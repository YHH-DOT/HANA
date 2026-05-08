#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310110P40
// Description  : 수불전표 팝업
// Create By    : 2018.09.04 안경은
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
    public partial class PD310110P40 : BaseForm
    {
		private int mFocusedRow = -1;

        #region 변수선언
        string[] returnVal = null;
        //DataParam param = new DataParam();
        public object returnValue = new object();
        public int ChangeCount = 0;
        #endregion

        #region Constructor
        public PD310110P40()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;
            //전체체크
            chkSelect.Click += chkSelect_Click;

            this.Text = "수불검색팝업";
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

                dteEiobDt.EditFrValue = DateTime.Now.AddDays(-7);
                dteEiobDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

                //수불구분
                lueEiobCls.SetDefault();
                lueEiobCls.SetNullText("ALL");
                lueEiobCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1300", GlobalVar.CorpCd);
                if (lueEiobCls.RowCount > 0) lueEiobCls.SelectedIndex = 0;


                //수불부서
                lueEiobOrgNo.SetDefault();
                lueEiobOrgNo.SetNullText("ALL");
                lueEiobOrgNo.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1200m, GlobalVar.CorpCd);
                if (lueEiobOrgNo.RowCount > 0) lueEiobOrgNo.SelectedIndex = 0;

                //발주담당자
                lueEiobEmpNo.SetDefault();
                lueEiobEmpNo.SetNullText("ALL");
                lueEiobEmpNo.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1400m, GlobalVar.CorpCd);
                if (lueEiobEmpNo.RowCount > 0) lueEiobEmpNo.SelectedIndex = 0;

                //거래처검색
                fteEiobVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, fteEiobVendNo.CodeName });
                fteEiobVendNo.mNameBoxWidth = 150;

                this.Text = "수불검색팝업";
                lueEiobCls.SetEnable(false);
                lueEiobCls.EditValue = "40";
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
                gridList.AddColumn("CORP_CD", "회사코드", false);
                gridList.AddColumn("EIOB_NO", "수불전표번호", HorzAlignment.Center);
                gridList.AddColumn("EIOB_DT", "수불일자", HorzAlignment.Center);
                gridList.AddColumn("EIOB_TYP", "전표종류", false);
                gridList.AddColumn("EIOB_TYP_NM", "전표명", HorzAlignment.Center);
                gridList.AddColumn("EIOB_CLS", "수불구분", false);
                gridList.AddColumn("EIOB_CLS_NM", "수불구분", HorzAlignment.Center);
                gridList.AddColumn("EIOB_NM", "수불명칭");
                gridList.AddColumn("EIOB_ORG_NO", "수불부서코드", false);
                gridList.AddColumn("EIOB_ORG_NM", "수불부서명");
                gridList.AddColumn("EIOB_EMP_NO", "수불담당자", false);
                gridList.AddColumn("EIOB_EMP_NM", "수불담당자", HorzAlignment.Center);
                gridList.AddColumn("EIOB_VEND_NO", "수불업체코드", false);
                gridList.AddColumn("EIOB_VEND_NM", "수불업체명");
                gridList.AddColumn("REMK", "비고");

                gridList.SetWidth("EIOB_NO", 120);
                gridList.SetWidth("EIOB_DT", 100);
                gridList.SetWidth("EIOB_NM", 130);
                gridList.SetWidth("EIOB_TYP_NM", 80);

                gridList.BestFitColumns();

                //상세내역
                gridEx.Init();
                gridEx.AddColumn("SEL_YN", "선택");
                gridEx.AddColumn("CORP_CD", "회사코드", false);
                gridEx.AddColumn("EIOB_NO", "수불전표번호", false);
                gridEx.AddColumn("EIOB_SQ", "수불전표순번", false);
                gridEx.AddColumn("EIOB_DT", "수불일자", false);
                gridEx.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
                gridEx.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridEx.AddColumn("ITEM_NM", "품목명");
                gridEx.AddColumn("ITEM_SIZE", "규격");
                gridEx.AddColumn("SUB_SIZE", "하위규격");
                gridEx.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridEx.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridEx.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridEx.AddColumn("PROJ_CD_NM", "프로젝트코드", HorzAlignment.Center);
                gridEx.AddColumn("PORD_NO", "발주전표번호", HorzAlignment.Center);
                gridEx.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                gridEx.AddColumn("REMK", "비고");

                gridEx.SetRepositoryItemSpinEdit("QTY", "n0");
                gridEx.SetRepositoryItemSpinEdit("UPR", "n2");
                gridEx.SetRepositoryItemSpinEdit("AMT", "n2");

                gridEx.SetWidth("ITEM_CD", 100);
                gridEx.SetWidth("ITEM_NM", 150);
                gridEx.SetWidth("ITEM_SIZE", 150);
                gridEx.SetWidth("SUB_SIZE", 150);
                gridEx.SetWidth("QTY", 100);
                gridEx.SetWidth("UPR", 100);
                gridEx.SetWidth("AMT", 110);
                gridEx.SetRepositoryItemCheckEdit("SEL_YN");
                gridEx.SetEditable("SEL_YN");
                gridEx.EmptyDataTableBinding();
                gridEx.BestFitColumns();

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
                data.Add("EIOB_NO", gridList.GetValue(e.RowHandle, "EIOB_NO"));
            }

        }
        protected override void ActConfirm()
        {
            List<DataParam> returnDatas = new List<DataParam>();
            DataTable dtSource = ((DataView)gridEx.MainView.DataSource).Table;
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
                MsgBox.Show("전표를 선택 후 확정해주세요.");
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

            for (int i = 0; i < gridEx.RecordCount; i++)
            {
                gridEx.SetValue(i, "SEL_YN", CHK);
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
                fteEiobVendNo.CodeId = dataParam.GetValue("EIOB_VEND_NO");
                fteEiobVendNo.CodeName = dataParam.GetValue("EIOB_VEND_NM");
                fteEiobVendNo.SetEnable();
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10"); 

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110L10_R10 = dtParams;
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
                    .DataTableColumnInputData("R_CRUD", "R11");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0).GetDataTableColumnConvert("REQ_DT", typeof(DateTime));
                    gridEx.BestFitColumns();
                    SetRecords(gridEx.RecordCount);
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

                DataTable dtSource = ((DataView)gridEx.MainView.DataSource).Table;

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