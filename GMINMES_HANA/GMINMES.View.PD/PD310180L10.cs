#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310180L10
// Description  : 매입/매출 집계표
// Create By    : 2018.10.24 김영회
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

namespace GMINMES.View.PD
{
    public partial class PD310180L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public PD310180L10()
        {
            InitializeComponent();

            gridList.RowClick += gridList_RowClick;

        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
		{
            if (this.MainParent != null && (this.MainParent.Contains("PD310180L10") || this.MainParent.Contains("PD310180L10")))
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
                    Preview = true,
                    New = false
                });
            }
			
		}

        protected override void InitCombo()
        {
            try
            {
                //수불거래처코드
                txtEiobVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEiobVendNo.CodeName });
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void InitControls()
        {
            datEiobDt.EditFrValue = DateTime.Now.AddDays(-7);
            datEiobDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
        }
		
		protected override void InitGrid()
        {
			try
			{
				gridList.Init();
                gridList.AddColumn("EIOB_VEND_NO", "수불업체코드", HorzAlignment.Center);
				gridList.AddColumn("VEND_NM", "거래처명");
                gridList.AddColumn("EIOB_DT", "일자", HorzAlignment.Center);
                gridList.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
				gridList.AddColumn("ITEM_NM", "품목명");
                gridList.AddColumn("ITEM_RV", "품목리비전",false);
                gridList.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList.AddColumn("IQTY", "입고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("IAMT", "입고금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList.AddColumn("OQTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("OAMT", "출고금액", HorzAlignment.Far, FormatType.Numeric, "n2");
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

        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {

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
                sendValue.USP_PD310180L10_R10 = dtParams;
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