#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM210150L10
// Description  : 생산실적 상세현황 리스트
// Create By    : 2016.12.05 안경은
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
    public partial class PM210150L10 : BaseForm
    {
        #region Constructor
        public PM210150L10()
        {
            InitializeComponent();

            gridM10.RowClick += gridList_RowClick;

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
                rdoDelvTmCls.EditValue = "";
                datWorkDt.EditFrValue = DateTime.Now.AddDays(-7);
                datWorkDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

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
                gridM10.AddColumn("PDIR_SQ", "지시순번", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridM10.AddColumn("PINP_QTY", "발주입고", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridM10.AddColumn("GINP_QTY", "기타입고", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridM10.AddColumn("POUT_QTY", "생산출고", HorzAlignment.Far, FormatType.Numeric, "n2");
                //gridM10.AddColumn("GOUT_QTY", "기타출고", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("COM_YN_NM", "완료여부", HorzAlignment.Center);
                gridM10.AddColumn("PSQ", "실적순번", HorzAlignment.Center);
                gridM10.AddColumn("PDIR_CLS", "지시구분코드", false);
                gridM10.AddColumn("PDIR_CLS_NM", "지시구분", HorzAlignment.Center);
                gridM10.AddColumn("PROC_CD", "지시공정코드", false);
                gridM10.AddColumn("PROC_NM", "지시공정", HorzAlignment.Center);
                gridM10.AddColumn("WORK_DT", "작업일자", false);
                gridM10.AddColumn("ITEM_CD", "제품코드");
                gridM10.AddColumn("ITEM_NM", "제품명");
                //gridM10.AddColumn("ITEM_RV", "제품리비전");
                gridM10.AddColumn("ITEM_SIZE", "규격");
                gridM10.AddColumn("SUB_SIZE", "하위규격");
                gridM10.AddColumn("ITEMM_CLS", "제품구분코드", false);
                gridM10.AddColumn("ITEMM_CLS_NM", "제품구분");
                gridM10.AddColumn("TEAM_CLS", "관리팀코드", false);
                //gridM10.AddColumn("TEAM_CLS_NM", "관리팀");
                gridM10.AddColumn("PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("LOSS_QTY", "LOSS수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridM10.AddColumn("SHIF_CLS", "작업조코드", false);
                gridM10.AddColumn("SHIF_CLS_NM", "작업조", HorzAlignment.Center);
                gridM10.AddColumn("EMP_NAME", "작업자");
                gridM10.AddColumn("DATA_REGNT", "완료승인자", HorzAlignment.Center);
                gridM10.AddColumn("STARTTIMES", "작업시작일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
                gridM10.AddColumn("ENDTIMES", "작업종료일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd HH:mm:ss");
                gridM10.AddColumn("WORK_TM", "작업일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd hh:mm");
                gridM10.AddColumn("PROJ_NO", "유효기간", HorzAlignment.Center);
                gridM10.AddColumn("EQUI_CD", "설비코드", false);
                gridM10.AddColumn("EQUI_NM", "설비명", HorzAlignment.Center);
                gridM10.AddColumn("LINE_CLS", "작업라인코드", false);
                gridM10.AddColumn("LINE_CLS_NM", "작업라인", HorzAlignment.Center);
                gridM10.AddColumn("EIOB_NO", "생산입고전표", false);
                gridM10.AddColumn("PEIOB_NO", "생산출고전표", false);
                gridM10.AddColumn("REMK", "비고");   

                gridM10.SetMerge(new List<string> { "PDIR_NO", "PDIR_SQ", "PDIR_QTY", "COM_YN_NM" });
                gridM10.BestFitColumns();


            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region // 로우클릭 //
        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;
            
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                DataParam data = new DataParam();

                data.Add("PDIR_NO", gridM10.GetValue(e.RowHandle, "PDIR_NO"));
                data.Add("PDIR_SQ", gridM10.GetValue(e.RowHandle, "PDIR_SQ"));
                data.Add("PSQ", gridM10.GetValue(e.RowHandle, "PSQ"));
                ShowEdit(data);
            }
            
            
		
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                PM210150E10 form = new PM210150E10();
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
                                        .DataTableColumnInputData("V_COM_YN", rdoDelvTmCls.EditValue);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210150L10_R10 = dtParams;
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