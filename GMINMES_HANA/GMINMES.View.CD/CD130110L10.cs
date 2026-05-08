#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD130110L10
// Description  : 거래처리스트
// Create By    : 2016.10.25 김 용 남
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
//
using System.IO;

using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Export;


using GMINMES.CL;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.View.Controls;
using GMINMES.View.GridControls;


namespace GMINMES.View.CD
{
    public partial class CD130110L10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
		public CD130110L10()
        {
            InitializeComponent();

			gridList.RowClick += gridList_RowClick;
            gridList.PagingChanged += gridList_PagingChanged;           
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

        #region gridEx_PagingChanged
        void gridList_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
			try
			{
				SetFieldNames();
                //마감일 두번째 spinEdit 기본값 지정
                spnClosDt2.EditValue = 31;
                //마감일 spinEdit 최대값 최소값 지정
                spnClosDt.Properties.MinValue = 0;
                spnClosDt.Properties.MaxValue = 31;
                spnClosDt2.Properties.MinValue = 0;
                spnClosDt2.Properties.MaxValue = 31;
                chkUseYn.EditValue = "Y";
            }
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //확장 거래처구분
                lupVendCls.SetDefault();
                lupVendCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1010", GlobalVar.CorpCd);
                //확장 거래처등급
                lupVendGrd.SetDefault();
                lupVendGrd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1150", GlobalVar.CorpCd);
                //확장 거래처상태
                lupVendSta.SetDefault();
                lupVendSta.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1160", GlobalVar.CorpCd);
                //확장 지역구분
                lupRegnCls.SetDefault();
                lupRegnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1050", GlobalVar.CorpCd);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
			try
			{
				gridList.Init();
                gridList.ShowPaging = true;
                gridList.SetPageSize(100);
                gridList.AddColumn("CORP_CD","회사코드", false);
				gridList.AddColumn("VEND_NO", "거래처코드", HorzAlignment.Center);
				gridList.AddColumn("VEND_CLS_NM", "거래처구분");
				gridList.AddColumn("VEND_NM", "거래처명");
                gridList.AddColumn("VEND_TPY_NM", "과세형태", HorzAlignment.Center); //구)거래처분류
                gridList.AddColumn("VEND_SM", "거래처약칭", false);
                gridList.AddColumn("REL_VEND", "관계거래처", false);
                gridList.AddColumn("CNT_ITEM", "관리항목", false);
                gridList.AddColumn("BREG_RSNO", "사업자번호", HorzAlignment.Center, FormatType.Custom, "###-##-#####");
                gridList.AddColumn("CORP_NO", "법인번호", HorzAlignment.Center, FormatType.Custom, "######-#######");
                gridList.AddColumn("EXCUT_NM", "대표자명", HorzAlignment.Center);
                gridList.AddColumn("BSLN", "업태");
                gridList.AddColumn("BSCL", "종목");
                gridList.AddColumn("DSALE_CLS_NM", "영업담당자", HorzAlignment.Center);
                gridList.AddColumn("POST_NO", "우편번호", HorzAlignment.Center);
                gridList.AddColumn("ADDR_MAIN", "주소");
                gridList.AddColumn("ADDR_GITA", "주소2");
                gridList.AddColumn("TELNO", "전화번호", HorzAlignment.Center);
                gridList.AddColumn("FAXNO", "팩스번호", HorzAlignment.Center);
                gridList.AddColumn("INT_RATE", "기본수수료", false);
                gridList.AddColumn("OLD_CD", "기존코드", false);
                gridList.AddColumn("VAT_EMAIL", "세금계산서담당이메일");
                gridList.AddColumn("VAT_EMAILSUB", "세금계산서담당이메일2", false);
                gridList.AddColumn("EVALU_DT", "평가일자", false);
                gridList.AddColumn("REMK", "비고");
                gridList.AddColumn("REMK1", "비고1", false);
                gridList.AddColumn("REMK2", "비고2", false);
                gridList.AddColumn("REMK3", "비고3", false);
                gridList.AddColumn("REMK4", "비고4", false);
                gridList.AddColumn("BANK_CLS_NM", "은행코드");
                gridList.AddColumn("ACCT_NO", "계좌번호");
                gridList.AddColumn("EMAIL1", "발송메일");
                gridList.AddColumn("EMAIL2", "발송메일2", false);
                gridList.AddColumn("FAX1", "발송팩스1", false);
                gridList.AddColumn("FAX2", "발송팩스2", false);
                gridList.AddColumn("USE_YN_NM", "사용여부", HorzAlignment.Center);
                //사용하지 않음
                gridList.AddColumn("DEL_YN_NM", "삭제여부",false);
                //거래처 확장으로 인한 그리드 추가(2017-08-09)
                gridList.AddColumn("VEND_GRD_NM", "거래처등급", HorzAlignment.Center);
                gridList.AddColumn("VEND_STA_NM", "거래처상태", HorzAlignment.Center);
                gridList.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);
                gridList.AddColumn("CLOS_DT", "마감일자", false);
                gridList.AddColumn("DEF_REGNP", "기본납품장소");
                gridList.AddColumn("PSAG_WACD_NM", "사급창고", false);


                gridList.Columns["VEND_NO"].Fixed = FixedStyle.Left;
                gridList.Columns["VEND_CLS_NM"].Fixed = FixedStyle.Left;
                gridList.Columns["VEND_NM"].Fixed = FixedStyle.Left;

                gridList.SetWidth("VEND_NO", 50);
                gridList.SetWidth("VEND_NM", 130);
                gridList.SetWidth("VEND_SM", 100);
                gridList.SetWidth("BREG_RSNO", 90);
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
                ShowEdit(gridList.GetValue(e.RowHandle, "VEND_NO"));
            }
        }
        

        #region 거래처연락망 버튼 클릭 이벤트
        private void btn_click(object sender, EventArgs e)
        {
            DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10");
            
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_CD130110L10_R20 = dtParams;

            new CD130110P10(new DataParam(),dtParams);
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
                CD130110E10 form = new CD130110E10();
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
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_USE_YN", chkUseYn.EditValue.GetNullToEmpty())
                    .DataTableColumnInputData("V_PAGE_NO", gridList.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridList.PageSize);


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD130110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);
                    gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridList.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridList.SetPaging();
                    gridList.BestFitColumns();
                    SetRecords(gridList.TotalRecords, gridList.CurrentRecords);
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
	}
}