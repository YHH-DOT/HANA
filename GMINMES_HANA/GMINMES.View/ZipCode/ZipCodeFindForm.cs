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
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;

namespace GMINMES.View.ZipCode
{
	public partial class ZipCodeFindForm : BaseFindForm
	{
		private bool mIsLoaded = false;

		public ZipCodeFindForm()
		{
			InitializeComponent();

			btnSearchPost.Click += btnSearchPost_Click;
			btnSearchRoad.Click += btnSearchRoad_Click;
			gridPost.RowClick += gridPost_RowClick;
			gridPost.MainView.CustomColumnDisplayText += MainView_CustomColumnDisplayText;
			gridRoad.RowClick += gridRoad_RowClick;
			gridRoad.MainView.CustomColumnDisplayText += MainView_CustomColumnDisplayText;
			lupSido.EditValueChanged += lupSido_EditValueChanged;
			rdgAddrType.EditValueChanged += rdgAddrType_EditValueChanged;
			txtRoadName.KeyDown += txtRoadName_KeyDown;
			txtMstNo.KeyDown += txtMstNo_KeyDown;
			txtFindText.KeyDown += txtFindText_KeyDown;
		}

		void MainView_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
		{
			if (e.Column.FieldName.Equals("ZIP_NO"))
			{
				e.DisplayText = Convert.ToInt32(e.Value).ToString("#####");
			}
		}

		void txtFindText_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				DataLoad();
			}
		}

		void txtMstNo_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				DataLoad();
			}
		}

		void txtRoadName_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				DataLoad();
			}
		}

		void rdgAddrType_EditValueChanged(object sender, EventArgs e)
		{
			string addrType = rdgAddrType.EditValue.ToString();
			if (addrType.Equals("0"))
			{
				lcFieldRoadName.Text = "도로명:";
				lcFieldBldgMstNo.Text = "건물번호:";
				lcFieldBldgMstNo.ContentVisible = true;
			}
			else if (addrType.Equals("1"))
			{
				lcFieldRoadName.Text = "읍/면/동:";
				lcFieldBldgMstNo.Text = "지번:";
				lcFieldBldgMstNo.ContentVisible = true;
			}
			else if (addrType.Equals("2"))
			{
				lcFieldRoadName.Text = "건물명:";
				lcFieldBldgMstNo.Text = "";
				lcFieldBldgMstNo.ContentVisible = false;
			}
		}

		void lupSido_EditValueChanged(object sender, EventArgs e)
		{
			if (this.mIsLoaded)
			{
				if (lupSido.EditValue != null)
				{
					lupSigu.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetZipSigungu, lupSido.EditValue);
					if (lupSigu.RowCount > 0) lupSigu.SelectedIndex = 0;
				}
				else
				{
					lupSigu.DataSource = null;
					lupSigu.EditValue = null;
				}
			}
		}

		void btnSearchRoad_Click(object sender, EventArgs e)
		{
			DataLoad();
		}

		void btnSearchPost_Click(object sender, EventArgs e)
		{
			DataLoad();
		}

		void gridRoad_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;

			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
				DataParam data = new DataParam();
				data.SetValue("ZIP_NO", gridRoad.GetValue(e.RowHandle, "ZIP_NO"));
				data.SetValue("ADDR1", gridRoad.GetValue(e.RowHandle, "ADDR1"));
				data.SetValue("ADDR2", gridRoad.GetValue(e.RowHandle, "ADDR2"));

				this.ReturnData = data;
				this.ChangeCount++;
				Close();
			}
		}

		void gridPost_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
		{
			if (e.RowHandle < 0)
				return;

			if (e.Button == System.Windows.Forms.MouseButtons.Left && e.Clicks == 2)
			{
				DataParam data = new DataParam();
				data.SetValue("ZIP_NO", gridPost.GetValue(e.RowHandle, "ZIP_NO"));
				data.SetValue("ADDR1", gridPost.GetValue(e.RowHandle, "ADDR1"));
				data.SetValue("ADDR2", gridPost.GetValue(e.RowHandle, "ADDR2"));

				this.ReturnData = data;
				this.ChangeCount++;
				Close();
			}
		}

		private void InitControls()
		{
			//ToolbarVisible(false);

			rdgAddrType.EditValue = "0";
		}

		private void InitGrid()
		{
			gridPost.Init();
			gridPost.AddColumn("ZIP_NO", HorzAlignment.Center);
			gridPost.AddColumn("ADDR_NEW");
			gridPost.AddColumn("ADDR_OLD");
			gridPost.AddColumn("ADDR1", false);
			gridPost.AddColumn("ADDR2", false);

			gridPost.SetFormat("ZIP_NO", FormatType.Custom, "#####");

			gridRoad.Init();
			gridRoad.AddColumn("ZIP_NO", HorzAlignment.Center);
			gridRoad.AddColumn("ADDR_NEW");
			gridRoad.AddColumn("ADDR_OLD");
			gridRoad.AddColumn("ADDR1", false);
			gridRoad.AddColumn("ADDR2", false);
		}

		private void InitCombo()
		{
			lupSido.SetDefault();
			lupSido.SetNullText("All");
			lupSido.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetZipSido);
			if (lupSido.RowCount > 0) lupSido.SelectedIndex = 0;

			lupSigu.SetDefault();
			lupSigu.SetNullText("All");
			lupSigu.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetZipSigungu, lupSido.EditValue);
			if (lupSigu.RowCount > 0) lupSigu.SelectedIndex = 0;
		}

		private void DataLoad()
		{
			if (IsValidate() == false)
				return;

			SetMessage("조회중입니다... 잠시만..");

			DataRequest req = null;
			DataResult res = null;
			try
			{
				//검색구분: 0(도로명검색), 1(우편번호검색)
				string findType = lcTab.SelectedTabPageIndex.ToString();

				DataParam p = new DataParam();
				p.SetValue("FIND_TYPE", findType);
				p.SetValue("ROAD_TYPE", ((findType.Equals("0")) ? rdgAddrType.EditValue : null));
				p.SetValue("SIDO", ((findType.Equals("0")) ? lupSido.EditValue : null));
				p.SetValue("SIGU", ((findType.Equals("0")) ? lupSigu.EditValue : null));
				p.SetValue("FIND_TEXT", ((findType.Equals("0")) ? txtRoadName.EditValue : txtFindText.EditValue));
				p.SetValue("MST_NO", ((findType.Equals("0")) ? txtMstNo.EditValue : null));

				res = ServerProcRequest("USP_SELECT_ZIPCODE_FIND", p);

				if (!res.IsError)
				{
					if (findType.Equals("0"))
					{
						gridRoad.DataSource = res.GetData(0);
						gridRoad.BestFitColumns();
						SetRecordCount(gridRoad.RecordCount);
					}
					else
					{
						gridPost.DataSource = res.GetData(0);
						gridPost.BestFitColumns();
						SetRecordCount(gridRoad.RecordCount);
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
				SetMessage(String.Empty);
			}
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			InitControls();
			InitGrid();
			InitCombo();

			mIsLoaded = true;
		}

		private bool IsValidate()
		{
			if (lcTab.SelectedTabPageIndex == 0)
			{
				if (String.IsNullOrEmpty(txtRoadName.Text.Trim()))
				{					
					ShowMsgBox(lcFieldRoadName.Text.Replace(":","") + "을(를) 입력하세요!!!");
					txtRoadName.Focus();
					return false;
				}
			}
			else
			{
				if (String.IsNullOrEmpty(txtFindText.Text.Trim()))
				{
					ShowMsgBox("검색어를 입력하세요!!!");
					txtFindText.Focus();
					return false;
				}
			}
			return true;
		}
    }
}