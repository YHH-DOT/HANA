#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD710320L10
// Description  : 재고실사 등록(제품)
// Create By    : 2017-11-07 최지연
// Modified By  : 2021-08-30 GHR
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

using DevExpress.XtraGrid.Views.Base;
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
using GMINMES.View.PD;
using GMINMES.View;
using GMINMES.View.UserControls;
using DevExpress.XtraEditors.Controls;


namespace GMINMES.View.PD
{
    public partial class PD710320L10 : BaseForm
    {
        Dictionary<string, string> mDomainDetail = new Dictionary<string, string>();
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public PD710320L10()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //우측 그리드 삭제버튼 이벤트
            gridM01.ActDeleteClicked += GridM01_ActDeleteClicked;

            //전표생성 이벤트
            btnEiobCreate.Click += btnEiobCreate_Click;
            //전표삭제 이벤트
            btnEiobDelete.Click += btnEiobDelete_Click;
            //실사담당자 선택 시 부서 자동완성 이벤트
            txtChekEmpNo.EditValueChanged += TxtChekEmpNo_EditValueChanged;
            //등록/미등록 필터링 이벤트
            radioGroupEx1.Click += RadioGroupEx1_Click;
            //일자변경시 이벤트
            cboChekDt.EditValueChanged += CboChekDt_EditValueChanged;


        }

        private void CboChekDt_EditValueChanged(object value, EventArgs e)
        {
            datInvnYm.EditValue = cboChekDt.EditValue.GetNullToEmpty().Substring(0, 7);
        }

        private void RadioGroupEx1_Click(object sender, EventArgs e)
        {
            //TODO : Young Grid 내 데이터를 Filtering 하기(ActiveFilterString)
            if (radioGroupEx1.EditValue.GetNullToEmpty() == "10") // 등록
            {
                gridM01.MainGrid.MainView.ActiveFilterString = "[CHEK_DT] <> ''";

            }
            else if (radioGroupEx1.EditValue.GetNullToEmpty() == "20") // 미등록
            {
                gridM01.MainGrid.MainView.ActiveFilterString = "[CHEK_DT] == ''";
            }
            else
            {
                gridM01.MainGrid.MainView.ActiveFilterString = "";
            }
        }

        private void TxtChekEmpNo_EditValueChanged(object value)
        {
            DataParam param = value as DataParam;
            if (param != null)
            {
                txtChekOrgNo.CodeId = param["ORG_NO"].GetNullToEmpty();
                txtChekOrgNo.CodeName = param["ORG_NM"].GetNullToEmpty();
            }
        }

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
                Print = false,
                Preview = true
            });
        }
        #endregion

        #region InitControls
        protected override void InitControls()
        {
            try
            {
                lcItemChekDt.Tag = true;
                lcItemChekEmpNo.Tag = true;
                lcItemChekOrgNo.Tag = true;
                lcItemWacd.Tag = true;

                SetFieldNames();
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
            gridM01.MainGrid.Init();
            gridM01.MainGrid.SetPageSize(10000);

            gridM01.MainGrid.AddColumn("CORP_CD", false);
            gridM01.MainGrid.AddColumn("INVN_YM", false);
            gridM01.MainGrid.AddColumn("WACD", "창고", false);
            gridM01.MainGrid.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
            gridM01.MainGrid.AddColumn("ITEM_CD", "품목코드");
            gridM01.MainGrid.AddColumn("ITEM_NM", "품목명");
            gridM01.MainGrid.AddColumn("ITEM_RV", "품목리비전", false);
            gridM01.MainGrid.AddColumn("ITEMM_CLS_NM", "품목구분");
            gridM01.MainGrid.AddColumn("ITEM_SIZE", "규격");
            gridM01.MainGrid.AddColumn("SUB_SIZE", "하위규격");
            gridM01.MainGrid.AddColumn("UPRI", "단가", false);
            gridM01.MainGrid.AddColumn("JQTY", "장부재고", false);
            gridM01.MainGrid.AddColumn("JQTY_J", "전산재고", false);
            gridM01.MainGrid.AddColumn("CQTY", "실사재고", HorzAlignment.Far);
            gridM01.MainGrid.AddColumn("EIOB_QTY", "실사수량", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM01.MainGrid.AddColumn("LOT_QTY", "LOT재고", HorzAlignment.Far, FormatType.Numeric, "n2");
            gridM01.MainGrid.AddColumn("LOT_INFO", "LOT선택");
            gridM01.MainGrid.AddColumn("LOT_INFO_1", "LOT정보");
            gridM01.MainGrid.AddColumn("CQTY_ORG", "실사재고(원본)", false);
            gridM01.MainGrid.AddColumn("EIOB_NO", "수불전표번호");
            //gridM01.MainGrid.AddColumn("EIOB_SQ", "수불전표순번", HorzAlignment.Far, FormatType.Numeric, "n0");
            gridM01.MainGrid.AddColumn("CHEK_DT", "실사일자");
            gridM01.MainGrid.AddColumn("CHEK_ORG_NM", "실사부서");
            gridM01.MainGrid.AddColumn("CHEK_EMP_NM", "실사담당자", HorzAlignment.Center);



            //RepositoryItemSpinEdit editor = new RepositoryItemSpinEdit();
            //editor.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            //editor.Mask.EditMask = "";
            //editor.Mask.UseMaskAsDisplayFormat = true;
            //gridM01.MainGrid.SetRepositoryItemSpinEdit("CQTY", 0);


            //LOT선택 
            gridM01.MainGrid.SetRepositoryItemButtonEdit("LOT_INFO", true, "LOT선택");

            gridM01.MainGrid.SetEditable(new List<string>
            {
                "LOT_INFO", "CQTY"
            });

            gridM01.MainGrid.SetWidth("WACD_NM", 80);
            gridM01.MainGrid.SetWidth("ITEM_CD", 80);
            gridM01.MainGrid.SetWidth("ITEM_NM", 110);
            gridM01.MainGrid.SetWidth("ITEMM_CLS_NM", 110);
            gridM01.MainGrid.SetWidth("ITEM_SIZE", 170);
            gridM01.MainGrid.SetWidth("SUB_SIZE", 100);
            gridM01.MainGrid.SetWidth("UPRI", 100);
            gridM01.MainGrid.SetWidth("JQTY", 80);
            gridM01.MainGrid.SetWidth("CQTY", 80);
            gridM01.MainGrid.SetWidth("LOT_QTY", 80);
            gridM01.MainGrid.SetWidth("EIOB_NO", 100);
            //gridM01.MainGrid.SetWidth("EIOB_SQ", 100);

            //gridM01에 추가 삭제 링크표시
            gridM01.ButtonLinkVisible = false;
            gridM01.ButtonUnlinkVisible = false;
            gridM01.ButtonExportVisible = false;
            gridM01.ButtonAddVisible = false;
            gridM01.ButtonDeleteVisible = true;

            gridM01.MainGrid.EmptyDataTableBinding();

            ((RepositoryItemButtonEdit)this.gridM01.MainGrid.Columns["LOT_INFO"].ColumnEdit).ButtonClick -= LotInfoRequestControl_ButtonClick;
            ((RepositoryItemButtonEdit)this.gridM01.MainGrid.Columns["LOT_INFO"].ColumnEdit).ButtonClick += LotInfoRequestControl_ButtonClick;


            gridM01.MainGrid.ShowFooter = true;
            gridM01.BestFitColumns();
        }

        #endregion

        #region InitCombo
        protected override void InitCombo()
        {
            try
            {
                //품목구분
                lupItemmCls.SetDefault();
                lupItemmCls.SetNullText("선택");
                lupItemmCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1010", GlobalVar.CorpCd);
                if (lupItemmCls.RowCount > 0) lupItemmCls.SelectedIndex = 0;

                //대분류
                lueItem1Cls.SetDefault();
                lueItem1Cls.SetNullText("선택");
                lueItem1Cls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1020", GlobalVar.CorpCd);
                if (lueItem1Cls.RowCount > 0) lueItem1Cls.SelectedIndex = 0;

                //중분류
                lueItem2Cls.SetDefault();
                lueItem2Cls.SetNullText("선택");
                lueItem2Cls.Tag = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1030", GlobalVar.CorpCd);
                lueItem2Cls.DataSource = (lueItem2Cls.Tag as DataTable).Copy();
                if (lueItem2Cls.RowCount > 0) lueItem2Cls.SelectedIndex = 0;

                //소분류
                lupTeamCls.SetDefault();
                lupTeamCls.SetNullText("선택");
                lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1040", GlobalVar.CorpCd);
                if (lupTeamCls.RowCount > 0) lupTeamCls.SelectedIndex = 0;

                //창고
                lueWacd.SetDefault();
                //lueWacd.SetNullText("선택");
                lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m_pd1200, GlobalVar.CorpCd);
                if (lueWacd.RowCount > 0) lueWacd.SelectedIndex = 0;

                //실사담당자
                txtChekEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtChekEmpNo.CodeName });
                //실사부서
                txtChekOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtChekOrgNo.CodeName });
                //사업부 
                lupTeamCls.SetDefault();
                lupTeamCls.SetNullText("선택");
                lupTeamCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1090", GlobalVar.CorpCd);
                if (lupTeamCls.RowCount > 0) lupTeamCls.SelectedIndex = 0;

                //실사일자
                cboChekDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

                //재고년월
                datInvnYm.Init();
                datInvnYm.SetMonthCalendar();
                datInvnYm.EditValue = DateTime.Now.ToString("yyyy-MM");
                datInvnYm.SetEnable(false);

                //창고 Default 설정
                lueWacd.EditValue = "10";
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

        }
        #endregion

        #region
        protected override void DataSave(object arg, SaveCallback callback)
        {
            //그리드 상태 업데이트
            gridM01.MainGrid.MainView.PostEditor();
            gridM01.MainGrid.MainView.UpdateCurrentRow();

            //저장할 데이터 생성
            var selectedRows = gridM01.MainGrid.DataTable.GetStateAddToDataTable().AsEnumerable();

            if (selectedRows.Any())
            {
                //D10과, U10이 혼재할경우가 있으므로, U10이 있는지 확인
                foreach (var row in selectedRows)
                {
                    if (row["R_CRUD"].GetNullToEmpty() == "U10")
                    {
                        if (DataValidate(lc) == false) return;
                    }
                    //if(row["CQTY"].GetType() == typeof(string))
                    //{
                    //    ShowMsgBox("문자는 입력하실 수 없습니다.");
                    //    return;
                    //}
                }
                ShowWait();

                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();
                    //Grid 추가/삭제 구조에서 State(상태값)을 판단하여 I, U, D를 부여하는 DataTable
                    DataTable dtSave = gridM01.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                        .DataTableColumnInputData("V_INVN_YM", datInvnYm.EditValue.GetNullToEmpty())
                        .DataTableColumnInputData("V_CHEK_DT", cboChekDt.EditValue.GetNullToEmpty())
                        .DataTableColumnInputData("V_CHEK_EMP_NO", txtChekEmpNo.EditValue.GetNullToEmpty())
                        .DataTableColumnInputData("V_CHEK_ORG_NO", txtChekOrgNo.EditValue.GetNullToEmpty());
                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PD710320L10_A10 = dtSave;

                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                        if (errorMessages.Count == 0)
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                            callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
                        }
                        else
                        {
                            ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                        }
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
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                    CloseWait();
                }
            }
            else
            {
                ShowMsgBox("변경된 내용이 없습니다.");
            }
        }
        #endregion


        #region DataLoad
        protected override void DataLoad(object param)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_PD710320L10_A10", FuncEx.lcGroupToDataTable(lcGroupSearch)
                                .DataTableColumnInputData("V_INVN_YM", datInvnYm.EditValue.GetNullToEmpty())
                                .DataTableColumnInputData("R_CRUD", "R10")
                             ));

                ReturnData rtn = ProcCallAndBind(gridM01.MainGrid, list);
                if (rtn.success)
                {
                    DataTable dtMst = rtn.data.GetData(0).Copy();
                    dtMst.AcceptChanges();
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dtMst);
                    gridM01.MainGrid.MainView.ExpandAllRows();
                    gridM01.BestFitColumns();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }

        }
        #endregion
        #region //LOT 정보 가져오기//
        private bool ValidateLot(DataTable dt)
        {
            int cnt = 0;

            if (dt.Rows.Count < 1)
            {
                return true;
            }

            foreach (DataRow row in dt.Rows)
            {
                object lotYn = CodeHelp.FindData(CodeHelpTypeEnum.GetPd1000mLot, new List<object> { GlobalVar.CorpCd, row["ITEM_CD"].GetNullToEmpty(), row["ITEM_RV"].GetNullToEmpty() });

                //LOT사용하는 품목일 경우
                if (((DataParam)lotYn).GetValue("LOT_YN").Equals("Y"))
                {
                    //LOT정보가 없으면 FALSE반환
                    if (row["LOT_INFO_1"].GetNullToEmpty() == string.Empty)
                        cnt++;
                }
            }

            if (cnt != 0)
            {
                ShowErrBox("LOT사용 품목은 조정 할 LOT를 선택해주세요");
                return true;
            }
            else
                return false;
        }

        private bool isLot()
        {
            DataTable dt = ((DataView)gridM01.MainGrid.MainGrid.MainView.DataSource).Table;
            DataRow dx = dt.Rows[gridM01.MainGrid.FocusedRowHandle];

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

            //LOT 실사재고 수량 계산 
            decimal j_qty = gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "JQTY").GetDecimalNullToZero(); //장부재고
            decimal c_qty = gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "CQTY").GetDecimalNullToZero(); //실사재고
            object sqty = null;

            sqty = j_qty - c_qty;

            DataParam data = new DataParam();

            data.Add("EDIR_NO", gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "EDIR_NO"));
            data.Add("EDIR_SQ", gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "EDIR_SQ"));
            data.Add("ITEM_CD", gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "ITEM_CD"));
            data.Add("ITEM_RV", gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "ITEM_RV"));
            data.Add("WACD", gridM01.MainGrid.GetValue(gridM01.MainGrid.FocusedRowHandle, "WACD"));
            data.Add("EOUT_QTY", sqty);
            data.Add("R_CRUD", "R10");

            if (j_qty == c_qty)
            {
                ShowErrBox("LOT재고와 실사재고가 같습니다.");
                return;
            }
            else
            {
                PD450150L20 Lotform = new PD450150L20();
                Lotform.SetOpenFormSub(this, false, EditModeEnum.New, data);
                Lotform.ShowDialog();

                if (Lotform.DialogResult == DialogResult.OK)
                {
                    if (Lotform.lotinfo != 0)
                    {
                        gridM01.MainGrid.SetValue(gridM01.MainGrid.FocusedRowHandle, "LOT_INFO", Lotform.lotinfo);
                        gridM01.MainGrid.SetValue(gridM01.MainGrid.FocusedRowHandle, "LOT_INFO_1", Lotform.lotinfo);
                        gridM01.MainGrid.SetValue(gridM01.MainGrid.FocusedRowHandle, "SELECTED_QTY", Lotform.selectedQty);
                        gridM01.MainGrid.Columns["LOT_INFO"].Visible = true;
                        gridM01.MainGrid.Columns["LOT_INFO_1"].Visible = true;
                    }

                }
            }
        }
        #endregion
        // 선택된 ROW 삭제
        private void GridM01_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridM01.MainGrid.FocusedRowHandle < 0)
                return;

            gridM01.MainGrid.MainView.DeleteRow(gridM01.MainGrid.FocusedRowHandle);
        }

        //전표생성
        private void btnEiobCreate_Click(object arg, EventArgs e)
        {
            //전표생성 대상 목록 가져오기
            DataTable gridM10SaveFilter = gridM01.MainGrid.DataTable.AsEnumerable().Where(row => row.Field<String>("CQTY") != "" && row.Field<String>("EIOB_NO") == "").CopyToDataTable();

            //LOT사용 품목의 경우 실사조정 LOT 번호가 선택되었는지 확인 
            if (ValidateLot(gridM10SaveFilter) == false)
            {
                if (MsgBox.Show("전표를 생성하시겠습니까?", "Confirm", MessageBoxButtons.OKCancel) != DialogResult.OK)
                {
                    return;
                }
                //그리드 상태 업데이트
                gridM01.MainGrid.MainView.PostEditor();
                gridM01.MainGrid.MainView.UpdateCurrentRow();

                if (DataValidate(lc) == false) return;

                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();
                    DataTable dtSave = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                             .DataTableColumnInputData("R_CRUD", "P10")
                                             .DataTableColumnInputData("V_INVN_YM", datInvnYm.EditValue.GetNullToEmpty())
                                             .DataTableColumnInputData("V_CHEK_DT", cboChekDt.EditValue.GetNullToEmpty())
                                             .DataTableColumnInputData("V_CHEK_EMP_NO", txtChekEmpNo.EditValue.GetNullToEmpty())
                                             .DataTableColumnInputData("V_CHEK_ORG_NO", txtChekOrgNo.EditValue.GetNullToEmpty());
                    dynamic sendValue = new ExpandoObject();

                    sendValue.USP_PD710320L10_A10 = dtSave;

                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                        if (errorMessages.Count == 0)
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                            DataLoad(null);
                        }
                        else
                        {
                            ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                        }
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
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                    CloseWait();
                }
            }
        }

        //전표삭제
        private void btnEiobDelete_Click(object sender, EventArgs e)
        {
            //Confirm 알럿
            if (MsgBox.Show("전표를 삭제하시겠습니까?", "Confirm", MessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                return;
            }

            //그리드 상태 업데이트
            gridM01.MainGrid.MainView.PostEditor();
            gridM01.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                DataTable dtSave = FuncEx.lcGroupToDataTable(lcGroupSearch)
                        .DataTableColumnInputData("R_CRUD", "P11")
                        .DataTableColumnInputData("V_INVN_YM", datInvnYm.EditValue.GetNullToEmpty())
                        .DataTableColumnInputData("V_CHEK_DT", cboChekDt.EditValue.GetNullToEmpty())
                        .DataTableColumnInputData("V_CHEK_EMP_NO", txtChekEmpNo.EditValue.GetNullToEmpty())
                        .DataTableColumnInputData("V_CHEK_ORG_NO", txtChekOrgNo.EditValue.GetNullToEmpty());
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PD710320L10_A10 = dtSave;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    }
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        #endregion
    }
}