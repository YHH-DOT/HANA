#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310110P30
// Description  : 출고지시서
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

namespace GMINMES.View.PD
{
    public partial class PD310110E20 : BaseForm
    {
		private int mFocusedRow = -1;

        #region 변수선언
        string[] returnVal = null;
        #endregion

        #region Constructor
        public PD310110E20()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;
            this.Text = "제품수불상세전표등록";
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
                Save = true,
                SaveAndClose = true,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
			try
			{
                SetFieldNames();

                this.EditMode = EditModeEnum.New;
                this.Text = "제품수불상세전표등록";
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
				gridList.AddColumn("EIOB_NO", "수불전표번호", false);
				gridList.AddColumn("EIOB_SQ", "수불전표순번", false);
				gridList.AddColumn("EIOB_AQ", "수불전표항번", false);
                gridList.AddColumn("EIOB_DT", "수불일자", false);
                gridList.AddColumn("ITEM_CD", "제품코드", false);
                gridList.AddColumn("ESERI_NO", "제품시리얼번호");

                gridList.AddColumn("DATA_REGDT", "등록수정일", false);
                gridList.AddColumn("DATA_REGNT", "등록수정자", false);

                gridList.SetEditable(new List<string>
                {
                    "ESERI_NO"
                });

                gridList.SetWidth("ESERI_NO", 200);

                //gridList.SetRepositoryItemDateEdit("EIOB_DT", "d");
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
        // 이벤트 핸들링
        //---------------------------------------------------------------------

		void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;

			this.mFocusedRow = e.RowHandle;
			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
                //DataParam data = new DataParam();
                //data.Add("CORP_CD", GlobalVar.CorpCd);
                //data.Add("VEND_NO", gridList.GetValue(e.RowHandle, "VEND_NO"));
                //ShowEdit(data);
                fnRtnStr(e.RowHandle);
                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }

        //---------------------------------------------------------------------
        // 폼로딩 핸들링
        //---------------------------------------------------------------------
        #region ShowEdit
        protected override void ShowEdit(object data)
        {
            try
            {
                /*
                PD310110E10 form = new PD310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
                */
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 핸들링
        //---------------------------------------------------------------------
        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        //---------------------------------------------------------------------
        // 데이터 핸들링
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                MsgBox.Show("데이터 조회 오류...", "확인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }


            ShowWait();

            DataTable dtParams1 = (param as DataParam).GetDictionaryToDataTable();

            txtEiobNo.EditValue = dtParams1.Rows[0]["Eiob_No"].ToString();
            txtEiobSq.EditValue = dtParams1.Rows[0]["Eiob_Sq"].ToString();
            dteEiobDt.EditValue = dtParams1.Rows[0]["Eiob_DT"].ToString();
            txtItemCd.EditValue = dtParams1.Rows[0]["ITEM_CD"].ToString();
            txtItemNm.EditValue = dtParams1.Rows[0]["ITEM_NM"].ToString();
            txtQty.EditValue = dtParams1.Rows[0]["QTY"].ToString();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110E10_A30 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.BestFitColumns();

                    if (gridList.MainGrid.MainView.RowCount < 1)
                    {
                        for (int i = 0; i < txtQty.EditValue.GetIntNullToZero(); i++)
                        {
                            gridList.AddNewRow();
                        }

                        gridList.MainGrid.MainView.Focus();
                        gridList.MainGrid.MainView.UpdateCurrentRow();
                        gridList.FocusedRowHandle = 0;
                    }

                    this.EditMode = EditModeEnum.Modify;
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

        protected override void DataSave(object arg, SaveCallback callback)
        {
            //그리드 상태 업데이트
            gridList.MainGrid.MainView.PostEditor();
            gridList.MainGrid.MainView.UpdateCurrentRow();

            ShowWait();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidateEditPrdtGrid() == false) return;


            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPD6150M = gridList.DataTable.GetStateAddToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110E10_A30 = dtPD6150M;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                        DataParam data = new DataParam();
                        data.Add("CORP_CD", GlobalVar.CorpCd);
                        data.Add("EIOB_NO", res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                        data.Add("EIOB_SQ", res.GetData(0).Rows[0]["RTN_SQ"].ToString());

                        data.Add("EIOB_DT", dteEiobDt.EditValue.ToString());
                        data.Add("ITEM_CD", txtItemCd.EditValue.ToString());
                        data.Add("ITEM_NM", txtItemNm.EditValue.ToString());
                        data.Add("QTY", txtQty.EditValue.ToString());

                        callback(arg, data);
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }


        #region // DataValidate ///////////////////////////////////////////////
        private bool DataValidateEditPrdtGrid()
        {
            try
            {
                if (gridList.RecordCount > 0)
                {
                    for (int i = 0; i < gridList.MainGrid.MainView.DataRowCount; i++)
                    {

                        string ESERI_NO = gridList.GetValue(i, "ESERI_NO").ToString();

                        if (ESERI_NO == "" )
                        {
                            MsgBox.Show(string.Format("{0}행의 제품시리얼번호를 입력하세요.: ", i));
                            return false;
                        }

                        gridList.SetValue(i, "EIOB_NO", txtEiobNo.Text);
                        gridList.SetValue(i, "EIOB_SQ", txtEiobSq.Text);
                        //gridList.SetValue(i, "EIOB_AQ", txtEiobNo.Text);
                        gridList.SetValue(i, "EIOB_DT", dteEiobDt.EditValue.ToString());
                        gridList.SetValue(i, "ITEM_CD", txtItemCd.Text);
                        //gridList.SetValue(i, "CRUD", "I10");

                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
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

        #region 그리드 선택값 입력밑 전송
        public string[] ReturnVal { get { return returnVal; } set { returnVal = value; } }

        public void fnRtnStr(int row)
        {
            if (gridList.RecordCount > 0)
            {
                returnVal = new string[gridList.Columns.Count];

                for (int i = 0; i < gridList.Columns.Count; i++)
                {
                    returnVal[i] = Convert.ToString(gridList.GetValue(row, i));
                }
            }
            
        }
        #endregion

        #endregion

    }
}