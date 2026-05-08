#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM310110E10
// Description  : 생산실적처리
// Create By    : 2016.12.2 김용남
//
//---------------------------------------------------------------------------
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

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Controls;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.Util.Handler;
using GMINMES.View;
using GMINMES.View.Handler;


#endregion

namespace GMINMES.View.PM
{
    public partial class PM310110E10 : BaseForm
    {
        #region // Constructor ////////////////////////////////////////////////
		
		public PM310110E10()
        {
            InitializeComponent();

			gridMst.RowClick += gridParent_RowClick;
            //gridChild.RowClick += gridChild_RowClick;

            //gridDet.CellValueChanged += gridDet_CellValueChanged;
            chkSelect.Click += chkSelect_Click;
        }
        #endregion

        #region // Events /////////////////////////////////////////////////////

        void gridParent_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (this.NavMenuItemData.IsEdt == false)
				return;

			if (e.RowHandle < 0)
				return;

			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
			{

                string strPdir_No = gridMst.GetValue(e.RowHandle, "PDIR_NO").ToString();
                string strPsq = gridMst.GetValue(e.RowHandle, "PSQ").ToString();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("PDIR_NO", strPdir_No);
                data.Add("PSQ", strPsq);

                DataLoadDet(data);
                gridEx.Clear();
            }
        }
        
		#endregion

        #region // Init ///////////////////////////////////////////////////////
		protected override void InitButtons()
		{
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = true,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Export = true,
                Print = true,
                Preview = true
            });

        }
        protected override void InitControls()
        {
            lcItemTiobOrgNo.Tag = true;
            lcItemTiobEmpNo.Tag = true;

            lcItemSiobOrgNo.Tag = true;
            lcItemSiobEmpNo.Tag = true;
            lcItemItemCd.Tag = true;
            lcItemWacd.Tag = true;

            spnTiobQty.SetEnable(false);
            fteSiobOrgNo.SetEnable(false);
            fteItemCd.SetEnable(false);

            //인계담당자코드, 인계조직코드
            fteTiobEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, fteTiobEmpNo.CodeName });
            fteTiobEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    fteTiobEmpNo.CodeId = param["EMP_NO"].ToString();
                    fteTiobEmpNo.CodeName = param["EMP_NAME"].ToString();
                    fteTiobOrgNo.CodeId = param["ORG_NO"].ToString();
                    fteTiobOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            fteTiobEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                fteTiobEmpNo.CodeId = "";
                fteTiobEmpNo.CodeName = "";
                fteTiobOrgNo.CodeId = "";
                fteTiobOrgNo.CodeName = "";
            };
            fteTiobOrgNo.txtCodeNm.Properties.Buttons.Clear();
            fteTiobOrgNo.txtCodeNm.SetEnable(false);


            //인수담당자코드, 인수조직코드
            fteSiobEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, new List<object> { GlobalVar.CorpCd, fteSiobEmpNo.CodeName });
            fteSiobEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    fteSiobEmpNo.CodeId = param["EMP_NO"].ToString();
                    fteSiobEmpNo.CodeName = param["EMP_NAME"].ToString();
                    fteSiobOrgNo.CodeId = param["ORG_NO"].ToString();
                    fteSiobOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            fteSiobEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                fteSiobEmpNo.CodeId = "";
                fteSiobEmpNo.CodeName = "";
                fteSiobOrgNo.CodeId = "";
                fteSiobOrgNo.CodeName = "";
            };
            fteSiobOrgNo.txtCodeNm.Properties.Buttons.Clear();
            fteSiobOrgNo.txtCodeNm.SetEnable(false);

            //제품코드
            fteItemCd2.SetInit(CodeHelpTypeEnum.GetPd1000m, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, fteItemCd2.CodeName });

            SetFieldNames();

            //txtCodeParentCd.SetEnable(false);

            dttWorkDt.EditFrValue = DateTime.Now.AddDays(-7);
            dttWorkDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

            this.btnAllAdd.Click += btnAllAdd_Click;
            this.btnAdd.Click += btnAdd_Click;
            this.btnAllMinus.Click += btnAllMinus_Click;
            this.btnMinus.Click += btnMinus_Click;

        }
        protected override void InitCombo()
		{
            //창고
            lueWacd.SetDefault();
            //lueWacd.SetNullText("선택");
            lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
            if (lueWacd.RowCount > 0) lueWacd.SelectedIndex = 0;

        }
        protected override void InitGrid()
		{
			#region MST
			gridMst.Init();
            gridMst.AddColumn("CORP_CD", "회사코드", false);
            gridMst.AddColumn("PDIR_NO", "작업지시번호", HorzAlignment.Center);
            gridMst.AddColumn("PSQ", "실적순번", HorzAlignment.Center);
			gridMst.AddColumn("WORK_DT", "작업일자", HorzAlignment.Center);
            gridMst.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
            gridMst.AddColumn("ITEM_CD_NM", "제품명");
            gridMst.AddColumn("PRO_QTY", "생산수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridMst.AddColumn("GOD_QTY", "양품수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridMst.AddColumn("BAD_QTY", "불량수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridMst.AddColumn("SHIF_CLS", "작업조코드", false);
            gridMst.AddColumn("SHIF_CLS_NM", "작업조", HorzAlignment.Center);
            gridMst.AddColumn("WORK_EMP_NO", "작업자코드", false);
            gridMst.AddColumn("WORK_EMP_NO_NM", "작업자");
            gridMst.AddColumn("EQUI_CD", "설비코드", false);
            gridMst.AddColumn("EQUI_CD_NM", "설비");
            gridMst.AddColumn("REMK", "비고");

            gridMst.SetWidth("ITEM_CD", 80);
            gridMst.SetWidth("ITEM_CD_NM", 110);
            gridMst.SetWidth("PRO_QTY", 70);
            gridMst.SetWidth("GOD_QTY", 70);
            gridMst.SetWidth("BAD_QTY", 70);

            gridMst.ShowFooter = true;
            gridMst.EmptyDataTableBinding();
            gridMst.BestFitColumns();

            gridMst.Columns["PDIR_NO"].Fixed = FixedStyle.Left;
            gridMst.Columns["PSQ"].Fixed = FixedStyle.Left;
            #endregion

            #region DET
            gridDet.Init();
            gridDet.AddColumn("CHK", "선택");
            gridDet.AddColumn("CORP_CD", "회사코드", false);
            gridDet.AddColumn("PDIR_NO", "작업지시번호", false);
            gridDet.AddColumn("PSQ", "실적순번", HorzAlignment.Center);
            gridDet.AddColumn("SSQ", "관리번호", HorzAlignment.Center);
            gridDet.AddColumn("ESERI_NO", "제품시리얼");
            gridDet.AddColumn("ESERI_QTY", "제품시리얼수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);
            gridDet.AddColumn("WORK_DT", "작업일자", HorzAlignment.Center);
            gridDet.AddColumn("WORK_EMP_NO", "작업자", false);
            gridDet.AddColumn("WORK_EMP_NO_NM", "작업자");
            gridDet.AddColumn("WORK_TM", "작업일시", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd hh:mm");
            gridDet.AddColumn("REMK", "비고");

            gridDet.SetRepositoryItemCheckEdit("CHK");
            gridDet.SetEditable("CHK");

            gridDet.SetWidth("PSQ", 40);

            gridDet.ShowFooter = true;
            gridDet.EmptyDataTableBinding();
            gridDet.BestFitColumns();

            gridDet.Columns["CHK"].Fixed = FixedStyle.Left;
            gridDet.Columns["PSQ"].Fixed = FixedStyle.Left;
            gridDet.Columns["SSQ"].Fixed = FixedStyle.Left;
            #endregion


            #region SAVE
            gridEx.Init();
            gridEx.AddColumn("CHK", "선택");
            gridEx.AddColumn("CORP_CD", "회사코드", false);
            gridEx.AddColumn("TIOB_NO", "이동전표번호", false);
            gridEx.AddColumn("TSQ", "완료순번", false);
            gridEx.AddColumn("ITEM_CD", "제품코드", false);
            gridEx.AddColumn("ITEM_CD_NM", "제품명",false);
            gridEx.AddColumn("ESERI_NO", "제품시리얼");
            gridEx.AddColumn("SCAN_DT", "스캔일자", false);
            gridEx.AddColumn("SCAN_TM", "스캔일시", false);
            gridEx.AddColumn("EIOB_NO", "수불전표번호", false);
            gridEx.AddColumn("EIOB_SQ", "수불전표순번", false);
            gridEx.AddColumn("EIOB_QS", "수불전표항번", false);
            
            gridEx.AddColumn("REMK", "비고");
            gridEx.AddColumn("DEL_YN", "삭제여부", false);
            gridEx.AddColumn("DEL_YN_NM", "삭제여부", false);
            
            gridEx.AddColumn("DATA_REGDT", "등록수정일", false);
            gridEx.AddColumn("DATA_REGNT", "등록수정자", false);
            gridEx.AddColumn("DATA_REGNT_NM", "등록수정자", false);
            //gridEx.ShowFooter = true;
            gridEx.SetRepositoryItemCheckEdit("CHK");

            //gridEx.SetWidth("CHK", 20);
            gridEx.SetWidth("ITEM_CD", 80);
            gridEx.SetWidth("ITEM_CD_NM", 110);
            gridEx.SetWidth("ESERI_NO", 150);

            gridEx.SetEditable("CHK");

            gridEx.EmptyDataTableBinding();
            gridEx.BestFitColumns();
            #endregion

        }
        #endregion

        protected override void DataLoad(object param)
		{
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                           .DataTableColumnInputData("R_CRUD", "");


                sendValue.USP_PM310110E10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {

                    gridMst.DataSource = res.GetData(0);
                    gridMst.BestFitColumns();
                    int rowHandle = gridMst.FocusedRowHandle;

                    //gridChild.DataSource = null;
                    if (rowHandle > -1)
                    {
                        gridMst.FocusedRowHandle = rowHandle;

                        string strPdir_No = gridMst.GetValue(0, "PDIR_NO").ToString();
                        string strPsq = gridMst.GetValue(0, "PSQ").ToString();

                        DataParam data = new DataParam();
                        data.Add("CORP_CD", GlobalVar.CorpCd);
                        data.Add("PDIR_NO", strPdir_No);
                        data.Add("PSQ", strPsq);

                        DataLoadDet(data);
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }

        private void DataLoadDet(object data)
        {
            ShowWait();
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "");


                sendValue.USP_PM310110E10_R20 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridDet.DataSource = res.GetData(0);

                    gridDet.BestFitColumns();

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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }

        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            ShowWait();
            //그리드 상태 업데이트
            gridEx.MainGrid.MainView.PostEditor();
            gridEx.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidateEditPrdtGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {

                string strState = "I10";
                if (this.EditMode == EditModeEnum.Modify)
                {
                    strState = "U10";
                }

                req = new DataRequest();

                DataTable dtMst = FuncEx.lcGroupToDataTable(lcGroupSaveSearch)
                                        .DataTableColumnInputData("R_CRUD", strState)
                                        .DataTableColumnInputData("V_DEL_YN", "N")
                                        .DataTableColumnInputData("V_TSMT_YN", "N");


                DataTable dtDet = gridEx.DataTable.GetStateAddToDataTable().SetParaRename();
                
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM310110E10_A10 = new object[] { dtMst, "V_TIOB_NO" };
                sendValue.USP_PM310110E10_A20 = dtDet;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

                        gridEx.Clear();
                        callback(arg, res.GetReturnValue());
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }
        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            /*
            if (txtCodeParentCd.EditValue == null)
                return;

            string msg = txtCodeParentCd.Text + " 코드를 삭제 하시겠습니다?. \r\n 삭제시 복구 불가합니다";

            if (DialogResult.Cancel == MessageBox.Show(msg, "확인", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
            {
                return;
            }
            */
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtVendMst = FuncEx.lcGroupToDataTable(lcGroupSaveSearch).DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                             .DataTableColumnInputData("V_CD_CLS", "CD00")
                                             .DataTableColumnInputData("V_ROWSTATE", "DELETE")
                                             .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo);

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD210110E10_A10 = dtVendMst;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        MessageBox.Show("정상처리되었습니다");
                        //txtVendNo.EditValue = res.GetReturnValue();
                        DataLoad(null); 
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }

        protected override void DataInit()
        {


            fteTiobOrgNo.CodeId = GlobalVar.OrgNo;
            fteTiobOrgNo.CodeName = GlobalVar.OrgNm;

            fteTiobEmpNo.CodeId = GlobalVar.EmpNo;
            fteTiobEmpNo.CodeName = GlobalVar.EmpNm;


            lcItemSiobOrgNo.Tag = true;
            lcItemSiobEmpNo.Tag = true;

            lcItemWacd.Tag = true;

            dttWorkDt.EditFrValue = DateTime.Now.AddDays(-7);
            dttWorkDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

            txtTiobNo.SetEnable(false);
            this.EditMode = Enums.EditModeEnum.New;

            dttWorkDt.Focus();
            
        }

        private void AddNewRow()
        {
            
            gridEx.MainGrid.MainView.PostEditor();
            gridEx.MainView.AddNewRow();
            gridEx.MainGrid.MainView.Focus();
            gridEx.MainGrid.MainView.UpdateCurrentRow();
            gridEx.BestFitColumns();

        }

        #region // DataValidate ///////////////////////////////////////////////
        private bool DataValidateEditPrdtGrid()
        {
            try
            {
                /*
                if (txtCodeParentCd.EditValue.ToString().Length < 2)
                {
                    MsgBox.Show("그룹코드는 2글자 이상 입력하세요.");
                    txtCodeParentCd.Focus();
                    return false;
                }

                if (gridChild.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < gridChild.MainGrid.MainView.DataRowCount; i++)
                    {
                        string strCD = gridChild.MainGrid.GetValue(i, "CD").ToString();
                        string strCD_NM = gridChild.MainGrid.GetValue(i, "CD_NM").ToString();

                        if (strCD == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 코드를 입력하세요: ", i + 1));
                            return false;
                        }

                        if (strCD_NM == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 코드명을 입력하세요.: ", i + 1));
                            return false;
                        }

                    }
                }
                */
                return true;
            }
            catch
            {

                return false;
            }
        }
        #endregion

        private void PM310110E10_Load(object sender, EventArgs e)
        {

        }

        private void btnAllAdd_Click(object sender, EventArgs e)
        {
            int maxRow1 = gridDet.MainGrid.MainView.RowCount;

            for (int i = 0; i < maxRow1; i++)
            {
                gridDet.SetValue(i, "CHK", "Y");
            }

            fnProcAdd();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            fnProcAdd();

        }

        private void fnProcAdd()
        {
            int maxRow1 = gridDet.MainGrid.MainView.RowCount;
            int maxRow2 = gridEx.MainGrid.MainView.RowCount;
            string chkSN = "";
            int rowHandle = gridMst.FocusedRowHandle;

            string strPDIR_NO = gridMst.GetValue(rowHandle, "PDIR_NO").GetNullToEmpty();
            string strPSQ = gridMst.GetValue(rowHandle, "PSQ").GetNullToEmpty();
            string strWORK_DT = gridMst.GetValue(rowHandle, "WORK_DT").GetNullToEmpty();
            string strITEM_CD = gridMst.GetValue(rowHandle, "ITEM_CD").GetNullToEmpty();
            string strITEM_CD_NM = gridMst.GetValue(rowHandle, "ITEM_CD_NM").GetNullToEmpty();

            fteItemCd.CodeId = strITEM_CD;
            fteItemCd.CodeName = strITEM_CD_NM;

            for (int i = 0; i < maxRow1; i++)
            {
                string chk = gridDet.GetValue(i, "CHK").GetNullToEmpty();

                if (chk == "Y")
                {
                    string strSSQ = gridDet.GetValue(i, "SSQ").ToString();
                    string strESERI_NO = gridDet.GetValue(i, "ESERI_NO").ToString();
                    string strESERI_QTY = gridDet.GetValue(i, "ESERI_QTY").ToString();
                    string strWORK_EMP_NO = gridDet.GetValue(i, "WORK_EMP_NO").ToString();
                    string strWORK_TM = gridDet.GetValue(i, "WORK_TM").ToString();

                    for (int j = 0; j < maxRow2; j++)
                    {
                        string strESERI_NO_NEW = gridEx.GetValue(j, "ESERI_NO").ToString();

                        if (strESERI_NO == strESERI_NO_NEW)
                        {
                            chkSN = "Y";
                            break;
                        }
                    }

                    if (chkSN != "Y")
                    {
                        AddNewRow();
                        int rowHandle2 = gridEx.MainGrid.MainView.RowCount - 1;

                        gridEx.SetValue(rowHandle2, "CORP_CD", GlobalVar.CorpCd);
                        gridEx.SetValue(rowHandle2, "TIOB_NO", "");
                        gridEx.SetValue(rowHandle2, "TSQ", "");
                        gridEx.SetValue(rowHandle2, "ITEM_CD", strITEM_CD);
                        gridEx.SetValue(rowHandle2, "ITEM_CD_NM", strITEM_CD_NM);
                        gridEx.SetValue(rowHandle2, "ESERI_NO", strESERI_NO);
                        gridEx.SetValue(rowHandle2, "SCAN_DT", "");
                        gridEx.SetValue(rowHandle2, "SCAN_TM", "");
                        gridEx.SetValue(rowHandle2, "EIOB_NO", "");
                        gridEx.SetValue(rowHandle2, "EIOB_SQ", "");
                        gridEx.SetValue(rowHandle2, "EIOB_QS", "");
                        gridEx.SetValue(rowHandle2, "DEL_YN", "N");

                    }

                    gridDet.SetValue(i, "CHK", "N");
                }

            }

            spnTiobQty.EditValue = gridEx.MainGrid.MainView.RowCount;
        }

        private void btnAllMinus_Click(object sender, EventArgs e)
        {
            gridEx.Clear();

            spnTiobQty.EditValue = gridEx.MainGrid.MainView.RowCount;
        }
        private void btnMinus_Click(object sender, EventArgs e)
        {
            int maxRow1 = gridEx.MainGrid.MainView.RowCount;

            for (int i = 0; i < maxRow1; i++)
            {
                string chk = gridEx.GetValue(i, "CHK").GetNullToEmpty();

                if (chk == "Y")
                {
                    gridEx.MainGrid.MainView.PostEditor();
                    gridEx.MainView.DeleteRow(i);
                    gridEx.MainGrid.MainView.Focus();
                    gridEx.MainGrid.MainView.UpdateCurrentRow();
                    i = i - 1;
                }

            }

            spnTiobQty.EditValue = gridEx.MainGrid.MainView.RowCount;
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

            for (int i = 0; i < gridDet.RecordCount; i++)
            {
                gridDet.SetValue(i, "CHK", CHK);
            }

        }


    }
}