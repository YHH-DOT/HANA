#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CD210110L10
// Description  : 공통코드등록
// Create By    : 2017.10.31 김용남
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

namespace GMINMES.View.CD
{
    public partial class CD210110L10 : BaseForm
    {
        #region // Constructor ////////////////////////////////////////////////
		
		public CD210110L10()
        {
            InitializeComponent();

			gridM01.MainGrid.RowClick += gridParent_RowClick;
			btnParentRefresh.Click += btnParentRefresh_Click;
            gridM10.ActAddClicked += gridChild_ActAddClicked;
            gridM10.ActDeleteClicked += gridChild_ActDeleteClicked;
            btnDelete.Click += btnDelete_Click;
        }
        #endregion

        void gridChild_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            try
            {
                if (e.RowHandle < 0)
                    return;

                gridM10.MainGrid.MainView.PostEditor();

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }


        #region // Events /////////////////////////////////////////////////////

        void gridParent_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (this.NavMenuItemData.IsEdt == false)
				return;

			if (e.RowHandle < 0)
				return;

			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 1)
			{
				SetChildData();
			}
		}
   
        void btnParentRefresh_Click(object sender, EventArgs e)
		{
			ParentDataRefresh();
		}
        
		#endregion

        #region // Init ///////////////////////////////////////////////////////
		protected override void InitButtons()
		{
		    SetToolbarButtons(new Models.ToolbarButtons()
		    {
		        New = true,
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
            lcItemCodeParentCd2.Tag = true;
            lcItemCodeParentNm.Tag = true;


            SetFieldNames();

			txtCodeParentCd.SetEnable(false);
        }
		protected override void InitCombo()
		{
		}
		protected override void InitGrid()
		{
			#region 그룹코드
			gridM01.MainGrid.Init();
            gridM01.MainGrid.AddColumn("CORP_CD", "회사코드", false);
            gridM01.MainGrid.AddColumn("CD_CLS", "코드분류", false);
            gridM01.MainGrid.AddColumn("CD", "코드명칭");
			gridM01.MainGrid.AddColumn("CD_NM", "코드명칭");
            gridM01.MainGrid.AddColumn("CD_DS", "코드설명");
            gridM01.MainGrid.AddColumn("EFF_ENDT", "유효종료일자");
			gridM01.MainGrid.BestFitColumns();
            #endregion

            #region 상세코드
            gridM10.ButtonLinkVisible = false;
            gridM10.ButtonUnlinkVisible = false;
            gridM10.ButtonExportVisible = false;
            gridM10.ButtonDeleteVisible = true;

            gridM10.MainGrid.Init();
            gridM10.MainGrid.ShowFooter = true;
            gridM10.MainGrid.AddColumn("CORP_CD", "회사코드", false);
            gridM10.MainGrid.AddColumn("CD_CLS", "코드분류", false);
            gridM10.MainGrid.AddColumn("CD", "공통코드");
			gridM10.MainGrid.AddColumn("CD_NM", "코드명칭");
			gridM10.MainGrid.AddColumn("CD_DS", "코드설명");
			gridM10.MainGrid.AddColumn("CD_V1", "값1");
			gridM10.MainGrid.AddColumn("CD_V2", "값2");
            gridM10.MainGrid.AddColumn("CD_V3", "값3");
            gridM10.MainGrid.AddColumn("CD_V4", "값4");
            gridM10.MainGrid.AddColumn("CD_V5", "값5");
            gridM10.MainGrid.AddColumn("CD_V6", "값6");
            gridM10.MainGrid.AddColumn("CD_V7", "값7");
            gridM10.MainGrid.AddColumn("CD_V8", "값8");
            gridM10.MainGrid.AddColumn("CD_V9", "값9");
            gridM10.MainGrid.AddColumn("DSP_SEQ", "표시순서", HorzAlignment.Far, FormatType.Numeric, "n0");
			gridM10.MainGrid.AddColumn("EFF_ENDT", "유효종료일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            gridM10.MainGrid.AddColumn("YN", "YN", false);

            gridM10.MainGrid.MainView.SetRepositoryItemDateEdit("EFF_ENDT", "d");
            gridM10.MainGrid.SetRepositoryItemSpinEdit("DSP_SEQ", "n0", null, true);

            gridM10.MainGrid.SetWidth("CD_NM", 150);
            gridM10.MainGrid.SetWidth("CD_DS", 150);
            gridM01.MainGrid.SetWidth("CD_DS", 50);

            gridM10.MainGrid.SetEditable(new List<string>
                {
                    "CD", "CD_NM", "CD_DS", "CD_V1", "CD_V2", "CD_V3", "CD_V4", "CD_V5", "CD_V6", "CD_V7", "CD_V8", "CD_V9", "DSP_SEQ", "EFF_ENDT"
                });

            //필수항목
            gridM10.MainGrid.MainView.Columns["CD"].Tag = true;
            gridM10.MainGrid.MainView.Columns["CD_NM"].Tag = true;
            gridM10.MainGrid.MainView.Columns["EFF_ENDT"].Tag = true;

            gridM10.MainGrid.EmptyDataTableBinding();
            gridM10.MainGrid.BestFitColumns();
            #endregion
        }
        #endregion

        protected override void DataLoad(object param)
		{
			ParentDataRefresh();
		}

        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            ShowWait();
            //그리드 상태 업데이트
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidateEditPrdtGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtVendMst = FuncEx.lcGroupToDataTable(lcGroupChildSearch).DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                             .DataTableColumnInputData("V_CD_CLS", txtCodeParentCd.Text.Substring(0,2) + "00")
                                             .DataTableColumnInputData("V_CD", txtCodeParentCd.Text)
                                             .DataTableColumnInputData("V_CD_NM", txtCodeParentNm.Text)
                                             //그룹코드설명 추가
                                             .DataTableColumnInputData("V_CD_DS", txtParentCdDs.EditValue.GetNullToEmpty())
                                             .DataTableColumnInputData("V_ROWSTATE", "INSERT")
                                             .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo);
                DataTable dtVendDet = gridM10.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
                
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD210110E10_A10 = new object[] { dtVendMst, "NEW_CD" };
                sendValue.USP_CD210110E10_A20 = dtVendDet;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, res.GetReturnValue());
                        string cdcls = res.GetReturnValue() as string;

                        for (int i = 0; i < gridM01.MainGrid.RecordCount; i++)
                        {
                            if (cdcls == gridM01.MainGrid.GetValueToString(i, "CD"))
                            {
                                gridM01.MainGrid.Focus();
                                gridM01.MainGrid.FocusedRowHandle = i;
                                break;
                            }
                        }
                        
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
            if (txtCodeParentCd.EditValue == null)
                return;

            string msg = txtCodeParentCd.Text + " 코드를 삭제 하시겠습니다?. \r\n 삭제시 복구 불가합니다";

            if (DialogResult.Cancel == MessageBox.Show(msg, "확인", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation))
            {
                return;
            }

            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtVendMst = FuncEx.lcGroupToDataTable(lcGroupChildSearch).DataTableColumnInputData("V_CORP_CD", GlobalVar.CorpCd)
                                             .DataTableColumnInputData("V_CD_CLS", txtCodeParentCd.Text.Substring(0, 2) + "00")
                                             .DataTableColumnInputData("V_CD", txtCodeParentCd.Text)
                                             .DataTableColumnInputData("V_CD_NM", txtCodeParentNm.Text)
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
            txtCodeParentCd.EditValue = "";  
            txtCodeParentNm.EditValue = "";
            txtParentCdDs.EditValue = "";

            gridM10.DataSource = null;
            gridM10.MainGrid.EmptyDataTableBinding();

            txtCodeParentCd.SetEnable(true);
            txtCodeParentCd.Focus();
        }

        #region // Code Group Handling ////////////////////////////////////////

        private void ParentDataRefresh()
		{
			ShowWait();

			DataRequest req = null;
			DataResult res = null;

			try
			{
				req = new DataRequest();
				dynamic sendValue = new ExpandoObject();
                DataTable dtParams = (new DataParam() {
                                        { "R_CORP_CD", GlobalVar.CorpCd }
                                       ,{ "V_CODE", txtCode.Text}
                                       ,{ "V_NAME", txtName.Text }
                                    }).GetDictionaryToDataTable();

                sendValue.USP_CD210110L10_R10 = dtParams;
				req.ProcParam.sendValue = sendValue;
				res = ServerProcRequest(req);
				if (!res.IsError)
				{

					gridM01.DataSource = res.GetData(0);
					gridM01.BestFitColumns();
					SetRecords(gridM01.MainGrid.RecordCount);
                    int rowHandle = gridM01.MainGrid.FocusedRowHandle;

                    gridM10.DataSource = null;
					if (rowHandle > -1)
					{
						gridM01.MainGrid.FocusedRowHandle = rowHandle;
						SetChildData();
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
		#endregion

		#region // Code Child Handling ////////////////////////////////////////
		private void SetChildData()
		{
			try
			{
				int rowHandle = gridM01.MainGrid.FocusedRowHandle;

				//상세조회
				txtCodeParentCd.EditValue = gridM01.MainGrid.GetValue(rowHandle, "CD");
				txtCodeParentNm.EditValue = gridM01.MainGrid.GetValue(rowHandle, "CD_NM");
                //조회 시 코드설명값 넣어줌
                txtParentCdDs.EditValue = gridM01.MainGrid.GetValue(rowHandle, "CD_DS");
                ChildDataRefresh();
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		private void ChildDataRefresh()
		{
			ShowWait();
			DataRequest req = null;
			DataResult res = null;

			try
			{
				req = new DataRequest();

				if (txtCodeParentCd.EditValue==null)
					return;

                txtCodeParentCd.SetEnable(false);

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                DataTable dtParams = (new DataParam() {
                                        { "R_CORP_CD", GlobalVar.CorpCd }
                                       ,{ "V_CD_CLS", txtCodeParentCd.Text}
                                    }).GetDictionaryToDataTable();

                sendValue.USP_CD210110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
				res = ServerProcRequest(req);

                if (!res.IsError)
				{
                    DataTable dt = new DataTable();

                    gridM10.MainGrid.DataSource = res.GetData(0).GetDataTableColumnConvert("EFF_ENDT", typeof(DateTime));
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

        void gridChild_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (txtCodeParentCd.Text == "")
            {
                ShowMsgBox("검색어를 입력하여 주십시오.");
                return;
            }
            AddNewRow();

        }
        void gridChild_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridM10.MainGrid.FocusedRowHandle < 0)
                return;

            gridM10.MainGrid.MainView.DeleteRow(gridM10.MainGrid.FocusedRowHandle);

        }

        private void AddNewRow()
        {
            
            gridM10.MainGrid.MainView.PostEditor();
            gridM10.MainGrid.MainView.AddNewRow();
            gridM10.MainGrid.MainView.Focus();
            gridM10.MainGrid.MainView.UpdateCurrentRow();
            gridM10.MainGrid.MainView.FocusedRowHandle = gridM10.MainGrid.MainView.RowCount - 1;

            int rowHandle = gridM10.MainGrid.FocusedRowHandle;
            gridM10.MainGrid.MainView.SetRowCellValue(rowHandle, "DSP_SEQ", "0");
            gridM10.MainGrid.MainView.SetRowCellValue(rowHandle, "EFF_ENDT", "9999-12-31");
        }


        #endregion

        #region // DataValidate ///////////////////////////////////////////////
        private bool DataValidateEditPrdtGrid()
        {
            try
            {
                if (txtCodeParentCd.EditValue.ToString().Length < 2)
                {
                    MsgBox.Show("그룹코드는 2글자 이상 입력하세요.");
                    txtCodeParentCd.Focus();
                    return false;
                }

                if (gridM10.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < gridM10.MainGrid.MainView.DataRowCount; i++)
                    {
                        string strCD = gridM10.MainGrid.GetValue(i, "CD").ToString();
                        string strCD_NM = gridM10.MainGrid.GetValue(i, "CD_NM").ToString();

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

                        gridM10.MainGrid.SetValue(i, "CORP_CD", GlobalVar.CorpCd);
                        gridM10.MainGrid.SetValue(i, "CD_CLS", txtCodeParentCd.Text);
                        gridM10.MainGrid.SetValue(i, "DATA_REGNT", GlobalVar.EmpNo);
                    }
                }

                return true;
            }
            catch
            {

                return false;
            }
        }
        #endregion

        void ColumnEdit_EditValueChanged(object sender, EventArgs e)
        {
            gridM10.MainGrid.PostEditor();
        }

    }
}