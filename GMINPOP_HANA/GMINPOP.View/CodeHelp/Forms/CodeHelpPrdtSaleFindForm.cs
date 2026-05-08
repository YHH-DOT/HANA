#region // Document Header ////////////////////////////////////////////////////
/* ****************************************************************************
 * Class Name	: CodeHelpPrdtCostFindForm.cs
 * Description	: 단가별 상품검색
 * Created		: 2014.05.26
 * Author		: Woo Jong Ho
** ***************************************************************************/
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

using GMINPOP.Util;
using GMINPOP.Models;
using GMINPOP.Models.Helper;
using GMINPOP.View.Bases;
using GMINPOP.View.Helper;
using GMINPOP.Win.Utils;

#endregion ////////////////////////////////////////////////////////////////////////////////////////

namespace GMINPOP.View
{
	public partial class CodeHelpPrdtSaleFindForm : BaseFindForm
	{
		private bool mIsLoaded = false;

		public CodeHelpPrdtSaleFindForm()
		{
			InitializeComponent();

			gridList.PagingChanged += gridList_PagingChanged;
			gridList.RowClick += gridList_RowClick;
			txtFindText.KeyDown += txtFindText_KeyDown;
			btnSearch.Click += btnSearch_Click;
		}

		void btnSearch_Click(object sender, EventArgs e)
		{
			DataLoad(null);
		}

		void txtFindText_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
			{
				DataLoad(null);
			}
			else if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
		}

		void gridList_RowClick(object sender, RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;

			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
				SetReturnData(e.RowHandle);
				this.ChangeCount++;
				Close();
			}
		}

		void gridList_PagingChanged(object sender, EventArgs e)
		{
			if (this.mIsLoaded)
				DataLoad(null);
		}

		#region // Init /////////////////////////////////////////////////////////////
		private void InitButtons()
		{
		}
		private void InitControls()
		{
			lc.SetFieldName();

			chkIsDeal.Checked = false;
			chkIsResv.Checked = false;

			if (((DataParam)this.ParamData).GetValue("INV_TP").ToString().Equals("1"))
				lcItemIsDeal.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
			else
				lcItemIsDeal.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;				
		}
		private void InitCombo()
		{			
		}
		private void InitGrid()
		{
			gridList.Init();
			gridList.ShowPaging = true;
			gridList.SetPageSize(100);

			gridList.AddColumn("PRDT_CD", HorzAlignment.Center);
			gridList.AddColumn("PRDT_NM");
			gridList.AddColumn("MD_EMP_NO", false);
			gridList.AddColumn("MD_EMP_NM", HorzAlignment.Center);
			gridList.AddColumn("MIN_PRICE", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("STD_PRICE", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("INV_TP", false);
			gridList.AddColumn("INV_TP_NM", HorzAlignment.Center);
			gridList.AddColumn("CON_TP", false);
			gridList.AddColumn("CON_TP_NM", HorzAlignment.Center);
            gridList.AddColumn("PO_NO", false);
            gridList.AddColumn("DISP_TITLE", HorzAlignment.Center);
			gridList.AddColumn("SALEBOOK_YN", HorzAlignment.Center);
			gridList.AddColumn("INV_CURR_QTY", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("INV_LOCK_QTY", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("INV_UCAN_QTY", null, HorzAlignment.Far, FormatType.Numeric, "n0");

			gridList.SetRepositoryItemCheckEdit("SALEBOOK_YN");
			gridList.SetMerge(new List<string>
			{
				"PRDT_CD", "PRDT_NM", "MD_EMP_NO", "MD_EMP_NM", "MIN_PRICE", "STD_PRICE", "INV_TP", "INV_TP_NM", "CON_TP", "CON_TP_NM"
			});

			gridList.SetWidth("PRDT_NM", 200);
			gridList.BestFitColumns();
		}
		#endregion 

		#region // Data Handling ////////////////////////////////////////////////////
		private void DataLoad(object param)
		{
			DataRequest req = null;
			DataResult res = null;

			try
			{
				req = new DataRequest();

				DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
					.DataTableColumnInputData("DWGP_CD", GlobalVar.CorpCd)
					.DataTableColumnInputData("DEPT_CD", ((DataParam)this.ParamData).GetValue("DEPT_CD"))
					.DataTableColumnInputData("CUST_CD", ((DataParam)this.ParamData).GetValue("CUST_CD"))
					.DataTableColumnInputData("EMP_NO", ((DataParam)this.ParamData).GetValue("EMP_NO"))
					.DataTableColumnInputData("WH_CD", ((DataParam)this.ParamData).GetValue("WH_CD"))
					.DataTableColumnInputData("INV_TP", ((DataParam)this.ParamData).GetValue("INV_TP"))
					.DataTableColumnInputData("CON_TP", ((DataParam)this.ParamData).GetValue("CON_TP"))
					.DataTableColumnInputData("IS_DIRECT", ((DataParam)this.ParamData).GetValue("IS_DIRECT"))
					.DataTableColumnInputData("IS_DEAL", (chkIsDeal.Checked ? "Y" : "N"))
					.DataTableColumnInputData("IS_RESV", (chkIsResv.Checked ? "Y" : "N"))
					.DataTableColumnInputData("CRM_NO", ((DataParam)this.ParamData).GetValue("CRM_NO"))
					.DataTableColumnInputData("REG_DWGP_CD", GlobalVar.CorpCd)
					.DataTableColumnInputData("REG_EMP_NO", GlobalVar.EmpNo)
					.DataTableColumnInputData("PageNo", gridList.PageNo)
					.DataTableColumnInputData("PageSize", gridList.PageSize);

				dynamic sendValue = new ExpandoObject();
				sendValue.USP_CODEHELP_PRODUCTS_BY_SALE = dtParams;
				req.ProcParam.sendValue = sendValue;
				res = ServerProcRequest(req);
				if (!res.IsError)
				{
					gridList.DataSource = res.GetData(0);
					gridList.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
					gridList.TotalRecords = Convert.ToInt32(res.GetData(1).Rows[0][0]);
					gridList.SetPaging();
					gridList.MainView.ExpandAllGroups();
					gridList.BestFitColumns();
					SetRecordCount(gridList.TotalRecords, gridList.RecordCount);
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
			}
		}
		#endregion

		protected override void OnLoad(EventArgs e)
		{
			InitButtons();
			InitControls();
			InitCombo();
			InitGrid();

			if (this.ParamData != null && this.ParamData.GetType() == typeof(DataParam))
			{
				txtFindText.EditValue = ((DataParam)this.ParamData).GetValue("FIND_TEXT");
				DataLoad(null);
			}
			this.mIsLoaded = true;
		}

		#region // Return Data //////////////////////////////////////////////////////
		private void SetReturnData(int rowHandle)
		{
			if (rowHandle < 0)
				return;

			DataParam data = new DataParam();
			for (int i = 0; i < gridList.Columns.Count; i++)
			{
				data.Add(gridList.Columns[i].FieldName, gridList.GetValue(rowHandle, i));
			}
			this.ReturnData = data;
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