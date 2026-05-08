#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM310130L10
// Description  : 가동비가동등록
// Create By    : 2018.08.17 안경은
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

namespace GMINMES.View.PM
{
    public partial class PM310130L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public PM310130L10()
        {
            InitializeComponent();
            gridM10.MainGrid.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                string runsCls = gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "RUNS_CLS").GetNullToEmpty();

                gridM10.MainGrid.MainView.BeginUpdate();

                if (runsCls != "20" && (
                    gridM10.MainGrid.MainView.FocusedColumn.FieldName == "NRUN_COD"
                    || gridM10.MainGrid.MainView.FocusedColumn.FieldName == "NRUN_CAU_COD"
                    || gridM10.MainGrid.MainView.FocusedColumn.FieldName == "NRUN_REMK"
                    ))
                {
                    e.Cancel = true;
                }

                gridM10.MainGrid.MainView.EndUpdate();
            };
            txtEquiCd.EditValueChanged += txtEquiCd_EditValueChanged;
        }
        private void txtEquiCd_EditValueChanged(object value)
        {
            txtFEquiCd.CodeId = txtEquiCd.CodeId.GetNullToEmpty();
            txtFEquiCd.CodeName = txtEquiCd.CodeName.GetNullToEmpty();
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
                //가동구분
                lupRunsCls.SetDefault();
                lupRunsCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2510", GlobalVar.CorpCd);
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
                datWorkDt.EditFrValue = DateTime.Now.AddDays(-7);
                datWorkDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                //검색설비코드
                txtEquiCd.SetInit(CodeHelpTypeEnum.GetEm1000mv1, "EQUI_CD", "EQUI_NM", new List<object> { GlobalVar.CorpCd, txtEquiCd.CodeName });
                //등록설비코드
                txtFEquiCd.SetInit(CodeHelpTypeEnum.GetEm1000mv1, "EQUI_CD", "EQUI_NM", new List<object> { GlobalVar.CorpCd, txtFEquiCd.CodeName }); 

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
                // 가동/비가동 리스트 영역
                gridM10.MainGrid.Init();
                gridM10.MainGrid.AddColumn("STUS_NO", "상태번호", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("WORK_DT", "작업일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridM10.MainGrid.AddColumn("SHIF_CLS", "작업조", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("WORK_EMP_NM", "등록자");
                gridM10.MainGrid.AddColumn("WORK_EMP_NO", "등록자코드", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("EQUI_CD_NM", "설비");
                gridM10.MainGrid.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                gridM10.MainGrid.AddColumn("RUNS_CLS", "가동구분");
                gridM10.MainGrid.AddColumn("LINE_CLS", "작업라인");
                gridM10.MainGrid.AddColumn("STDT", "시작시각", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm");
                gridM10.MainGrid.AddColumn("ENDT", "종료시각", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm");
                gridM10.MainGrid.AddColumn("RUNS_TM", "가동비가동시간(분)", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.MainGrid.AddColumn("NRUN_COD", "비가동코드");
                gridM10.MainGrid.AddColumn("NRUN_CAU_COD", "비가동원인코드");
                gridM10.MainGrid.AddColumn("NRUN_REMK", "비가동원인기록");
                gridM10.MainGrid.AddColumn("REMK", "비고");

                gridM10.MainGrid.SetWidth("REMK", 150);
                gridM10.MainGrid.SetWidth("STDT", 150);
                gridM10.MainGrid.SetWidth("ENDT", 150);

                //추가버튼 클릭시 이벤트
                gridM10.ActAddClicked += (object sender, ItemClickEventArgs e) =>
                {
                    //그리드 초기화
                    gridM10.MainGrid.AddNewRowEx();
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "WORK_DT", DateTime.Now.ToString("yyyy-MM-dd"));
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "SHIF_CLS", "10");
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NO", GlobalVar.EmpNo);
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NM", GlobalVar.EmpNm);
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "EQUI_CD", txtFEquiCd.CodeId.GetNullToEmpty());
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "EQUI_CD_NM", txtFEquiCd.CodeName.GetNullToEmpty());
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "STDT", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "ENDT", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "RUNS_TM", 0);
                    gridM10.MainGrid.BestFitColumns();
                };

                //삭제시 이벤트
                gridM10.ActDeleteClicked += (object sender, ItemClickEventArgs e) =>
                {
                    if (gridM10.MainGrid.FocusedRowHandle < 0)
                        return;

                    gridM10.MainGrid.MainView.DeleteRow(gridM10.MainGrid.FocusedRowHandle);
                    gridM10.MainGrid.PostEditor();
                };

                //Validation Require
                gridM10.MainGrid.MainView.Columns["WORK_DT"].Tag = ValiType.Require;
                gridM10.MainGrid.MainView.Columns["SHIF_CLS"].Tag = ValiType.Require;
                gridM10.MainGrid.MainView.Columns["WORK_EMP_NO"].Tag = ValiType.Require;
                gridM10.MainGrid.MainView.Columns["EQUI_CD"].Tag = ValiType.Require;
                gridM10.MainGrid.MainView.Columns["RUNS_CLS"].Tag = ValiType.Require;
                gridM10.MainGrid.MainView.Columns["STDT"].Tag = ValiType.Require;
                gridM10.MainGrid.MainView.Columns["ENDT"].Tag = ValiType.Require;
                //gridM10.MainGrid.MainView.Columns["RUNS_TM"].Tag = ValiType.NotZero;

                gridM10.MainGrid.SetEditable(new List<string>
                {
                    "WORK_DT", "WORK_EMP_NM", "REMK", "SHIF_CLS", "EQUI_CD_NM", "RUNS_CLS", "NRUN_COD", "NRUN_CAU_COD", "STDT", "ENDT", "NRUN_REMK", "LINE_CLS"
                });


                //작업조
                gridM10.MainGrid.SetRepositoryItemLookUpEdit("SHIF_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM1030", GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "SHIF_CLS") });

                //등록자
                gridM10.MainGrid.SetRepositoryItem("WORK_EMP_NM", new RepositoryItemButtonEdit());
                gridM10.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.KeyDown += gridM10Emp_KeyDown;
                gridM10.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit.EditValueChanged += gridM10Emp_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM10.MainGrid.Columns["WORK_EMP_NM"].ColumnEdit).ButtonClick += gridM10Emp_ButtonClick;

                //설비코드
                gridM10.MainGrid.SetRepositoryItem("EQUI_CD_NM", new RepositoryItemButtonEdit());
                gridM10.MainGrid.Columns["EQUI_CD_NM"].ColumnEdit.KeyDown += gridM10Equi_KeyDown;
                gridM10.MainGrid.Columns["EQUI_CD_NM"].ColumnEdit.EditValueChanged += gridM10Equi_EditValueChanged;
                ((RepositoryItemButtonEdit)gridM10.MainGrid.Columns["EQUI_CD_NM"].ColumnEdit).ButtonClick += gridM10Equi_ButtonClick;

                //가동구분
                gridM10.MainGrid.SetRepositoryItemLookUpEdit("RUNS_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM2510", GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "RUNS_CLS") });

                //비가동코드
                gridM10.MainGrid.SetRepositoryItemLookUpEdit("NRUN_COD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM2520", GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "NRUN_COD") });

                //비가동원인코드
                gridM10.MainGrid.SetRepositoryItemLookUpEdit("NRUN_CAU_COD", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM2530", GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "NRUN_CAU_COD") });

                //라인구분
                gridM10.MainGrid.SetRepositoryItemLookUpEdit("LINE_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                new List<object> { "PM2040", GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "LINE_CLS") });

                gridM10.MainGrid.SetRepositoryItemDateEdit("WORK_DT", "d");
                gridM10.MainGrid.SetRepositoryItemDateEdit("STDT", "yyyy-MM-dd HH:mm");
                gridM10.MainGrid.SetRepositoryItemDateEdit("ENDT", "yyyy-MM-dd HH:mm");

                gridM10.MainGrid.EmptyDataTableBinding();
                gridM10.MainGrid.BestFitColumns();

                gridM10.MainGrid.Columns["STDT"].ColumnEdit.EditValueChanged += (object sender, EventArgs e) =>
                {
                    gridM10.MainGrid.PostEditor();
                    DateTime stdt = new DateTime();
                    DateTime endt = new DateTime();


                    //시작시각
                    if (gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "STDT").GetNullToEmpty() != "")
                    {
                        stdt = DateTime.Parse(gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "STDT").GetNullToEmpty());
                    }
                    //종료시각
                    if (gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "STDT").GetNullToEmpty() != "")
                    {
                        endt = DateTime.Parse(gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "ENDT").GetNullToEmpty());
                    }

                    //TimeSpan을 이용한 분계산
                    TimeSpan sp = endt.Subtract(stdt);

                    if (sp.TotalMinutes.GetIntNullToZero() < 0)
                    {
                        ShowMsgBox("가동/비가동 시간은 -가 될 수 없습니다.");
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "STDT", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "ENDT", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        sp = TimeSpan.Zero;
                    }

                    //합계
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "RUNS_TM", sp.TotalMinutes.GetIntNullToZero());
                };

                gridM10.MainGrid.Columns["ENDT"].ColumnEdit.EditValueChanged += (object sender, EventArgs e) =>
                {
                    gridM10.MainGrid.PostEditor();
                    DateTime stdt = new DateTime();
                    DateTime endt = new DateTime();

                    //시작시각
                    if (gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "ENDT").GetNullToEmpty() != "")
                    {
                        stdt = DateTime.Parse(gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "STDT").GetNullToEmpty());
                    }

                    //종료시각
                    if (gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "ENDT").GetNullToEmpty() != "")
                    {
                        endt = DateTime.Parse(gridM10.MainGrid.GetValue(gridM10.MainGrid.FocusedRowHandle, "ENDT").GetNullToEmpty());
                    }

                    //TimeSpan을 이용한 분계산
                    TimeSpan sp = endt.Subtract(stdt);

                    if (sp.TotalMinutes.GetIntNullToZero() < 0)
                    {
                        ShowMsgBox("가동/비가동 시간은 -가 될 수 없습니다.");
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "STDT", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "ENDT", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                        sp = TimeSpan.Zero;
                    }

                    //합계
                    gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "RUNS_TM", sp.TotalMinutes.GetIntNullToZero());
                };

                //가동, 비가동에 따른 Validation 설정
                gridM10.MainGrid.Columns["RUNS_CLS"].ColumnEdit.EditValueChanged += (object sender, EventArgs e) =>
                {
                    gridM10.MainGrid.PostEditor();
                    object value = ((ButtonEdit)sender).EditValue;
                    if (value.GetNullToEmpty() == "10")
                    {
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "NRUN_COD", "");
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "NRUN_CAU_COD", "");
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "NRUN_REMK", "");
                        gridM10.MainGrid.MainView.Columns["NRUN_COD"].Tag = "";
                        gridM10.MainGrid.MainView.Columns["NRUN_CAU_COD"].Tag = "";
                    }
                    else
                    {
                        gridM10.MainGrid.SetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "NRUN_CAU_COD", "0000");
                    }
                };

                gridM10.SetToolbarVisible(true);
                gridM10.ButtonAddVisible = true;
                gridM10.ButtonAddEnabled = true;
                gridM10.ButtonDeleteVisible = true;
                gridM10.ButtonDeleteEnabled = true;
                gridM10.ButtonLinkVisible = false;
                gridM10.ButtonUnlinkVisible = false;
                gridM10.ButtonExportVisible = false;


            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region // 작업자, 작업자코드 //
        void gridM10Emp_EditValueChanged(object sender, EventArgs e)
        {
            gridM10.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "WORK_EMP_NO", null);
            }
        }
        void gridM10Emp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM10EmpNmFind();
            }
        }
        void gridM10Emp_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM10EmpNmFind();
            }
        }
        void gridM10EmpNmFind()
        {
            try
            {
                gridM10.MainGrid.MainView.PostEditor();
                int rowHandle = gridM10.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetCd1400m, new List<object> { GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "WORK_EMP_NM") });
                if (data != null)
                {
                    gridM10.MainGrid.SetValue(rowHandle, "WORK_EMP_NO", ((DataParam)data).GetValue("ID"));
                    gridM10.MainGrid.SetValue(rowHandle, "WORK_EMP_NM", ((DataParam)data).GetValue("NM"));
                    gridM10.MainGrid.MainView.UpdateCurrentRow();
                    gridM10.MainGrid.Focus();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 설비코드 //
        void gridM10Equi_EditValueChanged(object sender, EventArgs e)
        {
            gridM10.MainGrid.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;
            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM10.MainGrid.SetValue(gridM10.MainGrid.FocusedRowHandle, "EQUI_CD", null);
            }
        }
        void gridM10Equi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridM10EquiFind();
            }
        }
        void gridM10Equi_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridM10EquiFind();
            }
        }
        void gridM10EquiFind()
        {
            try
            {
                gridM10.MainGrid.MainView.PostEditor();
                int rowHandle = gridM10.MainGrid.FocusedRowHandle;

                object data = null;
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetEm1000mv1, new List<object> { GlobalVar.CorpCd, gridM10.MainGrid.GetValue(gridM10.MainGrid.MainView.FocusedRowHandle, "EQUI_CD_NM") });

                if (data != null)
                {
                    gridM10.MainGrid.SetValue(rowHandle, "EQUI_CD", ((DataParam)data).GetValue("EQUI_CD"));
                    gridM10.MainGrid.SetValue(rowHandle, "EQUI_CD_NM", ((DataParam)data).GetValue("EQUI_NM"));
                    gridM10.MainGrid.MainView.UpdateCurrentRow();
                    gridM10.MainGrid.Focus();
                }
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
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM310130L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    //Grid11에 데이터 바인딩
                    gridM10.DataSource = res.GetData(0).GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("WORK_DT", typeof(DateTime)), new KeyValuePair<string, Type>("STDT", typeof(DateTime)), new KeyValuePair<string, Type>("ENDT", typeof(DateTime)) });
                    gridM10.BestFitColumns();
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
        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(gridM10.MainGrid) == false) return;
            if (DataValidategrid10() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dt = gridM10.MainGrid.DataTable.GetStateAddToDataTable().GetDataTableColumnConvert(new List<KeyValuePair<string, Type>>() { new KeyValuePair<string, Type>("WORK_DT", typeof(DateTime)), new KeyValuePair<string, Type>("STDT", typeof(DateTime)), new KeyValuePair<string, Type>("ENDT", typeof(DateTime)) })
                    .DataTableColumnInputData("R_CRUD", "I10")
                    .SetParaRename().Copy();

                foreach (DataRow row in dt.Rows)
                {
                    if(row["V_ROWSTATE"].GetNullToEmpty() == "DELETE")
                    {
                        row["R_CRUD"] = "D10";
                    }
                }
                //Status Validation
                if (dt.Rows.Count.GetNullToZero() == 0)
                {
                    ShowMsgBox("변경된 내용이 없습니다.");
                    return;
                }

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM310130L10_A10 = dt.GetDataTableDateToStringConvert("yyyy-MM-dd HH:mm");

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                        //state상태를 초기화함(중복저장 방지)
                        gridM10.MainGrid.DataTable.AcceptChanges();
                        DataLoad(null);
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

        #region // 그리드 필수체크 //
        private bool DataValidategrid10()
        {
            try
            {
                if (gridM10.MainGrid.DataTable.GetStateAddToDataTable().Rows.Count > 0)
                {

                    for (int i = 0; i < gridM10.MainGrid.DataTable.Rows.Count; i++)
                    {
                        string RusnCls = gridM10.MainGrid.GetValue(i, "RUNS_CLS").GetNullToEmpty();
                        if (RusnCls == "20")
                        {
                            string NrunCod = gridM10.MainGrid.GetValue(i, "NRUN_COD").GetNullToEmpty();
                            string NrunCauCod = gridM10.MainGrid.GetValue(i, "NRUN_CAU_COD").GetNullToEmpty();

                            if (NrunCod == "")
                            {
                                MsgBox.Show(string.Format("{0}행의 비가동코드를 선택하세요: ", i + 1));
                                return false;
                            }
                            if (NrunCauCod == "")
                            {
                                MsgBox.Show(string.Format("{0}행의 비가동원인코드를 선택하세요: ", i + 1));
                                return false;
                            }
                        }
                    }
                }
                return true;
            }
            catch
            {

                return false;
            }
        }
        #endregion

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion      
    }
}