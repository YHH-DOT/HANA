#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Drawing;

using DevExpress.XtraEditors;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraBars.Helpers;

using GMINMES.Win.Utils;
using GMINMES.Win.Utils.Enums;
using GMINMES.Win.Utils.Helper;

#endregion

namespace GMINMES.View.Helper
{
	public partial class SettingForm : XtraForm
	{
		private int mChangeCount = 0;

		public SettingForm()
		{
			InitializeComponent();
			InitSkin();

			btnOk.Click += btnOk_Click;
			btnCancel.Click += btnCancel_Click;
		}

		void InitSkin()
		{
			UserLookAndFeel.Default.SetSkinStyle(GlobalVar.SkinName);
			SkinHelper.InitSkinGallery(galleryControl, true);			
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		void btnOk_Click(object sender, EventArgs e)
		{
			GlobalVar.Culture = txtCulture.EditValue.ToString();
			GlobalVar.FontName = txtFont.EditValue.ToString();
			GlobalVar.FontSize = Convert.ToSingle(spnFontSize.EditValue);

            GlobalVar.AlarmState = rdgAlarmStyle.EditValue.ToString();
			
			GlobalVar.MainFormStyle = (rdgFormStyle.EditValue.ToString().Equals("Ribbon")) ? MainFormStyle.Ribbon : MainFormStyle.General;
			GlobalVar.OpenFormStyle = (rdgSubFormStyle.EditValue.ToString().Equals("Docking")) ? OpenFormStyle.Docking : OpenFormStyle.Floating;
						
			GlobalVar.SkinName = UserLookAndFeel.Default.SkinName;			

			GlobalVar.IsReal = rdgServerMode.EditValue.ToString();

			GlobalVar.WebServerMode = rgWebServerMode.EditValue.ToString();
			GlobalVar.TestServerURI = txtTestServerUri.EditValue.ToString();
			GlobalVar.RealServerURI = txtRealServerUri.EditValue.ToString();
			GlobalVar.DebugServerURI = txtDebugServerURI.EditValue.ToString();

			AppearanceObject.DefaultFont = new Font(GlobalVar.FontName, GlobalVar.FontSize);
			UserLookAndFeel.Default.SetSkinStyle(GlobalVar.SkinName);

			SettingHelper.SetSettings();

			mChangeCount++;
			Close();
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			txtCulture.EditValue = GlobalVar.Culture;
			txtFont.EditValue = AppearanceObject.DefaultFont.FontFamily.Name;
			spnFontSize.EditValue = AppearanceObject.DefaultFont.SizeInPoints;
			
			rdgFormStyle.EditValue = GlobalVar.MainFormStyle.ToString();
			rdgSubFormStyle.EditValue = GlobalVar.OpenFormStyle.ToString();

            rdgAlarmStyle.EditValue = GlobalVar.AlarmState;

			rdgServerMode.EditValue = GlobalVar.IsReal;
			rgWebServerMode.EditValue = GlobalVar.WebServerMode;
			txtTestServerUri.EditValue = GlobalVar.TestServerURI;
			txtRealServerUri.EditValue = GlobalVar.RealServerURI;
			txtDebugServerURI.EditValue = GlobalVar.DebugServerURI;

		}

		protected override void OnFormClosing(System.Windows.Forms.FormClosingEventArgs e)
		{
			base.OnFormClosing(e);

			if (this.mChangeCount > 0)
				this.DialogResult = System.Windows.Forms.DialogResult.OK;
			else
				this.DialogResult = System.Windows.Forms.DialogResult.Cancel;

		}
	}
}