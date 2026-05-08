#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM350110L10
// Description  : 생산계획
// Create By    : 2017.08.16 김영회
// Modify By    : 2020.05.14 박민지
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;

using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Enums;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using DevExpress.XtraEditors.Controls;
using DevExpress.Data;
using GMINMES.View.Handler;
using GMINMES.Util.Resources;

namespace GMINMES.View.SM
{
    public partial class SM350110L10 : BaseForm
    {

        #region Constructor
        public SM350110L10()
        {
            InitializeComponent();

            //전체체크
            chkSelect.Click += chkSelect_Click;
            //승인버튼 이벤트
            btnAppY.Click += BtnAppY_Click;

            gridEx.ActAddClicked += gridEx_ActAddClicked;
            gridEx.ActDeleteClicked += gridEx_ActDeleteClicked;

            //대분류 동적콤보
            lupItem1Cls.EditValueChanged += (object sender, EventArgs e) =>
            {
                lupItem2Cls.DataSource = null;

                if (lupItem1Cls.EditValue.GetNullToEmpty() == "")
                {
                    if (lupItem2Cls.Tag != null)
                    {
                        lupItem2Cls.DataSource = lupItem2Cls.Tag;
                    }
                }
                else
                {
                    DataTable dt = lupItem2Cls.Tag as DataTable;
                    if (dt != null)
                    {
                        var rowFilter = dt.AsEnumerable()
                            .Where(row => row["CD_V1"].GetNullToEmpty() == lupItem1Cls.EditValue.GetNullToEmpty());
                        if (rowFilter.Any())
                        {
                            lupItem2Cls.DataSource = rowFilter.CopyToDataTable();
                        }
                    }
                }
                lupItem2Cls.EditValue = "";
            };

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            if (this.MainParent != null && (this.MainParent.Contains("SM350110L10") || this.MainParent.Contains("SM350110L10")))
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Save = true,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Cancel = false,
                    Delete = false,
                    Confirm = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    New = false,
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }
            else
            {
                SetToolbarButtons(new Models.ToolbarButtons()
                {
                    Save = true,
                    SaveAndClose = false,
                    SaveAndNew = false,
                    Cancel = false,
                    Delete = false,
                    Confirm = false,
                    Next = false,
                    Previous = false,
                    Download = false,
                    New = false,
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }

        }

        protected override void InitControls()
        {
            //계획담당자
            txtPlanEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtPlanEmpNo.CodeName });

            //계획부서코드
            txtPlanOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv3, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtPlanOrgNo.CodeName });

            //대분류
            lupItem1Cls.SetDefault();
            lupItem1Cls.SetNullText("선택");
            lupItem1Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
            lupItem1Cls.DataSource = (lupItem1Cls.Tag as DataTable).Copy();
            if (lupItem1Cls.RowCount > 0) lupItem1Cls.SelectedIndex = 0;

            //중분류
            lupItem2Cls.SetDefault();
            lupItem2Cls.SetNullText("선택");
            lupItem2Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
            lupItem2Cls.DataSource = (lupItem2Cls.Tag as DataTable).Copy();
            if (lupItem2Cls.RowCount > 0) lupItem2Cls.SelectedIndex = 0;

            try
            {
                SetFieldNames();

                //TODO : Young 검색조건에 공통코드 Default 하기
                datPlanDt.EditFrValue = DateTime.Now.AddDays(0);
                datPlanDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                datPlanDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void DataInit()
        {
            //승인여부 초기화
            chkAppYn.EditValue = "";
        }

        protected override void InitGrid()
        {
            try
            {
                gridEx.MainGrid.Init();
                gridEx.MainGrid.AddColumn("CHK", "선택");
                gridEx.MainGrid.AddColumn("PLAN_NO", "계획번호", HorzAlignment.Center);
                gridEx.MainGrid.AddColumn("PLAN_ORG_NO", "계획부서코드", false);
                gridEx.MainGrid.AddColumn("PLAN_ORG_NM", "계획부서명");
                gridEx.MainGrid.AddColumn("PLAN_EMP_NO", "계획담당코드", false);
                gridEx.MainGrid.AddColumn("PLAN_EMP_NM", "계획담당", HorzAlignment.Center);
                gridEx.MainGrid.AddColumn("ITEM_CD", "제품코드");
                gridEx.MainGrid.AddColumn("ITEM_NM", "제품명");
                gridEx.MainGrid.AddColumn("ITEM_RV", "제품리비전", false);
                gridEx.MainGrid.AddColumn("BOM_CD", "BOM코드", false);
                gridEx.MainGrid.AddColumn("BOM_RV", "BOM리비전", false);
                gridEx.MainGrid.AddColumn("ITEM_SIZE", "규격");
                gridEx.MainGrid.AddColumn("SUB_SIZE", "하위규격", false);
                gridEx.MainGrid.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridEx.MainGrid.AddColumn("UNIT_CD", "단위",false);
                gridEx.MainGrid.AddColumn("PLAN_DT", "계획생산일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridEx.MainGrid.AddColumn("ITEM1_CLS", "대분류코드", false);
                gridEx.MainGrid.AddColumn("ITEM1_CLS_NM", "대분류");
                gridEx.MainGrid.AddColumn("ITEM2_CLS", "중분류코드", false);
                gridEx.MainGrid.AddColumn("ITEM2_CLS_NM", "중분류");
                gridEx.MainGrid.AddColumn("MOLD_CD", "금형코드", false);
                gridEx.MainGrid.AddColumn("MOLD_NM", "금형", false);
                gridEx.MainGrid.AddColumn("EQUI_CD", "설비코드", false);
                gridEx.MainGrid.AddColumn("EQUI_NM", "설비");
                gridEx.MainGrid.AddColumn("LINE_CLS", "라인코드", false);
                gridEx.MainGrid.AddColumn("LINE_CLS_NM", "지시라인");
                gridEx.MainGrid.AddColumn("APP_NM", "승인여부", HorzAlignment.Center);
                gridEx.MainGrid.AddColumn("APPLY_DT", "적용일자", HorzAlignment.Center, FormatType.DateTime, "d");
                gridEx.MainGrid.AddColumn("APPLY_YN", "적용여부", false);
                gridEx.MainGrid.AddColumn("REMK", "비고");

                gridEx.MainGrid.SetRepositoryItemCheckEdit("CHK");
                gridEx.MainGrid.SetEditable("CHK");

                //TODO : Young Grid Validation을 Init에서 Tag 함, if (DataValidate(gridEx.MainGrid) == false) return; 을 쓰기 위해 NotZero, Required가 필요함
                gridEx.MainGrid.SetRepositoryItemSpinEdit("QTY", "n2", null, false, true);
                gridEx.MainGrid.MainView.Columns["QTY"].Tag = ValiType.NotZero;
                gridEx.MainGrid.MainView.Columns["PLAN_EMP_NM"].Tag = ValiType.Require;
                gridEx.MainGrid.MainView.Columns["ITEM_NM"].Tag = ValiType.Require;
                gridEx.MainGrid.MainView.Columns["BOM_RV"].Tag = ValiType.Require;
                gridEx.MainGrid.SetRepositoryItemDateEdit("PLAN_DT", "d");

                //TODO : Young Grid Edit 활성화 한번에 주기
                gridEx.MainGrid.Editable = true;
                gridEx.MainGrid.SetEditable(new List<string>
                {
                    "PLAN_EMP_NM", "ITEM_NM", "QTY", "PLAN_DT", "EQUI_NM", "LINE_CLS_NM", "MOLD_NM", "BOM_RV", "REMK"
                });

                //TODO : Young Grid MinWidth 값 주기
                gridEx.MainGrid.Columns["QTY"].MinWidth = 80;
                gridEx.MainGrid.Columns["REMK"].MinWidth = 80;

                //그리드에 계획담당자 버튼 이벤트
                gridEx.MainGrid.SetRepositoryItem("PLAN_EMP_NM", new RepositoryItemButtonEdit());
                gridEx.MainGrid.Columns["PLAN_EMP_NM"].ColumnEdit.KeyDown += gridExEmpNo_KeyDown;
                gridEx.MainGrid.Columns["PLAN_EMP_NM"].ColumnEdit.EditValueChanged += gridExEmpNo_EditValueChanged;
                ((RepositoryItemButtonEdit)gridEx.MainGrid.Columns["PLAN_EMP_NM"].ColumnEdit).ButtonClick += gridExEmpNo_ButtonClick;

                //그리드에 제품코드 버튼이벤트
                gridEx.MainGrid.SetRepositoryItem("ITEM_NM", new RepositoryItemButtonEdit());
                gridEx.MainGrid.Columns["ITEM_NM"].ColumnEdit.KeyDown += gridExItemCd_KeyDown;
                gridEx.MainGrid.Columns["ITEM_NM"].ColumnEdit.EditValueChanged += gridExItemCd_EditValueChanged;
                ((RepositoryItemButtonEdit)gridEx.MainGrid.Columns["ITEM_NM"].ColumnEdit).ButtonClick += gridExItemCd_ButtonClick;

                //그리드에 설비 버튼 이벤트
                gridEx.MainGrid.SetRepositoryItem("EQUI_NM", new RepositoryItemButtonEdit());
                gridEx.MainGrid.Columns["EQUI_NM"].ColumnEdit.KeyDown += gridExEquiCd_KeyDown;
                gridEx.MainGrid.Columns["EQUI_NM"].ColumnEdit.EditValueChanged += gridExEquiCd_EditValueChanged;
                ((RepositoryItemButtonEdit)gridEx.MainGrid.Columns["EQUI_NM"].ColumnEdit).ButtonClick += gridExEquiCd_ButtonClick;

                //그리드에 금형 버튼 이벤트
                gridEx.MainGrid.SetRepositoryItem("MOLD_NM", new RepositoryItemButtonEdit());
                gridEx.MainGrid.Columns["MOLD_NM"].ColumnEdit.KeyDown += gridExMoldCd_KeyDown;
                gridEx.MainGrid.Columns["MOLD_NM"].ColumnEdit.EditValueChanged += gridExMoldCd_EditValueChanged;
                ((RepositoryItemButtonEdit)gridEx.MainGrid.Columns["MOLD_NM"].ColumnEdit).ButtonClick += gridExMoldCd_ButtonClick;

                //BOM리비전 버튼
                gridEx.MainGrid.SetRepositoryItem("BOM_RV", new RepositoryItemButtonEdit());
                gridEx.MainGrid.Columns["BOM_RV"].ColumnEdit.KeyDown += gridExBomRv_KeyDown;
                gridEx.MainGrid.Columns["BOM_RV"].ColumnEdit.EditValueChanged += gridExBomRv_EditValueChanged;
                ((RepositoryItemButtonEdit)gridEx.MainGrid.Columns["BOM_RV"].ColumnEdit).ButtonClick += gridExBomRv_ButtonClick;

                //그리드에 지시라인 버튼 이벤트
                gridEx.MainGrid.SetRepositoryItemLookUpEdit("LINE_CLS_NM", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM2040", GlobalVar.CorpCd, gridEx.MainGrid.GetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "LINE_CLS_NM") });

                //TODO : Young Empty그리드 일 때, 데이터가 들어갈 수 있게 Binding
                gridEx.MainGrid.EmptyDataTableBinding(true);

                //TODO : Young Grid에 추가/삭제/링크 버튼제어
                gridEx.SetToolbarVisible(true);
                gridEx.ButtonAddVisible = true;
                gridEx.ButtonAddEnabled = true;
                gridEx.ButtonDeleteVisible = true;
                gridEx.ButtonDeleteEnabled = true;
                gridEx.ButtonLinkVisible = false;
                gridEx.ButtonUnlinkVisible = false;
                gridEx.ButtonExportVisible = false;

                gridEx.SetEnable(true);

                gridEx.MainGrid.BestFitColumns();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_APP_YN", chkAppYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM350110L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.MainGrid.DataSource = res.GetData(0).GetDataTableColumnConvert("PLAN_DT", typeof(DateTime)); ;
                    gridEx.MainGrid.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridEx.MainGrid.BestFitColumns();
                    SetRecords(gridEx.MainGrid.TotalRecords, gridEx.MainGrid.CurrentRecords);

                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        #region 승인버튼 이벤트
        private void BtnAppY_Click(object sender, EventArgs e)
        {
            AppYnUpdate("Y");
        }

        private void AppYnUpdate(string pram)
        {
            if (gridEx.MainGrid.FocusedRowHandle < 0)
                return;

            gridEx.MainGrid.PostEditor();
            gridEx.MainGrid.UpdateCurrentRow();

            var chekedRows = gridEx.MainGrid.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            if (chekedRows.Any())
            {
                DataTable appYnUpdate = chekedRows.CopyToDataTable().SetParaRename()
                                    .DataTableColumnInputData("R_CRUD", "U10")
                                    .DataTableColumnInputData("V_APP_YN", pram);

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_SM350110L10_A10", appYnUpdate));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }
        #endregion

        #region 계획담당 이벤트
        void gridExEmpNo_EditValueChanged(object sender, EventArgs e)
        {
            gridEx.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "PLAN_EMP_NM", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "PLAN_EMP_NO", null);
            }
        }

        void gridExEmpNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEmpNoFind();
            }
        }

        void gridExEmpNo_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEmpNoFind();
            }
        }

        void gridExEmpNoFind()
        {
            try
            {
                gridEx.MainGrid.MainView.PostEditor();
                int rowHandle = gridEx.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridEx.MainGrid.SetValue(rowHandle, "PLAN_EMP_NM", ((DataParam)data).GetValue("EMP_NAME"));
                    gridEx.MainGrid.SetValue(rowHandle, "PLAN_EMP_NO", ((DataParam)data).GetValue("EMP_NO"));
                    gridEx.MainGrid.SetValue(rowHandle, "PLAN_ORG_NM", ((DataParam)data).GetValue("ORG_NM"));
                    gridEx.MainGrid.SetValue(rowHandle, "PLAN_ORG_NO", ((DataParam)data).GetValue("ORG_NO"));

                    gridEx.MainGrid.MainView.UpdateCurrentRow();
                    gridEx.MainGrid.BestFitColumns();
                    gridEx.MainGrid.Focus();
                    gridEx.MainGrid.SetFocus(rowHandle, "PLAN_EMP_NM");

                }
            }
            catch (Exception ex)
            {

                ShowErrBox(ex);
            }
        }
        #endregion

        #region 제품코드 이벤트
        void gridExItemCd_EditValueChanged(object sender, EventArgs e)
        {
            gridEx.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "ITEM_CD", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "ITEM_NM", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "ITEM_RV", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "BOM_RV", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "BOM_CD", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "ITEM_SIZE", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "SUB_SIZE", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "ITEM1_CLS_NM", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "ITEM2_CLS_NM", null);
            }
        }

        void gridExItemCd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExItemCdFind();
            }
        }

        void gridExItemCd_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExItemCdFind();
            }
        }

        void gridExItemCdFind()
        {
            try
            {
                gridEx.MainGrid.MainView.PostEditor();
                int rowHandle = gridEx.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridEx.MainGrid.SetValue(rowHandle, "ITEM_CD", ((DataParam)data).GetValue("ITEM_CD"));
                    gridEx.MainGrid.SetValue(rowHandle, "ITEM_NM", ((DataParam)data).GetValue("ITEM_NM"));
                    gridEx.MainGrid.SetValue(rowHandle, "ITEM_RV", ((DataParam)data).GetValue("ITEM_RV"));
                    gridEx.MainGrid.SetValue(rowHandle, "BOM_CD", ((DataParam)data).GetValue("BOM_CD"));
                    gridEx.MainGrid.SetValue(rowHandle, "BOM_RV", ((DataParam)data).GetValue("BOM_RV"));
                    gridEx.MainGrid.SetValue(rowHandle, "BOM_CD", ((DataParam)data).GetValue("BOM_CD"));
                    gridEx.MainGrid.SetValue(rowHandle, "ITEM_SIZE", ((DataParam)data).GetValue("ITEM_SIZE"));
                    gridEx.MainGrid.SetValue(rowHandle, "SUB_SIZE", ((DataParam)data).GetValue("SUB_SIZE"));
                    gridEx.MainGrid.SetValue(rowHandle, "ITEM1_CLS_NM", ((DataParam)data).GetValue("ITEM1_CLS_NM"));
                    gridEx.MainGrid.SetValue(rowHandle, "ITEM2_CLS_NM", ((DataParam)data).GetValue("ITEM2_CLS_NM"));

                    gridEx.MainGrid.MainView.UpdateCurrentRow();
                    gridEx.MainGrid.BestFitColumns();
                    gridEx.MainGrid.Focus();
                    gridEx.MainGrid.SetFocus(rowHandle, "ITEM_NM");
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region 설비코드 이벤트
        private void gridExEquiCd_EditValueChanged(object sender, EventArgs e)
        {
            gridEx.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "EQUI_NM", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "EQUI_CD", null);
            }
        }

        private void gridExEquiCd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExEquiCdFind();
            }
        }

        private void gridExEquiCd_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExEquiCdFind();
            }
        }

        void gridExEquiCdFind()
        {
            try
            {
                gridEx.MainGrid.MainView.PostEditor();
                int rowHandle = gridEx.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetEm1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridEx.MainGrid.SetValue(rowHandle, "EQUI_CD", ((DataParam)data).GetValue("EQUI_CD"));
                    gridEx.MainGrid.SetValue(rowHandle, "EQUI_NM", ((DataParam)data).GetValue("EQUI_NM"));

                    gridEx.MainGrid.MainView.UpdateCurrentRow();
                    gridEx.MainGrid.BestFitColumns();
                    gridEx.MainGrid.Focus();
                    gridEx.MainGrid.SetFocus(rowHandle, "EQUI_NM");
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region 금형코드 이벤트
        private void gridExMoldCd_EditValueChanged(object sender, EventArgs e)
        {
            gridEx.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "MOLD_NM", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "MOLD_CD", null);
            }
        }

        private void gridExMoldCd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExMoldCdFind();
            }
        }

        private void gridExMoldCd_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExMoldCdFind();
            }
        }

        void gridExMoldCdFind()
        {
            try
            {
                gridEx.MainGrid.MainView.PostEditor();
                int rowHandle = gridEx.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetEd1000m, new List<object> { GlobalVar.CorpCd });

                if (data != null)
                {
                    gridEx.MainGrid.SetValue(rowHandle, "MOLD_CD", ((DataParam)data).GetValue("MOLD_CD"));
                    gridEx.MainGrid.SetValue(rowHandle, "MOLD_NM", ((DataParam)data).GetValue("MOLD_NM"));

                    gridEx.MainGrid.MainView.UpdateCurrentRow();
                    gridEx.MainGrid.BestFitColumns();
                    gridEx.MainGrid.Focus();
                    gridEx.MainGrid.SetFocus(rowHandle, "MOLD_NM");
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region BOM리비전 버튼 이벤트
        private void gridExBomRv_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExBomRvFind();
            }
        }
        private void gridExBomRv_EditValueChanged(object sender, EventArgs e)
        {
            gridEx.MainGrid.PostEditor();

            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "BOM_CD", null);
                gridEx.MainGrid.SetValue(gridEx.MainGrid.FocusedRowHandle, "BOM_RV", null);
            }
        }

        private void gridExBomRv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExBomRvFind();
            }
        }

        private void gridExBomRvFind()
        {
            try
            {
                gridEx.MainGrid.PostEditor();
                int rowHandle = gridEx.MainGrid.FocusedRowHandle;

                object data = null;

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetSm3500_BOMRV, new List<object>
                                            { GlobalVar.CorpCd,
                                            gridEx.MainGrid.GetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "ITEM_CD"),
                                            gridEx.MainGrid.GetValue(gridEx.MainGrid.FocusedRowHandle, "ITEM_RV")
                                            });

                if (data != null)
                {
                    gridEx.MainGrid.SetValue(rowHandle, "BOM_CD", ((DataParam)data).GetValue("BOM_CD"));
                    gridEx.MainGrid.SetValue(rowHandle, "BOM_RV", ((DataParam)data).GetValue("BOM_RV"));

                    gridEx.MainGrid.MainView.UpdateCurrentRow();
                    gridEx.MainGrid.BestFitColumns();
                    gridEx.MainGrid.Focus();
                    gridEx.MainGrid.SetFocus(rowHandle, "BOM_RV");
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        private void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridEx.MainGrid.RecordCount; i++)
            {
                gridEx.MainGrid.SetValue(i, "CHK", CHK);
            }
        }

        //TODO : Young Grid 추가/삭제 시 이벤트 주기
        void gridEx_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();
        }

        void gridEx_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridEx.MainGrid.FocusedRowHandle < 0)
                return;

            var selectedRows = gridEx.MainGrid.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            if (selectedRows.AsEnumerable().Where(row => row["APPLY_YN"].GetNullToEmpty() == "Y").Any())
            {
                ShowMsgBox("작업지시가 확정된 계획은 삭제,수정할 수 없습니다.");
                return;
            }

            gridEx.MainGrid.MainView.DeleteRow(gridEx.MainGrid.FocusedRowHandle);
        }

        //TODO : Young Grid 추가/삭제 시 Default 값 주기
        private void AddNewRow()
        {
            gridEx.MainGrid.MainView.PostEditor();
            gridEx.MainGrid.MainView.AddNewRow();
            gridEx.MainGrid.MainView.Focus();
            gridEx.MainGrid.MainView.UpdateCurrentRow();
            gridEx.MainGrid.MainView.FocusedRowHandle = gridEx.MainGrid.MainView.RowCount - 1;

            int i = gridEx.MainGrid.MainView.FocusedRowHandle;
            gridEx.MainGrid.MainView.SetRowCellValue(gridEx.MainGrid.MainView.FocusedRowHandle, "CHK", "Y");
            gridEx.MainGrid.SetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "PLAN_ORG_NO", GlobalVar.OrgNo);
            gridEx.MainGrid.SetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "PLAN_ORG_NM", GlobalVar.OrgNm);
            gridEx.MainGrid.SetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "PLAN_EMP_NO", GlobalVar.EmpNo);
            gridEx.MainGrid.SetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "PLAN_EMP_NM", GlobalVar.EmpNm);
            gridEx.MainGrid.SetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "PLAN_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            gridEx.MainGrid.SetValue(gridEx.MainGrid.MainView.FocusedRowHandle, "QTY", 0);


        }

        #region DataSave
        protected override void DataSave(object arg, SaveCallback callback)
        {
            //그리드 상태 업데이트
            gridEx.MainGrid.MainView.PostEditor();
            gridEx.MainGrid.MainView.UpdateCurrentRow();

            var selectedRows = gridEx.MainGrid.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y" || row["ROWSTATE"].GetNullToEmpty() == "DELETE");
            if (selectedRows.Any())
            {
                if (selectedRows.AsEnumerable().Where(row => row["APPLY_YN"].GetNullToEmpty() == "Y").Any())
                {
                    ShowMsgBox("작업지시가 확정된 계획은 삭제,수정할 수 없습니다.");
                    return;
                }
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridEx.MainGrid) == false) return;

                DataRequest req = null;
                DataResult res = null;

                try
                {
                    req = new DataRequest();

                    DataTable selectDt = selectedRows.CopyToDataTable().SetParaRename();

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_SM350110L10_A10 = selectDt;

                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                        if (errorMessages.Count == 0)
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                            callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                        }
                        else
                        {
                            ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                        }
                    }
                    else
                    {
                        ShowErrBox(res.Message, res.ErrorObject);
                    }
                }
                catch (Exception ex)
                {
                    ShowErrBox(ex);
                }
            }
        }
        #endregion
    }
}