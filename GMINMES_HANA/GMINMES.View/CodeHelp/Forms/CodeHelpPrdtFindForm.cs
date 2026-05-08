#region DocumentInfomation
/*
 * File			: CodeHelpGridForm
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 코드헬프 그리드구조 폼
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Data;

using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;

using GMINMES.Models;
using GMINMES.Util.Handler;
using GMINMES.View.Bases;
using GMINMES.View.Handler;
using DevExpress.Utils;

namespace GMINMES.View
{
    public partial class CodeHelpPrdtFindForm : BaseFindForm
    {
		#region Variables
		private bool mIsLoaded = false;
		private object mFindType = null;
		private object mDwgpCd = null;
		private object mWhCd = null;
		private object mCustCd = null;
		private object mPurTp = null;
		private object mInvTp = null;
		private object mConTp = null;
		#endregion

		#region Constructor
		public CodeHelpPrdtFindForm()
        {
            InitializeComponent();

			gridList.RowClick += gridEx_RowClick;
			gridList.MainView.KeyDown += gridList_KeyDown;
			gridList.PagingChanged += gridList_PagingChanged;
			txtFindText.ButtonClick += txtFindText_ButtonClick;
			txtFindText.KeyDown += txtFindText_KeyDown;
        }

		void gridList_PagingChanged(object sender, EventArgs e)
		{
			if (!this.IsLoaded)
				return;

			DoSearch();
		}
		
        #endregion

		#region Properties
		public bool IsLoaded
		{
			get { return this.mIsLoaded; }
			set { this.mIsLoaded = value; }
		}

		#endregion

		#region Init

		private void InitControls()
		{
			lcGroupSearch.BeginUpdate();

			lcItemFindText.Text = DomainResourceHandler.GetFieldName("FIND_TEXT") + ":";
			lcItemFindText.AppearanceItemCaption.Options.UseTextOptions = true;
			lcItemFindText.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

			//lcItemUseYn.Text = DomainResourceHandler.GetFieldName("USE_YN") + ":";
			//lcItemUseYn.AppearanceItemCaption.Options.UseTextOptions = true;
			//lcItemUseYn.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

			lcGroupSearch.EndUpdate();
		}
		private void InitGrid()
		{
			gridList.Init();
			gridList.ShowPaging = true;
			gridList.SetPageSize(50);

			gridList.AddColumn("ROW_NO");
			gridList.AddColumn("INV_LONG_YN", HorzAlignment.Center);
			gridList.AddColumn("PRDT_CD");
			gridList.AddColumn("PRDT_NM");
			gridList.AddColumn("STD_PRICE", HorzAlignment.Far,  FormatType.Numeric, "n0");
			gridList.AddColumn("MIN_PRICE", HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("INV_CURR_QTY", HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("INV_LOCK_QTY", HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("INV_UCAN_QTY", HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("PRDT_PM_EMP_NO", false);
			gridList.AddColumn("PRDT_PM_EMP_NM", HorzAlignment.Center);
			gridList.AddColumn("PRDT_MODEL_NM");
			gridList.AddColumn("PRDT_CUST_CD");
			gridList.AddColumn("PRDT_CUST_NM");
			gridList.AddColumn("PRDT_STD_CD");			
			gridList.AddColumn("PRDT_STD_NM");
			gridList.AddColumn("PRDT_CUST_TP");
			gridList.AddColumn("PRDT_SET_YN", HorzAlignment.Center);
			gridList.AddColumn("BIGDEAL_YN", HorzAlignment.Center);
			gridList.AddColumn("EOPUR_YN", HorzAlignment.Center);

			gridList.SetRepositoryItemCheckEdit("INV_LONG_YN");
			gridList.SetRepositoryItemCheckEdit("PRDT_SET_YN");
			gridList.SetRepositoryItemCheckEdit("BIGDEAL_YN");
			gridList.SetRepositoryItemCheckEdit("EOPUR_YN");

			gridList.BestFitColumns();
		}

		public void Init()
		{
			this.mFindType = this.ParamData.GetValue("FIND_TYPE");
			this.mDwgpCd = this.ParamData.GetValue("DWGP_CD");
			this.mWhCd = this.ParamData.GetValue("WH_CD");
			this.mCustCd = this.ParamData.GetValue("CUST_CD");
			txtFindText.EditValue = this.ParamData.GetValue("FIND_TEXT");
			object eopurYn = this.ParamData.GetValue("EOPUR_YN");
			if (eopurYn == null)
				chkEopurYn.Checked = false;
			else
				chkEopurYn.Checked = (eopurYn.ToString().Equals("Y") ? true : false);
			
			object inStockYn = this.ParamData.GetValue("STOCK_YN");
			if (inStockYn == null)
				chkInStock.Checked = false;
			else
				chkInStock.Checked = (inStockYn.ToString().Equals("Y") ? true : false);

			this.mPurTp = this.ParamData.GetValue("PUR_TP");
			this.mInvTp = this.ParamData.GetValue("INV_TP");
			this.mConTp = this.ParamData.GetValue("CON_TP");

			if (this.mFindType == null)
				this.Text = this.Text + "[전체]";
			else if (this.mFindType.ToString().Equals("S"))
				this.Text = this.Text + "[매출상품]";
			else if (this.mFindType.ToString().Equals("N"))
				this.Text = this.Text + "[비매출상품]";
			else if(this.mFindType.ToString().Equals("A"))
				this.Text = this.Text + "[A/S상품]";
			else
				this.Text = this.Text + "[전체]";
		}

		#endregion

		#region Extended Properties

		#endregion

		#region Events

		void gridList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
				SelectData();
		}  

		void gridEx_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
			if (e.RowHandle < 0)
				return;

            if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
            {
				SelectData();
            }
        }                

        void txtFindText_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
            {
                DoSearch();
            }
        }
        void txtFindText_KeyDown(object sender, KeyEventArgs e)
        {
			if (e.KeyCode == Keys.Enter)
			{
				DoSearch();
			}
			else if (e.KeyCode == Keys.Down)
			{
				if (gridList.RecordCount > 0)
				{
					gridList.FocusedRowHandle = 0;
					gridList.Focus();
				}
			}
        }

		protected override void OnLoad(EventArgs e)
		{
			this.Hide();

			base.OnLoad(e);

			InitControls();
			InitGrid();
			Init();

			if (this.mDwgpCd != null && this.txtFindText.EditValue != null)
			{
				DoSearch();
			}
			this.Show();

			this.mIsLoaded = true;
		}
		
		#endregion

		#region Methods

        public void DoSearch()
        {
			SetMessage("조회하는 중입니다... 잠시만...");

			DataResult res = null;
			try
			{
				DataParam param = new DataParam()
				{
					{"FIND_TYPE", this.mFindType},
					{"DWGP_CD", this.mDwgpCd},
					{"WH_CD", this.mWhCd},
					{"CUST_CD", this.mCustCd},
					{"FIND_TEXT", txtFindText.EditValue},
					{"EOPUR_YN", (chkEopurYn.Checked?"Y":"N")},
					{"STOCK_YN", (chkInStock.Checked?"Y":"N")},
					{"PUR_TP", this.mPurTp},
					{"INV_TP", this.mInvTp},
					{"CON_TP", this.mConTp},
					{"PAGE_NO", gridList.PageNo},
					{"PAGE_SIZE", gridList.PageSize}
				};

				res = ServerProcRequest("USP_CODEHELP_PRODUCTS", param);
				if (!res.IsError)
				{
					if (res.GetData(0) != null)
					{
						gridList.DataSource = res.GetData(0);
						gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
						gridList.TotalRecords = Convert.ToInt32(res.GetData(1).Rows[0][0]);
						gridList.SetPaging();
						gridList.BestFitColumns();
						SetRecordCount(gridList.RecordCount);
						SetMessage("조회가 완료되었습니다.");

						if (!this.IsLoaded && gridList.RecordCount == 1)
						{
							SelectData();
						}
					}
				}
				else
				{
					ShowErrBox(res.Message, res.ErrorObject);
				}
			}
			catch (Exception ex)
			{
				SetMessage("조회 중 오류가 발생하였습니다.");
				ShowErrBox(ex);
			}
		}

		private void SelectData()
		{
			try
			{
				if (gridList.FocusedRowHandle < 0)
					return;

				if (this.mFindType != null)
				{
					object ucanQty = gridList.GetValue(gridList.FocusedRowHandle, "INV_UCAN_QTY");
					if (ucanQty == null || Convert.ToInt32(ucanQty) < 1)
					{
						ShowMsgBox("가용재고가 부족합니다...\r\n확인 후 다시 시도하세요!!!");
						return;
					}
				}

				DataParam returnValue = new DataParam();
				foreach (GridColumn col in gridList.Columns)
				{
					returnValue.SetValue(col.FieldName, gridList.GetValue(gridList.FocusedRowHandle, col.FieldName));
				}
				this.ReturnData = returnValue;
				this.ChangeCount++;
				Close();				
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		
		#endregion

		#region ProcessCmdKey
		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == (Keys.Escape)) // 닫기
			{
				this.Close();
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}
		#endregion
	}
}