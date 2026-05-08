#region Header
//---------------------------------------------------------------------------
//
// Class Name   : EM110110L20
// Description  : 설비리스트
// Create By    : 2016.11.03 김 용 남, 2016.11.18 안경은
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

namespace GMINMES.View.EM
{
    public partial class EM110110L20 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
		public EM110110L20()
        {
            InitializeComponent();

            gridList.PagingChanged += gridList_PagingChanged;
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
                Export = true,
                Print = true,
                New = false,
                Preview = true
            });
		}
	
		protected override void InitControls()
        {
			try
			{
                SetFieldNames();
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
                gridList.ShowPaging = true;
                gridList.SetPageSize(100);
				gridList.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
                gridList.AddColumn("EQUI_NM", "설비명칭");
                gridList.AddColumn("EQUI_UNIQ_NO", "설비고유번호", HorzAlignment.Center);
                gridList.AddColumn("OFF_CHK_DT", "공인기관 검교정일자", HorzAlignment.Center, FormatType.DateTime, "d");
                gridList.AddColumn("SELF_CHK_DT", "자체검교정일자", HorzAlignment.Center, FormatType.DateTime, "d");
                gridList.AddColumn("NEXT_CHK_DT", "차기검교정일자", HorzAlignment.Center, FormatType.DateTime, "d");

                gridList.SetWidth("OFF_CHK_DT", 120);

                gridList.SetRepositoryItemDateEdit("OFF_CHK_DT", "d");
                gridList.SetRepositoryItemDateEdit("SELF_CHK_DT", "d");
                gridList.SetRepositoryItemDateEdit("NEXT_CHK_DT", "d");

                gridList.SetEditable(new List<string>
                {
                    "OFF_CHK_DT","SELF_CHK_DT","NEXT_CHK_DT"
                });

                gridList.Columns["EQUI_CD"].Fixed = FixedStyle.Left;
                gridList.Columns["EQUI_NM"].Fixed = FixedStyle.Left;
                gridList.Columns["EQUI_UNIQ_NO"].Fixed = FixedStyle.Left;

                gridList.BestFitColumns();

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion       

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                EM110110E10 form = new EM110110E10();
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
                                        .DataTableColumnInputData("V_PAGE_NO", gridList.PageNo)
                                        .DataTableColumnInputData("V_PAGE_SIZE", gridList.PageSize);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM110110L20_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    //gridList.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridList.SetPaging();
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

        #region gridEx_PagingChanged
        void gridList_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion

        #region DataSave
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            ShowWait();
            //그리드 상태 업데이트
            gridList.MainGrid.MainView.PostEditor();
            gridList.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dt = gridList.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "U10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM110110L20_R10 = dt;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                  ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                  callback(arg, res.GetReturnValue());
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
    }
}