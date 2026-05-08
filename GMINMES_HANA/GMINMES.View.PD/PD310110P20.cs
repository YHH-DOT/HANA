#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310110P20
// Description  : 수불등록 -> 출고지시서 팝업
// Create By    : 
//
//---------------------------------------------------------------------------
#endregion

using System;
using DevExpress.Utils;
using System.Data;
using System.Windows.Forms;

using GMINMES.Models;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Util;
using GMINMES.Win.Utils;
using System.Dynamic;
using System.Collections.Generic;
using DevExpress.XtraGrid.Columns;


namespace GMINMES.View.PD
{
    public partial class PD310110P20 : BaseForm
    {
		private int mFocusedRow = -1;
        public int ChangeCount = 0;

        #region 변수선언
        string[] returnVal = null;
        #endregion

        #region Constructor
        public PD310110P20()
        {
            InitializeComponent();

			gridMstList.RowClick += gridList_RowClick;
            this.Text = "출고지시서검색팝업";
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
                Refresh = true,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = true,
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

                dteEdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                dteEdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

                //전표종류
                lueEdirCls.SetDefault();
                lueEdirCls.SetNullText("ALL");
                lueEdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1120", GlobalVar.CorpCd);
                if (lueEdirCls.RowCount > 0) lueEdirCls.SelectedIndex = 0;

                //수불구분
                lueWacd.SetDefault();
                lueWacd.SetNullText("ALL");
                lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1300", GlobalVar.CorpCd);
                if (lueWacd.RowCount > 0) lueWacd.SelectedIndex = 0;

                //창고
                lueEmetCls.SetDefault();
                lueEmetCls.SetNullText("ALL");
                lueEmetCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lueEmetCls.RowCount > 0) lueEmetCls.SelectedIndex = 0;

                //수불부서
                lueEdirOrgNo.SetDefault();
                lueEdirOrgNo.SetNullText("ALL");
                lueEdirOrgNo.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1200m, GlobalVar.CorpCd);
                if (lueEdirOrgNo.RowCount > 0) lueEdirOrgNo.SelectedIndex = 0;

                //수불담당자
                lueEdirEmpNo.SetDefault();
                lueEdirEmpNo.SetNullText("ALL");
                lueEdirEmpNo.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1400m, GlobalVar.CorpCd);
                if (lueEdirEmpNo.RowCount > 0) lueEdirEmpNo.SelectedIndex = 0;

                //출고업체
                txtEdirVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtEdirVendNo.CodeName });

                this.Text = "출고지시서검색팝업";
                this.btnAdd.Click += btnAdd_Click;
                this.btnMinus.Click += btnMinus_Click;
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

                gridMstList.Init();
				gridMstList.AddColumn("EDIR_NO", "출고지시번호");
				gridMstList.AddColumn("EDIR_DT", "출고지시일자");
				gridMstList.AddColumn("ITEM_CD", "제품코드",false);
                gridMstList.AddColumn("ITEM_NM", "제품명", false);
                gridMstList.AddColumn("ITEM_RV", "제품리비전", false);
                gridMstList.AddColumn("EDIR_CLS", "지시구분", false);
                gridMstList.AddColumn("EDIR_CLS_NM", "지시구분");
                gridMstList.AddColumn("WACD", "창고코드", false);
                gridMstList.AddColumn("WACD_NM", "창고");
                gridMstList.AddColumn("RWACD", "요청창고코드", false);
                gridMstList.AddColumn("RWACD_NM", "요청창고");

                gridMstList.AddColumn("EDIR_ORG_NO", "지시부서코드", false);
                gridMstList.AddColumn("EDIR_ORG_NM", "지시부서");
                gridMstList.AddColumn("EDIR_EMP_NO", "지시담당자", false);
                gridMstList.AddColumn("EDIR_EMP_NM", "지시담당자", HorzAlignment.Center);
                gridMstList.AddColumn("TRNS_EMP_NO", "출고담당자", false);
                gridMstList.AddColumn("TRNS_EMP_NM", "출고담당자");
                gridMstList.AddColumn("EDIR_VEND_NO", "출고업체코드", false);
                gridMstList.AddColumn("EDIR_VEND_NM", "출고업체명");
                gridMstList.AddColumn("REGN_CLS", "지역구분", false);
                gridMstList.AddColumn("REGN_CLS_NM", "지역구분");
                gridMstList.AddColumn("EMET_CLS", "출고방법구분" , false);
                gridMstList.AddColumn("EMET_CLS_NM", "출고방법");
                gridMstList.AddColumn("RORD_NO", "수주번호");
                gridMstList.AddColumn("REQ_POSI", "납품장소");
                gridMstList.AddColumn("REMK", "비고");

                gridMstList.ShowFooter = true;
                gridMstList.EmptyDataTableBinding();
                gridMstList.BestFitColumns();

                gridDtlList.Init();
                gridDtlList.AddColumn("SEL_YN", "선택");
                gridDtlList.AddColumn("CORP_CD", "회사코드", false);
                gridDtlList.AddColumn("EDIR_NO", "출고지시번호", false);
                gridDtlList.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridDtlList.AddColumn("WACD", "창고", false);
                gridDtlList.AddColumn("ITEM_NM", "제품명");
                gridDtlList.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                gridDtlList.AddColumn("ITEM_RV", "제품리비전", false);
                gridDtlList.AddColumn("ITEM_SIZE", "규격");
                gridDtlList.AddColumn("SUB_SIZE", "하위규격");
                gridDtlList.AddColumn("EDIR_VEND_NO", "출고업체코드", false);
                gridDtlList.AddColumn("EDIR_VEND_NM", "출고업체명");
                gridDtlList.AddColumn("QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridDtlList.AddColumn("EOUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridDtlList.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridDtlList.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridDtlList.AddColumn("SM_REMK", "비고", false);

                gridDtlList.SetRepositoryItemCheckEdit("SEL_YN");
                gridDtlList.SetEditable("SEL_YN");

                gridDtlList.SetVisible(false, "UPR", "AMT");

                gridDtlList.SetWidth("ITEM_CD", 80);
                gridDtlList.SetWidth("ITEM_NM", 150);
                gridDtlList.SetWidth("ITEM_SIZE", 160);
                gridDtlList.ShowFooter = true;
                gridDtlList.EmptyDataTableBinding();
                gridDtlList.BestFitColumns();

                gridSelList.Init();
                gridSelList.AddColumn("SEL_YN", "선택");
                gridSelList.AddColumn("CORP_CD", "회사코드", false);
                gridSelList.AddColumn("EDIR_NO", "출고지시번호", false);
                gridSelList.AddColumn("EDIR_SQ", "순번", false);
                gridSelList.AddColumn("WACD", "창고", false);
                gridSelList.AddColumn("ITEM_NM", "제품명", false);
                gridSelList.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                gridSelList.AddColumn("ITEM_RV", "제품리비전", false);
                gridSelList.AddColumn("ITEM_SIZE", "규격",false);
                gridSelList.AddColumn("SUB_SIZE", "하위규격", false);
                gridSelList.AddColumn("EDIR_VEND_NO", "출고업체코드", false);
                gridSelList.AddColumn("EDIR_VEND_NM", "출고업체명", false);
                gridSelList.AddColumn("QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridSelList.AddColumn("EOUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridSelList.AddColumn("UPR", "단가", false);
                gridSelList.AddColumn("SM_REMK", "비고", false);

                gridSelList.SetRepositoryItemCheckEdit("SEL_YN");

                gridSelList.SetVisible(false, "UPR");

                gridSelList.SetWidth("ITEM_CD", 80);
                gridSelList.SetEditable("SEL_YN");
                gridSelList.ShowFooter = true;
                gridSelList.EmptyDataTableBinding();
                gridSelList.BestFitColumns();

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            gridSelList.Clear();

            this.mFocusedRow = e.RowHandle;

            DataParam data = new DataParam();
            data.Add("CORP_CD", GlobalVar.CorpCd);
            data.Add("EDIR_NO", gridMstList.GetValue(e.RowHandle, "EDIR_NO"));
            data.Add("COM_YN", "N");

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DataLoad_Det(data);   //디테일 조회
            }
        }
        
        #region // 확정 //
        protected override void ActConfirm()
        {
            DataTable dtSource = ((DataView)gridSelList.MainView.DataSource).Table;
            if (dtSource.Rows.Count == 0)
            {
                MsgBox.Show("출고할 제품을 선택 후 확정해주세요.");
                return;
            }
            fnRtnStr();
            this.DialogResult = DialogResult.OK;
            this.Close();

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
        #region DataLoad_Det
        private void DataLoad_Det(object data)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R11");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dt = new DataTable();
                    dt = res.GetData(0);

                    gridDtlList.DataSource = res.GetData(0);
                    gridDtlList.BestFitColumns();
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

        #region DataLoad
        protected override void DataLoad(object param)
        {
            ShowWait();

            var dataParam = param as DataParam;
            if (dataParam != null)
            {
                txtEdirVendNo.CodeId = dataParam.GetValue("EDIR_VEND_NO");
                txtEdirVendNo.CodeName = dataParam.GetValue("EDIR_VEND_NM");
                txtEdirVendNo.SetEnable();
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_PAGE_NO", 1)
                                        .DataTableColumnInputData("V_PAGE_SIZE", 10000);
                                        //.DataTableColumnInputData("V_COM_YN", "N");


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridMstList.DataSource = res.GetData(0);
                    gridMstList.BestFitColumns();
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

        #region // 제품선택값 이동  //
        private void btnAdd_Click(object sender, EventArgs e)
        {
            fnProcAdd();

        }
        private void btnMinus_Click(object sender, EventArgs e)
        {
            int maxRow1 = gridSelList.MainGrid.MainView.RowCount;

            for (int i = 0; i < maxRow1; i++)
            {
                string chk = gridSelList.GetValue(i, "SEL_YN").GetNullToEmpty();

                if (chk == "Y")
                {
                    gridSelList.MainGrid.MainView.PostEditor();
                    gridSelList.MainView.DeleteRow(i);
                    gridSelList.MainGrid.MainView.Focus();
                    gridSelList.MainGrid.MainView.UpdateCurrentRow();
                    i = i - 1;
                }

            }
        }
        private void fnProcAdd()
        {
            int maxRow1 = gridDtlList.MainGrid.MainView.RowCount;
            int maxRow2 = gridSelList.MainGrid.MainView.RowCount;
            string chkSN = "";

            for (int i = 0; i < maxRow1; i++)
            {
                string chk = gridDtlList.GetValue(i, "SEL_YN").GetNullToEmpty();

                if (chk == "Y")
                {

                    string strEdirNo = gridDtlList.GetValue(i, "EDIR_NO").ToString();
                    string strEdirSQ = gridDtlList.GetValue(i, "EDIR_SQ").ToString();
                    string strIpFlag = "I";
                    string strFlagNm = "제품"; 
                    string strItemCd = gridDtlList.GetValue(i, "ITEM_CD").ToString();
                    string strItemNm = gridDtlList.GetValue(i, "ITEM_NM").ToString();
                    string srtItemRv = gridDtlList.GetValue(i, "ITEM_RV").ToString();
                    string strItemSize = gridDtlList.GetValue(i, "ITEM_SIZE").ToString();
                    string strSubSize = gridDtlList.GetValue(i, "SUB_SIZE").ToString();
                    string strWacd = gridDtlList.GetValue(i, "WACD").ToString();
                    string strVendNo = gridDtlList.GetValue(i, "EDIR_VEND_NO").ToString();
                    string strVendNm = gridDtlList.GetValue(i, "EDIR_VEND_NM").ToString();
                    string strSmRemk = gridDtlList.GetValue(i, "SM_REMK").ToString();
                    decimal strQty = gridDtlList.GetValue(i, "QTY").GetDecimalNullToZero();
                    decimal strOutQty = gridDtlList.GetValue(i, "EOUT_QTY").GetDecimalNullToZero();
                    int strUpr = gridDtlList.GetValue(i, "UPR").GetIntNullToZero();

                    for (int j = 0; j < maxRow2; j++)
                    {
                        string strEdirSQ_NEW = gridSelList.GetValue(j, "ITEM_CD").ToString();

                        if (strItemCd == strEdirSQ_NEW)
                        {
                            chkSN = "Y";
                            break;
                        }
                    }

                    if (chkSN != "Y")
                    {
                        AddNewRow();
                        int rowHandle2 = gridSelList.MainGrid.MainView.RowCount - 1;

                        gridSelList.SetValue(rowHandle2, "CORP_CD", GlobalVar.CorpCd);
                        gridSelList.SetValue(rowHandle2, "EDIR_NO", strEdirNo);
                        gridSelList.SetValue(rowHandle2, "EDIR_SQ", strEdirSQ);
                        gridSelList.SetValue(rowHandle2, "ITEM_CD", strItemCd);
                        gridSelList.SetValue(rowHandle2, "ITEM_NM", strItemNm);
                        gridSelList.SetValue(rowHandle2, "ITEM_RV", srtItemRv);
                        gridSelList.SetValue(rowHandle2, "ITEM_SIZE", strItemSize);
                        gridSelList.SetValue(rowHandle2, "EDIR_VEND_NO", strVendNo);
                        gridSelList.SetValue(rowHandle2, "EDIR_VEND_NM", strVendNm);
                        gridSelList.SetValue(rowHandle2, "SUB_SIZE", strSubSize);
                        gridSelList.SetValue(rowHandle2, "WACD", strWacd);
                        gridSelList.SetValue(rowHandle2, "QTY", strQty);
                        gridSelList.SetValue(rowHandle2, "EOUT_QTY", strOutQty);
                        gridSelList.SetValue(rowHandle2, "UPR", strUpr);
                        gridSelList.SetValue(rowHandle2, "SM_REMK", strSmRemk);
                        gridSelList.SetValue(rowHandle2, "SEL_YN", "Y");
                    }
                }
            }
        }
        private void AddNewRow()
        {

            gridSelList.MainGrid.MainView.PostEditor();
            gridSelList.MainView.AddNewRow();
            gridSelList.MainGrid.MainView.Focus();
            gridSelList.MainGrid.MainView.UpdateCurrentRow();
            gridSelList.BestFitColumns();

        }
        #endregion

        #region 그리드 선택값 입력밑 전송
        //public List<DataParam> returnVal { get { return  returnVal; } set { returnVal = value; } }
        public List<DataParam> ReturnDatas { get; set; }

        public void fnRtnStr()
        {
            
            try
            {
                List<DataParam> returnDatas = new List<DataParam>();

                DataTable dtSource = ((DataView)gridSelList.MainView.DataSource).Table;

                foreach (DataRow dr in dtSource.Rows)                
                {

                    DataParam returnValue = new DataParam();
                    foreach (DataColumn col in dtSource.Columns)
                    {
                        returnValue.SetValue(col.ColumnName, dr[col.ColumnName]);
                    }

                    returnDatas.Add(returnValue);
                    this.ChangeCount++;
                    
                }

                this.ReturnDatas = returnDatas;
                Close();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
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