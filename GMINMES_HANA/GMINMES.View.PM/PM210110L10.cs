#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM210110L10
// Description  : 생산실적 리스트
// Create By    : 2016.12.01 안경은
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

namespace GMINMES.View.PM
{
    public partial class PM210110L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public PM210110L10()
        {
            InitializeComponent();

            gridM10.RowClick += gridM10_RowClick;
            gridM10.CellValueChanged += gridM10_CellValueChanged;
            btnCom_Y.Click += btnComY_Click;
            btnCom_N.Click += btnComN_Click;
            btnStr_Y.Click += btnStrY_Click; 
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
			SetToolbarButtons(new Models.ToolbarButtons()
			{
				Save = false,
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
                //사업부
                lupTeamCls.SetDefault();
                lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                //제품구분
                lupItemmCls.SetDefault();
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                //공정코드
                lupProcCd.SetDefault();
                lupProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);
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
                chkComYn.EditValue = "";
                datPdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                datPdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                chkComYn.EditValue = "";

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
                gridM10.AddColumn("CHK", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_NO", "지시번호", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_SQ", "순번", HorzAlignment.Center, FormatType.Numeric, "n0");
                gridM10.AddColumn("PDIR_CLS_NM", "지시구분명");
                gridM10.AddColumn("PDIR_DT", "지시일자", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_CD", "제품코드");
                gridM10.AddColumn("ITEM_NM", "제품코드명");
                gridM10.AddColumn("ITEM_RV", "제품리비전",false);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("TEAM_CLS_NM", "관리팀명");
                gridM10.AddColumn("ITEMM_CLS_NM", "제품구분명", HorzAlignment.Center);
                gridM10.AddColumn("PD_STDT", "생산시작지시일", HorzAlignment.Center);
                gridM10.AddColumn("PD_ENDT", "생산종료지시일", HorzAlignment.Center);
                gridM10.AddColumn("PD_ENDT_REAL", "최근생산일",false);
                gridM10.AddColumn("ROUTE_CD", "라우팅코드명", HorzAlignment.Center);
                gridM10.AddColumn("PROC_NM", "지시공정명");
                gridM10.AddColumn("WORK_CLS", "자작구분", false); 
                gridM10.AddColumn("JWRK_QTY", "가용수량", HorzAlignment.Far, FormatType.Numeric, "N2");
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_LOSS_QTY", "LOSS수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("LPR_NM", "최종공정", HorzAlignment.Center);
                gridM10.AddColumn("COM_NM", "완료", HorzAlignment.Center);
                gridM10.AddColumn("SOUR_CLS_NM", "근거구분");
                gridM10.AddColumn("CPLAN_NO", "출하계획번호",false);
                gridM10.AddColumn("ST_YN1", "시작여부");
                //gridM10.AddColumn("PLAN_NO", "생산계획번호", HorzAlignment.Center);

                gridM10.SetRepositoryItemCheckEdit("CHK");
                gridM10.SetEditable("CHK");

                gridM10.SetWidth("PDIR_QTY", 80);
                gridM10.SetWidth("S_PRO_QTY", 80);
                gridM10.SetWidth("S_GOD_QTY", 80);
                gridM10.SetWidth("S_BAD_QTY", 80);
                gridM10.SetWidth("REMK", 160);

                gridM10.BestFitColumns();

                gridM10.Columns["CHK"].Fixed = FixedStyle.Left;
                gridM10.Columns["PDIR_NO"].Fixed = FixedStyle.Left;
                gridM10.Columns["PDIR_SQ"].Fixed = FixedStyle.Left;

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region // 로우클릭 //
        void gridM10_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;
            
			this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                if (gridM10.GetValue(e.RowHandle, "ST_YN1").GetNullToEmpty() == "미시작")
                {
                    ShowMsgBox("시작후 입력할수 있습니다");
                    return;
                }
                if (gridM10.GetValue(e.RowHandle, "COM_YN").GetNullToEmpty() == "Y")
                {
                    ShowMsgBox("진행이 완료된 실적은 생산실적 추가 불가합니다.");
                    return;
                }
                else if (gridM10.GetValue(e.RowHandle, "WORK_CLS").GetNullToEmpty() != "10")
                {
                    ShowMsgBox("외주 공정은 실적등록이 불가합니다.");
                    return;
                }
                else
                {
                    DataParam data = new DataParam();
                    data.Add("PDIR_NO", gridM10.GetValue(e.RowHandle, "PDIR_NO"));
                    data.Add("PDIR_SQ", gridM10.GetValue(e.RowHandle, "PDIR_SQ"));
                    ShowEdit(data);
                }
            }
            
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                PM210110E10 form = new PM210110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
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
                                        .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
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
        #endregion

        #region // 완료, 미완료버튼 //
        //
        void gridM10_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {


            if (e.Column.FieldName.Equals("CHK"))
            {
                ((DataView)gridM10.MainGrid.MainView.DataSource).Table
                    .Select("PDIR_NO=" + gridM10.GetValue(e.RowHandle, "PDIR_NO").GetNullToEmpty() + "AND PDIR_SQ=" + gridM10.GetValue(e.RowHandle, "PDIR_SQ").GetNullToEmpty()).ToList<DataRow>()
                    .ForEach(r => r["CHK"] = gridM10.GetValue(e.RowHandle, "CHK").GetNullToEmpty());
            }

        }

        void btnComY_Click(object sender, EventArgs e)  //완료처리
        {

            if (gridM10.FocusedRowHandle < 0)
                return;

            gridM10.MainView.PostEditor();
            gridM10.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMenus = gridM10.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "I10")
                    .DataTableColumnInputData("V_WORK_STATE", "C")
                    .DataTableColumnInputData("V_PDIR_EMP_NO", GlobalVar.EmpNo)
                    .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                    ;

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_POP_PDIR_ST_BUTTON = dtMenus;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (res.GetData(0).Rows.Count == 0)
                {
                    MsgBox.Show("처리할 지시번호를 체크해주세요.");
                    return;
                }

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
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
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }


            ComYNUpdate("Y");
        }


        void btnComN_Click(object sender, EventArgs e)  //미완료처리
        {
            ComYNUpdate("N");
        }



        private void ComYNUpdate(string pram)
        {
            if (gridM10.FocusedRowHandle < 0)
                return;

            gridM10.MainView.PostEditor();
            gridM10.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMenus = gridM10.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "U10")
                    .DataTableColumnInputData("V_COM_YN", pram);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210110L10_A10 = dtMenus;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (res.GetData(0).Rows.Count == 0)
                {
                    MsgBox.Show("처리할 지시번호를 체크해주세요.");
                    return;
                }

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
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
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }

        }
        #endregion

        #region //작업시작버튼//
        void btnStrY_Click(object sender, EventArgs e)  //작업시작처리
        {
            if (gridM10.FocusedRowHandle < 0)
                return;

            gridM10.MainView.PostEditor();
            gridM10.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMenus = gridM10.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "I10")
                    .DataTableColumnInputData("V_WORK_STATE", "S")
                    .DataTableColumnInputData("V_PDIR_EMP_NO", GlobalVar.EmpNo)
                    .DataTableColumnInputData("V_WORK_EMP_NO", GlobalVar.EmpNo)
                    ;

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_POP_PDIR_ST_BUTTON = dtMenus;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (res.GetData(0).Rows.Count == 0)
                {
                    MsgBox.Show("처리할 지시번호를 체크해주세요.");
                    return;
                }

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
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
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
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