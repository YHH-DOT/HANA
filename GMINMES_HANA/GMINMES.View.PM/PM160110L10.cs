#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : PM160110L10
// Description  : 수주현황조회
// Create By    : 2016.11.07 Kang Sang Kyu
// Modify By    : 2016.11.14 정동식, 2020.07.02 GHR
// 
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
using GMINMES.Win.Reports;
using GMINMES.View.Handler;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using GMINMES.View.PD;
using GMINMES.View.GridControls;

#endregion

namespace GMINMES.View.PM
{
    public partial class PM160110L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        //---------------------------------------------------------------------
        // 생성
        //---------------------------------------------------------------------
        #region Constructor
        public PM160110L10()
        {
            InitializeComponent();

            btnBarcode.Click += btnBarcode_Click;

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            // 상세화면등 처리
            gridM10.RowClick += gridEx_RowClick;
            // 페이징
            gridM10.PagingChanged += gridEx_PagingChanged;

            //전체체크
            chkSelect.Click += chkSelect_Click;

            //전체확정
            checkEditEx1.Click += checkEditEx1_Click;

            gridM10.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
            {
                string mconfYn = gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "MCONF_YN").GetNullToEmpty();

                if (mconfYn == "Y" && (
                    gridM10.MainView.FocusedColumn.FieldName == "MTRQ_DT"
                    || gridM10.MainView.FocusedColumn.FieldName == "QTY"
                    ))
                {
                    e.Cancel = true;
                }
            };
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
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = true,     //자재출고요청 삭제버튼 비활성화/20.07.29/ghr
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                New = true,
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
                //기존창고
                lupFromWacd.SetDefault();
                lupFromWacd.SetNullText("All");
                lupFromWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1200", GlobalVar.CorpCd, "1");

                //투입창고
                lupToWacd.SetDefault();
                lupToWacd.SetNullText("All");
                lupToWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000mv3, "PD1200", GlobalVar.CorpCd, "3");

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
            // 컨트롤 초기화
            controls.CallMethod("Clear");
            // 요청일 초기화
            dteMtrqDt.DateFrEdit.DateTime = DateTime.Now.AddDays(-7);
            dteMtrqDt.DateToEdit.DateTime = DateTime.Now;

        }
        #endregion

        #region InitGrid
        protected override void InitGrid()
        {
            gridM10.Init();
            gridM10.ShowPaging = true;
            gridM10.SetPageSize(100);

            gridM10.ShowFooter = true;

            gridM10.AddColumn("CHK", "선택", HorzAlignment.Center);
            gridM10.AddColumn("CORP_CD", "회사코드");
            gridM10.AddColumn("MTRQ_DT", "요청일", HorzAlignment.Center, FormatType.DateTime, "d");
            gridM10.AddColumn("MTRQ_NO", "요청번호");
            gridM10.AddColumn("MTRQ_SQ", "요청순번");
            gridM10.AddColumn("MTRQ_NM", "요청명");
            gridM10.AddColumn("PDIR_NO", "작업지시번호", HorzAlignment.Center);
            gridM10.AddColumn("ITEM_CD", "품목코드");
            gridM10.AddColumn("ITEM_NM", "품목명");
            gridM10.AddColumn("ITEM_RV", "품목리비전", false);
            gridM10.AddColumn("PART_CD", "자재코드");
            gridM10.AddColumn("PART_NM", "자재명");
            gridM10.AddColumn("PART_RV", "자재리비전", false);
            gridM10.AddColumn("PART_SIZE", "자재규격");
            gridM10.AddColumn("QTY", "요청수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            //gridM10.AddColumn("ACCEPT_YN", "접수");
            gridM10.AddColumn("MCONF_YN", "자재출고확정");
            gridM10.AddColumn("OUT_PROC_CD", "출고공정코드");
            gridM10.AddColumn("OUT_PROC_CD_NM", "출고공정");
            gridM10.AddColumn("FROM_WACD", "기존창고코드");
            gridM10.AddColumn("FROM_WACD_NM", "기존창고");
            gridM10.AddColumn("TO_WACD", "투입창고코드");
            gridM10.AddColumn("TO_WACD_NM", "투입창고");
            gridM10.AddColumn("LOT_INFO", "LOT정보");
            gridM10.AddColumn("LOT_INFO_1", "LOT정보", false);
            //gridM10.AddColumn("LOT_NO", "LOT번호");
            gridM10.AddColumn("INPUT_QTY", "투입수량");
            gridM10.AddColumn("SERIAL_INFO", "시리얼정보", false);
            gridM10.AddColumn("MTRQ_REMK", "비고");

            //TODO : Grid 내, 라디오버튼 추가 시 항목 설정
            DataParam param = new DataParam();
            param.Add("Y", "확정");
            param.Add("N", "미확정");

            //TODO : Grid 내, 라디오버튼 추가 및 항목 파라미터 넣기
            gridM10.SetRepositoryItemRadioGroup("MCONF_YN", param);
            //gridM10.SetRepositoryItemRadioGroup("ACCEPT_YN", param);

            //LOT정보
            gridM10.SetRepositoryItemButtonEdit("LOT_INFO", true, "LOT정보");
            ((RepositoryItemButtonEdit)this.gridM10.Columns["LOT_INFO"].ColumnEdit).ButtonClick -= LotInfoRequestControl_ButtonClick;
            ((RepositoryItemButtonEdit)this.gridM10.Columns["LOT_INFO"].ColumnEdit).ButtonClick += LotInfoRequestControl_ButtonClick;


            gridM10.SetRepositoryItemCheckEdit("CHK");
            gridM10.SetEditable("CHK");

            //fixed
            gridM10.Columns["CHK"].Fixed = FixedStyle.Left;

            // 보임숨김처리
            gridM10.SetVisible(false
                , "CORP_CD"
                , "FROM_WACD"
                , "TO_WACD"
                , "OUT_PROC_CD"
                , "MTRQ_SQ"
                );

            gridM10.SetEditable(new List<string>
                {
                    "MCONF_YN","LOT_INFO"
                });

            //컬럼 고정길이 값
            gridM10.SetWidth("QTY", 80);
            gridM10.SetWidth("CHK", 20);

            gridM10.EmptyDataTableBinding();
            //gridM10.BestFitColumns();

            gridM10.SetMerge(new List<string> { "MTRQ_DT", "MTRQ_NO", "MTRQ_NM", "PDIR_NO", "ITEM_CD", "ITEM_NM", "ITEM_RV" });

            gridM20.Init();
            gridM20.AddColumn("MTRQ_DT", "요청일자");
            gridM20.AddColumn("MTRQ_NO","요청번호");
            gridM20.AddColumn("MTRQ_SQ", "요청순번", false);
            gridM20.AddColumn("INP_NO", "입고번호");
            gridM20.AddColumn("INP_SQ", "입고순번");
            gridM20.AddColumn("PORD_NO", "발주번호");
            gridM20.AddColumn("PORD_SQ", "발주순번");
            gridM20.AddColumn("VEND_NM", "입고업체");
            gridM20.AddColumn("INP_DT", "입고일자");
            gridM20.AddColumn("QTY", "투입수량");
            gridM20.AddColumn("UPR", "투입단가", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridM20.AddColumn("AMT", "투입금액", HorzAlignment.Far, FormatType.Numeric, "n2", true, true, DevExpress.Data.SummaryItemType.Sum);
            //gridM20.AddColumn("UNIT_CD", "단위", false);
            gridM20.AddColumn("LOT_NO", "LOT번호");
            gridM20.AddColumn("LOT_INFO", "LOT정보");

        }
        #endregion


        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridM10.RecordCount; i++)
            {
                gridM10.SetValue(i, "CHK", CHK);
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

            for (int i = 0; i < gridM10.RecordCount; i++)
            {
                gridM10.SetValue(i, "MCONF_YN", CHK);
            }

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

            // 로우 더블클릭시 처리
            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
                object cd = gridM10.GetValue(e.RowHandle, "RORD_NO");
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
                // PM160110E10 form = new PM160110E10();
                // form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                //  form.Show();
                List<SendDataV2> list = new List<SendDataV2>();

                List<DataParam> listDataParam = data as List<DataParam>;
                list.Add(new SendDataV2("USP_PM160110L10_R10", (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                                      .DataTableColumnInputData("R_CRUD", "R10")
                                    ));

                ReturnData rtn = ProcCallAndBind(gridM10, list);
                if (rtn.success)
                {

                    DataTable dtMst = rtn.data.GetData(0).Copy();

                    dtMst.AcceptChanges();

                    DataSet ds = new DataSet();

                    ds.Tables.Add(dtMst);

                    gridM10.DataSource = ds.Tables[0];
                    gridM10.MainView.ExpandAllRows();
                    gridM10.BestFitColumns();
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
            //if (gridM10.FocusedRowHandle < 0)                   //선택된 로우가 0개 미만이라면 return
            //    return;

            //Grid Validation 적용을 위한 구문=
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(LINQ)
            var checkedRows = gridM10.DataTable.GetStateAddToDataTable().Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            //TODO : Young Grid에서 특정 컬럼의 값으로 조건을 걸어 Insert, Update를 나누기(선언한 변수를 반복을 돌려 확인 ADO.NET)
            foreach (DataRow row in checkedRows)
            {
                row["R_CRUD"] = "U10";
            }

            if (checkedRows.Any())
            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(gridM10) == false) return;

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();

                //Master/Detail 그리드에서 Return Key를 받아 저장
                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        //object st_yn = CodeHelp.FindData(CodeHelpTypeEnum.GetRm3020m_Styn, new List<object> { GlobalVar.CorpCd, row["PDIR_NO"].GetNullToEmpty(), row["OUT_PROC_CD"].GetNullToEmpty() });

                        //if (row["ACCEPT_YN"].GetNullToEmpty() == "N")
                        //{
                        //    if (row["MCONF_YN"].GetNullToEmpty() == "Y")
                        //    {
                        //        ShowErrBox("접수되지 않은 건은 자재출고확정 할 수 없습니다.");
                        //        return;
                        //    }
                        //}

                        //생산 시작 여부 판별 -> DB에서 판별하기로함
                        //if (row["MCONF_YN"].GetNullToEmpty() == "N" && ((DataParam)st_yn).GetValue("ST_YN").Equals("Y"))
                        //{
                        //    ShowErrBox("해당 건은 작업이 시작되어 수정할 수 없습니다.");
                        //    return;
                        //}
                        DataTable dtData = gridM10Save.Clone().SetParaRename();
                        dtData.Rows.Add(row.ItemArray);
                        if (row["MCONF_YN"].GetNullToEmpty() == "Y")
                        {
                            if (ValidateLot(row) == false)
                            {
                                //선입선출에 따른 LOT_INFO 지정
                                list.Add(new SendDataV2("USP_PM160110L10_A10", dtData.Copy().DataTableColumnInputData("R_CRUD", "I10")
                                    , "RTN_KEY", "USP_PM160110L10_R10", "V_LOT_INFO"
                                ));
                            }
                        }
                        list.Add(new SendDataV2("USP_PM160110L10_R10", dtData.Copy().DataTableColumnInputData("R_CRUD", "U10")));
                    }
                    catch (Exception)
                    {
                        throw new Exception("작업 시작 여부 확인 중 오류 발생");
                    }
                }

                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    ShowMsgBox("처리 되었습니다.");
                    DataLoad(null);
                }
                else
                {
                    ShowErrBox(rtn.errorMessage);
                    DataLoad(null);
                }
            }
            else
            {
                ShowMsgBox("선택된 항목이 없습니다.");
            }
        }

        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            if (gridM10.FocusedRowHandle < 0)
                return;

            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            var checkedRows = gridM10.DataTable.Copy().AsEnumerable().Where(row => row["CHK"].GetNullToEmpty() == "Y");

            if (checkedRows.Any())
            {

                DataTable gridM10Save = checkedRows.CopyToDataTable();
                gridM10Save.AcceptChanges();

                List<SendDataV2> list = new List<SendDataV2>();

                foreach (DataRow row in gridM10Save.Rows)
                {
                    try
                    {
                        if (row["MCONF_YN"].GetNullToEmpty() == "N")        //자재출고 미확정일때만 삭제 가능하도록
                        {
                            list.Add(new SendDataV2("USP_PM160110L10_R10", gridM10Save.Copy().DataTableColumnInputData("R_CRUD", "D10").SetParaRename()));
                        }
                        else
                        {
                            ShowErrBox("자재출고가 확정된 요청건은 삭제할 수 없습니다.");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowErrBox(ex);
                    }
                }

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
        }

        private bool isLot()
        {
            DataTable dt = ((DataView)gridM10.MainView.DataSource).Table;
            DataRow dx = dt.Rows[gridM10.MainView.FocusedRowHandle];

            object lotYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, dx["ITEM_CD"].GetNullToEmpty(), dx["ITEM_RV"].GetNullToEmpty() });
            bool islot;
            if (((DataParam)lotYn).GetValue("LOT_YN").Equals("Y"))
            {
                islot = true;
            }
            else
            {
                islot = false;
            }

            return islot;
        }
        private void LotInfoRequestControl_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            bool isLot;

            isLot = this.isLot();
            if (isLot == false)
            {
                MsgBox.Show("Lot사용 불가항목입니다.");
                return;
            }

            object sComyn = CodeHelp.FindData(CodeHelpTypeEnum.GetRm2020m, new List<object> { GlobalVar.CorpCd, gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "MTRQ_NO"), gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "MTRQ_SQ") });

            //LOT사용하는 품목일 경우
            if (((DataParam)sComyn).GetValue("MCONF_YN").Equals("Y"))
            {
                MsgBox.Show("자재출고가 확정된 항목입니다.");
                return;
            }

            DataParam data = new DataParam();

            data.Add("MTRQ_NO", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "MTRQ_NO"));
            data.Add("MTRQ_SQ", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "MTRQ_SQ"));
            data.Add("PART_CD", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "PART_CD"));
            data.Add("PART_RV", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "PART_RV"));
            data.Add("TREQ_QTY", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "QTY"));
            data.Add("R_CRUD", "R10");
            PD110150L10 Lotform = new PD110150L10();
            Lotform.SetOpenFormSub(this, false, EditModeEnum.New, data);
            Lotform.ShowDialog();

            if (Lotform.DialogResult == DialogResult.OK)
            {
                if (Lotform.lotinfo != 0)
                {
                    gridM10.SetValue(gridM10.MainView.FocusedRowHandle, "LOT_INFO", Lotform.lotinfo);
                    gridM10.SetValue(gridM10.MainView.FocusedRowHandle, "LOT_INFO_1", Lotform.lotinfo);
                }
            }
        }
        //---------------------------------------------------------------------
        // LOT여부 체크
        //---------------------------------------------------------------------
        #region ValidateLot
        public bool ValidateLot(DataRow row)
        {
            int cnt = 0;

            object lotYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, row["PART_CD"].GetNullToEmpty(), row["PART_RV"].GetNullToEmpty() });

            //LOT사용하는 품목일 경우
            if (((DataParam)lotYn).GetValue("LOT_YN").Equals("Y"))
            {
                //LOT정보가 없으면 FALSE반환
                if (row["LOT_INFO"].GetNullToEmpty() == string.Empty || row["LOT_INFO"].GetNullToEmpty() == "0")
                    cnt++;
            }


            if (cnt != 0)
                return false;
            else
                return true;
        }
        #endregion

        //---------------------------------------------------------------------
        // 툴바버튼 핸들링
        //---------------------------------------------------------------------
        #region ActNew
        protected override void ActNew()
        {
            //자재요청컨트롤 팝업
            //ReqControl.Init();
            //ShowEdit(null);

            PM160110E20 form = new PM160110E20();
            form.SetOpenFormSub(this, false, EditModeEnum.New, null);
            form.Show();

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
                    .DataTableColumnInputData("V_PAGE_NO", gridM10.PageNo)
                    .DataTableColumnInputData("V_PAGE_SIZE", gridM10.PageSize);
                // .DataTableColumnInputData("V_MCONF_YN", gridM10.mconf_yn);


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM160110L10_R10 = dtMst;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridM10.DataSource = res.GetData(0);
                    gridM10.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    gridM10.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    gridM10.SetPaging();
                    gridM10.BestFitColumns();
                    SetRecords(gridM10.TotalRecords, gridM10.CurrentRecords);
                    
                    DataRequest req2 = null;
                    DataResult res2 = null;

                    req2 = new DataRequest();

                    DataTable dtSub = FuncEx.lcGroupToDataTable(lc)
                        .DataTableColumnInputData("R_CRUD", "R11");
                    dynamic sendValue2 = new ExpandoObject();
                    sendValue2.USP_PM160110L10_R10 = dtSub;
                    req2.ProcParam.sendValue = sendValue2;
                    res2 = ServerProcRequest(req2);

                    if (!res2.IsError)
                    {
                        gridM20.DataSource = res2.GetData(0);
                        gridM20.SetPaging();
                        gridM20.BestFitColumns();
                    }
                    else
                    {
                        ShowErrBox(res2.Message, res2.ErrorObject);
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

        //상단 그리드에서 선택한 LOT정보를 조회하는 메소드
        protected override void ActSelectedRow(DataParam param, GridEx grid)
        {
            if (grid != gridM10)
                return;

            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = param.GetDictionaryToDataTable()
                    .SetParaRename()
                    .DataTableColumnInputData("CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("R_CRUD", "R12")
                    .DataTableColumnInputData("LOT_INFO", gridM10.GetValue(gridM10.MainView.FocusedRowHandle, "LOT_INFO"));

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM160110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    gridM20.DataSource = res.GetData(0);
                    gridM20.SetPaging();
                    gridM20.BestFitColumns();
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null)
                {
                    res.Dispose();
                    res = null;
                }
                if (req != null)
                {
                    req.Dispose();
                    req = null;
                }
                CloseWait();
            }
        }

        private void btnBarcode_Click(object sender, EventArgs e)
        {
            DataLoad(null);

            DataTable dtParams = FuncEx.lcGroupToDataTable(lc);
            new PM160110P10(dtParams);
        }

        protected override void ActExport()
        {
            //상단과 하단 그리드를 엑셀파일로 변환
            //엑셀변환 버튼 누를시 상단, 하단 그리드 엑셀파일이 같은 이름으로 만들어지기때문에 사용자가 저장할때 이름 변경 필요
            gridM10.ExportToXlsx();
            gridM20.ExportToXlsx();

			//gridList.ExportToXlsx();
        }
    }
}