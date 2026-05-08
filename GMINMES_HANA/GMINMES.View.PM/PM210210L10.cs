#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM210210L10
// Description  : 생산실적이동
// Create By    : 2018.08.17 김영회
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
    public partial class PM210210L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public PM210210L10()
        {
            InitializeComponent();

            gridM10.RowClick += gridList_RowClick;

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
            if (this.MainParent != null && (this.MainParent.Contains("PM210210L10") || this.MainParent.Contains("PM210210L10")))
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
            else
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
                    Export = true,
                    Print = true,
                    Preview = true
                });
            }
			
		}

        protected override void InitCombo()
        {
            try
            {
                lupTrsProcCd.SetDefault();
                lupTrsProcCd.SetNullText("선택");
                lupTrsProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);
                if (lupTrsProcCd.RowCount > 0) lupTrsProcCd.SelectedIndex = 0;

                lupSouProcCd.SetDefault();
                lupSouProcCd.SetNullText("선택");
                lupSouProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1010", GlobalVar.CorpCd);
                if (lupSouProcCd.RowCount > 0) lupSouProcCd.SelectedIndex = 0;

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            datTranDt.EditFrValue = DateTime.Now.AddDays(-7);
            datTranDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
        }
		
		protected override void InitGrid()
        {
			try
			{
				gridM10.Init();
    //            gridList.AddColumn("QDC_NO_UP_NM", "상위문서명", HorzAlignment.Center);
				//gridList.AddColumn("QDC_NO", "문서번호", HorzAlignment.Center);
    //            gridList.AddColumn("QDC_NM", "문서명");
    //            gridList.AddColumn("QDC_DAT_NM", "파일명");
				//gridList.AddColumn("QDC_CLS_NM", "문서종류", HorzAlignment.Center);
    //            gridList.AddColumn("QDC_VER", "문서버전", HorzAlignment.Center);
    //            gridList.AddColumn("WRT_DT", "작성일자",HorzAlignment.Far);
    //            gridList.AddColumn("WRT_EMP_NM", "작성자", HorzAlignment.Center);
    //            gridList.AddColumn("CNF_DT", "승인일자", HorzAlignment.Center);
    //            gridList.AddColumn("CNF_EMP_NM", "승인자", HorzAlignment.Center);
    //            gridList.AddColumn("QDC_TYP_NM", "문서형식");
    //            gridList.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center);
    //            gridList.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center);
    //            gridList.AddColumn("DSP_SEQ", "표시순서", HorzAlignment.Center);
    //            gridList.AddColumn("REMK", "비고");

                gridM10.AddColumn("TRAN_NO", "이동전표번호", HorzAlignment.Center);
                gridM10.AddColumn("TRAN_DT", "이동일자", HorzAlignment.Center);
                gridM10.AddColumn("TRAN_CLS", "이동전표구분", false);
                gridM10.AddColumn("TRAN_CLS_NM", "이동전표구분명", HorzAlignment.Center);
                gridM10.AddColumn("SOU_PDIR_NO", "지시번호", HorzAlignment.Center);
                gridM10.AddColumn("SOU_PDIR_SQ", "지시순번", HorzAlignment.Center);
                gridM10.AddColumn("SOU_PROC_CD", "지시공정", false);
                gridM10.AddColumn("SOU_PROC_NM", "지시공정명");
                gridM10.AddColumn("TRS_PDIR_NO", "이동지시번호", HorzAlignment.Center);
                gridM10.AddColumn("TRS_PDIR_SQ", "이동지시순번", HorzAlignment.Center);
                gridM10.AddColumn("TRS_PROC_CD", "이동지시공정", false);
                gridM10.AddColumn("TRS_PROC_NM", "이동지시공정명");
                gridM10.AddColumn("TRAN_QTY", "이동수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridM10.AddColumn("REMK", "비고");

                gridM10.BestFitColumns();
                gridM10.EmptyDataTableBinding(true);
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

            this.mFocusedRow = e.RowHandle;
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                ShowEdit(gridM10.GetValue(e.RowHandle, "TRAN_NO"));
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                PM210210E10 form = new PM210210E10();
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
                                        .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM210210L10_R10 = dtParams;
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