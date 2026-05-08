#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310110P30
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

namespace GMINMES.View.PD
{
    public partial class PD310110P30 : BaseForm
    {
		private int mFocusedRow = -1;

        #region 변수선언
        string[] returnVal = null;
        //DataParam param = new DataParam();
        public object returnValue = new object();
        public int ChangeCount = 0;
        #endregion

        #region Constructor
        public PD310110P30()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;
            //전체체크
            chkSelect.Click += chkSelect_Click;

            this.Text = "발주검색팝업";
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

                dtePordDt.EditFrValue = DateTime.Now.AddDays(-7);
                dtePordDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

                //발주구분
                luePordCls.SetDefault();
                luePordCls.SetNullText("ALL");
                luePordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "RM1080", GlobalVar.CorpCd);
                if (luePordCls.RowCount > 0) luePordCls.SelectedIndex = 0;


                //발주부서
                luePordOrgNo.SetDefault();
                luePordOrgNo.SetNullText("ALL");
                luePordOrgNo.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1200m, GlobalVar.CorpCd);
                if (luePordOrgNo.RowCount > 0) luePordOrgNo.SelectedIndex = 0;

                //발주담당자
                luePordEmpNo.SetDefault();
                luePordEmpNo.SetNullText("ALL");
                luePordEmpNo.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1400m, GlobalVar.CorpCd);
                if (luePordEmpNo.RowCount > 0) luePordEmpNo.SelectedIndex = 0;

                //거래처검색
                ftePordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, ftePordVendNo.CodeName });
                ftePordVendNo.mNameBoxWidth = 150;

                this.Text = "발주검색팝업";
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
                gridList.AddColumn("PORD_DT", "발주일자", HorzAlignment.Center);
                gridList.AddColumn("PORD_NO", "발주번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_CLS", "발주구분", false);
                gridList.AddColumn("PORD_CLS_NM", "발주구분", HorzAlignment.Center);
                gridList.AddColumn("PORD_NM", "발주명칭");

                gridList.AddColumn("PORD_ORG_NO", "발주부서코드", false);
                gridList.AddColumn("PORD_ORG_NM", "발주부서");
                gridList.AddColumn("PORD_EMP_NO", "발주담당자", false);
                gridList.AddColumn("PORD_EMP_NM", "발주담당자", HorzAlignment.Center);
                gridList.AddColumn("PORD_VEND_NO", "업체코드", false);
                gridList.AddColumn("PORD_VEND_NM", "업체명");
                gridList.AddColumn("VEND_REPR", "업체담당자", false);
                gridList.AddColumn("VEND_REPR_NM", "업체담당자", HorzAlignment.Center);

                gridList.AddColumn("DIRE_CLS_NM", "직납구분", false);
                gridList.AddColumn("DIRE_VEND_NO", "직납업체코드", false);
                gridList.AddColumn("DIRE_VEND_NM", "직납업체명", false);
                gridList.AddColumn("DIRE_ADDR", "직납업체주소", false);
                gridList.AddColumn("DIRE_REPR", "직납업체담당자", false);

                gridList.AddColumn("AMT", "공급가", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("VAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("REMK", "비고");

                gridList.SetVisible(false, "VAT", "AMT");
                gridList.ShowFooter = true;
                gridList.EmptyDataTableBinding();
                gridList.BestFitColumns();

                //상세내역
                gridList_Det.Init();
                gridList_Det.AddColumn("SEL_YN", "선택");
                gridList_Det.AddColumn("PORD_NO", "발주번호",false);
                gridList_Det.AddColumn("PORD_SQ", "발주순번", HorzAlignment.Center);

                gridList_Det.AddColumn("WACD", "창고", false);
                gridList_Det.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
                gridList_Det.AddColumn("ITEM_CD", "품목코드");
                gridList_Det.AddColumn("ITEM_NM", "품목명");
                gridList_Det.AddColumn("ITEM_RV", "품목리비전", false);
                gridList_Det.AddColumn("ITEM_SIZE", "규격");
                gridList_Det.AddColumn("SUB_SIZE", "하위규격");
                gridList_Det.AddColumn("UNIT_NM", "단위");
                gridList_Det.AddColumn("UNIT_CD", "단위코드", false);
                gridList_Det.AddColumn("WGT", "이론중량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList_Det.AddColumn("REAL_WGT", "실중량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList_Det.AddColumn("PSAG_CLS_NM", "발급사급구분");
                gridList_Det.AddColumn("PSAG_WACD_NM", "사급창고");
                gridList_Det.AddColumn("IQTY", "기입고수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList_Det.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList_Det.AddColumn("EXC_QTY", "환산수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList_Det.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList_Det.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);

                gridList_Det.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center);
                gridList_Det.AddColumn("REQ_POSI", "납품장소");
                gridList_Det.AddColumn("PORD_VEND_NO", "발주업체코드");
                gridList_Det.AddColumn("PORD_VEND_NM", "발주업체명");
                gridList_Det.AddColumn("DIRE_CLS", "직납구분", false);

                gridList_Det.SetVisible(false, "PORD_VEND_NO", "PORD_VEND_NM");
                gridList_Det.SetRepositoryItemCheckEdit("SEL_YN");
                gridList_Det.AddColumn("REMK", "비고");
                gridList_Det.SetEditable("SEL_YN");
                gridList_Det.ShowFooter = true;
                gridList_Det.EmptyDataTableBinding();
                gridList_Det.BestFitColumns();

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
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("PORD_NO", gridList.GetValue(e.RowHandle, "PORD_NO"));
            }

        }
        protected override void ActConfirm()
        {
            List<DataParam> returnDatas = new List<DataParam>();
            DataTable dtSource = ((DataView)gridList_Det.MainView.DataSource).Table;
            foreach (DataRow dr in dtSource.AsEnumerable().Where(row => row["SEL_YN"].ToString() == "Y"))
            {
                DataParam returnValue = new DataParam();
                foreach (DataColumn col in dtSource.Columns)
                {
                    returnValue.SetValue(col.ColumnName, dr[col.ColumnName]);
                }

                returnDatas.Add(returnValue);
                this.ChangeCount++;

            }
            if (returnDatas.Count == 0)
            {
                MsgBox.Show("발주내릴 품목을 선택 후 확정해주세요.");
                return;
            }
            fnRtnStr();
            this.DialogResult = DialogResult.OK;
            this.Close();

        }
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridList_Det.RecordCount; i++)
            {
                gridList_Det.SetValue(i, "SEL_YN", CHK);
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
            ShowWait();

            var dataParam = param as DataParam;
            if (dataParam != null)
            {
                ftePordVendNo.CodeId = dataParam.GetValue("PORD_VEND_NO");
                ftePordVendNo.CodeName = dataParam.GetValue("PORD_VEND_NM");
                ftePordVendNo.SetEnable();
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10")
                                        .DataTableColumnInputData("V_COM_YN", "N"); 


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210210L10_R10 = dtParams;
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

        protected override void ActSelectedRow(DataParam param, GridEx grid)
        {
            if (grid != gridList)
                return;

            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = param.GetDictionaryToDataTable()
                    .SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R11")
                    .DataTableColumnInputData("V_COM_YN", "N");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210210L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridList_Det.DataSource = res.GetData(0).GetDataTableColumnConvert("REQ_DT", typeof(DateTime));
                    gridList_Det.BestFitColumns();
                    SetRecords(gridList_Det.RecordCount);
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
                if (res != null)
                {
                    res.Dispose();
                    res = null;
                }
                if (req != null)
                {
                    req.Dispose();
                    req = null;
                }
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

        #region 그리드 선택값 입력밑 전송
        public List<DataParam> ReturnDatas { get; set; }

        public void fnRtnStr()
        {

            try
            {
                List<DataParam> returnDatas = new List<DataParam>();

                DataTable dtSource = ((DataView)gridList_Det.MainView.DataSource).Table;

                foreach (DataRow dr in dtSource.AsEnumerable().Where(row => row["SEL_YN"].ToString() == "Y"))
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

        #endregion

    }
}