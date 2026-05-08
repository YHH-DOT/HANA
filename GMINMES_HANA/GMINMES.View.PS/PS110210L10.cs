#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PS110210L10
// Description  : 매입마감상세
// Create By    : 2017-07-25 정동식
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
//using GMINMES.Win.Reports;

namespace GMINMES.View.PS
{
    public partial class PS110210L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PS110210L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            gridScloVend.RowCellClick += gridScloVendNo_RowCellClick;

            //gridScloVendNoDetail.MainGrid.PagingChanged += gridEx_PagingChanged;

            //전체체크
            chkSelect.Click += chkSelect_Click;

            gridScloVendNoDetail.ActDeleteClicked += gridScloVendNoDetail_ActDeleteClicked;

            //거래명세표 버튼 이벤트
            btnTra.Click += BtnTra_Click;

        }
        #endregion

        #region InitButtons
        protected override void InitButtons()
        {
            //가용버튼 설정
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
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
            txtScloVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtScloVendNo.CodeName });
            txtCashVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv1, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtCashVendNo.CodeName });
            
            

            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                dteScloYm.Init();
                dteScloYm.SetMonthCalendar();
                dteScloYm.EditFrValue = DateTime.Now.AddMonths(-1);
                dteScloYm.EditToValue = DateTime.Now;
                //dteScloYm.EditFrValue = DateTime.Now.AddMonths(-1);
                //dteScloYm.EditToValue = DateTime.Now.ToString("yyyy-MM");


                dteScloDt.EditFrValue = DateTime.Now.AddDays(0);
                dteScloDt.EditFrValue = DateTime.Now.AddMonths(-1);
                dteScloDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");
                rdoVatCls.EditValue = "";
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
            gridScloVendNoDetail.MainGrid.Init();

            //gridScloVendNoDetail.MainGrid.MainView.OptionsSelection.CheckBoxSelectorColumnWidth = 40;
            //gridScloVendNoDetail.MainGrid.MainView.OptionsSelection.MultiSelect = true;
            //gridScloVendNoDetail.MainGrid.MainView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            //gridScloVendNoDetail.MainGrid.MainView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;

            gridScloVend.ShowFooter = true;
            gridScloVendNoDetail.MainGrid.ShowFooter = true;
            //gridEx.ShowPaging = true;
            //gridEx.SetPageSize(100);

            //좌측 Grid
            gridScloVend.AddColumn("SCLO_NO", "마감번호", HorzAlignment.Center);
            gridScloVend.AddColumn("SCLO_VEND_NO","거래처", HorzAlignment.Center);
            gridScloVend.AddColumn("SCLO_VEND_NO_NM","거래처명", HorzAlignment.Near);
            gridScloVend.AddColumn("CASH_VEND_NO","지급거래처", HorzAlignment.Center);
            gridScloVend.AddColumn("CASH_VEND_NO_NM","지급거래처명", HorzAlignment.Near);
            gridScloVend.AddColumn("VAT_CLS", false);
            gridScloVend.AddColumn("VAT_CLS_NM", HorzAlignment.Center);
            gridScloVend.AddColumn("SCLO_NO", false);
            gridScloVend.AddColumn("VIOB_NO", false);
            gridScloVend.AddColumn("VIOB_CLS",false);
            //gridScloVend.AddColumn("VIOB_CLS_NM", HorzAlignment.Center);
            gridScloVend.AddColumn("CASH_VAND_NO", false);
            gridScloVend.AddColumn("CASH_VAND_NO_NM", false);
            gridScloVend.AddColumn("CAMT", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVend.AddColumn("CVAT", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVend.AddColumn("CTOT", HorzAlignment.Far, FormatType.Numeric, "n0");

            //우측 Grid
            gridScloVendNoDetail.MainGrid.AddColumn("CHK","선택");
            
            gridScloVendNoDetail.MainGrid.AddColumn("SCLO_NO",false);
            gridScloVendNoDetail.MainGrid.AddColumn("SCLO_SQ", "순번", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("PROD_CLS", "품목코드",false);
            gridScloVendNoDetail.MainGrid.AddColumn("PROD_CLS_NM","품목구분", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("ITEM_CD", "품목", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("ITEM_NM", "품명", HorzAlignment.Near);
            gridScloVendNoDetail.MainGrid.AddColumn("ITEM_RV", "리비전", false);
            gridScloVendNoDetail.MainGrid.AddColumn("ITEM_SIZE", "규격", HorzAlignment.Near);
            gridScloVendNoDetail.MainGrid.AddColumn("SUB_SIZE", "하위규격", HorzAlignment.Near);
            gridScloVendNoDetail.MainGrid.AddColumn("CUPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n4");
            gridScloVendNoDetail.MainGrid.AddColumn("CQTY", "수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.MainGrid.AddColumn("CAMT", "공급가액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.MainGrid.AddColumn("CVAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.MainGrid.AddColumn("CTOT", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.MainGrid.AddColumn("EIOB_DT", "수불일자", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("EIOB_NO", "품목수불전표번호", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("EIOB_SQ", "순번", HorzAlignment.Center);
            //gridScloVendNoDetail.MainGrid.AddColumn("MIOB_NO", "자재수불전표번호", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("MIOB_SQ", "순번", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("BUTTON", "전표보기", HorzAlignment.Center);
            gridScloVendNoDetail.MainGrid.AddColumn("REMK", "비고");

            gridScloVendNoDetail.MainGrid.BestFitColumns();
            gridScloVendNoDetail.MainGrid.Editable = true;
            gridScloVendNoDetail.ButtonLinkVisible = false;
            gridScloVendNoDetail.ButtonUnlinkVisible = false;
            gridScloVendNoDetail.ButtonExportVisible = false;
            gridScloVendNoDetail.ButtonAddVisible = false;
            

            gridScloVendNoDetail.MainGrid.Columns["CUPR"].MinWidth = 110;
            gridScloVendNoDetail.MainGrid.Columns["CQTY"].MinWidth = 80;
            gridScloVendNoDetail.MainGrid.Columns["CVAT"].MinWidth = 90;
            gridScloVendNoDetail.MainGrid.Columns["CAMT"].MinWidth = 120;
            gridScloVendNoDetail.MainGrid.Columns["CTOT"].MinWidth = 100;

            //gridScloVend.Columns["SCLO_VEND_NO"].Fixed = FixedStyle.Left;

            //gridScloVendNoDetail.MainGrid.Columns["CHK"].Fixed = FixedStyle.Left;
            //gridScloVendNoDetail.MainGrid.Columns["SCLO_SQ"].Fixed = FixedStyle.Left;
            //gridScloVendNoDetail.MainGrid.Columns["PROD_CLS"].Fixed = FixedStyle.Left;
            //gridScloVendNoDetail.MainGrid.Columns["PROD_CLS_NM"].Fixed = FixedStyle.Left;

            //Check, Edit able
            gridScloVendNoDetail.MainGrid.SetRepositoryItemCheckEdit("CHK");
            gridScloVendNoDetail.MainGrid.SetRepositoryItemButtonEdit("BUTTON", true, "전표보기");
            gridScloVendNoDetail.MainGrid.SetEditable("CHK");
            gridScloVendNoDetail.MainGrid.SetEditable("CUPR");
            gridScloVendNoDetail.MainGrid.SetEditable("CVAT");
            gridScloVendNoDetail.MainGrid.SetEditable("BUTTON");
            gridScloVendNoDetail.MainGrid.SetEditable("REMK");

            
            //단가 수정시 Validation 및 계산
            gridScloVendNoDetail.MainGrid.SetRepositoryItemSpinEdit("CUPR", "n0", null, false, true);
            gridScloVendNoDetail.MainGrid.Columns["CUPR"].ColumnEdit.EditValueChanged += gridUpr_EditValueChanged;
            gridScloVendNoDetail.MainGrid.MainView.Columns["CUPR"].Tag = ValiType.Require;

            //공급가액 수정시 Validation 및 계산
            gridScloVendNoDetail.MainGrid.SetRepositoryItemSpinEdit("CAMT", "n0", null, false, true);
            //gridScloVendNoDetail.MainGrid.Columns["CAMT"].ColumnEdit.EditValueChanged += gridAmt_EditValueChanged;
            //gridScloVendNoDetail.MainGrid.MainView.Columns["CAMT"].Tag = ValiType.Require;

            //부가세 수정시 Validation 및 계산
            gridScloVendNoDetail.MainGrid.SetRepositoryItemSpinEdit("CVAT", "n0", null, false, true);
            gridScloVendNoDetail.MainGrid.Columns["CVAT"].ColumnEdit.EditValueChanged += gridCvat_EditValueChanged;
            gridScloVendNoDetail.MainGrid.MainView.Columns["CVAT"].Tag = ValiType.Require;

            ((RepositoryItemButtonEdit)gridScloVendNoDetail.MainGrid.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

            //그리드 검색기능 삭제
            gridScloVend.MainView.OptionsFind.AllowFindPanel = false;
            gridScloVend.MainView.OptionsFind.AlwaysVisible = false;
            gridScloVendNoDetail.MainGrid.MainView.OptionsFind.AllowFindPanel = false;
            gridScloVendNoDetail.MainGrid.MainView.OptionsFind.AlwaysVisible = false;
            gridScloVendNoDetail.MainGrid.EmptyDataTableBinding();
            gridScloVendNoDetail.MainGrid.BestFitColumns();
            
        }

        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if(gridScloVendNoDetail.MainGrid.GetValue(e.Button.Index, "EIOB_NO").GetNullToEmpty() != "")
            {
                DataParam data = new DataParam();
                data.Add("EIOB_NO", gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.MainView.FocusedRowHandle, "EIOB_NO"));
                data.Add("EIOB_SQ", gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.MainView.FocusedRowHandle, "EIOB_SQ"));
                PD310110E10 form = new PD310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.List, null, data);
                form.Show();
            }

            if (gridScloVendNoDetail.MainGrid.GetValue(e.Button.Index, "MIOB_NO").GetNullToEmpty() != "")
            {
                //DataParam data = new DataParam();
                //data.Add("MIOB_NO", gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.MainView.FocusedRowHandle, "MIOB_NO"));
                //data.Add("MIOB_SQ", gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.MainView.FocusedRowHandle, "MIOB_SQ"));
                //RM310110E10 form = new RM310110E10();
                //form.SetOpenFormSub(this, false, EditModeEnum.List, null, data);
                //form.Show();
                
            }
        }

        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //lupSalemanCls.SetDefault();
                //lupSalemanCls.SetNullText("All");
                //lupSalemanCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1120", GlobalVar.CorpCd);

                //lupProdCls.SetDefault();
                //lupProdCls.SetNullText("All");
                //lupProdCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1110", GlobalVar.CorpCd);

                //lupVatCls.SetDefault();
                //lupVatCls.SetNullText("All");
                //lupVatCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PS1090", GlobalVar.CorpCd);

                //txtScloVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtScloVendNo.CodeName });


                ////대분류
                //lupItem1Cls.SetDefault();
                //lupItem1Cls.SetNullText("ALL");
                //lupItem1Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
                //if (lupItem1Cls.RowCount > 0) lupItem1Cls.SelectedIndex = 0;

                ////중분류
                //lupItem2Cls.SetDefault();
                //lupItem2Cls.SetNullText("ALL");
                //lupItem2Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
                //if (lupItem2Cls.RowCount > 0) lupItem2Cls.SelectedIndex = 0;

                ////소분류
                //lupItem3Cls.SetDefault();
                //lupItem3Cls.SetNullText("ALL");
                //lupItem3Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1040", GlobalVar.CorpCd);
                //if (lupItem3Cls.RowCount > 0) lupItem3Cls.SelectedIndex = 0;

                //txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });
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
                
                List<SendDataV2> list = new List<SendDataV2>();


                List<DataParam> listDataParam = data as List<DataParam>;
                list.Add(new SendDataV2("USP_PS110210L10_R10", (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                                      .DataTableColumnInputData("R_CRUD", "R20")
                                    //.DataTableColumnInputData("V_PAGE_NO", gridScloVendNoDetail.MainGrid.PageNo)
                                    //.DataTableColumnInputData("V_PAGE_SIZE", gridScloVendNoDetail.MainGrid.PageSize)
                                    ));


                ReturnData rtn = ProcCallAndBind(gridScloVendNoDetail.MainGrid, list);
                if (rtn.success)
                {
                    DataTable dtMst = rtn.data.GetData(0).Copy();
                    DataParam param = data as DataParam;
                    dtMst.AcceptChanges();

                    txtCashVendNo.CodeId = gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "CASH_VEND_NO");
                    txtCashVendNo.CodeName = gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "CASH_VEND_NO_NM");
                                        
                    DataSet ds = new DataSet();

                    ds.Tables.Add(dtMst);
                   
                    if (gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "VIOB_CLS").GetIntNullToZero() == 20)
                    {
                        gridScloVendNoDetail.MainGrid.SetEditable(false, "CUPR");
                        gridScloVendNoDetail.MainGrid.SetEditable(false, "CAMT");
                        gridScloVendNoDetail.MainGrid.SetEditable(false, "CVAT"); 
                        gridScloVendNoDetail.MainGrid.SetEditable(false, "REMK");
                    }
                    else
                    {
                        gridScloVendNoDetail.MainGrid.SetEditable(true, "CUPR");
                        gridScloVendNoDetail.MainGrid.SetEditable(true, "CAMT");
                        gridScloVendNoDetail.MainGrid.SetEditable(true, "CVAT");
                    }
                    if (gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "VAT_CLS").GetNullToEmpty() == "50")
                    {
                        gridScloVendNoDetail.MainGrid.SetEditable(false, "CVAT");
                    }
                    gridScloVendNoDetail.MainGrid.DataSource = ds.Tables[0];
                    gridScloVendNoDetail.MainGrid.MainView.ExpandAllRows();
                    gridScloVendNoDetail.MainGrid.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        protected override void DataSave(object arg, SaveCallback callback)
        {
            gridScloVendNoDetail.MainGrid.MainGrid.MainView.PostEditor();
            gridScloVendNoDetail.MainGrid.MainGrid.MainView.UpdateCurrentRow();
            if(gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "VIOB_CLS").GetIntNullToZero() == 20)
            {
                ShowMsgBox("세금계산서 신고 후 수정을 할수 없습니다.");
                return;
            }
            
                    
            //for (int i = 0; i < gridScloVendNoDetail.MainGrid.MainView.RowCount; i++)
            //{
            //    if (gridScloVendNoDetail.MainGrid.MainView.GetDetailView(i, 0) != null)
            //    {
            //        gridScloVendNoDetail.MainGrid.MainView.GetDetailView(i, 0).PostEditor();
            //        gridScloVendNoDetail.MainGrid.MainView.GetDetailView(i, 0).UpdateCurrentRow();
            //    }
            //}
         

                //컬럼명과 받는 파라미터가 다를때 추가
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("CUPR", typeof(Decimal), "CUPR");
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("CQTY", typeof(Decimal), "CQTY");
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("PROD_CLS", typeof(String), "IOB_CLS");
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("CAMT", typeof(Decimal), "CAMT");
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("SCLO_VEND_NO", typeof(String), "VEND_NO");
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("CASH_VEND_NO", typeof(String), "VEND_NO");
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("SCLO_EMP_NO", typeof(String), GlobalVar.EmpNo);

                //if (DataValidate(lc) == false) return;
                //if (DataValidate(gridScloVendNoDetail.MainGrid) == false) return;

            //서브
            DataTable dtSub = gridScloVendNoDetail.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
            if (dtSub.Rows.Count == 0)
            {
                DataTable dtTemp = gridScloVendNoDetail.MainGrid.DataTable.SetParaRename();
                dtSub = dtTemp;
            }

            

            //dtDtlSave.AcceptChanges();

            DataTable dtMstSave = new DataTable().RowAdd()
                                    .DataTableColumnInputData("V_SCLO_NO", gridScloVend.GetValue(gridScloVend.MainView.FocusedRowHandle, "SCLO_NO").GetNullToEmpty())
                                    .DataTableColumnInputData("V_SCLO_YM", DateTime.Now.ToString("yyyy-MM"))
                                    .DataTableColumnInputData("V_SCLO_DT", DateTime.Now.ToString("yyyy-MM-dd"))
                                    .DataTableColumnInputData("V_SCLO_VEND_NO", gridScloVend.GetValue(gridScloVend.MainView.FocusedRowHandle, "SCLO_VEND_NO").GetNullToEmpty())
                                    .DataTableColumnInputData("V_CASH_VEND_NO", txtCashVendNo.EditValue)
                                    .DataTableColumnInputData("V_SCLO_EMP_NO", GlobalVar.EmpNo)
                                    .DataTableColumnInputData("V_VAT_CLS", gridScloVend.GetValue(gridScloVend.MainView.FocusedRowHandle, "VAT_CLS").GetNullToEmpty())
                                    .DataTableColumnInputData("V_CAMT", dtSub.Compute("SUM(V_CAMT)", null).GetDecimalNullToZero())
                                    .DataTableColumnInputData("V_CVAT", dtSub.Compute("SUM(V_CVAT)", null).GetDecimalNullToZero())
                                    .DataTableColumnInputData("V_CTOT", dtSub.Compute("SUM(V_CTOT)", null).GetDecimalNullToZero())
                                    .DataTableColumnInputData("V_REMK", "")
                                    .DataTableColumnInputData("V_VIOB_NO", "")
                                    .DataTableColumnInputData("V_DEL_YN", "N")
                                    .DataTableColumnInputData("R_CRUD", "U10");      

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PS110210L10_A10", dtMstSave));
                list.Add(new SendDataV2("USP_PS110210L10_A11", dtSub));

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

        #region ActNew
        protected override void ActNew()
        {
            ShowEdit(null);
        }
        #endregion

        #region DataInit
        protected override void DataInit()
        {
            // 컨트롤 초기화
            //controls.CallMethod("Clear");

            //개별 아이템 초기화
            /*
            lupItemm_Cls.Clear();
            lupItem1_Cls.Clear();
            lupItem2_Cls.Clear();
            lupItem3_Cls.Clear();
            */
        }
        #endregion

        #region DataLoad
        protected override void DataLoad(object param)
        {
            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_PS110210L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                //.DataTableColumnInputData("V_PAGE_NO", gridScloVendNoDetail.MainGrid.PageNo)
                                //.DataTableColumnInputData("V_PAGE_SIZE", gridScloVendNoDetail.MainGrid.PageSize)

                                ));


            ReturnData rtn = ProcCallAndBind(gridScloVend, list);

            //조회시 그리드 클리어 및 과세구분 Default 처리
            gridScloVendNoDetail.MainGrid.Clear();
            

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
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                if (e.RowHandle < 0)
                    return;

                if (gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "VAT_CLS").GetIntNullToZero() == 50)
                {
                    gridScloVendNoDetail.MainGrid.SetEditable(false, "CVAT");
                }

                DataParam data = new DataParam();
                //rdoVatCls.CheckedItems.ToString();
                if (gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "VIOB_CLS").GetIntNullToZero() == 20)
                {
                    txtCashVendNo.SetEnable();
                    gridScloVendNoDetail.ButtonDeleteVisible = false;
                    lcItemAllChk.ContentVisible = false;
                }
                else
                {
                    txtCashVendNo.SetEnable(true);
                    gridScloVendNoDetail.ButtonDeleteVisible = true;
                    lcItemAllChk.ContentVisible = true;
                }
                //좌측 Row 클릭시 columns
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("SCLO_VEND_NO", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_VEND_NO"));
                data.Add("SCLO_NO", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_NO"));
                data.Add("VIOB_CLS", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "VIOB_CLS"));
                //data.Add("SCLO_DT_ST", datScloDt.EditFrValue);
                //data.Add("SCLO_DT_ED", datScloDt.EditToValue);
                //data.Add("SCLO_VEND_NO", gridScloVendNo.GetValue(e.RowHandle, "VEND_NO"));
                ShowEdit(data);

            }
        }
        void gridQty_EditValueChanged(object sender, EventArgs e)
        {

            gridScloVendNoDetail.MainGrid.DataTable.Columns.Add("QTY_CHK", typeof(string), "IIF(JQTY > JQTYH, '1', '0')");
            
            List<string> chkList = gridScloVendNoDetail.MainGrid.DataTable.AsEnumerable()
            .Where(row => row["QTY_CHK"].GetNullToEmpty() == "1")
            .Select(row => $"수불 전표 번호: {row["EIOB_NO"].GetNullToEmpty()}, 번호: {row["EIOB_SQ"].GetNullToEmpty()}").ToList();
            string chkMessage = string.Join(Environment.NewLine, chkList.ToArray()) + Environment.NewLine + "마감수량보다 많습니다.";
            if (chkList.Count > 0)
            {
                ShowMsgBox(chkMessage);
                gridScloVendNoDetail.MainGrid.DataTable.Columns.Remove("QTY_CHK");
            }
            else
            {
                //현재 포커스되있는 Row의 컬럼을 가져옴
                int jqtyValue = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "JQTY").GetIntNullToZero();
                int uprValue = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "UPR").GetIntNullToZero();

                //공급가액
                gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "AMT", jqtyValue * uprValue);
                int amt = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "AMT").GetIntNullToZero();

                //부가세
                gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CVAT", Math.Floor(jqtyValue * uprValue * 0.1));
                int cVat = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CVAT").GetIntNullToZero();

                //합계금액
                gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CTOT", amt + cVat);
                gridScloVendNoDetail.MainGrid.DataTable.Columns.Remove("QTY_CHK");
            }

            //FitColumns
            //gridScloVendNoDetail.MainGrid.BestFitColumns();
        }


        private void gridUpr_EditValueChanged(object sender, EventArgs e)
        {
            //현재 포커스되있는 Row의 컬럼을 가져옴
            int jqtyValue = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CQTY").GetIntNullToZero();
            int uprValue = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CUPR").GetIntNullToZero();

            //공급가액
            gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CAMT", jqtyValue * uprValue);
            int amt = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CAMT").GetIntNullToZero();

            //부가세
            gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CVAT", Math.Floor(jqtyValue * uprValue * 0.1));
            int cVat = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CVAT").GetIntNullToZero();

            //합계금액
            gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CTOT", amt + cVat);

            //FitColumns
            //gridScloVendNoDetail.MainGrid.BestFitColumns();
        }

        private void gridCvat_EditValueChanged(object sender, EventArgs e)
        {
            //공급가액
            int amt = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CAMT").GetIntNullToZero();

            //부가세
            int cVat = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CVAT").GetIntNullToZero();

            //합계금액
            gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CTOT", amt + cVat);

            //FitColumns
            //gridScloVendNoDetail.MainGrid.BestFitColumns();
        }

        private void gridAmt_EditValueChanged(object sender, EventArgs e)
        {
            //공급가액
            int amt = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CAMT").GetIntNullToZero();

            //부가세
            gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CVAT", Math.Floor(amt * 0.1));
            int cVat = gridScloVendNoDetail.MainGrid.GetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CVAT").GetIntNullToZero();
                      

            //합계금액
            gridScloVendNoDetail.MainGrid.SetValue(gridScloVendNoDetail.MainGrid.FocusedRowHandle, "CTOT", amt + cVat);

            //FitColumns
            //gridScloVendNoDetail.MainGrid.BestFitColumns();
        }

        private void rdoVatCls_Click(object sender, EventArgs e)
        {
            gridScloVendNoDetail.MainGrid.DataTable.Columns["CTOT"].Expression = "CAMT + CVAT";

            if (rdoVatCls.EditValue.ToString() == "10")
            {   
                //영세율 -> 과세로 넘어갈때 부과세 재계산 Expression = AMT * 0.1 로 하면 반올림을 하는 Issue가 있어 아래와 같은 방법으로 사용
                gridScloVendNoDetail.MainGrid.DataTable.Columns["CVAT"].Expression = "Convert(CAMT / 10, 'System.Int32') - IIF(Convert(CAMT,'System.Int32') % 10 > 4,1,0)";
                gridScloVendNoDetail.MainGrid.SetEditable("CVAT");

            }
            else
            {
                //과세->영세율 값 0으로 초기화 및 Edit false
                gridScloVendNoDetail.MainGrid.DataTable.Columns["CVAT"].Expression = "0";
                gridScloVendNoDetail.MainGrid.SetEditable(false, "CVAT");
                //gridScloVendNoDetail.MainGrid.Clear();
                //gridScloVendNoDetail.MainGrid.DataTable.Columns.Remove("CVAT");
            }

           
        }



        #endregion

        private void gridScloVendNoDetail_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //gridScloVendNoDetail.MainGrid.MainView.DeleteSelectedRows();

            int max = gridScloVendNoDetail.MainGrid.MainView.RowCount;

            for (int i = (max - 1); i >= 0; i--)
            {
                if (gridScloVendNoDetail.MainGrid.GetValue(i, "CHK").GetNullToEmpty() == "Y")
                {
                    gridScloVendNoDetail.MainGrid.MainView.DeleteRow(i);
                }
            }
            gridScloVendNoDetail.MainGrid.PostEditor();
        }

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

            for (int i = 0; i < gridScloVendNoDetail.MainGrid.RecordCount; i++)
            {
                gridScloVendNoDetail.MainGrid.SetValue(i, "CHK", CHK);
            }

        }

        /// <summary>
        /// 거래명세표 버튼 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnTra_Click(object sender, EventArgs e)
        {
            if (gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_NO").GetNullToEmpty() == "")
            {
                ShowMsgBox("하단 리스트에서 거래처를 먼저 선택해주세요.");
                return;
            }
            else
            {
                new CM110110P10(new DataParam() { { "V_AIOB_NO", gridScloVend.GetValue(gridScloVend.FocusedRowHandle, "SCLO_NO") }, { "R_CRUD", "R30" } });  //매입 V_AIOB_NO : 마감번호
            }
        }
    }
}