#region Header
//---------------------------------------------------------------------------
//
// Class Name   : SM410120L10
// Description  : 생산의뢰
// Create By    : 2017-08-19 김영회
// Modify By    : 2020.05.29 박민지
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
using DevExpress.XtraGrid.Views.BandedGrid;

namespace GMINMES.View.SM
{
    public partial class SM410120L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public SM410120L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //전체체크
            chkSelect.Click += chkSelect_Click;

            //전체확정
            checkEditEx1.Click += checkEditEx1_Click;

            //TODO : Young Grid 내 컬럼 전체 Enable이 아닌, 개별 Cell에 대한 Enable 하기
            gridM00.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                //정렬시 문제가 있어 Getvalue로 수정
                //string pconfYn = (gridM00.MainView.DataSource as DataView).Table.Rows[gridM00.MainView.FocusedRowHandle]["PCONF_YN"].GetNullToEmpty();
                //string econfYn = (gridM00.MainView.DataSource as DataView).Table.Rows[gridM00.MainView.FocusedRowHandle]["ECONF_YN"].GetNullToEmpty();
                string pconfYn = gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "PCONF_YN_ORG").GetNullToEmpty();
                string econfYn = gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "ECONF_YN_ORG").GetNullToEmpty();

                if (pconfYn == "Y" && (
                    gridM00.MainView.FocusedColumn.FieldName == "PDIR_DT"
                    || gridM00.MainView.FocusedColumn.FieldName == "PDIR_TM_CLS"
                    || gridM00.MainView.FocusedColumn.FieldName == "IQTY"
                    || gridM00.MainView.FocusedColumn.FieldName == "WQTY"
                    || gridM00.MainView.FocusedColumn.FieldName == "PLAN_NO"
                    || gridM00.MainView.FocusedColumn.FieldName == "BOM_RV"
                    ))
                {
                    e.Cancel = true;
                }
                else if (econfYn == "Y" && (
                  gridM00.MainView.FocusedColumn.FieldName == "EDIR_DT"
                  || gridM00.MainView.FocusedColumn.FieldName == "EDIR_TM_CLS"
                  ))
                {
                    e.Cancel = true;
                }
            };

            tabbedControlGroup1.TabPages[1].Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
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
            txtVendNo.SetInit(CodeHelpTypeEnum.GetCd1600m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtVendNo.CodeName });

            try
            {
                //레이블 명칭 설정
                SetFieldNames();

                //검색조건 기간을 현재 ~ 일주일 후
                datReqDt.EditFrValue = DateTime.Now.ToString("yyyy-MM-dd");
                datReqDt.EditToValue = DateTime.Now.AddDays(+7);

                //Grid 내 마감일자
                //datRordDt2.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

                //출고시간구분/팀별구분 Default 설정
                rdoDelvTmCls.EditValue = "";
                
                //완료여부
                chkComYn.EditValue = "N";

                //사업부 
                lupTeamCls.SetDefault();
                lupTeamCls.SetNullText("선택");
                lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                if (lupTeamCls.RowCount > 0) lupTeamCls.SelectedIndex = 0;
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
            gridM00.Init();
            gridM00.ShowFooter = true;

            gridM10.Init();
            gridM10.ShowFooter = true;

            //2번째 탭 Grid
            gridM10.AddColumn("CPLAN_NO", "생산계획번호",false);

            gridM10.AddColumn("TEAM_CLS_NM","팀구분", HorzAlignment.Center);
            gridM10.AddColumn("DELV_DT", "출고일자", HorzAlignment.Center);
            gridM10.AddColumn("ITEM_CD","품목코드");
            gridM10.AddColumn("ITEM_NM", "품목명");
            gridM10.AddColumn("ITEM_SIZE", "규격", HorzAlignment.Center);
            gridM10.AddColumn("VEND_NO", "거래처번호", false);
            gridM10.AddColumn("VEND_NM", "거래처명");
            gridM10.AddColumn("PQTY", "수주수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM10.AddColumn("IQTY", "재고활용수량", false);

            gridM10.SetMerge(new List<string> { "TEAM_CLS_NM", "DELV_DT" });


            //1번째 탭 Grid
            gridM00.AddColumn("CHK");
            gridM00.AddColumn("NEW_APP_CLS", "구분", HorzAlignment.Center);
            gridM00.AddColumn("EORD_CLS_NM", "긴급", HorzAlignment.Center);
            gridM00.AddColumn("CPLAN_NO", "생산의뢰번호");

            gridM00.AddColumn("REQ_DT", "납품일자", HorzAlignment.Center);
            gridM00.AddColumn("REQ_TM_CLS", "출고시간",false);
            gridM00.AddColumn("REQ_TM_CLS_NM", "납품시간", HorzAlignment.Center);

            gridM00.AddColumn("VEND_NO", "거래처코드", false);
            gridM00.AddColumn("VEND_NO_NM", "거래처명");
            gridM00.AddColumn("RORD_NO", "수주번호");
            gridM00.AddColumn("RORD_SQ", "순번", HorzAlignment.Center);
            gridM00.AddColumn("EMP_NAME", "수주담당자", HorzAlignment.Center);
            gridM00.AddColumn("COM_NM", "완료여부", HorzAlignment.Center);
            gridM00.AddColumn("RORD_AQ", "항번",false);
            gridM00.AddColumn("UPLAN_NO_CLS", "품목구분", HorzAlignment.Center);
            gridM00.AddColumn("TEAM_CLS", "팀명",false);
            gridM00.AddColumn("TEAM_CLS_NM", "팀명", false);
            gridM00.AddColumn("ITEM_CD", "품목코드");
            gridM00.AddColumn("ITEM_NM", "품목명");
            gridM00.AddColumn("ITEM_RV", "리비전",false);
            gridM00.AddColumn("ITEM_SIZE", "제품규격");
            gridM00.AddColumn("BOM_CD", "BOM코드", false);
            //gridM00.AddColumn("BOM_RV", "BOM리비전");

            gridM00.AddColumn("QTY","수주수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //단위 사용시 주석 해제하여 사용
            //gridM00.AddColumn("UNIT_CD", "단위");
            gridM00.AddColumn("ORD_UNIT_NM", "수주단위");
            gridM00.AddColumn("JQTY", "현재고", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM00.AddColumn("IQTY", "재고활용수량", false);
            gridM00.AddColumn("WQTY", "생산계획수량", HorzAlignment.Far, FormatType.Numeric, "n2");            
            gridM00.AddColumn("PLAN_NO", "생산계획번호",false);
            gridM00.AddColumn("PWORK_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM00.AddColumn("PDIR_DT", "작업계획일자", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM00.AddColumn("PDIR_TM_CLS", "생산시간", HorzAlignment.Center);
            gridM00.AddColumn("PCONF_YN", "작업지시확정", HorzAlignment.Center);
            gridM00.AddColumn("PCONF_YN_ORG", "작업지시확정",false); //보관용
            gridM00.AddColumn("PDIR_NO", "생산지시번호");

            //생산지시는 일괄적으로 보내는걸로 나중에 수정
            gridM00.AddColumn("EDIR_DT", "출고계획일자", false);
            gridM00.AddColumn("ECONF_YN", "출고지시확정", false);
            gridM00.AddColumn("EDIR_TM_CLS", "출고시간", false);
            gridM00.AddColumn("EDIR_NO", "출고지시번호", false);
            gridM00.AddColumn("EDIR_SQ", "순번", false);

            gridM00.AddColumn("ECONF_YN_ORG", "출고지시확정", false); //보관용
            gridM00.AddColumn("SREMK", "수주비고");
            gridM00.AddColumn("REMK", "비고");

            //TODO : Young Grid 내, 라디오버튼 추가 시 항목 설정
            DataParam param = new DataParam();
            param.Add("Y", "확정");
            param.Add("N", "미확정");

            //TODO : Young Grid 내, 라디오버튼 추가 및 항목 파라미터 넣기
            gridM00.SetRepositoryItemRadioGroup("PCONF_YN", param);
            gridM00.SetRepositoryItemRadioGroup("ECONF_YN", param);

            gridM00.SetRepositoryItemDateEdit("PDIR_DT", "d");
            gridM00.SetRepositoryItemDateEdit("EDIR_DT", "d");

            gridM00.SetEditable(new List<string>
                {
                    "PDIR_DT", "PDIR_TM_CLS", "PCONF_YN", "EDIR_DT", "EDIR_TM_CLS", "ECONF_YN", "WQTY" ,"PLAN_NO"
                });


            //gridM00.SetShowInCustomizationForm(false
            //    , "CPLAN_NO"
            //    , "REQ_TM_CLS"
            //    , "VEND_NO"
            //    , "RORD_AQ"
            //    , "REGN_CLS"
            //    , "TEAM_CLS"
            //    , "ITEM_CD"
            //    , "PCONF_YN_ORG"
            //    , "ECONF_YN_ORG"

            //    );


            //fixed
            gridM00.Columns["CHK"].Fixed = FixedStyle.Left;
            gridM00.Columns["NEW_APP_CLS"].Fixed = FixedStyle.Left;
            gridM00.Columns["REQ_DT"].Fixed = FixedStyle.Left;
            gridM00.Columns["REQ_TM_CLS_NM"].Fixed = FixedStyle.Left;

            gridM00.Columns["EORD_CLS_NM"].Fixed = FixedStyle.Left;
            gridM00.Columns["VEND_NO_NM"].Fixed = FixedStyle.Left;
            gridM00.Columns["TEAM_CLS_NM"].Fixed = FixedStyle.Left;
            gridM00.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
            gridM00.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
            gridM00.Columns["ITEM_SIZE"].Fixed = FixedStyle.Left;
            gridM00.Columns["UPLAN_NO_CLS"].Fixed = FixedStyle.Left;


            //TODO : Young Grid에 LookUpEdit 추가하기(공통코드 불러오기)
            gridM00.SetRepositoryItemLookUpEdit("PDIR_TM_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
            new List<object> { "SM1080", GlobalVar.CorpCd, gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "PDIR_TM_CLS") });

            gridM00.SetRepositoryItemLookUpEdit("EDIR_TM_CLS", "ID", "NM", CodeHelpTypeEnum.GetCd4000m,
            new List<object> { "SM1080", GlobalVar.CorpCd, gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "EDIR_TM_CLS") });

            //계획생산번호 버튼
            gridM00.SetRepositoryItem("PLAN_NO", new RepositoryItemButtonEdit());
            gridM00.Columns["PLAN_NO"].ColumnEdit.KeyDown += gridExPlan_KeyDown;
            gridM00.Columns["PLAN_NO"].ColumnEdit.EditValueChanged += gridExPlan_EditValueChanged;
            ((RepositoryItemButtonEdit)gridM00.Columns["PLAN_NO"].ColumnEdit).ButtonClick += gridExPlan_ButtonClick;

            //BOM리비전 버튼
            //gridM00.SetRepositoryItem("BOM_RV", new RepositoryItemButtonEdit());
            //gridM00.Columns["BOM_RV"].ColumnEdit.KeyDown += gridExBomRv_KeyDown;
            //gridM00.Columns["BOM_RV"].ColumnEdit.EditValueChanged += gridExBomRv_EditValueChanged;
            //((RepositoryItemButtonEdit)gridM00.Columns["BOM_RV"].ColumnEdit).ButtonClick += gridExBomRv_ButtonClick;

            //그리드에 수주보기 버튼
            gridM00.AddColumn("BUTTON", "수주보기", HorzAlignment.Center);

            //Grid MinWidth 설정(BestFit 적용시 커서가 벗어나는 이슈가있어 설정)
            gridM00.Columns["REMK"].MinWidth = 100;

            //Check, Edit able
            gridM00.SetRepositoryItemCheckEdit("CHK");
            gridM00.SetEditable("CHK");

            gridM00.SetEditable("IQTY");
            gridM00.SetEditable("REMK");

            gridM00.SetRepositoryItemButtonEdit("BUTTON", true, "수주보기");
            gridM00.SetEditable("BUTTON");


            //재고활용수량 변경시 Validation 및 계산
            //gridM00.SetRepositoryItemSpinEdit("IQTY", "n0", null, false, true);
            //gridM00.Columns["IQTY"].ColumnEdit.EditValueChanged += gridQty_EditValueChanged;
            //gridM00.MainView.Columns["IQTY"].Tag = ValiType.Require;

            //gridM00.MainView.Columns["BOM_RV"].Tag = ValiType.Require;

            //그리드 컬럼내 버튼 이벤트
            ((RepositoryItemButtonEdit)gridM00.Columns["BUTTON"].ColumnEdit).ButtonClick += Button_ButtonClick;

            //TODO : Young Grid의 컬럼을 2줄로 바꾸고, Band 지정함
            gridM00.BandedView.Bands.Cast<GridBand>().ToList().ForEach(delegate (GridBand band) { band.Caption = ""; });
            gridM00.BandedView.SetGridBandAddedEx("생산구분", "PDIR_CLS",
                "PDIR_DT",
                "PDIR_TM_CLS",
                "PCONF_YN",
                "PDIR_NO"
                );

            //gridM00.BandedView.SetGridBandAddedEx("출고구분", "EDIR_CLS",
            //    "EDIR_DT",
            //    "EDIR_TM_CLS",
            //    "ECONF_YN",
            //    "EDIR_NO",
            //    "EDIR_SQ"
            //    );

            //TODO : Young Grid의 Band된 컬럼을 Fixed 하는방법
            gridM00.AdvancdedView.Columns["CHK"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["NEW_APP_CLS"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["EORD_CLS_NM"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["REQ_DT"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["REQ_TM_CLS_NM"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["VEND_NO_NM"].OwnerBand.Fixed = FixedStyle.Left;
            //gridM00.AdvancdedView.Columns["RORD_SQ"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["UPLAN_NO_CLS"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["TEAM_CLS_NM"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["ITEM_CD"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["ITEM_NM"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["ITEM_RV"].OwnerBand.Fixed = FixedStyle.Left;
            gridM00.AdvancdedView.Columns["ITEM_SIZE"].OwnerBand.Fixed = FixedStyle.Left;


            gridM00.EmptyDataTableBinding(true);
            gridM00.BestFitColumns();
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
                list.Add(new SendDataV2("USP_SM410120L10_R10", (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                                      .DataTableColumnInputData("R_CRUD", "R20")
                                    ));

                ReturnData rtn = ProcCallAndBind(gridM00, list);
                if (rtn.success)
                {

                    DataTable dtMst = rtn.data.GetData(0).Copy();

                    dtMst.AcceptChanges();

                    DataSet ds = new DataSet();

                    ds.Tables.Add(dtMst);

                    gridM00.DataSource = ds.Tables[0];
                    gridM00.MainView.ExpandAllRows();
                    gridM00.BestFitColumns();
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
            gridM00.MainGrid.MainView.PostEditor();
            gridM00.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            var chekedRows = gridM00.DataTable.Copy().DataTableColumnInputData("R_CRUD", "").AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in chekedRows)
            {
                if (row["NEW_APP_CLS"].GetNullToEmpty() == "기존")
                {
                    row["R_CRUD"] = "U10";
                }
                else
                {
                    row["R_CRUD"] = "I10";
                }
            }

            //TODO : Young Grid DataTable에서 특정 컬럼을 GroupBy 후, Sum 또는 Max값을 가져옴
            var iqtySum = chekedRows.GroupBy(row => row["ITEM_CD"].GetNullToEmpty()).Select(item => new { ITEM_CD = item.Key, IQTY = item.Sum(row => row["IQTY"].GetIntNullToZero()) } );
            var jqtySum = chekedRows.GroupBy(row => row["ITEM_CD"].GetNullToEmpty()).Select(item => new { ITEM_CD = item.Key, JQTY = item.Max(row => row["JQTY"].GetIntNullToZero()) });


            //GroupBy한 값을 가지고, 조건 및 비교를 함
            foreach (var item in iqtySum)
            {
                //현재고(MAX)값이 0보다 작고, 활용수량이 0 일경우( 재고수량이 마이너스(-)일경우 에러 방지)
                if (jqtySum.Where(iqtyItem => iqtyItem.ITEM_CD == item.ITEM_CD).First().JQTY < 0 && item.IQTY == 0)
                {

                } else if(jqtySum.Where(iqtyItem => iqtyItem.ITEM_CD == item.ITEM_CD).First().JQTY < item.IQTY)
                {
                    //현재 row의 ITEM_CD컬럼으로 ITEM_NM을 가져오기
                    var msg = chekedRows.Where(row => row["ITEM_CD"] == item.ITEM_CD.GetNullToEmpty()).Select(row => row["ITEM_NM"].GetNullToEmpty());
                    ShowMsgBox("제품명: " + msg.First() + "\n재고활용수량이 초과되었습니다.\n" + "현재고: " + jqtySum.Where(iqtyItem => iqtyItem.ITEM_CD == item.ITEM_CD).First().JQTY);
                    return;
                }
            }

            if (chekedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM00) == false) return;

                DataTable gridM00Save = chekedRows.CopyToDataTable().SetParaRename()
                    .DataTableColumnInputData("V_DELV_DT", gridM00.GetValue(gridM00.FocusedRowHandle, "V_REQ_DT").GetNullToEmpty());

                //if (gridM00Save.AsEnumerable().Where(row => row["V_ECONF_YN"].GetNullToEmpty() == "Y" && (row["V_EDIR_DT"].GetNullToEmpty() == "" || row["V_EDIR_TM_CLS"].GetNullToEmpty() == "")).Any())
                //{
                //    ShowMsgBox("출고지시확정이 확정인 경우 출고계획일자, 출고시간이 등록되어야 합니다.");
                //    return;
                //}

                //if(gridM00Save.AsEnumerable().Where(row => row["V_BOM_RV"].GetNullToEmpty() == string.Empty).Any())
                //{
                //    ShowMsgBox("BOM 지정이 되어야 합니다.");
                //    return;
                //}

                gridM00Save.Columns.Add("V_PQTY", typeof(Decimal), "V_QTY");
                gridM00Save.Columns.Add("V_DELV_TM_CLS", typeof(String), "V_REQ_TM_CLS");
                gridM00Save.AcceptChanges();

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                //TODO: Young Grid에 String 형식의 Date값이 있다면, 프로시저에 보내기전 Convert (프로시저 R10 부분도 바꿔줘야함)
                gridM00Save = gridM00Save.GetDataTableDateToStringConvert("yyyy-MM-dd");

                //TODO Young GUID 보내기
                string guid = Guid.NewGuid().ToString().ToUpper();

                foreach (DataRow row in gridM00Save.Rows)
                {
                    DataTable gridM00SaveClone = gridM00Save.Clone();
                    gridM00SaveClone.Rows.Add(row.ItemArray);
                    gridM00SaveClone = gridM00SaveClone.DataTableColumnInputData("V_GUID_NO", guid);

                    if(row["V_PLAN_NO"].GetNullToEmpty()!=string.Empty)
                    {
                        gridM00SaveClone = gridM00SaveClone.DataTableColumnInputData("V_APPLY_YN", "Y");
                    }
                    else
                    {
                        gridM00SaveClone = gridM00SaveClone.DataTableColumnInputData("V_APPLY_YN", "N");
                    }

                    list.Add(new SendDataV2("USP_SM410120L10_A10", gridM00SaveClone.Copy()
                        , "RTN_KEY", "USP_SM410120L10_A11", "V_CPLAN_NO"
                    ));

                    list.Add(new SendDataV2("USP_SM410120L10_A11", gridM00SaveClone.Copy().DataTableColumnInputData("R_CRUD", "I11")
                    ));
                }

                list.Add(new SendDataV2("USP_SM410120L10_A11", new DataTable().RowAdd().DataTableColumnInputData("R_CRUD", "I12").DataTableColumnInputData("V_GUID_NO", guid)));
                //list.Add(new SendDataV2("USP_SM410120L10_A11", new DataTable().RowAdd().DataTableColumnInputData("R_CRUD", "I13").DataTableColumnInputData("V_GUID_NO", guid)));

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

            list.Add(new SendDataV2("USP_SM410120L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R10")
                                  .DataTableColumnInputData("V_COM_YN", chkComYn.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FDELV_TM_CLS", rdoDelvTmCls.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FTEAM_CLS", lupTeamCls.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FVEND_NO", txtVendNo.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FREQ_DT_ST", datReqDt.EditFrValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FREQ_DT_ED", datReqDt.EditToValue.GetNullToEmpty())
                                ));
            ReturnData rtn = ProcCallAndBind(gridM00, list);

            if (rtn.success)
            {
                //TODO : Young Grid내 원하는 날짜로 지정해주기
                foreach (DataRow row in gridM00.DataTable.AsEnumerable().Where(row => row["NEW_APP_CLS"].GetNullToEmpty() == "추가"))
                {
                    int addDay = row["REQ_DT"].GetStringToDateTime("yyyy-MM-dd") <= DateTime.Now ? 0 : -1;

                    row["PDIR_DT"] = row["REQ_DT"].GetStringToDateTime("yyyy-MM-dd").AddDays(addDay).GetDateTimeConvert("yyyy-MM-dd");
                    row["PDIR_TM_CLS"] = row["REQ_TM_CLS"];

                    //if (row["PDIR_TM_CLS"].GetNullToEmpty() == "10")
                    //{
                    //    row["EDIR_TM_CLS"] = "50";
                    //    row["EDIR_DT"] = row["REQ_DT"].GetStringToDateTime("yyyy-MM-dd").AddDays(-1).GetDateTimeConvert("yyyy-MM-dd");
                    //}
                    //else
                    //{
                    //    row["EDIR_TM_CLS"] = "10";
                    //    row["EDIR_DT"] = row["REQ_DT"].GetStringToDateTime("yyyy-MM-dd").GetDateTimeConvert("yyyy-MM-dd");
                    //}
                }
            }


            List<SendDataV2> list2 = new List<SendDataV2>();

            list2.Add(new SendDataV2("USP_SM410120L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                  .DataTableColumnInputData("R_CRUD", "R20")
                                  .DataTableColumnInputData("V_FDELV_TM_CLS", rdoDelvTmCls.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FTEAM_CLS", lupTeamCls.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FVEND_NO", txtVendNo.EditValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FREQ_DT_ST", datReqDt.EditFrValue.GetNullToEmpty())
                                  .DataTableColumnInputData("V_FREQ_DT_ED", datReqDt.EditToValue.GetNullToEmpty())
                                ));
            ReturnData rtn2 = ProcCallAndBind(gridM10, list2);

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
        void gridQty_EditValueChanged(object sender, EventArgs e)
        {
            //TODO : Young Grid에 Hidden 혹은 다른 컬럼과 보여지는 컬럼을 비교하는 Event
            gridM00.DataTable.Columns.Add("QTY_CHK", typeof(string), "IIF(IQTY > JQTY, '1', '0')");
            List<string> chkList = gridM00.DataTable.AsEnumerable()
            //해당 row index를 찾아 where절에 넣는데, 컬럼을 sort 하면 남아있는 dataTable로 비교를 해버리는 오류가 생겨서 == && 사이에 있는 코드를 추가함
            .Where(row => gridM00.DataTable.Rows.IndexOf(row) == gridM00.DataTable.Rows.IndexOf((gridM00.MainGrid.MainView.GetRow(gridM00.FocusedRowHandle) as DataRowView).Row) && row["QTY_CHK"].GetNullToEmpty() == "1")
            .Select(row => $"거래처명: {row["VEND_NO_NM"].GetNullToEmpty()}, 제품코드: {row["ITEM_CD"].GetNullToEmpty()}").ToList();

            List<string> chkList2 = gridM00.DataTable.AsEnumerable()
            .Where(row => gridM00.DataTable.Rows.IndexOf(row) == gridM00.DataTable.Rows.IndexOf((gridM00.MainGrid.MainView.GetRow(gridM00.FocusedRowHandle) as DataRowView).Row) && row["QTY_CHK"].GetNullToEmpty() == "1")
            .Select(row => $"남은재고수량: {row["JQTY"].GetNullToEmpty()}").ToList();

            string chkMessage = string.Join(Environment.NewLine, chkList.ToArray()) + Environment.NewLine + "입력된 수량은 재고수량보다 많을 수 없습니다.\n" + string.Join(Environment.NewLine, chkList2.ToArray());
            if (chkList.Count > 0)
            {
                ShowMsgBox(chkMessage);
                gridM00.DataTable.Columns.Remove("QTY_CHK");

                //TODO : Young Grid에서 validation을 했을 경우, 원래의 값으로 돌려줄 때 사용
                if (gridM00.GetValue(gridM00.FocusedRowHandle, "JQTY").GetIntNullToZero() < 0)
                {
                    gridM00.SetValue(gridM00.FocusedRowHandle, "IQTY", 0);
                }
                else
                {
                    gridM00.SetValue(gridM00.FocusedRowHandle, "IQTY", gridM00.GetValue(gridM00.FocusedRowHandle, "JQTY"));
                }
            }
            else
            {
                //계획수량
                int pQty = gridM00.GetValue(gridM00.FocusedRowHandle, "QTY").GetIntNullToZero();

                //재고활용수량
                int iQty = gridM00.GetValue(gridM00.FocusedRowHandle, "IQTY").GetIntNullToZero();

                //합계
                gridM00.SetValue(gridM00.FocusedRowHandle, "WQTY", pQty - iQty);
                gridM00.DataTable.Columns.Remove("QTY_CHK");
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

            for (int i = 0; i < gridM00.RecordCount; i++)
            {
                gridM00.SetValue(i, "CHK", CHK);
            }

        }

        #region 전체확정
        void checkEditEx1_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            checkEditEx1.Text = "전체미확정";

            if (checkEditEx1.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                checkEditEx1.Text = "전체확정";
            }

            for (int i = 0; i < gridM00.RecordCount; i++)
            {
                gridM00.SetValue(i, "PCONF_YN", CHK);
            }

        }
        #endregion

        private void Button_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (gridM00.GetValue(e.Button.Index, "RORD_NO").GetNullToEmpty() != "")
            {
                //TODO : Young 다른 페이지에서 폼을 부를 때, 버튼 이벤트(단일 Parameter)
                SM310110E10 form = new SM310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "RORD_NO"));
                form.Show();
            }
        }
        
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            var chekedRows = gridM00.DataTable.Copy().DataTableColumnInputData("R_CRUD", "").AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            foreach (DataRow row in chekedRows)
            {
                if (row["NEW_APP_CLS"].GetNullToEmpty() == "기존")
                {
                    row["R_CRUD"] = "D10";
                }
                else
                {
                    ShowMsgBox("추가건은 삭제하실 수 없습니다.");
                    return;
                }
            }

            if (chekedRows.Any())
            {
                DataTable gridM00Delete = chekedRows.CopyToDataTable().SetParaRename();
                gridM00Delete.AcceptChanges();
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_SM410120L10_A10", gridM00Delete));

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
        
        #region BOM리비전 버튼 이벤트
        private void gridExBomRv_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExBomRvFind();
            }
        }
        private void gridExBomRv_EditValueChanged(object sender, EventArgs e)
        {
            gridM00.PostEditor();
           // object value = ((ButtonEdit)sender).EditValue;
           // var itemcd = gridM00.GetValue(gridM00.FocusedRowHandle, "ITEM_CD").GetIntNullToZero();
           // if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
           // {
           //     gridM00.SetValue(gridM00.FocusedRowHandle, "BOM_RV", null);
                //gridM00.SetValue(gridM00.FocusedRowHandle, "ITEM_CD", itemcd);
           // }
        }

        private void gridExBomRv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExBomRvFind();
            }
        }

        private void gridExBomRvFind()
        {
            try
            {
                gridM00.PostEditor();
                int rowHandle = gridM00.FocusedRowHandle;

                object data = null;
                
                data = CodeHelp.FindData(CodeHelpTypeEnum.GetPd2350_BOMRV,
                       new List<object> { GlobalVar.CorpCd, gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "ITEM_CD")
                                          ,gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "ITEM_RV")
                                          ,gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "RORD_NO")
                                          ,gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "RORD_SQ")
                                        });

                if (data != null)
                {
                    gridM00.SetValue(rowHandle, "BOM_CD", ((DataParam)data).GetValue("BOM_CD").GetNullToEmpty());
                    gridM00.SetValue(rowHandle, "BOM_RV", ((DataParam)data).GetValue("BOM_RV").GetNullToEmpty());

                    gridM00.MainView.UpdateCurrentRow();
                    gridM00.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
        #region 계획생산번호 버튼 이벤트
        private void gridExPlan_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                gridExPlanNoFind();
            }
        }

        private void gridExPlan_EditValueChanged(object sender, EventArgs e)
        {
            gridM00.PostEditor();
            object value = ((ButtonEdit)sender).EditValue;

            var qty = gridM00.GetValue(gridM00.FocusedRowHandle, "QTY").GetIntNullToZero();

            if (value == null || value == DBNull.Value || String.IsNullOrEmpty(value.ToString()))
            {
                gridM00.SetValue(gridM00.FocusedRowHandle, "PLAN_NO", null);
                gridM00.SetValue(gridM00.FocusedRowHandle, "WQTY", qty);
            }
        }

        private void gridExPlan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gridExPlanNoFind();
            }
        }

        private void gridExPlanNoFind()
        {
            try
            {
                gridM00.PostEditor();
                int rowHandle = gridM00.FocusedRowHandle;

                object data = null;

                var qty = gridM00.GetValue(gridM00.FocusedRowHandle, "QTY").GetIntNullToZero();
                gridM00.SetValue(gridM00.FocusedRowHandle, "WQTY", qty);

                data = CodeHelp.FindData(CodeHelpTypeEnum.GetSM3500mv2, 
                       new List<object> { GlobalVar.CorpCd, gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "ITEM_CD")
                                          ,gridM00.GetValue(gridM00.MainView.FocusedRowHandle, "ITEM_RV")
                                        });

                if (data != null)
                {
                    gridM00.SetValue(rowHandle, "PLAN_NO",((DataParam)data).GetValue("PLAN_NO").GetNullToEmpty());

                    //생산의뢰수량 + 생산계획수량 
                    var wqty = gridM00.GetValue(rowHandle, "WQTY").GetIntNullToZero();
                    var planQty = ((DataParam)data).GetValue("QTY").GetIntNullToZero();

                    gridM00.SetValue(rowHandle, "WQTY", wqty + planQty);

                    gridM00.MainView.UpdateCurrentRow();
                    gridM00.Focus();
                }

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region 지시여부 업데이트
        public void ApplyYnUpdate(string param, object planNo)
        {

            List<SendDataV2> list = new List<SendDataV2>();

            list.Add(new SendDataV2("USP_SM410120L10_A10", new DataTable().RowAdd()
                .DataTableColumnInputData("R_CRUD", "I10")
                .DataTableColumnInputData("V_PLAN_NO", planNo)
                .DataTableColumnInputData("V_APPLY_YN", param)));

            ReturnData rtn = ProcCall(list);


            if (!rtn.success)
            {
                ShowErrBox(rtn.errorMessage);
            }
        }
        #endregion
    }
}