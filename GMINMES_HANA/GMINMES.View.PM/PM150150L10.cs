#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM150150L10
// Description  : 생산지시 상세현황 리스트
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
    public partial class PM150150L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public PM150150L10()
        {
            InitializeComponent();

            gridM10.RowClick += gridM10_RowClick;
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
                datPdirDt.EditFrValue = DateTime.Now.ToString("yyy-MM-01");
                datPdirDt.EditToValue = DateTime.Now.AddMonths(1).AddDays(0 - DateTime.Now.Day);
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
                gridM10.AddColumn("PDIR_CLS_NM", "지시구분명", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_DT", "지시일자", HorzAlignment.Center);
                gridM10.AddColumn("ITEM_CD", "제품코드");
                gridM10.AddColumn("ITEM_NM", "제품명");
                gridM10.AddColumn("ITEM_RV", "리비전", false);
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("TEAM_CLS_NM", "관리팀명");
                gridM10.AddColumn("ITEMM_CLS_NM", "제품구분명");
                gridM10.AddColumn("PD_STDT", "생산시작일자", HorzAlignment.Center);
                gridM10.AddColumn("PD_ENDT", "생산종료일자", HorzAlignment.Center);
                gridM10.AddColumn("ROUTE_CD", "라우팅코드명", HorzAlignment.Center);
                gridM10.AddColumn("PROC_NM", "지시공정명");
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("S_BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("REMK", "비고");
                gridM10.AddColumn("LPR_NM", "최종공정", HorzAlignment.Center);
                gridM10.AddColumn("COM_NM", "완료", HorzAlignment.Center);
                gridM10.AddColumn("SOUR_CLS_NM", "근거구분", HorzAlignment.Center);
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
                ShowEdit(gridM10.GetValue(e.RowHandle, "PDIR_NO"));
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                PM150110E10 form = new PM150110E10();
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
                sendValue.USP_PM150150L10_R10 = dtParams;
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

        #region // 버튼핸들링 //
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        
    }
}