#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310110P10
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
    public partial class PD310110P10 : BaseForm
    {
		private int mFocusedRow = -1;
        public object returnValue = new object();

        #region Constructor
        public PD310110P10()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;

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

                dteRordDt.EditFrValue = System.DateTime.Today.AddMonths(-3).ToShortDateString();
                dteRordDt.EditToValue = System.DateTime.Today.ToShortDateString();

                //수주구분
                lueRordCls.SetDefault();
                lueRordCls.SetNullText("ALL");
                lueRordCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1010", GlobalVar.CorpCd);
                if (lueRordCls.RowCount > 0) lueRordCls.SelectedIndex = 0;

                //거래처검색
                fteRordVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, fteRordVendNo.CodeName });
                fteRordVendNo.mNameBoxWidth = 150;

                this.Text = "수주검색";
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
                gridList.AddColumn("CHK", "체크");
                gridList.AddColumn("RORD_DT", "수주일자", HorzAlignment.Center);
                gridList.AddColumn("RORD_CLS", "수주구분", false);
                gridList.AddColumn("RORD_CLS_NM", "수주구분", HorzAlignment.Center);
                gridList.AddColumn("RORD_NO", "수주번호", HorzAlignment.Center);
                gridList.AddColumn("RORD_SQ", "수주순번", HorzAlignment.Center);
                gridList.AddColumn("ITEM_NM", "제품명");
                gridList.AddColumn("ITEM_CD", "제품코드");
                gridList.AddColumn("ITEM_RV", "제품리비전",false);
                gridList.AddColumn("ITEM_SIZE", "규격");
                gridList.AddColumn("SUB_SIZE", "하위규격");
                gridList.AddColumn("JQTY", "재고수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("RORD_VEND_NO", "업체코드", false);
                gridList.AddColumn("RORD_VEND_NM", "업체명");
                gridList.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("UNIT_CD", "단위코드", false);
                gridList.AddColumn("UNIT_NM", "단위명");
                gridList.AddColumn("EXC_QTY", "환산수량", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("UPR", "단가", false);
                gridList.AddColumn("AMT", "금액", false);
                gridList.AddColumn("HAMT", "공급가액", false);
                gridList.AddColumn("HVAT", "부가세", false);
                gridList.AddColumn("HTOT", "합계금액", false);
                
                gridList.AddColumn("REQ_DT", "납품요구일자", HorzAlignment.Center);
                gridList.AddColumn("REQ_TM_CLS_NM", "납품시간", HorzAlignment.Center);
                gridList.AddColumn("RORD_ORG_NO", "수주부서코드", false);
                gridList.AddColumn("RORD_ORG_NM", "수주부서", false);
                gridList.AddColumn("RORD_EMP_NO", "수주담당자", false);
                gridList.AddColumn("RORD_EMP_NM", "수주담당자", false);
                gridList.AddColumn("REQ_POSI", "납품장소");
                gridList.AddColumn("REGN_CLS", "지역구분" , false);
                gridList.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);

                gridList.SetMerge(new List<string> { "RORD_DT", "RORD_NO", "RORD_CLS_NM" });

                gridList.SetRepositoryItemCheckEdit("CHK");
                gridList.SetEditable("CHK");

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
        // 이벤트 핸들링
        //---------------------------------------------------------------------

		void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;

			this.mFocusedRow = e.RowHandle;
			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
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
        #region ActConfirm
        protected override void ActConfirm()
        {
            //Grid Validation 적용을 위한 구문
            gridList.MainGrid.MainView.PostEditor();
            gridList.MainGrid.MainView.UpdateCurrentRow();

            //체크가 된것만 저장
            var selectedRows = gridList.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            if (selectedRows.Any())
            {

                returnValue = selectedRows.ToList();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }
        #endregion
        #endregion

        //---------------------------------------------------------------------
        // 데이터 핸들링
        //---------------------------------------------------------------------
        #region DataLoad
        protected override void DataLoad(object param)
        {
            //PD210110E10 에서 팝업을 호출할 때, parameter받은것을 DataParam으로 변환 후, GetValue하여 사용
            var dataParam = param as DataParam;
            if(dataParam != null)
            {
                fteRordVendNo.CodeId = dataParam.GetValue("EDIR_VEND_NO");
                fteRordVendNo.CodeName = dataParam.GetValue("EDIR_VEND_NM");
                fteRordVendNo.SetEnable();
            }

            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                        .DataTableColumnInputData("R_CRUD", "R10");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110P10_R10 = dtParams;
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
        //호출 그리드에 값 리턴
        public void fnRtnStr(int row)
        {
            try
            {
                if (row < 0)
                    return;

                DataParam returnVal = new DataParam();
                foreach (GridColumn col in gridList.Columns)
                {
                    returnVal.SetValue(col.FieldName, gridList.GetValue(row, col.FieldName));
                }
                this.returnValue = returnVal;
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
    }
}