namespace GMINMES.View.Helper
{
	partial class CertPwdForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.lc = new GMINMES.View.Controls.LayoutControlEx();
			this.btnCancel = new GMINMES.View.Controls.ButtonEx();
			this.btnOk = new GMINMES.View.Controls.ButtonEx();
			this.txtPassword = new GMINMES.View.Controls.TextEditEx();
			this.picPwdIcon = new DevExpress.XtraEditors.PictureEdit();
			this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcItemLoginImage = new DevExpress.XtraLayout.LayoutControlItem();
			this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
			this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
			this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
			this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
			this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
			this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
			this.emptySpaceItem6 = new DevExpress.XtraLayout.EmptySpaceItem();
			this.lcItemPassword = new DevExpress.XtraLayout.LayoutControlItem();
			this.emptySpaceItem5 = new DevExpress.XtraLayout.EmptySpaceItem();
			this.simpleLabelItem1 = new DevExpress.XtraLayout.SimpleLabelItem();
			((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
			this.lc.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.picPwdIcon.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemLoginImage)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemPassword)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.simpleLabelItem1)).BeginInit();
			this.SuspendLayout();
			// 
			// lc
			// 
			this.lc.AllowCustomizationMenu = false;
			this.lc.Controls.Add(this.btnCancel);
			this.lc.Controls.Add(this.btnOk);
			this.lc.Controls.Add(this.txtPassword);
			this.lc.Controls.Add(this.picPwdIcon);
			this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lc.Location = new System.Drawing.Point(0, 0);
			this.lc.Name = "lc";
			this.lc.Root = this.lcGroupBase;
			this.lc.Size = new System.Drawing.Size(421, 160);
			this.lc.TabIndex = 0;
			this.lc.Text = "layoutControlEx1";
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(313, 126);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(96, 22);
			this.btnCancel.StyleController = this.lc;
			this.btnCancel.TabIndex = 15;
			this.btnCancel.Text = "Cancel";
			// 
			// btnOk
			// 
			this.btnOk.Location = new System.Drawing.Point(213, 126);
			this.btnOk.Name = "btnOk";
			this.btnOk.Size = new System.Drawing.Size(96, 22);
			this.btnOk.StyleController = this.lc;
			this.btnOk.TabIndex = 14;
			this.btnOk.Text = "OK";
			// 
			// txtPassword
			// 
			this.txtPassword.Location = new System.Drawing.Point(273, 65);
			this.txtPassword.Name = "txtPassword";
			this.txtPassword.Properties.PasswordChar = '*';
			this.txtPassword.Size = new System.Drawing.Size(136, 20);
			this.txtPassword.StyleController = this.lc;
			this.txtPassword.TabIndex = 13;
			// 
			// picPwdIcon
			// 
			this.picPwdIcon.EditValue = global::GMINMES.View.Properties.Resources.IcoLogin;
			this.picPwdIcon.Location = new System.Drawing.Point(12, 12);
			this.picPwdIcon.Name = "picPwdIcon";
			this.picPwdIcon.Properties.AllowFocused = false;
			this.picPwdIcon.Properties.ShowMenu = false;
			this.picPwdIcon.Size = new System.Drawing.Size(102, 84);
			this.picPwdIcon.StyleController = this.lc;
			this.picPwdIcon.TabIndex = 12;
			// 
			// lcGroupBase
			// 
			this.lcGroupBase.CustomizationFormText = "Root";
			this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
			this.lcGroupBase.GroupBordersVisible = false;
			this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemLoginImage,
            this.emptySpaceItem1,
            this.emptySpaceItem3,
            this.emptySpaceItem2,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.simpleSeparator1,
            this.emptySpaceItem6,
            this.lcItemPassword,
            this.emptySpaceItem5,
            this.simpleLabelItem1});
			this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
			this.lcGroupBase.Name = "Root";
			this.lcGroupBase.Size = new System.Drawing.Size(421, 160);
			this.lcGroupBase.Text = "Root";
			this.lcGroupBase.TextVisible = false;
			// 
			// lcItemLoginImage
			// 
			this.lcItemLoginImage.Control = this.picPwdIcon;
			this.lcItemLoginImage.CustomizationFormText = "lcItemLoginImage";
			this.lcItemLoginImage.Location = new System.Drawing.Point(0, 0);
			this.lcItemLoginImage.MaxSize = new System.Drawing.Size(106, 88);
			this.lcItemLoginImage.MinSize = new System.Drawing.Size(106, 88);
			this.lcItemLoginImage.Name = "lcItemLoginImage";
			this.lcItemLoginImage.Size = new System.Drawing.Size(106, 88);
			this.lcItemLoginImage.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
			this.lcItemLoginImage.Text = "lcItemLoginImage";
			this.lcItemLoginImage.TextSize = new System.Drawing.Size(0, 0);
			this.lcItemLoginImage.TextToControlDistance = 0;
			this.lcItemLoginImage.TextVisible = false;
			// 
			// emptySpaceItem1
			// 
			this.emptySpaceItem1.AllowHotTrack = false;
			this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
			this.emptySpaceItem1.Location = new System.Drawing.Point(0, 88);
			this.emptySpaceItem1.Name = "emptySpaceItem1";
			this.emptySpaceItem1.Size = new System.Drawing.Size(401, 14);
			this.emptySpaceItem1.Text = "emptySpaceItem1";
			this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
			// 
			// emptySpaceItem3
			// 
			this.emptySpaceItem3.AllowHotTrack = false;
			this.emptySpaceItem3.CustomizationFormText = "emptySpaceItem3";
			this.emptySpaceItem3.Location = new System.Drawing.Point(106, 18);
			this.emptySpaceItem3.Name = "emptySpaceItem3";
			this.emptySpaceItem3.Size = new System.Drawing.Size(295, 35);
			this.emptySpaceItem3.Text = "emptySpaceItem3";
			this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
			// 
			// emptySpaceItem2
			// 
			this.emptySpaceItem2.AllowHotTrack = false;
			this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
			this.emptySpaceItem2.Location = new System.Drawing.Point(0, 114);
			this.emptySpaceItem2.Name = "emptySpaceItem2";
			this.emptySpaceItem2.Size = new System.Drawing.Size(201, 26);
			this.emptySpaceItem2.Text = "emptySpaceItem2";
			this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
			// 
			// layoutControlItem2
			// 
			this.layoutControlItem2.Control = this.btnOk;
			this.layoutControlItem2.CustomizationFormText = "layoutControlItem2";
			this.layoutControlItem2.Location = new System.Drawing.Point(201, 114);
			this.layoutControlItem2.MaxSize = new System.Drawing.Size(100, 26);
			this.layoutControlItem2.MinSize = new System.Drawing.Size(100, 26);
			this.layoutControlItem2.Name = "layoutControlItem2";
			this.layoutControlItem2.Size = new System.Drawing.Size(100, 26);
			this.layoutControlItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
			this.layoutControlItem2.Text = "layoutControlItem2";
			this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem2.TextToControlDistance = 0;
			this.layoutControlItem2.TextVisible = false;
			// 
			// layoutControlItem3
			// 
			this.layoutControlItem3.Control = this.btnCancel;
			this.layoutControlItem3.CustomizationFormText = "layoutControlItem3";
			this.layoutControlItem3.Location = new System.Drawing.Point(301, 114);
			this.layoutControlItem3.MaxSize = new System.Drawing.Size(100, 26);
			this.layoutControlItem3.MinSize = new System.Drawing.Size(100, 26);
			this.layoutControlItem3.Name = "layoutControlItem3";
			this.layoutControlItem3.Size = new System.Drawing.Size(100, 26);
			this.layoutControlItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
			this.layoutControlItem3.Text = "layoutControlItem3";
			this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem3.TextToControlDistance = 0;
			this.layoutControlItem3.TextVisible = false;
			// 
			// simpleSeparator1
			// 
			this.simpleSeparator1.AllowHotTrack = false;
			this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
			this.simpleSeparator1.Location = new System.Drawing.Point(0, 102);
			this.simpleSeparator1.Name = "simpleSeparator1";
			this.simpleSeparator1.Size = new System.Drawing.Size(401, 2);
			this.simpleSeparator1.Text = "simpleSeparator1";
			// 
			// emptySpaceItem6
			// 
			this.emptySpaceItem6.AllowHotTrack = false;
			this.emptySpaceItem6.CustomizationFormText = "emptySpaceItem6";
			this.emptySpaceItem6.Location = new System.Drawing.Point(0, 104);
			this.emptySpaceItem6.Name = "emptySpaceItem6";
			this.emptySpaceItem6.Size = new System.Drawing.Size(401, 10);
			this.emptySpaceItem6.Text = "emptySpaceItem6";
			this.emptySpaceItem6.TextSize = new System.Drawing.Size(0, 0);
			// 
			// lcItemPassword
			// 
			this.lcItemPassword.AppearanceItemCaption.Options.UseTextOptions = true;
			this.lcItemPassword.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.lcItemPassword.Control = this.txtPassword;
			this.lcItemPassword.CustomizationFormText = "Password :";
			this.lcItemPassword.Location = new System.Drawing.Point(106, 53);
			this.lcItemPassword.Name = "lcItemPassword";
			this.lcItemPassword.Size = new System.Drawing.Size(295, 24);
			this.lcItemPassword.Text = "Password :";
			this.lcItemPassword.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.CustomSize;
			this.lcItemPassword.TextSize = new System.Drawing.Size(150, 20);
			this.lcItemPassword.TextToControlDistance = 5;
			// 
			// emptySpaceItem5
			// 
			this.emptySpaceItem5.AllowHotTrack = false;
			this.emptySpaceItem5.CustomizationFormText = "emptySpaceItem5";
			this.emptySpaceItem5.Location = new System.Drawing.Point(106, 77);
			this.emptySpaceItem5.Name = "emptySpaceItem5";
			this.emptySpaceItem5.Size = new System.Drawing.Size(295, 11);
			this.emptySpaceItem5.Text = "emptySpaceItem5";
			this.emptySpaceItem5.TextSize = new System.Drawing.Size(0, 0);
			// 
			// simpleLabelItem1
			// 
			this.simpleLabelItem1.AllowHotTrack = false;
			this.simpleLabelItem1.AppearanceItemCaption.Options.UseTextOptions = true;
			this.simpleLabelItem1.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.simpleLabelItem1.CustomizationFormText = "관리자 비밀번호를 입력하세요!!!";
			this.simpleLabelItem1.Location = new System.Drawing.Point(106, 0);
			this.simpleLabelItem1.Name = "simpleLabelItem1";
			this.simpleLabelItem1.Size = new System.Drawing.Size(295, 18);
			this.simpleLabelItem1.Text = "관리자 비밀번호를 입력하세요!!!";
			this.simpleLabelItem1.TextSize = new System.Drawing.Size(176, 14);
			// 
			// CertPwdForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(421, 160);
			this.Controls.Add(this.lc);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "CertPwdForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "확인";
			((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
			this.lc.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.picPwdIcon.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemLoginImage)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemPassword)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.simpleLabelItem1)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Controls.LayoutControlEx lc;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private DevExpress.XtraEditors.PictureEdit picPwdIcon;
		private DevExpress.XtraLayout.LayoutControlItem lcItemLoginImage;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
		private Controls.TextEditEx txtPassword;
		private DevExpress.XtraLayout.LayoutControlItem lcItemPassword;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
		private Controls.ButtonEx btnCancel;
		private Controls.ButtonEx btnOk;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
		private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem6;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem5;
		private DevExpress.XtraLayout.SimpleLabelItem simpleLabelItem1;
	}
}