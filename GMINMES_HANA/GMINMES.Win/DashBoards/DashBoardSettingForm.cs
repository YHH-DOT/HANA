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
using System.Reflection;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraCharts;
using DevExpress.XtraLayout;

using GMINMES.View.Interfaces;
using GMINMES.View.Models;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.Win.Utils;
using GMINMES.Win.Utils.Enums;
using GMINMES.Util.Handler;
using GMINMES.View.Handler;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Controls;
using GMINMES.View.UserControls;
using GMINMES.View.GridControls;
using GMINMES.Util.Resources;
using GMINMES.Util;
using GMINMES.View.Upload;
using GMINMES.View.Bases;
using GMINMES.Win.Utils.Helper;

#endregion

namespace GMINMES.Win
{
	public partial class DashBoardSettingForm : BaseForm
	{
		public DashBoardSettingForm()
		{
			InitializeComponent();

			btnCancel.Click += btnCancel_Click;
			btnSave.Click += btnSave_Click;
		}

		void btnSave_Click(object sender, EventArgs e)
		{
			GlobalVar.DashBoardItem.SetValue("Item01", ts01.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item02", ts02.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item03", ts03.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item04", ts04.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item05", ts05.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item06", ts06.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item07", ts07.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item08", ts08.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item09", ts09.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item10", ts10.IsOn == true ? "Y" : "N");
			GlobalVar.DashBoardItem.SetValue("Item11", ts11.IsOn == true ? "Y" : "N");

			SettingHelper.SetDashboardSettings();

			this.ChangedDataCount++;
			Close();
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}
		protected override void InitButtons()
		{
			SetToolbarButtons();
			ToolbarVisible(false);
		}
		protected override void InitControls()
		{
			try
			{
				SettingHelper.SetDashboardSettings();
				foreach (LayoutControlItem lci in lc.Items.OfType<LayoutControlItem>().Where(x => (x.Control != null && x.Control.GetType() == typeof(ToggleSwitch))))
				{
					((ToggleSwitch)lci.Control).Properties.OnText = "설정";
					((ToggleSwitch)lci.Control).Properties.OffText = "미설정";
					((ToggleSwitch)lci.Control).IsOn = (GlobalVar.DashBoardItem.GetValue("Item" + lci.Control.Name.Replace("ts", "")).GetNullToEmpty() == "Y") ? true : false;
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
	}
}