#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD120200L10
// Description  : 마감관리
// Create By    : 2017.11.30 안 경 은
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

namespace GMINMES.View.CD
{
    public partial class CD120200L10 : BaseForm
    {
        #region Constructor
		public CD120200L10()
        {
            InitializeComponent();

            gridM10.CustomDrawCell += GridList_CustomDrawCell;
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
				Save = true,
                //Refresh = false,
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
		#endregion

		#region InitControls
		protected override void InitControls()
        {
			try
			{
				SetFieldNames();

                //마감년도
				spnCloYy.SetFormat("0000");
				spnCloYy.Properties.MinValue = 2000;
				spnCloYy.Properties.MaxValue = 2999;
				spnCloYy.EditValue = DateTime.Now.Year;
				spnCloYy.Properties.Appearance.Options.UseTextOptions = true;
				spnCloYy.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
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
				gridM10.Init();
				gridM10.AddColumn("CORP_CD", "회사코드", false);
				gridM10.AddColumn("CLO_YYMM", "마감년월", HorzAlignment.Center);
                gridM10.AddColumn("CLO_BUS", "마감업무", HorzAlignment.Center);
                gridM10.AddColumn("CLO_NM", "마감여부", HorzAlignment.Center);
                gridM10.AddColumn("REMK", "마감사유");
                gridM10.AddColumn("CLO_YN", "선택", HorzAlignment.Center);
                gridM10.SetRepositoryItemCheckEdit("CLO_YN");

                #region RepositoryItemLookUpEdit
                //마감업무
                gridM10.SetRepositoryItemLookUpEdit("CLO_BUS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                    new List<object> { "CD1060", GlobalVar.CorpCd, gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "CLO_BUS") });
                #endregion

                gridM10.SetWidth("CLO_BUS", 180);
                gridM10.SetWidth("CLO_YYMM", 150);
                gridM10.SetWidth("REMK", 300);

                gridM10.SetEditable(new List<string> { "CLO_YN", "CLO_BUS", "REMK" });

                gridM10.EmptyDataTableBinding(true);
                gridM10.BestFitColumns();
            }
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (spnCloYy.Value.ToString() == "")
            {
                MessageBox.Show("마감년도를 입력하세요.", "확인");
                spnCloYy.Focus();
                return;
            }
            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                DataTable dt = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD120200L10_A10 = dt;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
					gridM10.DataSource = res.GetData(0);
					gridM10.BestFitColumns();
					if (res.GetData(0) != null)
						SetRecords(res.GetData(0).Rows.Count);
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

        #region DataSave
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            ShowWait();
            //그리드 상태 업데이트
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dt = gridM10.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "U10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD120200L10_A10 = dt;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, res.GetReturnValue());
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
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }
        #endregion

        #region
        //그리드 뷰 커스터마이징     
        private void GridList_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            GridView view = sender as GridView;

            if (e.Column.FieldName == "CLO_NM")
            {
                string value = view.GetRowCellValue(e.RowHandle, "CLO_NM").ToString();

                if (value.Equals("마감"))
                {
                    e.Appearance.ForeColor = Color.Red;
                }
            }
        }
        #endregion
    }
}