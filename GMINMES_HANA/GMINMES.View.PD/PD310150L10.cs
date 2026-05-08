#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD310150L10
// Description  : 수불전표조회
// Create By    : 2017.11.08 안 경 은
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
using GMINMES.Win.Reports;

namespace GMINMES.View.PD
{
    public partial class PD310150L10 : BaseForm
    {
        private int mFocusedRow = -1;

        #region Constructor
        public PD310150L10()
        {
            InitializeComponent();

            gridList.RowClick += gridList_RowClick;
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
                SetFieldNames();
                //전표종류
                lueEiobTyp.SetDefault();
                lueEiobTyp.SetNullText("ALL");
                lueEiobTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1120", GlobalVar.CorpCd);
                if (lueEiobTyp.RowCount > 0) lueEiobTyp.SelectedIndex = 0;

                //수불구분
                lueEiobCls.SetDefault();
                lueEiobCls.SetNullText("ALL");
                lueEiobCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1300", GlobalVar.CorpCd);
                if (lueEiobCls.RowCount > 0) lueEiobCls.SelectedIndex = 0;

                //창고
                lueWacd.SetDefault(); // 디폴트 지정
                lueWacd.SetNullText("ALL"); // 디자인에서 널로 지정되있음 널인 텍스트를 ALL로 변경
                lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lueWacd.RowCount > 0) lueWacd.SelectedIndex = 0;

                //수불업체
                txtEiobVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, new List<object> { GlobalVar.CorpCd, txtEiobVendNo.CodeName });

                dteEiobDt.EditFrValue = System.DateTime.Today.AddMonths(-1).ToShortDateString();
                dteEiobDt.EditToValue = System.DateTime.Today.ToShortDateString();

                txtEiobOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEiobOrgNo.CodeName });
                txtEiobEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEiobEmpNo.CodeName });

                //품목별, 지시별 선택 라디오버튼 이벤트
                rdoCls.Click += rdoGroup1_Click;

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
            dteEiobDt.EditFrValue = DateTime.Now.AddDays(-7);
            dteEiobDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
            rdoCls.EditValue = "1";
            if (this.Owner != null && this.Owner.GetType().FullName == "GMINMES.View.AS.AS110110E10")
            {
                DataParam param = (DataParam)this.ReferData;
                DataLoad(param);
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
                gridList.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridList.AddColumn("ITEM_NM", "품목명");
                gridList.AddColumn("ITEM_RV", "품목리비전",false);
                gridList.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
                gridList.AddColumn("EIOB_ORG_NO", "수불부서코드", false);
                gridList.AddColumn("EIOB_ORG_NM", "수불부서명");
                gridList.AddColumn("EIOB_EMP_NO", "수불담당자", false);
                gridList.AddColumn("EIOB_EMP_NM", "수불담당자", HorzAlignment.Center);
                gridList.AddColumn("EIOB_VEND_NO", "수불업체코드", false);
                gridList.AddColumn("EIOB_VEND_NM", "수불업체명");
                gridList.AddColumn("ITEM_SIZE", "규격");
                gridList.AddColumn("SUB_SIZE", "하위규격");
                gridList.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("PROJ_CD_NM", "프로젝트코드", HorzAlignment.Center);
                gridList.AddColumn("RORD_NO", "수주전표번호", false);
                gridList.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                gridList.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("PDIR_NO", "생산지시번호", HorzAlignment.Center);
                gridList.AddColumn("PSQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("PORD_NO", "발주전표번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("CEIOB_NO", "원인전표번호", HorzAlignment.Center);
                gridList.AddColumn("CEIOB_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");
                gridList.AddColumn("DATA_REGDT", "등록(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");

                gridList.SetWidth("EIOB_DT", 100);
                gridList.SetWidth("EIOB_NM", 130);
                gridList.SetWidth("EIOB_TYP_NM", 80);

                gridList.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
                gridList.Columns["ITEM_NM"].Fixed = FixedStyle.Left;

                gridList.ShowFooter = true;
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

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2) // 더블 클릭 이벤트
            {
                object cd = gridList.GetValue(e.RowHandle, "EIOB_NO");
                if (cd != null && cd.ToString() != "")
                {
                    DataParam data = new DataParam();
                    data.Add("CORP_CD", GlobalVar.CorpCd);
                    data.Add("EIOB_NO", gridList.GetValue(e.RowHandle, "EIOB_NO"));
                    data.Add("EDIR_NO", gridList.GetValue(e.RowHandle, "EDIR_NO"));

                    ShowEdit(data);
                }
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
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch) // 검색조건 그룹들의 데이터들을 키(R_CRUD)를 합쳐서 저장
                                        .DataTableColumnInputData("R_CRUD", "R10");


                req = new DataRequest();
                 // 리포트 프로시저에 값 저장
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD310150L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridList.DataSource = res.GetData(0);

                    gridList.MainView.ExpandAllGroups();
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

        #region 조회구분
        void rdoGroup1_Click(object sender, EventArgs e)
        {
            gridList.Columns.Clear();
            gridList.Init();
            gridList.SetPageSize(100000);

            if (rdoCls.EditValue.ToString() == "1")   //품목별
            {
                gridList.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridList.AddColumn("ITEM_NM", "품목명");
                gridList.AddColumn("ITEM_RV", "품목리비전",false);
                gridList.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
                gridList.AddColumn("ITEM_SIZE", "규격");
                gridList.AddColumn("SUB_SIZE", "하위규격");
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
                gridList.AddColumn("PROJ_CD_NM", "프로젝트코드", HorzAlignment.Center);
                gridList.AddColumn("RORD_NO", "수주전표번호", false);
                gridList.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                gridList.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("PDIR_NO", "생산지시번호", HorzAlignment.Center);
                gridList.AddColumn("PSQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("PORD_NO", "발주전표번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("CEIOB_NO", "원인전표번호", HorzAlignment.Center);
                gridList.AddColumn("CEIOB_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");
                gridList.AddColumn("DATA_REGDT", "등록(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");

                gridList.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
                gridList.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            }
            else if (rdoCls.EditValue.ToString() == "2")   //수불일자별
            {
                gridList.AddColumn("CORP_CD", "회사코드", false);
                gridList.AddColumn("EIOB_DT", "수불일자", HorzAlignment.Center);
                gridList.AddColumn("EIOB_NO", "수불전표번호", HorzAlignment.Center);
                gridList.AddColumn("EIOB_TYP", "전표종류", false);
                gridList.AddColumn("EIOB_TYP_NM", "전표명", HorzAlignment.Center);
                gridList.AddColumn("EIOB_CLS", "수불구분", false);
                gridList.AddColumn("EIOB_CLS_NM", "수불구분", HorzAlignment.Center);
                gridList.AddColumn("EIOB_NM", "수불명칭");
                gridList.AddColumn("ITEM_CD", "품목코드", HorzAlignment.Center);
                gridList.AddColumn("ITEM_NM", "품목명");
                gridList.AddColumn("ITEM_RV", "품목리비전",false);
                gridList.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
                gridList.AddColumn("EIOB_ORG_NO", "수불부서코드", false);
                gridList.AddColumn("EIOB_ORG_NM", "수불부서명");
                gridList.AddColumn("EIOB_EMP_NO", "수불담당자", false);
                gridList.AddColumn("EIOB_EMP_NM", "수불담당자", HorzAlignment.Center);
                gridList.AddColumn("EIOB_VEND_NO", "수불업체코드", false);
                gridList.AddColumn("EIOB_VEND_NM", "수불업체명");
                gridList.AddColumn("ITEM_SIZE", "규격");
                gridList.AddColumn("SUB_SIZE", "하위규격");
                gridList.AddColumn("QTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n2");
                gridList.AddColumn("AMT", "금액", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridList.AddColumn("PROJ_CD_NM", "프로젝트코드", HorzAlignment.Center);
                gridList.AddColumn("RORD_NO", "수주전표번호", false);
                gridList.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                gridList.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("PDIR_NO", "생산지시번호", HorzAlignment.Center);
                gridList.AddColumn("PSQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("PORD_NO", "발주전표번호", HorzAlignment.Center);
                gridList.AddColumn("PORD_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("CEIOB_NO", "원인전표번호", HorzAlignment.Center);
                gridList.AddColumn("CEIOB_SQ", "순번", HorzAlignment.Center);
                gridList.AddColumn("REMK", "비고");
                gridList.AddColumn("DATA_REGDT", "등록(수정)일시", HorzAlignment.Center, FormatType.DateTime, "yyyy.MM.dd HH:mm");

                gridList.Columns["EIOB_DT"].Fixed = FixedStyle.Left;
                gridList.Columns["EIOB_NO"].Fixed = FixedStyle.Left;
                gridList.Columns["EIOB_TYP_NM"].Fixed = FixedStyle.Left;
            }

            gridList.SetWidth("ITEM_CD", 150);
            gridList.SetWidth("ITEM_NM", 220);
            gridList.SetWidth("EIOB_DT", 100);
            gridList.SetWidth("EIOB_NM", 130);
            gridList.SetWidth("EIOB_TYP_NM", 80);

            gridList.ShowFooter = true;
            gridList.BestFitColumns();
        }



        private void ReportbuttonEX01(object sender, EventArgs e)// 미완
        {
            DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch).DataTableColumnInputData("R_CRUD", "R10");
            

            new PD310150P20(new DataParam(),dtParams);
            #endregion
        }
    }
}