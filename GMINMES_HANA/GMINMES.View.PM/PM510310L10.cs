#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM510310L10
// Description  : 공정검사
// Create By    : 2018.08.23 김영회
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
using DevExpress.XtraBars;
using System.IO;

namespace GMINMES.View.PM
{
    public partial class PM510310L10 : BaseForm
    {
        private int mFocusedRow = -1;

        DataTable codeDt = new DataTable();

        #region Constructor
        public PM510310L10()
        {
            InitializeComponent();

            gridM10.SelectionChanged += GridM10_SelectionChanged;

            datWorkDt.EditValueChanged += DatWorkDt_EditValueChanged;

            codeDt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2570", GlobalVar.CorpCd);
        }

        private void DatWorkDt_EditValueChanged(object sender, EventArgs e)
        {
            txtStusDt.EditValue = datWorkDt.Text.Substring(0, 10);
        }
        #endregion

        #region // 생산지시리스트 그리드 클릭 이벤트 // 
        private void GridM10_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            txtPdirNo.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO");
            txtPdirSq.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ");
            txtProcCd.EditValue = gridM10.GetValue(gridM10.FocusedRowHandle, "PROC_NM");

            try
            {
                req = new DataRequest();
                DataTable dtParams = new DataTable().RowAdd().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PDIR_NO", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_NO"))
                    .DataTableColumnInputData("V_PDIR_SQ", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_SQ"))
                    .DataTableColumnInputData("V_PROC_CD", gridM10.GetValue(gridM10.FocusedRowHandle, "PROC_CD"));

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM510310L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    datWorkDt.Properties.Mask.EditMask = "yyyy-MM-dd HH:mm";
                    datWorkDt.Properties.Mask.UseMaskAsDisplayFormat = true;

                     if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);
                        txtProcCd.EditValue = dr["PROC_CD_NM"];
                        datWorkDt.EditValue = dr["WORK_DT"];
                        txtWorkEmpNo.SetEnable(false);
                        lupShifCls.SetEnable(false);
                    }
                    else 
                    {
                        txtWorkEmpNo.CodeName = "";
                        txtWorkEmpNo.CodeId = "";
                        lupShifCls.EditValue = "";
                        txtWorkEmpNo.SetEnable(true);
                        lupShifCls.SetEnable(true);
                        datWorkDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                        txtStusDt.EditValue = datWorkDt.Text.Substring(0, 10);
                    }
                   
                    var addColumn = codeDt.AsEnumerable().Where(row => row["CD_V1"].GetNullToEmpty() == gridM10.GetValue(gridM10.FocusedRowHandle, "PROC_CD").GetNullToEmpty() && row["CD_V5"].GetNullToEmpty() == "Y");
                    //Begin
                    grid11.MainGrid.MainView.BeginUpdate();
 
                    grid11.MainGrid.Columns.Clear();
   
                    grid11.MainGrid.AddColumn("PISP_SQ", "순번", HorzAlignment.Center);
                    grid11.MainGrid.AddColumn("EQUI_CD", "설비코드");
                    grid11.MainGrid.AddColumn("EQUI_CD_NM", "설비명");
                    grid11.MainGrid.AddColumn("ISPI_CLS", "항목구분");
                    grid11.MainGrid.AddColumn("ISPT_CLS", "검사구분", HorzAlignment.Center);
                    grid11.MainGrid.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "N0");
                    grid11.MainGrid.AddColumn("INPU_QTY", "투입수량", HorzAlignment.Far, FormatType.Numeric, "N0");
                    grid11.MainGrid.AddColumn("WROK_QTY", "작업수량", HorzAlignment.Far, FormatType.Numeric, "N0");

                    //grid Validation
                    grid11.MainGrid.MainView.Columns["EQUI_CD"].Tag = ValiType.Require;
                    grid11.MainGrid.MainView.Columns["ISPI_CLS"].Tag = ValiType.Require;
                    grid11.MainGrid.MainView.Columns["ISPT_CLS"].Tag = ValiType.Require;

                    //TODO : Young Grid, 조건에 맞는 Item을 addColumn
                    foreach (var item in addColumn)
                    {
                        switch (item["CD_V6"].GetNullToEmpty())
                        {
                            //CD_V6 = 데이터Type, ""=NVARCHAR(양품/불량), "DECIMAL"=(숫자값), "CONFIRM"=NVARCHAR(완료/제외)
                            case "":
                                grid11.MainGrid.AddColumn(item["CD_V3"].GetNullToEmpty(), item["NM"].GetNullToEmpty(), HorzAlignment.Center);
                                //RadioGroup 하드코딩, RadioGroup은 DataParam을 파라미터로 받는다.
                                DataParam param1 = new DataParam() { { "Y", "양품" }, { "N", "불량" } };
                                //RadioGroup으로 SetRepository설정
                                grid11.MainGrid.SetRepositoryItemRadioGroup(item["CD_V3"].GetNullToEmpty(), param1);
                                break;

                            case "DECIMAL":
                                grid11.MainGrid.AddColumn(item["CD_V3"].GetNullToEmpty(), item["NM"].GetNullToEmpty() + item["CD_V4"].GetNullToEmpty(), HorzAlignment.Far, FormatType.Numeric, "N0");
                                //DECIMAL이므로 SpinEdit
                                grid11.MainGrid.SetRepositoryItemSpinEdit(item["CD_V3"].GetNullToEmpty(), "n0", null, false, true);
                                break;
                            case "DECIMAL2":
                                grid11.MainGrid.AddColumn(item["CD_V3"].GetNullToEmpty(), item["NM"].GetNullToEmpty() + item["CD_V4"].GetNullToEmpty(), HorzAlignment.Far, FormatType.Numeric, "N2");
                                //DECIMAL이므로 SpinEdit
                                grid11.MainGrid.SetRepositoryItemSpinEdit(item["CD_V3"].GetNullToEmpty(), "n2", null, false, true);
                                break;
                            case "CONFIRM":
                                grid11.MainGrid.AddColumn(item["CD_V3"].GetNullToEmpty(), item["NM"].GetNullToEmpty(), HorzAlignment.Center);
                                DataParam param2 = new DataParam() { { "Y", "완료" }, { "N", "제외" } };
                                grid11.MainGrid.SetRepositoryItemRadioGroup(item["CD_V3"].GetNullToEmpty(), param2);
                                break;
                            case "STRING":
                                grid11.MainGrid.AddColumn(item["CD_V3"].GetNullToEmpty(), item["NM"].GetNullToEmpty(), HorzAlignment.Default);
                                break;
                        }
                        //추가된 컬럼은 Editable
                        grid11.MainGrid.SetEditable(new List<string>
                        {
                            item["CD_V3"].GetNullToEmpty()
                        });
                    }
                    //항목구분 SetWidth
                    grid11.MainGrid.SetWidth("ISPI_CLS", 150);

                    //설비코드
                    grid11.MainGrid.SetRepositoryItem("EQUI_CD_NM", new RepositoryItemButtonEdit());
                    grid11.MainGrid.Columns["EQUI_CD_NM"].ColumnEdit.KeyDown += gridM11Equi_KeyDown;
                    grid11.MainGrid.Columns["EQUI_CD_NM"].ColumnEdit.EditValueChanged += gridM11Equi_EditValueChanged;
                    ((RepositoryItemButtonEdit)grid11.MainGrid.Columns["EQUI_CD_NM"].ColumnEdit).ButtonClick += gridM11Equi_ButtonClick;

                    //항목구분
                    grid11.MainGrid.SetRepositoryItemLookUpEdit("ISPI_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PM2540", GlobalVar.CorpCd, grid11.MainGrid.GetValue(grid11.MainGrid.MainView.FocusedRowHandle, "ISPI_CLS") });

                    //검사구분
                    grid11.MainGrid.SetRepositoryItemLookUpEdit("ISPT_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "PM2550", GlobalVar.CorpCd, grid11.MainGrid.GetValue(grid11.MainGrid.MainView.FocusedRowHandle, "ISPT_CLS") });

                    //기본컬럼 SetEditable
                    grid11.MainGrid.SetEditable(new List<string>
                    {
                        "EQUI_CD_NM", "ISPI_CLS", "ISPT_CLS", "INPU_QTY", "WROK_QTY"
                    });

                    //Grid11에 데이터 바인딩
                    grid11.MainGrid.EmptyDataTableBinding();
                    grid11.DataSource = res.GetData(0);
                    grid11.BestFitColumns();

                    //END
                    grid11.MainGrid.MainView.EndUpdate();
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
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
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
        protected override void InitCombo()
        {
            try
            {
                //지시구분
                lupPdirCls.SetDefault();
                lupPdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1020", GlobalVar.CorpCd);
                //제품구분
                lupItemmCls.SetDefault();
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                //공정코드
                lupProcCdF.SetDefault();
                lupProcCdF.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);
                //작업조
                lupShifCls.SetDefault();
                lupShifCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1030", GlobalVar.CorpCd);
                //등록자
                txtWorkEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtWorkEmpNo.CodeName });
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            try
            {
                SetFieldNames();
                datPdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                datPdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                txtPdirNo.SetEnable(false);
                txtPdirSq.SetEnable(false);
                txtProcCd.SetEnable(false);
                txtStusDt.SetEnable(false);
                lcItemShifCls.Tag = true;
                lcItemWorkEmpNo.Tag = true;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        protected override void InitGrid()
        {
            try
            {
                gridM10.Init();
                gridM10.AddColumn("PDIR_NO", "지시번호", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("PDIR_CLS_NM", "지시구분명");
                gridM10.AddColumn("PROC_NM", "지시공정명");
                gridM10.AddColumn("PDIR_DT", "지시일자", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_CD", "제품코드");
                gridM10.AddColumn("ITEM_NM", "제품코드명");
                gridM10.AddColumn("ITEM_RV", "제품리비전",false);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("TEAM_CLS_NM", "관리팀명");
                gridM10.AddColumn("ITEMM_CLS_NM", "제품구분명", HorzAlignment.Center);
                gridM10.AddColumn("PD_STDT", "생산시작일자", HorzAlignment.Center);
                gridM10.AddColumn("PD_ENDT", "생산종료일자", HorzAlignment.Center);
                gridM10.AddColumn("ROUTE_CD", "라우팅코드명", HorzAlignment.Center);
                gridM10.AddColumn("WORK_CLS", "자작구분", false);
                gridM10.AddColumn("JWRK_QTY", "가용수량", HorzAlignment.Far, FormatType.Numeric, "N0");
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("S_BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("LPR_NM", "최종공정", HorzAlignment.Center);
                gridM10.AddColumn("COM_NM", "완료", HorzAlignment.Center);
                gridM10.AddColumn("SOUR_CLS_NM", "근거구분");
                gridM10.AddColumn("CPLAN_NO", "출하계획번호", HorzAlignment.Center);
                gridM10.AddColumn("PLAN_NO", "생산계획번호", HorzAlignment.Center);

                gridM10.SetWidth("PDIR_QTY", 80);
                gridM10.SetWidth("S_PRO_QTY", 80);
                gridM10.SetWidth("S_GOD_QTY", 80);
                gridM10.SetWidth("S_BAD_QTY", 80);
                gridM10.SetWidth("REMK", 160);

                gridM10.BestFitColumns();

                gridM10.Columns["PDIR_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["PDIR_SQ"].Fixed = FixedStyle.Left;

                //추가버튼 클릭시 이벤트
                grid11.ActAddClicked += (object sender, ItemClickEventArgs e) =>
                {
                    //Validation
                    if (txtPdirNo.EditValue.GetNullToEmpty() == "" && txtPdirSq.EditValue.GetNullToEmpty() == "")
                    {
                        ShowMsgBox("먼저 작업지시를 선택해주세요.");
                        return;
                    }
                    grid11.MainGrid.AddNewRowEx();
                    //지시수량은 작업지시서에서 가져옴
                    grid11.MainGrid.SetValue(grid11.MainGrid.MainView.FocusedRowHandle, "PDIR_QTY", gridM10.GetValue(gridM10.FocusedRowHandle, "PDIR_QTY"));
                    grid11.MainGrid.BestFitColumns();
                };

                //삭제시 이벤트
                grid11.ActDeleteClicked += (object sender, ItemClickEventArgs e) =>
                {
                    if (grid11.MainGrid.FocusedRowHandle < 0)
                        return;

                    grid11.MainGrid.MainView.DeleteRow(grid11.MainGrid.FocusedRowHandle);
                };

                grid11.MainGrid.BestFitColumns();

                //Grid11 추가/삭제 외 버튼설정
                grid11.SetToolbarVisible(true);
                grid11.ButtonAddVisible = true;
                grid11.ButtonAddEnabled = true;
                grid11.ButtonDeleteVisible = true;
                grid11.ButtonDeleteEnabled = true;
                grid11.ButtonLinkVisible = false;
                grid11.ButtonUnlinkVisible = false;
                grid11.ButtonExportVisible = false;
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

            DataTable dt = new DataTable();
            dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2570", GlobalVar.CorpCd);

            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10");

                dtParams.Columns.Add("V_PROC_CD", typeof(string), "V_PROC_CD_F");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210550L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    if (res.GetData(0).Rows.Count == 0)
                    {
                        //Grid10에 값이 없을경우, Grid11영역 및 하단 버튼 초기화
                        grid11.Clear();
                        txtPdirNo.EditValue = "";
                        txtPdirSq.EditValue = "";
                        txtProcCd.EditValue = "";
                        txtWorkEmpNo.CodeName = "";
                        txtWorkEmpNo.CodeId = "";
                        lupShifCls.EditValue = "";
                        txtWorkEmpNo.SetEnable(true);
                        lupShifCls.SetEnable(true);
                        datWorkDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                        txtStusDt.EditValue = datWorkDt.Text.Substring(8, 2);
                    }
                    gridM10.BestFitColumns();
                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);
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

        protected override void DataSave(object arg, SaveCallback callback)
        {
            grid11.MainGrid.MainView.PostEditor();
            grid11.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidate(grid11.MainGrid) == false) return;

            DataRequest req = null;
            DataResult res = null;
            DataTable dtMst = null;

            DataTable dtMasterSave = grid11.MainGrid.MainView.GetGridViewToEmptyDataTable();

            try
            {
                req = new DataRequest();

                dtMst = grid11.MainGrid.DataTable.GetStateAddToDataTable().Copy();
                foreach(DataRow row in dtMst.Rows)
                {
                    if(row["ROWSTATE"].ToString().Equals("INSERT"))
                    {
                        row["PDIR_NO"] = txtPdirNo.EditValue.GetNullToEmpty();
                        row["PDIR_SQ"] = txtPdirSq.EditValue.GetNullToEmpty();
                        row["PROC_CD"] = gridM10.GetValue(gridM10.FocusedRowHandle, "PROC_CD");
                        row["STUS_DT"] = txtStusDt.EditValue.GetNullToEmpty();
                        row["SHIF_CLS"] = lupShifCls.EditValue.GetNullToEmpty();
                        row["WORK_EMP_NO"] = txtWorkEmpNo.EditValue.GetNullToEmpty();
                    }                    
                }
                dtMst.DataTableColumnInputData("WORK_DT", datWorkDt.EditValue.GetDateTimeConvert("yyyy-MM-dd HH:mm")).SetParaRename().Copy();

                //Status Validation
                if (dtMst.Rows.Count.GetNullToZero() == 0)
                {
                    ShowMsgBox("변경된 내용이 없습니다.");
                    return;
                }

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM510310L10_A10 = dtMst;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        //저장후 Grid11 재로딩
                        GridM10_SelectionChanged(null, null);
                        //state상태를 초기화함(중복저장 방지)
                        grid11.MainGrid.DataTable.AcceptChanges();
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }
        #endregion

        #region // 등록자, 등록자코드 //
        void gridM11Emp_EditValueChanged(object sender, EventArgs e)
        {
            grid11.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                grid11.MainGrid.SetValue(grid11.MainGrid.FocusedRowHandle, "WORK_EMP_NO", null);
            }
        }
        void gridM11Emp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM11EmpNmFind();
            }
        }
        void gridM11Emp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM11EmpNmFind();
            }
        }
        void gridM11EmpNmFind()
        {
            try
            {
                grid11.MainGrid.MainView.PostEditor();
                int rowHandle = grid11.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400m, new List<object> { GlobalVar.CorpCd, grid11.MainGrid.GetValue(grid11.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NO") });
                if (data != null)
                {
                    grid11.MainGrid.SetValue(rowHandle, "WORK_EMP_NO", ((DataParam)data).GetValue("ID"));
                    grid11.MainGrid.SetValue(rowHandle, "WORK_EMP_NM", ((DataParam)data).GetValue("NM"));
                    grid11.MainGrid.MainView.UpdateCurrentRow();
                    grid11.MainGrid.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion      

        #region // 설비코드 //
        void gridM11Equi_EditValueChanged(object sender, EventArgs e)
        {
            grid11.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                grid11.MainGrid.SetValue(grid11.MainGrid.FocusedRowHandle, "EQUI_CD", null);
            }
        }

        void gridM11Equi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM11EquiFind();
            }
        }
        void gridM11Equi_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM11EquiFind();
            }
        }
        void gridM11EquiFind()
        {
            try
            {
                grid11.MainGrid.MainView.PostEditor();
                int rowHandle = grid11.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetEm1000mv1, new List<object> { GlobalVar.CorpCd, grid11.MainGrid.GetValue(grid11.MainGrid.MainView.FocusedRowHandle, "EQUI_CD_NM") });

                if (data != null)
                {
                    grid11.MainGrid.SetValue(rowHandle, "EQUI_CD", ((DataParam)data).GetValue("EQUI_CD"));
                    grid11.MainGrid.SetValue(rowHandle, "EQUI_CD_NM", ((DataParam)data).GetValue("EQUI_NM"));
                    grid11.MainGrid.MainView.UpdateCurrentRow();
                    grid11.MainGrid.Focus();
                    grid11.BestFitColumns();

                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
    }
}