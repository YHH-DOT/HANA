#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PM310150E10
// Description  : 설비리스트
// Create By    : 2016.11.03 김 용 남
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

namespace GMINMES.View.PM
{
    public partial class PM310150E10 : BaseForm
    {
		private int mFocusedRow = -1;

        #region Constructor
		public PM310150E10()
        {
            InitializeComponent();

			gridMst.RowClick += gridList_RowClick;
            chkSelect.Click += chkSelect_Click;
            btnConfirm.Click += btnConfirm_Click;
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

                fteTiobOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, fteTiobOrgNo.CodeName });
                fteTiobEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, fteTiobEmpNo.CodeName });

                fteSiobOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, fteSiobOrgNo.CodeName });
                fteSiobEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, fteSiobEmpNo.CodeName });


                //창고
                lueWacd.SetDefault();
                lueWacd.SetNullText("ALL");
                lueWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
                if (lueWacd.RowCount > 0) lueWacd.SelectedIndex = 0;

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
			try
            {

                gridMst.Init();
                gridMst.AddColumn("CHK", "선택", HorzAlignment.Center);
                gridMst.AddColumn("CORP_CD","회사코드", false);
                gridMst.AddColumn("TSMT_YN", "인수여부", false);
                gridMst.AddColumn("TSMT_YN_NM", "인수여부", HorzAlignment.Center);
                gridMst.AddColumn("TIOB_NO", "이동전표번호", HorzAlignment.Center);
				gridMst.AddColumn("TIOB_ORG_NO", "인계부서", false);
				gridMst.AddColumn("TIOB_ORG_NO_NM", "인계부서" );
				gridMst.AddColumn("TIOB_EMP_NO", "인계자", false);
				gridMst.AddColumn("TIOB_EMP_NO_NM", "인계자");

                gridMst.AddColumn("SIOB_ORG_NO", "인수부서", false);
                gridMst.AddColumn("SIOB_ORG_NO_NM", "인수부서");
                gridMst.AddColumn("SIOB_EMP_NO", "인수자", false);
                gridMst.AddColumn("SIOB_EMP_NO_NM", "인수자");

                gridMst.AddColumn("WACD", "창고", false);
                gridMst.AddColumn("WACD_NM", "창고", HorzAlignment.Center);
                gridMst.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                gridMst.AddColumn("ITEM_CD_NM", "제품명");
                gridMst.AddColumn("TIOB_QTY", "전달수량", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Sum);

                gridMst.AddColumn("EIOB_NO", "제품전표번호", HorzAlignment.Center);
                gridMst.AddColumn("EIOB_SQ", "제품전표순번", HorzAlignment.Center);


                gridMst.AddColumn("REMK", "비고");
                gridMst.AddColumn("DEL_YN", "삭제구분", false);
                gridMst.AddColumn("DEL_YN_NM", "삭제구분", false );

                gridMst.SetRepositoryItemCheckEdit("CHK");

                gridMst.SetEditable("CHK");

                gridMst.EmptyDataTableBinding();
                gridMst.BestFitColumns();

                gridDet.Init();
                gridDet.AddColumn("CORP_CD", "회사코드", false);
                gridDet.AddColumn("TIOB_NO", "이동전표번호", false);
                gridDet.AddColumn("TSQ", "완료순번", HorzAlignment.Center);
                gridDet.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                gridDet.AddColumn("ITEM_CD_NM", "제품명");
                gridDet.AddColumn("ESERI_NO", "제품시리얼");
                gridDet.AddColumn("SCAN_DT", "스캔일자", false );
                gridDet.AddColumn("SCAN_TM", "스캔일시", HorzAlignment.Center);

                gridDet.AddColumn("EIOB_NO", "수불전표번호", HorzAlignment.Center);
                gridDet.AddColumn("EIOB_SQ", "수불전표순번", HorzAlignment.Center);
                gridDet.AddColumn("EIOB_AQ", "수불전표항번", HorzAlignment.Center);

                gridDet.AddColumn("REMK", "비고");
                gridDet.AddColumn("DEL_YN", "삭제구분", false);
                gridDet.AddColumn("DEL_YN_NM", "삭제구분", false);

                gridDet.SetWidth("ITEM_CD", 80);
                gridDet.SetWidth("ITEM_CD_NM", 120);
                gridDet.SetWidth("ESERI_NO", 100);

                gridDet.ShowFooter = true;
                gridDet.EmptyDataTableBinding();
                gridDet.BestFitColumns();

            }
            catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }
        #endregion

        protected override void DataInit()
        {

            fteSiobOrgNo.CodeId = GlobalVar.OrgNo;
            fteSiobOrgNo.CodeName = GlobalVar.OrgNm;

            fteSiobEmpNo.CodeId = GlobalVar.EmpNo;
            fteSiobEmpNo.CodeName = GlobalVar.EmpNm;
            rdoTsmtYn.EditValue = "N";

        }

        //---------------------------------------------------------------------
        // 이벤트 핸들링
        //---------------------------------------------------------------------

        void gridList_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;

			this.mFocusedRow = e.RowHandle;

            DataParam data = new DataParam();
            data.Add("CORP_CD", GlobalVar.CorpCd);
            data.Add("TIOB_NO", gridMst.GetValue(e.RowHandle, "TIOB_NO"));

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
                ShowEdit(data);   //신규,수정
			}
            else if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
            {
                DataLoad_Detail(data);    //디테일 조회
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
                /*
                PM310110E10 form = new PM310110E10();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
                */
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
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
                                           .DataTableColumnInputData("R_CRUD", "");


                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM310150E10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    gridMst.DataSource = res.GetData(0);

                    gridMst.MainView.ExpandAllGroups();
                    gridMst.BestFitColumns();

                    string strTiob_No = "";

                    if (gridMst.RecordCount > 0)
                    {
                        
                        gridMst.MainGrid.MainView.Focus();
                        gridMst.FocusedRowHandle = 0;

                        strTiob_No = gridMst.GetValue(0, "TIOB_NO").ToString();
                    }

                    DataParam data = new DataParam();
                    data.Add("CORP_CD", GlobalVar.CorpCd);
                    data.Add("TIOB_NO", strTiob_No);
                    DataLoad_Detail(data);    //디테일 조회;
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

        #region DataLoad_Detail
        private void DataLoad_Detail(object data)
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "");

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_PM310150E10_R20 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dt = new DataTable();
                    dt = res.GetData(0);

                    gridDet.DataSource = res.GetData(0);

                    //gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    //gridList.TotalRecords = Convert.ToInt32(res.GetData(1).Rows[0][0]);
                    //gridList.SetPaging();
                    //gridEx.MainView.ExpandAllGroups();
                    gridDet.BestFitColumns();
                    //SetRecords(gridList.RecordCount);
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
        void chkSelect_Click(object sender, EventArgs e)
        {
            string CHK = "Y";
            chkSelect.Text = "전체해제";

            if (chkSelect.EditValue.GetNullToEmpty() == "Y")
            {
                CHK = "N";
                chkSelect.Text = "전체선택";
            }

            for (int i = 0; i < gridMst.RecordCount; i++)
            {
                gridMst.SetValue(i, "CHK", CHK);
            }

        }

        void btnConfirm_Click(object sender, EventArgs e)
        {
            ShowWait();
            //그리드 상태 업데이트
            gridMst.MainGrid.MainView.PostEditor();
            gridMst.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidateEditPrdtGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {

                string strState = "U10";

                req = new DataRequest();

                DataTable dtMst = gridMst.DataTable.GetStateAddToDataTable().SetParaRename()
                                         .DataTableColumnInputData("R_CRUD", strState)
                                         .DataTableColumnInputData("V_TSMT_YN", "Y");

                dynamic sendValue = new ExpandoObject();

                sendValue.USP_PM310150E10_A20 = dtMst;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.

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


        #region // DataValidate ///////////////////////////////////////////////
        private bool DataValidateEditPrdtGrid()
        {
            try
            {
                if(rdoTsmtYn.EditValue.ToString() == "N")
                {
                    return true;
                }
                else
                {
                    MsgBox.Show("이미 인수처리된 제품입니다.");
                    return false;
                }
            }
            catch
            {

                return false;
            }
        }
        #endregion


    }
}