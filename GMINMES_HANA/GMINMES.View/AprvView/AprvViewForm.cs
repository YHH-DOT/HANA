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

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View;
using DevExpress.XtraGrid.Views.BandedGrid;
using GMINMES.View.Handler;

namespace GMINMES.View
{
	public partial class AprvViewForm : BaseForm
	{
		public AprvViewForm()
		{
			InitializeComponent();

			gridList.CustomDrawCell += gridList_CustomDrawCell;
		}

		void gridList_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
		{
			try
			{
				if (!this.IsLoaded)
					return;

				if (e.Column.FieldName.Equals("APRV_STEP_01"))
				{
					if (gridList.GetValue(e.RowHandle, "STEP_01_APRV_YN").GetNullToEmpty() == "Y")
						e.Appearance.BackColor = Color.LightGreen;
					else if (gridList.GetValue(e.RowHandle, "STEP_01_APRV_YN").GetNullToEmpty() == "N")
						e.Appearance.BackColor = Color.LightPink;
				}
				else if (e.Column.FieldName.Equals("APRV_STEP_02"))
				{
					if (gridList.GetValue(e.RowHandle, "STEP_02_APRV_YN").GetNullToEmpty() == "Y")
						e.Appearance.BackColor = Color.LightGreen;
					else if (gridList.GetValue(e.RowHandle, "STEP_02_APRV_YN").GetNullToEmpty() == "N")
						e.Appearance.BackColor = Color.LightPink;
				}
				else if (e.Column.FieldName.Equals("APRV_STEP_03"))
				{
					if (gridList.GetValue(e.RowHandle, "STEP_03_APRV_YN").GetNullToEmpty() == "Y")
						e.Appearance.BackColor = Color.LightGreen;
					else if (gridList.GetValue(e.RowHandle, "STEP_03_APRV_YN").GetNullToEmpty() == "N")
						e.Appearance.BackColor = Color.LightPink;
				}
				else if (e.Column.FieldName.Equals("APRV_STEP_04"))
				{
					if (gridList.GetValue(e.RowHandle, "STEP_04_APRV_YN").GetNullToEmpty() == "Y")
						e.Appearance.BackColor = Color.LightGreen;
					else if (gridList.GetValue(e.RowHandle, "STEP_04_APRV_YN").GetNullToEmpty() == "N")
						e.Appearance.BackColor = Color.LightPink;
				}
				else if (e.Column.FieldName.Equals("APRV_STEP_05"))
				{
					if (gridList.GetValue(e.RowHandle, "STEP_05_APRV_YN").GetNullToEmpty() == "Y")
						e.Appearance.BackColor = Color.LightGreen;
					else if (gridList.GetValue(e.RowHandle, "STEP_05_APRV_YN").GetNullToEmpty() == "N")
						e.Appearance.BackColor = Color.LightPink;
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		protected override void InitButtons()
		{
			SetToolbarButtons(isRefresh: true);
		}
		protected override void InitControls()
		{
			lc.SetFieldName();

			txtAprvNo.SetEnable(false);
			txtAprvReqDocNo.SetEnable(false);
			txtAprvDocNm.SetEnable(false);
			txtAprvReqEmpNm.SetEnable(false);
			txtAprvReqDtm.SetEnable(false);
			txtAprvStat.SetEnable(false);
			txtAprvDtm.SetEnable(false);
			memAprvReqNotes.SetEnable(false);
		}
		protected override void InitCombo()
		{
		}
		protected override void InitGrid()
		{
			try
			{
				gridList.Init();
				gridList.MainView.OptionsView.RowAutoHeight = true;

				gridList.AddColumn("APRV_NO", false);
				gridList.AddColumn("APRV_SEQ", HorzAlignment.Center);

				gridList.AddColumn("APRV_STEP_01", "1차승인");
				gridList.AddColumn("APRV_STEP_02", "2차승인");
				gridList.AddColumn("APRV_STEP_03", "3차승인");
				gridList.AddColumn("APRV_STEP_04", "4차승인");
				gridList.AddColumn("APRV_STEP_05", "5차승인");

				gridList.SetWidth("APRV_STEP_01", 150);
				gridList.SetWidth("APRV_STEP_02", 150);
				gridList.SetWidth("APRV_STEP_03", 150);
				gridList.SetWidth("APRV_STEP_04", 150);
				gridList.SetWidth("APRV_STEP_05", 150);

				gridList.MainView.SetRepositoryItem("APRV_STEP_01", new RepositoryItemMemoEdit());
				gridList.MainView.SetRepositoryItem("APRV_STEP_02", new RepositoryItemMemoEdit());
				gridList.MainView.SetRepositoryItem("APRV_STEP_03", new RepositoryItemMemoEdit());
				gridList.MainView.SetRepositoryItem("APRV_STEP_04", new RepositoryItemMemoEdit());
				gridList.MainView.SetRepositoryItem("APRV_STEP_05", new RepositoryItemMemoEdit());

				gridList.BestFitColumns();
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		protected override void DataLoad(object param)
		{
			if (String.IsNullOrEmpty(param.GetNullToEmpty()))
				return;

			DataRequest req = null;
			DataResult res = null;

			try
			{
				req = new DataRequest();

				DataTable dtParams = (new DataParam() { { "APRV_NO", param } }).GetDictionaryToDataTable();

				dynamic sendValue = new ExpandoObject();
				sendValue.USP_SELECT_APRV_DATA = dtParams;
				req.ProcParam.sendValue = sendValue;
				res = ServerProcRequest(req);
				if (!res.IsError)
				{
					if (res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
					{
						FuncEx.lcGroupBind(res.GetData(0).Rows[0], lcGroupInfo);
					}
					gridList.DataSource = res.GetData(1);
					gridList.BestFitColumns();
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
	}
}