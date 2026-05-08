#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310110L20
// Description  : 수불전표등록(거래처별)
// Create By    : 2016.11.03 김 용 남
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
using GMINMES.Win.Reports;
using GMINMES.CL;

namespace GMINMES.View.PD
{
    public partial class PD310110L20 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
		public PD310110L20()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;

            //전체체크
            chkSelect.Click += chkSelect_Click;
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
                Save = false,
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
                lcItemEiobDt.Tag = true;
                lcItemEiobVendNo.Tag = true;
                
                SetFieldNames();               

                //수불거래처코드
                txtEiobVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEiobVendNo.CodeName });

                dteEiobDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
               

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
                gridList.AddColumn("CHK","선택");
                gridList.AddColumn("CORP_CD","회사코드", false);
				gridList.AddColumn("EIOB_NO", "수불전표번호", HorzAlignment.Center);
				gridList.AddColumn("EIOB_DT", "수불일자", HorzAlignment.Center);
                gridList.AddColumn("EIOB_VEND_NO", "수불업체코드" , false);
                gridList.AddColumn("EIOB_VEND_NM", "수불업체명");
                
                gridList.SetWidth("EIOB_NO", 120);
                gridList.SetWidth("EIOB_DT", 100);
                gridList.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
                gridList.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridList.AddColumn("ITEM_NM", "품목명");
                gridList.AddColumn("ITEM_RV", "품목리비전", false);
                gridList.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
                gridList.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                gridList.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");

                gridList.SetRepositoryItemSpinEdit("QTY", "n2");
                gridList.SetRepositoryItemSpinEdit("UPR", "n0");
                gridList.SetRepositoryItemSpinEdit("AMT", "n0");

                gridList.SetWidth("ITEM_CD", 100);
                gridList.SetWidth("ITEM_NM", 150);

                gridList.SetWidth("QTY", 100);
                gridList.SetWidth("UPR", 100);
                gridList.SetWidth("AMT", 110);

                //gridList.AddColumn("REMK", "비고");
                //gridList.AddColumn("DATA_REGDT", "등록(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");
                //gridList.AddColumn("BUTTON", "거래명세서", HorzAlignment.Center);

                //수불명세서 버튼
                //gridList.SetRepositoryItemButtonEdit("BUTTON", true, "거래명세서", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
                //gridList.SetEditable("BUTTON");

                //수불명세서 버튼 이벤트
                //((RepositoryItemButtonEdit)gridList.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

                //gridList.AddColumn("EIOB_TYP", "전표종류", false);
                //gridList.AddColumn("EIOB_TYP_NM", "전표명", HorzAlignment.Center);
                //gridList.AddColumn("EIOB_CLS", "수불구분", false);
                //gridList.AddColumn("EIOB_CLS_NM", "수불구분", HorzAlignment.Center);
                //gridList.AddColumn("EIOB_NM", "수불명칭");
                //gridList.AddColumn("EIOB_ORG_NO", "수불부서코드", false);
                //gridList.AddColumn("EIOB_ORG_NM", "수불부서명");
                //gridList.AddColumn("EIOB_EMP_NO", "수불담당자", false);
                //gridList.AddColumn("EIOB_EMP_NM", "수불담당자", HorzAlignment.Center);
                //gridList.SetWidth("ITEM_SIZE", 150);
                //gridList.SetWidth("EIOB_NM", 130);
                //gridList.SetWidth("EIOB_TYP_NM", 80);

                //gridEx.AddColumn("ITEM_SIZE", "규격");
                //gridEx.AddColumn("SUB_SIZE", "하위규격");

                //gridEx.AddColumn("RORD_NO", "수주전표번호", false);

                //gridEx.AddColumn("PDIR_NO", "생산지시번호", HorzAlignment.Center);
                //gridEx.AddColumn("PSQ", "순번", HorzAlignment.Center);
                //gridEx.AddColumn("PSAG_CLS_NM", "발급사급창고", HorzAlignment.Center);
                //gridEx.AddColumn("PORD_NO", "발주전표번호", HorzAlignment.Center);
                //gridEx.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                //gridEx.AddColumn("CEIOB_NO", "원인전표번호", HorzAlignment.Center);
                //gridEx.AddColumn("CEIOB_SQ", "순번", HorzAlignment.Center);
                //gridEx.AddColumn("STO_MG_YN", "재고반영여부");

                //fixed
               
                gridList.Columns["CHK"].Fixed = FixedStyle.Left;
                //Check, Edit able
                gridList.SetRepositoryItemCheckEdit("CHK");
                gridList.SetEditable("CHK");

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

            DataParam data = new DataParam();
            data.Add("CORP_CD", GlobalVar.CorpCd);
            data.Add("EIOB_NO", gridList.GetValue(e.RowHandle, "EIOB_NO"));
            data.Add("EDIR_NO", gridList.GetValue(e.RowHandle, "EDIR_NO"));

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
                ShowEdit(data);   //신규,수정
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
                PD310110E10 form = new PD310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();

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
            if (DataValidate(lc) == false) return;
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                           .DataTableColumnInputData("R_CRUD", "R10");


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310110L20_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);

                    gridList.MainView.ExpandAllGroups();
                    gridList.BestFitColumns();

                    if (gridList.RecordCount > 0)
                    {
                        gridList.MainGrid.MainView.Focus();
                        gridList.FocusedRowHandle = 0;
                    }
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
            string CHK = "Y";
      

            if (chkSelect.EditValue.GetNullToEmpty() == "N")
            {
                CHK = "Y";
              
            }

            for (int i = 0; i < gridList.RecordCount; i++)
            {
                gridList.SetValue(i, "CHK", CHK);
         


            }
        }

        protected override void ActSelectedRow(DataParam param, GridEx grid)
        {
            //if (grid != gridList)
            //    return;

            //ShowWait();
            //DataRequest req = null;
            //DataResult res = null;

            //try
            //{
            //    req = new DataRequest();

            //    DataTable dtParams = param.GetDictionaryToDataTable()
            //        .SetParaRename()
            //        .DataTableColumnInputData("R_CRUD", "R11");

            //    dynamic sendValue = new ExpandoObject();
            //    sendValue.USP_PD310110L20_R10 = dtParams;
            //    req.ProcParam.sendValue = sendValue;
            //    res = ServerProcRequest(req);
            //    if (!res.IsError)
            //    {
            //        DataTable dt = new DataTable();
            //        dt = res.GetData(0);
            //        gridEx.DataSource = res.GetData(0);
            //        gridEx.BestFitColumns();
            //    }
            //    else
            //    {
            //        ShowErrBox(res.Message, res.ErrorObject);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ShowErrBox(ex);
            //}
            //finally
            //{
            //    if (req != null) { req.Dispose(); req = null; }
            //    if (res != null) { res.Dispose(); res = null; }
            //    CloseWait();
            //}
        }
        #endregion

        #region 명세서 BUTTON 이벤트
        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            string Eiob_no = gridList.GetValue(gridList.FocusedRowHandle, "EIOB_NO").GetNullToEmpty();

            //20.10.05 PMJ 엔에스텍 전용 거래명세표 출력
            //if (CL_PD310110L20.SetEiobReport(GlobalVar.CorpCd) == "01")
            //{
            //    new CM110110P20(new DataParam() { { "V_AIOB_NO", Eiob_no }, { "R_CRUD", "R20" } });
            //}
            //else
            //{
            //    new CM110110P10(new DataParam() { { "V_AIOB_NO", Eiob_no }, { "R_CRUD", "R20" } });
            //}
        }

        private void buttonEx1_Click(object sender, EventArgs e)
        {
            string Eiob_no = gridList.GetValue(gridList.FocusedRowHandle, "EIOB_NO").GetNullToEmpty();

            var sendList = gridList.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");


            List<string> eiobs = new List<string>();
            foreach (DataRow item in sendList)
            {
                eiobs.Add(item["EIOB_NO"].ToString());
            }

            string eiob = string.Join(",", eiobs.ToArray());

            new PD310110R10(new DataParam() { { "V_EIOB_VEND_NO", txtEiobVendNo.EditValue }, { "V_EIOB_DT", dteEiobDt.EditValue.ToString() }, { "R_CRUD", "R10" }, { "V_EIOB_NO", eiob } });

        }

        #endregion

        #region 체크박스 클릭 이벤트

        //전체선택 클릭이벤트
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
          

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridList.RecordCount; i++)
            {
                gridList.SetValue(i, "CHK", CHK);
            }

        }

        #endregion

        //레포트 버튼 사용법(기존 ReportLib -> Form 생성자로 불러옴)
        //private void buttonEx1_Click(object sender, EventArgs e)
        //{
        //    DataParam dtParams = new DataParam();
        //    dtParams.Add("V_EIOB_NO", "201712100007");

        //    PD310110T10 form = new PD310110T10(dtParams);
        //}
    }
}