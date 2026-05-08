#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PS210310L10
// Description  : 매출세금계산서발행
// Create By    : 2017-08-02 김영회
//
//---------------------------------------------------------------------------
#endregion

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

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;
using DevExpress.XtraGrid.Columns;
using GMINMES.View.Controls;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.Handler;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Controls;
using GMINMES.View.PD;
using GMINMES.Win.Reports;

namespace GMINMES.View.PS
{
    public partial class PS210310L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PS210310L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridScloVend.RowCellClick += gridScloVendNo_RowCellClick;

            //전체체크
            chkSelect.Click += chkSelect_Click;

        }

        #endregion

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
                Confirm = true,
                Next = false,
                Previous = false,
                Download = false,
                New = false,
                Export = true,
                Print = true,
                Preview = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            
            //거래처코드
            txtScloVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtScloVendNo.CodeName });

            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                dteScloYm.Init();
                dteScloYm.SetMonthCalendar();
                dteScloYm.EditFrValue = DateTime.Now.AddMonths(-1);
                dteScloYm.EditToValue = DateTime.Now;

                dteScloDt.EditFrValue = DateTime.Now.AddDays(0);
                dteScloDt.EditFrValue = DateTime.Now.AddMonths(-1);
                dteScloDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

                datScloDt2.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region 
        protected override void InitGrid()
        {
            gridScloVend.ShowFooter = true;

            //좌측 Grid
            gridScloVend.AddColumn("CHK");
            gridScloVend.AddColumn("SCLO_VEND_NO", "거래처코드", HorzAlignment.Center);
            gridScloVend.AddColumn("SCLO_VEND_NO_NM", "거래처명");
            gridScloVend.AddColumn("CASH_VEND_NO", "수금거래처", HorzAlignment.Center);
            gridScloVend.AddColumn("CASH_VEND_NO_NM", "수금거래처명");
            gridScloVend.AddColumn("VAT_CLS", false);
            gridScloVend.AddColumn("VAT_CLS_NM", "구분", HorzAlignment.Center);
            gridScloVend.AddColumn("SCLO_NO", false);
            gridScloVend.AddColumn("CAMT", "공급가액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVend.AddColumn("CVAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVend.AddColumn("CTOT", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVend.AddColumn("BUTTON", "현황", HorzAlignment.Center);
            //gridScloVend.AddColumn("FAX", "FAX", HorzAlignment.Center);

            gridScloVend.SetRepositoryItemButtonEdit("BUTTON", true, "연간거래현황");
            gridScloVend.SetEditable("BUTTON");
           ((RepositoryItemButtonEdit)gridScloVend.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

            //gridScloVend.SetRepositoryItemButtonEdit("FAX", true, "연간거래현황 FAX");
            //gridScloVend.SetEditable("FAX");
            //((RepositoryItemButtonEdit)gridScloVend.Columns["FAX"].ColumnEdit).ButtonClick += PS210310L10_ButtonClick;

            //Check Edit able
            gridScloVend.SetRepositoryItemCheckEdit("CHK");
            gridScloVend.SetEditable("CHK");
        }

        private void PS210310L10_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            //DataParam dtParams = new DataParam();

            ////레포트쿼리에서 전달받을 파라미터를 넘겨준다.
            //dtParams.Add("V_SCLO_VEND_NO", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_VEND_NO"));
            //dtParams.Add("V_SCLO_VEND_NM", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_VEND_NO_NM"));
            //dtParams.Add("V_SCLO_YY", datScloDt2.EditValue.GetNullToEmpty());

            //string fileName = ReportLib.RptPsPrint(dtParams, true);

            ////string receiptNum = APIPopbill.SendFAX(fileName, "제목", "01030366722", "05042216722", "수신자명");

            //bool re = FuncLib.SendMail(null, "powerweb21@hotmail.com", new string[] {"powerwebpro@naver.com", "powerweb21@hotmail.com", "powerweb21@h333213213otmail.com" }, null, null, "제목" + DateTime.Now.ToString("HH mm ss"), "내용", new string[] { fileName });

            //MessageBox.Show(re.ToString());
        }
        
        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {

            DataParam dtParams = new DataParam();

            //레포트쿼리에서 전달받을 파라미터를 넘겨준다.
            dtParams.Add("V_SCLO_VEND_NO", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_VEND_NO"));
            dtParams.Add("V_SCLO_VEND_NM", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_VEND_NO_NM"));
            dtParams.Add("V_SCLO_YY", datScloDt2.EditValue.GetNullToEmpty());

            ReportLib.RptPsPrint(dtParams);

        }

        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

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

        protected override void DataSave(object arg, SaveCallback callback)
        {

        }

        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {

        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PS210310L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                //.DataTableColumnInputData("V_PAGE_NO", gridScloVendNoDetail.MainGrid.PageNo)
                                //.DataTableColumnInputData("V_PAGE_SIZE", gridScloVendNoDetail.MainGrid.PageSize)
                                ));
            ReturnData rtn = ProcCallAndBind(gridScloVend, list);

            //조회시 발행방법 초기값을 합계로 Default
            rdoPublCls.EditValue = "H";
            //조회시 발행일자 초기값을 현재일로 Default
            datScloDt2.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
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

        #region gridEx_RowCellClick
        void gridScloVendNo_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {

        }
        #endregion

        #region ActConfirm
        protected override void ActConfirm()
        {
            //Grid Validation 적용을 위한 구문
            gridScloVend.MainGrid.MainView.PostEditor();
            gridScloVend.MainGrid.MainView.UpdateCurrentRow();

            //체크가 된것만 저장
            var selectedRows = gridScloVend.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");
            if (selectedRows.Any())
            {
                if (DataValidate(lc) == false) return;

                DataTable dtDtlSave = selectedRows.CopyToDataTable().SetParaRename()
                  .DataTableColumnInputData("R_CRUD", "I10")
                  //발행구분
                  .DataTableColumnInputData("V_PUBL_CLS", rdoPublCls.EditValue.GetNullToEmpty())
                  .DataTableColumnInputData("V_SCLO_DT", datScloDt2.EditValue.GetNullToEmpty())
                  .DataTableColumnInputData("V_DEL_YN", "N");

                //그리드값 저장
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PS210310L10_R10", dtDtlSave));

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }
        #endregion

        //PM310110E10 참조할것
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridScloVend.RecordCount; i++)
            {
                gridScloVend.SetValue(i, "CHK", CHK);
            }

        }
    }
}