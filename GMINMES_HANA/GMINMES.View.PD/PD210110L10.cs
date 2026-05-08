#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD210110L10
// Description  : 출고지시서
// Create By    : 2016.11.21 
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View.Controls;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Reports.PD;
using GMINMES.Win.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Windows.Forms;

#endregion

namespace GMINMES.View.PD
{
    public partial class PD210110L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PD210110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridEx.RowClick += gridEx_RowClick;
            gridEx.PagingChanged += gridEx_PagingChanged;
            btnPrt.Click += BtnPrt_Click;
        }

        private void BtnPrt_Click(object sender, EventArgs e)
        {
            DataLoad(null);

            DataTable dtParams = FuncEx.lcGroupToDataTable(lc);
            new PD210110T20(dtParams);
        }
        #endregion

        //---------------------------------------------------------------------
        // 초기화
        //---------------------------------------------------------------------
        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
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
                //레이블 명칭 설정
                SetFieldNames();

                txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });
                txtEdirOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtEdirOrgNo.CodeName });
                txtEdirEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEdirEmpNo.CodeName });

                dteEdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                dteEdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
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
                lupEdirCls.SetDefault();
                lupEdirCls.SetNullText("ALL");
                lupEdirCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1100", GlobalVar.CorpCd);
                if (lupEdirCls.RowCount > 0) lupEdirCls.SelectedIndex = 0;

                lupEmetCls.SetDefault();
                lupEmetCls.SetNullText("ALL");
                lupEmetCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1360", GlobalVar.CorpCd);
                if (lupEmetCls.RowCount > 0) lupEmetCls.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            controls.CallMethod("Clear");
            dteEdirDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteEdirDt.DateToEdit.DateTime = DateTime.Now;
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.ShowPaging = true;
            gridEx.SetPageSize(100);

            gridEx.AddColumn("CORP_CD", false);
            gridEx.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
            gridEx.AddColumn("EDIR_SQ", "순번",HorzAlignment.Center);
            gridEx.AddColumn("EDIR_DT", "출고지시일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            gridEx.AddColumn("ITEM_CD", "품목코드");
            gridEx.AddColumn("ITEM_NM", "품목명");
            gridEx.AddColumn("EDIR_TM_CLS_NM", "출고시간", HorzAlignment.Center);
            gridEx.AddColumn("EDIR_CLS", "지시구분", false);
            gridEx.AddColumn("EDIR_CLS_NM", "지시구분", false);

            gridEx.AddColumn("WACD", "창고", false);
            gridEx.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
            gridEx.AddColumn("RWACD", "요청창고", false);
            gridEx.AddColumn("RWACD_NM", "요청창고", false);

            gridEx.AddColumn("EDIR_ORG_NO", "지시부서", false);
            gridEx.AddColumn("EDIR_ORG_NM", "지시부서", false);
            gridEx.AddColumn("EDIR_EMP_NO", "지시담당자", false);
            gridEx.AddColumn("EDIR_EMP_NM", "지시담당자", false);
            gridEx.AddColumn("TRNS_EMP_NO", "출고담당자", false);
            gridEx.AddColumn("TRNS_EMP_NM", "출고담당자", HorzAlignment.Center);
            gridEx.AddColumn("EDIR_VEND_NO", "출고업체", false);
            gridEx.AddColumn("EDIR_VEND_NM", "출고업체");
            gridEx.AddColumn("REGN_CLS", "지역구분", false);
            gridEx.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);
            gridEx.AddColumn("EMET_CLS", "납품방법구분", false);
            gridEx.AddColumn("EMET_CLS_NM", "납품방법구분",false);
            gridEx.AddColumn("EMETSUB_CLS", "납품방법구분", false);
            gridEx.AddColumn("EMETSUB_CLS_NM", "납품방법상세구분",false);
            gridEx.AddColumn("EDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("EDIR_EXC_QTY", "지시환산수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            //gridEx.AddColumn("EOUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("REQ_POSI", "납품장소");
            gridEx.AddColumn("REMK", "비고");
            gridEx.AddColumn("BUTTON_RPT", "출고요청", HorzAlignment.Center);
            gridEx.AddColumn("BUTTON", "인수증", HorzAlignment.Center);
            gridEx.AddColumn("LOT_INFO", "LOT정보",false);
            //gridEx.AddColumn("FAX_STATUS_VIEW1");


            gridEx.SetRepositoryItemButtonEdit("BUTTON_RPT", true, "구매발주서 보기", DevExpress.Images.ImageResourceCache.Default.GetImage("images/business%20objects/boreport_16x16.png"));
            gridEx.SetEditable("BUTTON_RPT");
            ((RepositoryItemButtonEdit)gridEx.Columns["BUTTON_RPT"].ColumnEdit).ButtonClick += (sender, args) =>
            {
                new PD210110T10(new DataParam() { { "V_AIOB_NO", gridEx.GetValue(gridEx.FocusedRowHandle, "EDIR_NO") } }); // 출고지시서 출고요청
            };

            //gridEx.SetRepositoryItemButtonEdit("FAX_STATUS_VIEW1", false, "내역보기", DevExpress.Images.ImageResourceCache.Default.GetImage("images/find/find_16x16.png"));
            //gridEx.SetEditable("FAX_STATUS_VIEW1");

            //((RepositoryItemButtonEdit)gridEx.Columns["FAX_STATUS_VIEW1"].ColumnEdit).ButtonClick += (sender, args) =>
            //{
            //    CodeHelp.FindData(CodeHelpTypeEnum.GetCd6010mFax, new List<object> { GlobalVar.CorpCd, "20", gridEx.GetValue(gridEx.MainView.FocusedRowHandle, "EDIR_NO") });
            //};

            //인수증
            gridEx.SetRepositoryItemButtonEdit("BUTTON", true, "인수증");
            gridEx.SetEditable("BUTTON");

            ((RepositoryItemButtonEdit)gridEx.Columns["BUTTON"].ColumnEdit).ButtonClick += PD210110L10_ButtonClick;

            gridEx.ShowFooter = true;
            gridEx.BestFitColumns();

            gridEx.Columns["EDIR_NO"].Fixed = FixedStyle.Left;
            gridEx.Columns["EDIR_SQ"].Fixed = FixedStyle.Left;
            gridEx.Columns["EDIR_DT"].Fixed = FixedStyle.Left;
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        #region gridEx_RowClick
        void gridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
                return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                object cd = gridEx.GetValue(e.RowHandle, "EDIR_NO");
                if (cd != null)
                {
                    ShowEdit(cd);
                }
            }
        }
        #endregion

        #region gridEx_PagingChanged
        void gridEx_PagingChanged(object sender, EventArgs e)
        {
            if (this.IsLoaded)
            {
                DataLoad(null);
            }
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
                PD210110E10 form = new PD210110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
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
                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lc)
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_PAGE_NO", gridEx.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210110L10_R10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridEx.DataSource = res.GetData(0);
                    gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridEx.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridEx.SetPaging();
                    gridEx.BestFitColumns();
                    SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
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
        #endregion

        private void PD210110L10_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (string.IsNullOrEmpty(gridEx.GetValue(gridEx.MainView.FocusedRowHandle, "EDIR_NO").GetNullToEmpty()))
            {
                ShowMsgBox("출고지시서를 선택하여 주십시오.");
                return;
            }
            DataParam param = new DataParam();
            param.SetValue("EDIR_NO", gridEx.GetValue(gridEx.MainView.FocusedRowHandle, "EDIR_NO"));
            PD520110P10.PD210210P10(param, false, true);
        }


    }
}