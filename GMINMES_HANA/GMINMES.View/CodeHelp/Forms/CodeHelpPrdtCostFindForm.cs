#region DocumentInfomation
/*
 * File			: CodeHelpPrdtCostFindForm
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 단가별 상품검색
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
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

using GMINMES.Util;
using GMINMES.Models;
using GMINMES.Models.Helper;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;

#endregion ////////////////////////////////////////////////////////////////////////////////////////

namespace GMINMES.View
{
	public partial class CodeHelpPrdtCostFindForm : BaseFindForm
	{
		private bool mIsLoaded = false;

		public CodeHelpPrdtCostFindForm()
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
		}
		private void InitCombo()
		{			
		}
		private void InitGrid()
		{
			gridList.Init();
			gridList.ShowPaging = true;
			gridList.SetPageSize(100);

			gridList.AddColumn("ROW_NO", HorzAlignment.Center);
			gridList.AddColumn("PRDT_CD", HorzAlignment.Center);
			gridList.AddColumn("PRDT_NM");
			gridList.AddColumn("INV_TP", false);
			gridList.AddColumn("INV_TP_NM", HorzAlignment.Center);
			gridList.AddColumn("CON_TP", false);
			gridList.AddColumn("CON_TP_NM", HorzAlignment.Center);
			gridList.AddColumn("RCV_DT", HorzAlignment.Center);
			gridList.AddColumn("PO_NO", HorzAlignment.Center);
			gridList.AddColumn("PUR_TP", false);
			gridList.AddColumn("PUR_TP_NM", HorzAlignment.Center);
			gridList.AddColumn("PURC_PRICE", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("INVT_QTY", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("LOCK_QTY", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("UCAN_QTY", null, HorzAlignment.Far, FormatType.Numeric, "n0");
			gridList.AddColumn("MD_EMP_NO", false);
			gridList.AddColumn("MD_EMP_NM", HorzAlignment.Center);

			gridList.SetMerge(new List<string>
			{
				"PRDT_CD", "PRDT_NM", "INV_TP", "INV_TP_NM", "CON_TP", "CON_TP_NM", "RCV_DT", "PO_NO", "PUR_TP", "PUR_TP_NM", "MD_EMP_NO", "MD_EMP_NM"
			});

			gridList.SetWidth("PRDT_NM", 200);

			gridList.BestFitColumns();
		}
		#endregion 

		#region // Data Handling ////////////////////////////////////////////////////
		private void DataLoad(object param)
		{
			//if (txtFindText.EditValue == null || String.IsNullOrEmpty(txtFindText.Text))
			//{
			//	SetMessage("검색어를 상품코드 또는 상품명으로 입력하세요!!!");
			//	txtFindText.Focus();
			//	return;
			//}

			DataRequest req = null;
			DataResult res = null;

			try
			{
				req = new DataRequest();

				DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupSearch)
					.DataTableColumnInputData("DWGP_CD", GlobalVar.CorpCd)
					.DataTableColumnInputData("WH_CD", ((DataParam)this.ParamData).GetValue("WH_CD"))
					.DataTableColumnInputData("REG_DWGP_CD", GlobalVar.CorpCd)
					.DataTableColumnInputData("REG_EMP_NO", GlobalVar.EmpNo)
					.DataTableColumnInputData("PageNo", gridList.PageNo)
					.DataTableColumnInputData("PageSize", gridList.PageSize);

				dynamic sendValue = new ExpandoObject();
				sendValue.USP_CODEHELP_PRODUCTS_BY_COST = dtParams;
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
					SetRecordCount(gridList.RecordCount, gridList.TotalRecords);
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