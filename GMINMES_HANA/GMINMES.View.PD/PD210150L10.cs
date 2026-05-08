#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PD210150L10
// Description  : 출고지시서 조회
// Create By    : 2016.11.21 
// Modified By  : 2017.11.07 김영회 (테이블 변경 및 쿼리 수정에 의한 프로그램 수정 및 정리)
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using GMINMES.View.Controls;
using DevExpress.XtraLayout;
using GMINMES.View.GridControls;
using GMINMES.View.Handler;


#endregion

namespace GMINMES.View.PD
{
    public partial class PD210150L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PD210150L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            lc.OptionsFocus.AllowFocusControlOnActivatedTabPage = true;

            gridEx.RowClick += gridEx_RowClick;
            gridEx.PagingChanged += gridEx_PagingChanged;

            //출력탭 이동 메서드
            tabbedControlGroup1.SelectedPageChanged += TabbedControlGroup1_SelectedPageChanged;
            //완료 미완료처리
            btnCom_Y.Click += btnComY_Click;
            btnCom_N.Click += btnComN_Click;
            //전체체크
            chkSelect.Click += chkSelect_Click;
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
            }

            for (int i = 0; i < gridEx.RecordCount; i++)
            {
                gridEx.SetValue(i, "CHK", CHK);
            }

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

                txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });
                txtEdirVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "VEND_NO", "VEND_NM", new List<object> { GlobalVar.CorpCd, txtEdirVendNo.CodeName });
                txtEdirOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtEdirOrgNo.CodeName });
                txtEdirEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEdirEmpNo.CodeName });
                txtTrnsEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtTrnsEmpNo.CodeName });

                dteEdirDt.EditFrValue = DateTime.Now.AddDays(-7);
                dteEdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                //품목별, 지시별 선택 라디오버튼 이벤트
                rdoCls.Click += rdoGroup1_Click;
                //완료여부(전체)
                chkComYn.EditValue = "";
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
            dteEdirDt.EditFrValue = DateTime.Now.AddDays(-7);
            dteEdirDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
            rdoCls.EditValue = "1";
        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.SetPageSize(100);

            gridEx.AddColumn("CHK", HorzAlignment.Center);
            gridEx.AddColumn("ITEM_CD", "품목코드");
            gridEx.AddColumn("ITEM_NM", "품목명");
            gridEx.AddColumn("ITEM_RV", "리비전",false);
            gridEx.AddColumn("ITEM_SIZE", "규격");
            gridEx.AddColumn("SUB_SIZE", "하위규격");
            gridEx.AddColumn("EDIR_CLS", "지시구분", false);
            gridEx.AddColumn("EDIR_CLS_NM", "지시구분", HorzAlignment.Center);
            gridEx.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
            gridEx.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
            gridEx.AddColumn("EDIR_DT", "출고지시일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            gridEx.AddColumn("EDIR_TM_CLS_NM", "출고시간", HorzAlignment.Center);
            gridEx.AddColumn("WACD_NM", "창고");
            gridEx.AddColumn("RWACD_NM", "요청창고");
            gridEx.AddColumn("EDIR_ORG_NM", "지시부서");
            gridEx.AddColumn("EDIR_EMP_NM", "지시담당자", HorzAlignment.Center);
            gridEx.AddColumn("TRNS_EMP_NM", "출고담당자", HorzAlignment.Center);
            gridEx.AddColumn("REGN_CLS_NM", "지역구분");
            gridEx.AddColumn("EMET_CLS", "납품방법구분", false);
            gridEx.AddColumn("EMET_CLS_NM", "납품방법구분",false);
            gridEx.AddColumn("EMETSUB_CLS", "납품방법구분", false);
            gridEx.AddColumn("EMETSUB_CLS_NM", "납품방법상세구분",false);
            gridEx.AddColumn("EDIR_VEND_NM", "출고업체");
            gridEx.AddColumn("EDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("EDIR_EXC_QTY", "지시환산수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("EOUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridEx.AddColumn("RORD_NO", "수주번호", HorzAlignment.Center);
            gridEx.AddColumn("REQ_POSI", "납품장소");
            gridEx.AddColumn("COM_YN", "완료여부", false);
            gridEx.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);

            gridEx.SetRepositoryItemCheckEdit("CHK");
            gridEx.SetEditable("CHK");

            gridEx.SetWidth("ITEM_SIZE", 170);

            gridEx.Columns["CHK"].Fixed = FixedStyle.Left;
            gridEx.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            gridEx.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            gridEx.Columns["ITEM_RV"].Fixed = FixedStyle.Left;
            gridEx.Columns["EDIR_DT"].Fixed = FixedStyle.Left;
            gridEx.Columns["EDIR_NO"].Fixed = FixedStyle.Left;
            gridEx.Columns["EDIR_TM_CLS_NM"].Fixed = FixedStyle.Left;

            gridEx.BestFitColumns();
            
            //출력탭 그리드
            gridEx2.Init();
            gridEx2.AddColumn("EMETSUB_CLS_NM",HorzAlignment.Center);
            gridEx2.AddColumn("EDIR_VEND_NM", "거래처");
            gridEx2.AddColumn("ITEM_CD", "품목코드");
            gridEx2.AddColumn("ITEM_NM", "품목명");
            gridEx2.AddColumn("ITEM_RV", "리비전",false);
            gridEx2.AddColumn("ITEM_SIZE","규격(∮) X M");
            gridEx2.AddColumn("EOUT_QTY", "수량",HorzAlignment.Far);
            gridEx2.AddColumn("REQ_POSI", "납품장소");
            gridEx2.AddColumn("TRNS_EMP_NM","고객명");
            gridEx2.AddColumn("REMK", "납품비고");
            gridEx2.AddColumn("EDIR_DT","일자");
            gridEx2.AddColumn("COM_YN", "완료여부", false);
            gridEx2.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);

            //Merge
            gridEx2.SetMerge(new List<string> { "EMETSUB_CLS_NM", "EDIR_VEND_NM", "REMK", "REQ_POSI", "TRNS_EMP_NM", "EDIR_DT" });
            
            gridEx2.BestFitColumns();
        }
        #endregion

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------
        #region gridEx_RowClick
        void gridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            if (e.RowHandle < 0)
            {
                return;
            }
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                object cd = gridEx.GetValue(e.RowHandle, "EDIR_NO");
                if (cd != null && cd.ToString() != "")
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
                    .DataTableColumnInputData("V_PAGE_SIZE", gridEx.PageSize)
                    .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue.GetNullToEmpty()); 

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210150L10_R10 = dtMst;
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

                    if (res.GetData(1) != null)
                    {
                        gridEx2.DataSource = res.GetData(1);
                        gridEx2.SetPaging();
                        gridEx2.BestFitColumns();
                    }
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
        //조회구분 이벤트
        void rdoGroup1_Click(object sender, EventArgs e)
        {
            gridEx.Columns.Clear();
            gridEx.Init();
            gridEx.SetPageSize(100);

            if (rdoCls.EditValue.ToString() == "1") 
            {
                gridEx.AddColumn("CHK", HorzAlignment.Center);
                gridEx.AddColumn("ITEM_CD", "품목코드");
                gridEx.AddColumn("ITEM_NM", "품목명");
                gridEx.AddColumn("ITEM_RV", "리비전");
                gridEx.AddColumn("ITEM_SIZE", "규격");
                gridEx.AddColumn("SUB_SIZE", "하위규격");
                gridEx.AddColumn("EDIR_CLS", "지시구분", false);
                gridEx.AddColumn("EDIR_CLS_NM", "지시구분", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_DT", "출고지시일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridEx.AddColumn("EDIR_TM_CLS_NM", "출고시간", HorzAlignment.Center);
                gridEx.AddColumn("WACD_NM", "창고");
                gridEx.AddColumn("RWACD_NM", "요청창고");
                gridEx.AddColumn("EDIR_ORG_NM", "지시부서");
                gridEx.AddColumn("EDIR_EMP_NM", "지시담당자", HorzAlignment.Center);
                gridEx.AddColumn("TRNS_EMP_NM", "출고담당자", HorzAlignment.Center);
                gridEx.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);
                gridEx.AddColumn("EMET_CLS", "납품방법구분", false);
                gridEx.AddColumn("EMET_CLS_NM", "납품방법구분");
                gridEx.AddColumn("EMETSUB_CLS", "납품방법구분", false);
                gridEx.AddColumn("EMETSUB_CLS_NM", "납품방법상세구분");
                gridEx.AddColumn("EDIR_VEND_NM", "출고업체");
                gridEx.AddColumn("EDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridEx.AddColumn("EOUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridEx.AddColumn("RORD_NO", "수주번호", HorzAlignment.Center);
                gridEx.AddColumn("REQ_POSI", "납품장소");
                gridEx.AddColumn("COM_YN", "완료여부", false);
                gridEx.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
                gridEx.SetRepositoryItemCheckEdit("CHK");
                gridEx.SetEditable("CHK");
                gridEx.Columns["CHK"].Fixed = FixedStyle.Left;
                gridEx.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
                gridEx.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            }
            else if (rdoCls.EditValue.ToString() == "2") 
            {
                gridEx.AddColumn("CHK", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_DT", "출고지시일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                gridEx.AddColumn("EDIR_NO", "출고지시번호", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_SQ", "순번", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_TM_CLS_NM", "출고시간", HorzAlignment.Center);
                gridEx.AddColumn("ITEM_CD", "품목코드");
                gridEx.AddColumn("ITEM_NM", "품목명");
                gridEx.AddColumn("ITEM_RV", "리비전");
                gridEx.AddColumn("ITEM_SIZE", "규격");
                gridEx.AddColumn("SUB_SIZE", "하위규격");
                gridEx.AddColumn("EDIR_CLS_NM", "지시구분", HorzAlignment.Center);
                gridEx.AddColumn("WACD_NM", "창고");
                gridEx.AddColumn("RWACD_NM", "요청창고");
                gridEx.AddColumn("EDIR_ORG_NM", "지시부서");
                gridEx.AddColumn("EDIR_EMP_NM", "지시담당자", HorzAlignment.Center);
                gridEx.AddColumn("TRNS_EMP_NM", "출고담당자", HorzAlignment.Center);
                gridEx.AddColumn("EDIR_VEND_NM", "출고업체");
                gridEx.AddColumn("REGN_CLS_NM", "지역구분", HorzAlignment.Center);
                gridEx.AddColumn("EMET_CLS", "납품방법구분", false);
                gridEx.AddColumn("EMET_CLS_NM", "납품방법구분");
                gridEx.AddColumn("EMETSUB_CLS", "납품방법구분", false);
                gridEx.AddColumn("EMETSUB_CLS_NM", "납품방법상세구분");
                gridEx.AddColumn("EDIR_QTY", "지시수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridEx.AddColumn("EOUT_QTY", "출고수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
                gridEx.AddColumn("RORD_NO", "수주번호", HorzAlignment.Center);
                gridEx.AddColumn("REQ_POSI", "납품장소");
                gridEx.AddColumn("COM_YN", "완료여부", false);
                gridEx.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
                gridEx.SetRepositoryItemCheckEdit("CHK");
                gridEx.SetEditable("CHK");
                gridEx.Columns["CHK"].Fixed = FixedStyle.Left;
                gridEx.Columns["EDIR_DT"].Fixed = FixedStyle.Left;
                gridEx.Columns["EDIR_NO"].Fixed = FixedStyle.Left;
                gridEx.Columns["EDIR_TM_CLS_NM"].Fixed = FixedStyle.Left;
                gridEx.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            }

            gridEx.ShowFooter = true;
            gridEx.BestFitColumns();

        }
        private void TabbedControlGroup1_SelectedPageChanged(object sender, DevExpress.XtraLayout.LayoutTabPageChangedEventArgs e)
        {
            gridEx.Tag = false;
            gridEx2.Tag = false;
            //출력탭으로 이동 시 해당 그리드를 Select 함(탭 이동 후 미리보기, 인쇄시 그리드 설정)
            var gridSearchEx = tabbedControlGroup1.SelectedTabPage.Items.OfType<LayoutControlItem>().Where(item => item.Control.GetType() == typeof(GridEx))
                .Select(item => item.Control as GridEx);

            if (gridSearchEx.Any())
            {
                gridSearchEx.First().ActiveControl = gridSearchEx.First().MainGrid;
                gridSearchEx.First().Tag = true;
            }
        }

        #region // 완료, 미완료버튼 //
        void gridM10_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName.Equals("CHK"))
            {
                ((DataView)gridEx.MainGrid.MainView.DataSource).Table
                    .Select("EDIR_NO=" + gridEx.GetValue(e.RowHandle, "EDIR_NO").GetNullToEmpty() + "AND EDIR_SQ=" + gridEx.GetValue(e.RowHandle, "EDIR_SQ").GetNullToEmpty()).ToList<DataRow>()
                    .ForEach(r => r["CHK"] = gridEx.GetValue(e.RowHandle, "CHK").GetNullToEmpty());
            }
        }

        void btnComY_Click(object sender, EventArgs e)  //완료처리
        {
            ComYNUpdate("Y");
        }
        void btnComN_Click(object sender, EventArgs e)  //미완료처리
        {
            ComYNUpdate("N");
        }
        private void ComYNUpdate(string pram)
        {
            if (gridEx.FocusedRowHandle < 0)
                return;

            gridEx.MainView.PostEditor();
            gridEx.MainView.UpdateCurrentRow();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtMenus = gridEx.DataTable.GetStateAddToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "U10")
                    .DataTableColumnInputData("V_COM_YN", pram);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD210150L10_A10 = dtMenus;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (res.GetData(0).Rows.Count == 0)
                {
                    MsgBox.Show("처리할 출고지시번호를 체크해주세요.");
                    return;
                }

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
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
            }
        }
        #endregion
    }
}