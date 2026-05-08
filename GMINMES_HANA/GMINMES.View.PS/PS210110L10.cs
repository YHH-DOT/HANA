#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PS210110L10
// Description  : 매출마감처리 조회
// Create By    : 2017-07-25 김영회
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
using DevExpress.XtraEditors.Controls;
using GMINMES.View.PD;

namespace GMINMES.View.PS
{
    public partial class PS210110L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PS210110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //좌측 그리드 클릭 이벤트
            gridScloVendNo.RowCellClick += gridScloVendNo_RowCellClick;

            //Validation Check후 fontcolor를 red로 바꿔줌
            gridScloVendNoDetail.CustomDrawCell += (object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e) =>
            {
                if (e.Column.FieldName == "JQTY" || e.Column.FieldName == "UPR" || e.Column.FieldName == "AMT")
                {
                    if (gridScloVendNoDetail.GetValue(e.RowHandle, "SETCOLOR").GetNullToEmpty() == "2")
                    {
                        e.Appearance.ForeColor = Color.Red;
                    }
                    else
                    {
                        e.Appearance.ForeColor = AppearanceObject.ControlAppearance.ForeColor;
                    }
                }
            };
            //전체체크
            chkSelect.Click += chkSelect_Click;

            //과세구분 이벤트
            rdoVatCls.Click += rdoVatCls_Click;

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
            txtScloVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv2, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtScloVendNo.CodeName });

            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                //검색조건 기간을 1달전 ~ 현재
                datScloDt.EditFrValue = DateTime.Now.AddMonths(-1);
                datScloDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

                //Grid 내 마감일자
                datScloDt2.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

                //Grid 내 마감년월
                datScloYm2.Init();
                datScloYm2.SetMonthCalendar();
                datScloYm2.EditValue = DateTime.Now.ToString("yyyy-MM");

                //과세구분 Default 설정
                rdoVatCls.EditValue = "10";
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
            gridScloVendNoDetail.Init();
            gridScloVendNoDetail.ShowFooter = true;

            //좌측 Grid
            gridScloVendNo.AddColumn("VEND_NO", HorzAlignment.Center);
            gridScloVendNo.AddColumn("VEND_NM", HorzAlignment.Center);
            gridScloVendNo.AddColumn("CNT", "건수", HorzAlignment.Center);

            //우측 Grid
            gridScloVendNoDetail.AddColumn("CHK");

            //수불거래처, 수불거래처명은 Hidden 처리
            gridScloVendNoDetail.AddColumn("VEND_NO", "수불거래처", false);
            gridScloVendNoDetail.AddColumn("VEND_NM", "수불거래처명", false);

            gridScloVendNoDetail.AddColumn("IOB_DT", "수불일자");
            gridScloVendNoDetail.AddColumn("IOB_CLS", "구분", HorzAlignment.Center);
            gridScloVendNoDetail.AddColumn("IOB_NO", "전표번호");
            gridScloVendNoDetail.AddColumn("IOB_SQ", "순번", HorzAlignment.Center);
            gridScloVendNoDetail.AddColumn("IOB_NM", "전표명칭");
            gridScloVendNoDetail.AddColumn("ITEM_CD", "품목코드");
            gridScloVendNoDetail.AddColumn("ITEM_NM", "품목명");
            gridScloVendNoDetail.AddColumn("ITEM_RV", "리비전",false);
            gridScloVendNoDetail.AddColumn("ITEM_SIZE", "규격", HorzAlignment.Near);
            gridScloVendNoDetail.AddColumn("SUB_SIZE", "하위규격", HorzAlignment.Near);
            gridScloVendNoDetail.AddColumn("QTY", "수불수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.AddColumn("PQTY", "발행수량", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.AddColumn("JQTYH", false);  //미발행수량 초과 Validation을 위한 Hidden 컬럼
            gridScloVendNoDetail.AddColumn("JQTY", "미발행수량", HorzAlignment.Far, FormatType.Numeric, "n0");

            gridScloVendNoDetail.AddColumn("UPR", "단가", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.AddColumn("AMT", "공급가액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.AddColumn("CVAT", "부가세", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.AddColumn("CTOT", "합계금액", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridScloVendNoDetail.AddColumn("REMK", "비고");
            gridScloVendNoDetail.AddColumn("EIOB_NO", "제품수불전표번호", HorzAlignment.Center);
            gridScloVendNoDetail.AddColumn("EIOB_SQ", "순번", HorzAlignment.Center);
            //gridScloVendNoDetail.AddColumn("MIOB_NO", "자재수불전표번호", HorzAlignment.Center);
            gridScloVendNoDetail.AddColumn("MIOB_SQ", "순번", HorzAlignment.Center);
            gridScloVendNoDetail.AddColumn("BUTTON", "전표보기", HorzAlignment.Center);

            //Validation Font Color 설정을 위한 컬럼
            gridScloVendNoDetail.AddColumn("SETCOLOR");
            gridScloVendNoDetail.SetVisible(false, "SETCOLOR");

            //fixed
            gridScloVendNoDetail.Columns["CHK"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["IOB_DT"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["IOB_CLS"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["IOB_NO"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["IOB_SQ"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["IOB_NM"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            gridScloVendNoDetail.Columns["ITEM_RV"].Fixed = FixedStyle.Left;

            //Grid MinWidth 설정(BestFit 적용시 커서가 벗어나는 이슈가있어 설정)
            gridScloVendNoDetail.Columns["UPR"].MinWidth = 100;
            gridScloVendNoDetail.Columns["REMK"].MinWidth = 100;
            gridScloVendNoDetail.Columns["CVAT"].MinWidth = 100;
            gridScloVendNoDetail.Columns["CTOT"].MinWidth = 100;

            //Check, Edit able
            gridScloVendNoDetail.SetRepositoryItemCheckEdit("CHK");
            gridScloVendNoDetail.SetEditable("CHK");
            gridScloVendNoDetail.SetEditable("JQTY");
            gridScloVendNoDetail.SetEditable("UPR");
            gridScloVendNoDetail.SetEditable("AMT");
            gridScloVendNoDetail.SetEditable("REMK");
            gridScloVendNoDetail.SetEditable("CVAT");
            gridScloVendNoDetail.SetRepositoryItemButtonEdit("BUTTON", true, "전표보기");
            gridScloVendNoDetail.SetEditable("BUTTON");

            //제품자재구분 코드값으로 불러옴
            gridScloVendNoDetail.SetRepositoryItemLookUpEdit("IOB_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m, new List<object> { "CD1110", GlobalVar.CorpCd });

            //미발행수량 Validation 및 계산
            gridScloVendNoDetail.SetRepositoryItemSpinEdit("JQTY", "n0", null, false, true);
            gridScloVendNoDetail.Columns["JQTY"].ColumnEdit.EditValueChanged += gridQty_EditValueChanged;
            gridScloVendNoDetail.MainView.Columns["PQTY"].Tag = ValiType.Require;

            //단가 수정시 Validation 및 계산
            gridScloVendNoDetail.SetRepositoryItemSpinEdit("UPR", "n0", null, false, true);
            gridScloVendNoDetail.Columns["UPR"].ColumnEdit.EditValueChanged += gridUpr_EditValueChanged;
            gridScloVendNoDetail.MainView.Columns["UPR"].Tag = ValiType.Require;

            //공급가액 수정시 Validation 및 계산
            gridScloVendNoDetail.SetRepositoryItemSpinEdit("AMT", "n0", null, false, true);
            gridScloVendNoDetail.Columns["AMT"].ColumnEdit.EditValueChanged += gridAmt_EditValueChanged;
            gridScloVendNoDetail.MainView.Columns["AMT"].Tag = ValiType.Require;

            //부가세 수정시 Validation 및 계산
            gridScloVendNoDetail.SetRepositoryItemSpinEdit("CVAT", "n0", null, false, true);
            gridScloVendNoDetail.Columns["CVAT"].ColumnEdit.EditValueChanged += gridCvat_EditValueChanged;
            gridScloVendNoDetail.MainView.Columns["CVAT"].Tag = ValiType.Require;

            //그리드 컬럼내 버튼 이벤트
            ((RepositoryItemButtonEdit)gridScloVendNoDetail.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

            gridScloVendNoDetail.EmptyDataTableBinding();
            gridScloVendNoDetail.BestFitColumns();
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
                List<SendDataV2> list = new List<SendDataV2>();

                List<DataParam> listDataParam = data as List<DataParam>;
                list.Add(new SendDataV2("USP_PS210110L10_R10", (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                                      .DataTableColumnInputData("R_CRUD", "R20")
                                    ));

                ReturnData rtn = ProcCallAndBind(gridScloVendNoDetail, list);
                if (rtn.success)
                {

                    //이미 단가가 들어가있으면 부가세 계산(Expression을 사용할 경우 컬럼이 ReadOnly가 되므로 프로시저에서 계산해옴)
                    //gridScloVendNoDetail.DataTable.Columns["CVAT"].Expression = "Convert(AMT / 10, 'System.Int32') - IIF(Convert(AMT,'System.Int32') % 10 > 4,1,0)";
                    //gridScloVendNoDetail.DataTable.Columns["CTOT"].Expression = "AMT + CVAT";

                    DataTable dtMst = rtn.data.GetData(0).Copy();

                    dtMst.AcceptChanges();

                    DataSet ds = new DataSet();

                    ds.Tables.Add(dtMst);

                    gridScloVendNoDetail.DataSource = ds.Tables[0];
                    gridScloVendNoDetail.MainView.ExpandAllRows();
                    gridScloVendNoDetail.BestFitColumns();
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
            //Grid Validation 적용을 위한 구문=
            gridScloVendNoDetail.MainGrid.MainView.PostEditor();
            gridScloVendNoDetail.MainGrid.MainView.UpdateCurrentRow();



            //체크가 된것만 저장
            var selectedRows = gridScloVendNoDetail.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            //체크(Y)한것중 미발행수량, 단가, 공급가액이 0인것을 체크
            //var vali = gridScloVendNoDetail.DataTable.AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y"
            //    && (row["JQTY"].GetDecimalNullToZero() == 0 || row["UPR"].GetDecimalNullToZero() == 0 || row["AMT"].GetDecimalNullToZero() == 0)
            //    );

            //SETCOLOR Column을 1로 셋팅해준다.(저장시 다시 검은색으로 돌리기 위함)
            for (int i = 0; i < gridScloVendNoDetail.MainView.RowCount; i++)
            {
                gridScloVendNoDetail.SetValue(i, "SETCOLOR", "1");
            }

            //Validation
            //if (vali.Any())
            //{
            //    DataTable dtVali = vali.CopyToDataTable();
            //
            //    for (int i = 0; i < gridScloVendNoDetail.MainView.RowCount; i++)
            //    {
            //        if (dtVali.AsEnumerable().Any(row => row["IOB_NO"].GetNullToEmpty() == gridScloVendNoDetail.GetValue(i, "IOB_NO").GetNullToEmpty()
            //           && row["IOB_SQ"].GetNullToEmpty() == gridScloVendNoDetail.GetValue(i, "IOB_SQ").GetNullToEmpty()
            //           && row["IOB_CLS"].GetNullToEmpty() == gridScloVendNoDetail.GetValue(i, "IOB_CLS").GetNullToEmpty()
            //        ))
            //        {
            //            //validation 으로 0인 Row가 있으면 SETCOLOR의 columns값을 2로 설정해준다.
            //            gridScloVendNoDetail.SetValue(i, "SETCOLOR", "2");
            //        }
            //    }
            //    MsgBox.Show("미발행수량, 단가, 공급가액은 0이 될 수 없습니다.");
            //    return;
            //}

            if (selectedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridScloVendNoDetail) == false) return;

                #region 주석
                //if(selectedRowsJqty.Any())
                //{
                //    List<string> chkList = gridScloVendNoDetail.DataTable.AsEnumerable()
                //    .Where(row => row["CHK"].GetNullToEmpty() == "Y")
                //    .Where(row => row["JQTY"].GetDecimalNullToZero() == 0)
                //    .Select(row => $"수불 전표 번호: {row["EIOB_NO"].GetNullToEmpty()}, 번호: {row["EIOB_SQ"].GetNullToEmpty()}").ToList();
                //    string chkMessage = string.Join(Environment.NewLine, chkList.ToArray()) + Environment.NewLine + "미발행 수량은 0이 될 수 없습니다.";

                //    ShowMsgBox(chkMessage);
                //    return;
                //}
                //if (selectedRowsUpr.Any())
                //{
                //    List<string> chkList1 = gridScloVendNoDetail.DataTable.AsEnumerable()
                //    .Where(row => row["CHK"].GetNullToEmpty() == "Y")
                //    .Where(row => row["UPR"].GetDecimalNullToZero() == 0)
                //    .Select(row => $"수불 전표 번호: {row["EIOB_NO"].GetNullToEmpty()}, 번호: {row["EIOB_SQ"].GetNullToEmpty()}").ToList();
                //    string chkMessage = string.Join(Environment.NewLine, chkList1.ToArray()) + Environment.NewLine + "단가는 0이 될 수 없습니다.";

                //    ShowMsgBox(chkMessage);
                //    return;
                //}
                //if (selectedRowsAmt.Any())
                //{
                //    List<string> chkList = gridScloVendNoDetail.DataTable.AsEnumerable()
                //    .Where(row => row["CHK"].GetNullToEmpty() == "Y")
                //    .Where(row => row["AMT"].GetDecimalNullToZero() == 0)
                //    .Select(row => $"수불 전표 번호: {row["EIOB_NO"].GetNullToEmpty()}, 번호: {row["EIOB_SQ"].GetNullToEmpty()}").ToList();
                //    string chkMessage = string.Join(Environment.NewLine, chkList.ToArray()) + Environment.NewLine + "공급가액은 0이 될 수 없습니다.";

                //    ShowMsgBox(chkMessage);
                //    return;
                //} 
                #endregion

                DataTable dtDtlSave = selectedRows.CopyToDataTable().SetParaRename()
                  .DataTableColumnInputData("R_CRUD", "I10")
                  .DataTableColumnInputData("V_VAT_CLS", rdoVatCls.EditValue.GetNullToEmpty())
                  .DataTableColumnInputData("V_DEL_YN", "N");

                dtDtlSave.AcceptChanges();
                //Master/Sub Table 저장시 Grid가 한개일때, Master의 저장할 DataTable 만들기
                DataTable dtMstSave = new DataTable().RowAdd()
                                        .DataTableColumnInputData("V_SCLO_NO", "")
                                        .DataTableColumnInputData("V_SCLO_YM", datScloYm2.EditValue.GetNullToEmpty())
                                        .DataTableColumnInputData("V_SCLO_DT", datScloDt2.EditValue.GetNullToEmpty())
                                        //DataTable의 첫번째 Row값 가져오기
                                        .DataTableColumnInputData("V_SCLO_VEND_NO", dtDtlSave.AsEnumerable().Select(row => row["V_VEND_NO"].GetNullToEmpty()).First())
                                        .DataTableColumnInputData("V_CASH_VEND_NO", dtDtlSave.AsEnumerable().Select(row => row["V_VEND_NO"].GetNullToEmpty()).First())
                                        .DataTableColumnInputData("V_SCLO_EMP_NO", GlobalVar.EmpNo)
                                        .DataTableColumnInputData("V_VAT_CLS", rdoVatCls.EditValue.GetNullToEmpty())
                                        //Compute 함수를 활용하여 DataTable 계산하기
                                        .DataTableColumnInputData("V_CAMT", dtDtlSave.Compute("SUM(V_AMT)", null).GetDecimalNullToZero())
                                        .DataTableColumnInputData("V_CVAT", dtDtlSave.Compute("SUM(V_CVAT)", null).GetDecimalNullToZero())
                                        .DataTableColumnInputData("V_CTOT", dtDtlSave.Compute("SUM(V_CTOT)", null).GetDecimalNullToZero())
                                        .DataTableColumnInputData("V_REMK", "")
                                        .DataTableColumnInputData("V_VIOB_NO", "")
                                        .DataTableColumnInputData("V_DEL_YN", "N")
                                        .DataTableColumnInputData("R_CRUD", "I10");

                dtDtlSave.Columns.Add("V_CUPR", typeof(Decimal), "V_UPR");
                dtDtlSave.Columns.Add("V_CQTY", typeof(Decimal), "V_JQTY");
                dtDtlSave.Columns.Add("V_PROD_CLS", typeof(String), "V_IOB_CLS");
                dtDtlSave.Columns.Add("V_CAMT", typeof(Decimal), "V_AMT");

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PS210110L10_A10", dtMstSave
                   , "RTN_KEY", "USP_PS210110L10_A11", "V_SCLO_NO"));

                list.Add(new SendDataV2("USP_PS210110L10_A11", dtDtlSave));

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

            list.Add(new SendDataV2("USP_PS210110L10_R10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                  .DataTableColumnInputData("V_SCLO_VEND_NO", txtScloVendNo.EditValue.GetNullToEmpty())
                                ));
            ReturnData rtn = ProcCallAndBind(gridScloVendNo, list);

            //조회시 그리드 클리어 및 과세구분 Default 처리
            gridScloVendNoDetail.Clear();
            rdoVatCls.EditValue = "10";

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

                DataParam data = new DataParam();

                //좌측 Row 클릭시 데이터를 파라미터로 넘기기
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("SCLO_VEND_NO", gridScloVendNo.GetValue(gridScloVendNo.FocusedRowHandle, "VEND_NO").GetNullToEmpty());
                data.Add("SCLO_DT_ST", datScloDt.EditFrValue.GetNullToEmpty());
                data.Add("SCLO_DT_ED", datScloDt.EditToValue.GetNullToEmpty());

                ShowEdit(data);
            }
        }
        void gridQty_EditValueChanged(object sender, EventArgs e)
        {
            //Grid에 Hidden된 컬럼과 보여지는 컬럼을 비교하는 Event
            gridScloVendNoDetail.DataTable.Columns.Add("QTY_CHK", typeof(string), "IIF(JQTY > JQTYH, '1', '0')");
            List<string> chkList = gridScloVendNoDetail.DataTable.AsEnumerable()
            .Where(row => gridScloVendNoDetail.DataTable.Rows.IndexOf(row) == gridScloVendNoDetail.DataTable.Rows.IndexOf((gridScloVendNoDetail.MainGrid.MainView.GetRow(gridScloVendNoDetail.FocusedRowHandle) as DataRowView).Row) && row["QTY_CHK"].GetNullToEmpty() == "1")
            .Select(row => $"수불 전표 번호: {row["EIOB_NO"].GetNullToEmpty()}, 번호: {row["EIOB_SQ"].GetNullToEmpty()}").ToList();
            string chkMessage = string.Join(Environment.NewLine, chkList.ToArray()) + Environment.NewLine + "마감수량보다 많습니다.";
            if (chkList.Count > 0)
            {
                ShowMsgBox(chkMessage);
                gridScloVendNoDetail.DataTable.Columns.Remove("QTY_CHK");

                if (gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "JQTYH").GetNullToZero() < 0)
                {
                    gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "JQTY", 0);
                }
                else
                {
                    gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "JQTY", gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "JQTYH"));
                }
            }
            else
            {
                //현재 포커스되있는 Row의 컬럼을 가져옴
                int jqtyValue = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "JQTY").GetIntNullToZero();
                int uprValue = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "UPR").GetIntNullToZero();

                //공급가액
                gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "AMT", jqtyValue * uprValue);
                int amt = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "AMT").GetIntNullToZero();

                //부가세
                gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "CVAT", Math.Floor(jqtyValue * uprValue * 0.1));
                int cVat = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "CVAT").GetIntNullToZero();

                //합계금액
                gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "CTOT", amt + cVat);
                gridScloVendNoDetail.DataTable.Columns.Remove("QTY_CHK");
            }
        }
        private void gridUpr_EditValueChanged(object sender, EventArgs e)
        {
            //현재 포커스되있는 Row의 컬럼을 가져옴
            int jqtyValue = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "JQTY").GetIntNullToZero();
            int uprValue = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "UPR").GetIntNullToZero();

            //공급가액
            gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "AMT", jqtyValue * uprValue);
            int amt = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "AMT").GetIntNullToZero();

            //부가세
            gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "CVAT", Math.Floor(jqtyValue * uprValue * 0.1));
            int cVat = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "CVAT").GetIntNullToZero();

            //합계금액
            gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "CTOT", amt + cVat);

            //FitColumns
            //gridScloVendNoDetail.BestFitColumns();
        }
        private void gridCvat_EditValueChanged(object sender, EventArgs e)
        {
            //공급가액
            int amt = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "AMT").GetIntNullToZero();

            //부가세
            int cVat = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "CVAT").GetIntNullToZero();

            //합계금액
            gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "CTOT", amt + cVat);

            gridScloVendNoDetail.SetEditable("CVAT");

            //FitColumns
            //gridScloVendNoDetail.BestFitColumns();
        }
        private void gridAmt_EditValueChanged(object sender, EventArgs e)
        {
            //공급가액
            int amt = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "AMT").GetIntNullToZero();

            //부가세
            gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "CVAT", Math.Floor(amt * 0.1));
            int cVat = gridScloVendNoDetail.GetValue(gridScloVendNoDetail.FocusedRowHandle, "CVAT").GetIntNullToZero();


            //합계금액
            gridScloVendNoDetail.SetValue(gridScloVendNoDetail.FocusedRowHandle, "CTOT", amt + cVat);
        }
        private void rdoVatCls_Click(object sender, EventArgs e)
        {
            gridScloVendNoDetail.DataTable.Columns["CTOT"].Expression = "AMT + CVAT";

            if (rdoVatCls.EditValue.ToString() == "10")
            {
                //영세율 -> 과세로 넘어갈때 부가세 재계산 Expression = AMT * 0.1 로 하면 반올림을 하는 Issue가 있어 아래와 같은 방법으로 사용
                gridScloVendNoDetail.DataTable.Columns["CVAT"].Expression = "Convert(AMT / 10, 'System.Int32') - IIF(Convert(AMT,'System.Int32') % 10 > 4,1,0)";
                gridScloVendNoDetail.SetEditable("CVAT");
            }
            else
            {
                //과세->영세율 값 0으로 초기화 및 Edit false
                gridScloVendNoDetail.DataTable.Columns["CVAT"].Expression = "0";
                gridScloVendNoDetail.SetEditable(false, "CVAT");
            }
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

            for (int i = 0; i < gridScloVendNoDetail.RecordCount; i++)
            {
                gridScloVendNoDetail.SetValue(i, "CHK", CHK);
            }

        }

        //
        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (gridScloVendNoDetail.GetValue(e.Button.Index, "EIOB_NO").GetNullToEmpty() != "")
            {
                DataParam data = new DataParam();
                data.Add("EIOB_NO", gridScloVendNoDetail.GetValue(gridScloVendNoDetail.MainView.FocusedRowHandle, "EIOB_NO"));
                data.Add("EIOB_SQ", gridScloVendNoDetail.GetValue(gridScloVendNoDetail.MainView.FocusedRowHandle, "EIOB_SQ"));
                PD310110E10 form = new PD310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.List, null, data);
                form.Show();
            }

            if (gridScloVendNoDetail.GetValue(e.Button.Index, "MIOB_NO").GetNullToEmpty() != "")
            {
                //DataParam data = new DataParam();
                //data.Add("MIOB_NO", gridScloVendNoDetail.GetValue(gridScloVendNoDetail.MainView.FocusedRowHandle, "MIOB_NO"));
                //data.Add("MIOB_SQ", gridScloVendNoDetail.GetValue(gridScloVendNoDetail.MainView.FocusedRowHandle, "MIOB_SQ"));
                //RM310110E10 form = new RM310110E10();
                //form.SetOpenFormSub(this, false, EditModeEnum.List, null, data);
                //form.Show();

            }
        }
        #endregion
    }
}