#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PS210410L10
// Description  : 수금등록
// Create By    : 2017.07.21 김영회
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

namespace GMINMES.View.PS
{
    public partial class PS210410L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public PS210410L10()
        {
            InitializeComponent();

            gridList.RowClick += gridList_RowClick;

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
            if (this.MainParent != null && (this.MainParent.Contains("PS210410L10") || this.MainParent.Contains("PS210410L10")))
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
                //수금타입
                lupIcashTpy.SetDefault();
                lupIcashTpy.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PS1080", GlobalVar.CorpCd);

                //수금구분
                lupIcashCls.SetDefault();
                lupIcashCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PS1060", GlobalVar.CorpCd);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            //계좌번호
            txtIcashVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv6, "VEND_NO", "VEND_NM", new List<object> {GlobalVar.CorpCd, txtIcashVendNo.CodeName });

            //은행코드
            txtBankCd.SetInit(CodeHelpTypeEnum.GetCd4000mv2, "ID", "NM", new List<object> { "CD1180", GlobalVar.CorpCd, txtBankCd.CodeName });


            try
			{
				SetFieldNames();

                datIcashDt.EditFrValue = DateTime.Now.AddDays(0);
                datIcashDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
                datIcashDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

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
				gridList.Init();
				gridList.AddColumn("ICASH_NO", "수금번호", HorzAlignment.Center);
                gridList.AddColumn("ICASH_VEND_NO_NM", "수금거래처");
                gridList.AddColumn("ICASH_DT", "수금일자", HorzAlignment.Center);
				gridList.AddColumn("ICASH_TPY_NM", "수금타입", HorzAlignment.Center);
                gridList.AddColumn("ICASH_CLS_NM", "수금구분", HorzAlignment.Center);
                gridList.AddColumn("ICASH_AMT", "입금금액",HorzAlignment.Far);
                gridList.AddColumn("BACCT_NO", "계좌번호", HorzAlignment.Center);
                gridList.AddColumn("BILL_NO", "어음번호", HorzAlignment.Center);
                gridList.AddColumn("BANK_CD_NM", "은행코드", HorzAlignment.Center);
                //gridList.AddColumn("BANK_BRNM", "지점명", HorzAlignment.Center);
                gridList.AddColumn("DRAWER", "발행인");
                gridList.AddColumn("EN_DT", "만기일자", HorzAlignment.Center);
                gridList.AddColumn("RT_ICASH_NO", "반제지급번호", false);
                gridList.AddColumn("REMK", "비고");

                gridList.BestFitColumns();
                gridList.EmptyDataTableBinding(true);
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
                ShowEdit(gridList.GetValue(e.RowHandle, "ICASH_NO"));
            }
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                PS210410E10 form = new PS210410E10();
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
                sendValue.USP_PS210410L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);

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