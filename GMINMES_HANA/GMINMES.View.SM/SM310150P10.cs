#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM310150P10
// Description  : 수불등록 -> 발주전표 팝업
// Create By    : 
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
using GMINMES.View.GridControls;

namespace GMINMES.View.SM
{
    public partial class SM310150P10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region 변수선언
        string[] returnVal = null;
        //DataParam param = new DataParam();
        public object returnValue = new object();
        public int ChangeCount = 0;
        #endregion

        #region Constructor
        public SM310150P10()
        {
            InitializeComponent();

            this.Text = "BOM소요량조회";
        }
        #endregion

        //---------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------
        #region InitButtons
        protected override void InitButtons()
		{
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Refresh = false,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false,
                Preview = false
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
			try
			{
                SetFieldNames();

                this.Text = "BOM소요량조회";
            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

		#region InitGrid
		protected override void InitGrid()
        {
			try
            {

                gridList.Init();
                gridList.AddColumn("ITEM_CD", "품목코드");
                gridList.AddColumn("ITEM_RV", "품목리비전");
                gridList.AddColumn("ITEM_NM", "품목명");
                gridList.AddColumn("ITEM_SIZE", "규격");
                gridList.AddColumn("SUB_SIZE", "하위규격");
                gridList.AddColumn("TEAM_CLS_NM", "관리팀", HorzAlignment.Center);
                gridList.AddColumn("NUJ_QTY", "누적소요량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("SFQTY", "안전재고량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("SMQTY", "수주잔량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("JJQTY", "재고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("LOCA_NO", "창고위치", HorzAlignment.Center);

                gridList.ShowFooter = true;
                gridList.EmptyDataTableBinding();
                gridList.BestFitColumns();

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = (param as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");                

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_SM310150P10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.BestFitColumns();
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
                CloseWait();
            }
        }
        #endregion

        #region Export & Print 

        protected override void ActExport()
        {
			//gridList.ExportToXlsx();
        }
        protected override void ActPreview()
        {
			//gridList.PrintPreview();
        }
        protected override void ActPrint()
        {
			//gridList.MainView.Print();
		}

        #endregion

    }
}