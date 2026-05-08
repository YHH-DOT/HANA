#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD210210P10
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
    public partial class PD210210P30 : BaseForm
    {
		private int mFocusedRow = -1;
        public int ChangeCount = 0;

        #region 변수선언
        string[] returnVal = null;
        #endregion

        #region Constructor
        public PD210210P30()
        {
            InitializeComponent();

            //전체체크
            chkSelect.Click += chkSelect_Click;

            gridMstList.RowClick += gridList_RowClick;
            this.Text = "수주검색팝업";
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

                dteRordDt.EditFrValue = DateTime.Now.AddDays(-7);
                dteRordDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

                //품목구분
                lueItemmCls.SetDefault();
                lueItemmCls.SetNullText("ALL");
                lueItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lueItemmCls.RowCount > 0) lueItemmCls.SelectedIndex = 0;

                this.Text = "수주검색팝업";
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
                gridMstList.AddColumn("RORD_NO", "수주번호");
                gridMstList.AddColumn("RORD_DT", "수주일자");
                gridMstList.AddColumn("RORD_CLS", "수주구분", false);
                gridMstList.AddColumn("RORD_CLS_NM", "수주구분명");
                gridMstList.AddColumn("EORD_CLS_NM", "긴급오더구분");
                gridMstList.AddColumn("RORD_ORG_NO", "수주부서코드", false);
                gridMstList.AddColumn("RORD_ORG_NM", "수주부서코드명");
                gridMstList.AddColumn("RORD_EMP_NO", "수주담당", false);
                gridMstList.AddColumn("RORD_EMP_NM", "수주담당명");
                gridMstList.AddColumn("RORD_VEND_NO", "수주업체코드", false);
                gridMstList.AddColumn("RORD_VEND_NM", "수주업체코드명");
                gridMstList.AddColumn("VEND_REPR", "거래처담당자");
                gridMstList.AddColumn("AMT", "공급가액", false);
                gridMstList.AddColumn("VAT", "부가세", false);
                gridMstList.AddColumn("TOT", "합계금액", false);
                gridMstList.AddColumn("REQ_DT", "납품요구일자");
                gridMstList.AddColumn("RCV_REPR", "받는사람", false);
                gridMstList.AddColumn("REQ_POSI", "납품장소", false);
                gridMstList.AddColumn("REGN_CLS", "지역구분", false);
                gridMstList.AddColumn("REGN_CLS_NM", "지역구분명", false);
                gridMstList.AddColumn("REMK", "비고");

                gridMstList.SetMerge(new List<string> { "RORD_NO"});
                gridMstList.EmptyDataTableBinding();
                gridMstList.BestFitColumns();

                gridDtlList.Init();
                gridDtlList.AddColumn("SEL_YN", "선택");
                gridDtlList.AddColumn("RORD_NO", "수주번호", false);
                gridDtlList.AddColumn("ITEM_NM", "제품명");
                gridDtlList.AddColumn("ITEM_RV", "제품리비전",false);
                gridDtlList.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                gridDtlList.AddColumn("ITEM_SIZE", "규격");
                gridDtlList.AddColumn("SUB_SIZE", "하위규격");
                gridDtlList.AddColumn("ITEM2_CLS_NM", "중분류");
                gridDtlList.AddColumn("ITEM3_CLS_NM", "소분류");
                gridDtlList.AddColumn("ITEMM_CLS_NM", "품목구분");
                gridDtlList.AddColumn("UNIT_CLS", "단위", false);
                gridDtlList.AddColumn("UNIT_CLS_NM", "단위");
                gridDtlList.AddColumn("UPR", "단가", false);

                gridDtlList.SetRepositoryItemCheckEdit("SEL_YN");
                gridDtlList.SetEditable("SEL_YN");
                gridDtlList.SetMerge(new List<string> { "RORD_NO" });
                gridDtlList.EmptyDataTableBinding();
                gridDtlList.BestFitColumns();

                //단품색상
                //gridSelList.SetRepositoryItemLookUpEdit("COLOR_SMP", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
                //    new List<object> { "SM1180", GlobalVar.CorpCd, gridSelList.GetValue(gridSelList.MainView.FocusedRowHandle, "COLOR_SMP") });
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

            this.mFocusedRow = e.RowHandle;

            DataParam data = new DataParam();
            data.Add("CORP_CD", GlobalVar.CorpCd);
            data.Add("RORD_NO", gridMstList.GetValue(e.RowHandle, "RORD_NO"));
            data.Add("ITEMM_CLS", lueItemmCls.EditValue.GetNullToEmpty());

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DataLoad_Det(data);   //디테일 조회
            }
        }
        
        #region // 확정 //
        protected override void ActConfirm()
        {
            DataTable dtSource = ((DataView)gridDtlList.MainView.DataSource).Table;
            if (dtSource.Rows.Count == 0)
            {
                MsgBox.Show("발주할 제품을 선택 후 확정해주세요.");
                return;
            }
            fnRtnStr();
            this.DialogResult = DialogResult.OK;
            this.Close();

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
                sendValue.USP_PD210210P30_R10 = dtParams;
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

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_COM_YN", "N");


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210210P30_R10 = dtParams;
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

        #region 그리드 선택값 입력밑 전송
        //public List<DataParam> returnVal { get { return  returnVal; } set { returnVal = value; } }
        public List<DataParam> ReturnDatas { get; set; }

        public void fnRtnStr()
        {
            
            try
            {
                List<DataParam> returnDatas = new List<DataParam>();

                DataTable dtSource = ((DataView)gridDtlList.MainView.DataSource).Table.AsEnumerable().Where(row => row["SEL_YN"].GetNullToEmpty() == "Y").CopyToDataTable();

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

        #region // 전체선택 //
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridDtlList.RecordCount; i++)
            {
                gridDtlList.SetValue(i, "SEL_YN", CHK);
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