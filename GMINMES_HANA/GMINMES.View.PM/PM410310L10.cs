#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM410310L10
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
    public partial class PM410310L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
        public PM410310L10()
        {
            InitializeComponent();

            gridList.RowClick += gridList_RowClick;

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
                Preview = false
			});
		}

        protected override void InitCombo()
        {
            try
            {
           
                //공정코드
                lupSubProcCd.SetDefault();
                lupSubProcCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1015", GlobalVar.CorpCd);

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
                gridList.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                gridList.AddColumn("ITEM_NM", "제품명");
                gridList.AddColumn("WORK_DT", "작업일자", HorzAlignment.Center);
                gridList.AddColumn("PBAD_CLS_NM", "공정불량구분", HorzAlignment.Center);
                gridList.AddColumn("SUB_PROC_NM", "세부공정");
                gridList.AddColumn("BAD_CD_NM", "불량코드");
                gridList.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0");

                gridList.SetWidth("ITEM_CD", 120);
                gridList.SetWidth("ITEM_NM", 260);
                gridList.SetWidth("WORK_DT", 120);
                gridList.SetWidth("PBAD_CLS_NM", 100);
                gridList.SetWidth("SUB_PROC_NM", 120);
                gridList.SetWidth("BAD_CD_NM", 120);

                gridList.BestFitColumns();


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
        }
        #endregion

        #region // 폼로딩핸들링 //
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
                sendValue.USP_PM410310L10_R10 = dtParams;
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
        protected override void ActExport()
        {
			gridList.ExportToXlsx();
        }
        protected override void ActPreview()
        {
			gridList.PrintPreview();
        }
        protected override void ActPrint()
        {
			gridList.MainView.Print();
		}
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion
    }
}