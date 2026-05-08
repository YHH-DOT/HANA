namespace GMINMES.Win
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.lblSetting = new DevExpress.XtraEditors.LabelControl();
            this.lblCancel = new DevExpress.XtraEditors.LabelControl();
            this.btnLogOn = new System.Windows.Forms.Button();
            this.lupCorpCd = new GMINMES.View.Controls.LookUpEditEx();
            this.txtLoginId = new GMINMES.View.Controls.TextEditEx();
            this.txtPassword = new GMINMES.View.Controls.TextEditEx();
            this.chkRemember = new GMINMES.View.Controls.CheckEditEx();
            ((System.ComponentModel.ISupportInitialize)(this.lupCorpCd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLoginId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkRemember.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(90, 317);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(52, 18);
            this.labelControl1.TabIndex = 11;
            this.labelControl1.Text = "회사선택";
            this.labelControl1.Visible = false;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(100, 343);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(39, 18);
            this.labelControl2.TabIndex = 13;
            this.labelControl2.Text = "아이디";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(88, 370);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(52, 18);
            this.labelControl3.TabIndex = 14;
            this.labelControl3.Text = "비밀번호";
            // 
            // lblSetting
            // 
            this.lblSetting.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblSetting.Location = new System.Drawing.Point(526, 430);
            this.lblSetting.Name = "lblSetting";
            this.lblSetting.Size = new System.Drawing.Size(26, 18);
            this.lblSetting.TabIndex = 6;
            this.lblSetting.Text = "설정";
            // 
            // lblCancel
            // 
            this.lblCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCancel.Location = new System.Drawing.Point(564, 430);
            this.lblCancel.Name = "lblCancel";
            this.lblCancel.Size = new System.Drawing.Size(26, 18);
            this.lblCancel.TabIndex = 7;
            this.lblCancel.Text = "취소";
            // 
            // btnLogOn
            // 
            this.btnLogOn.BackColor = System.Drawing.Color.White;
            this.btnLogOn.BackgroundImage = global::GMINMES.Win.Properties.Resources.loginbutton23;
            this.btnLogOn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnLogOn.FlatAppearance.BorderSize = 0;
            this.btnLogOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOn.Location = new System.Drawing.Point(346, 340);
            this.btnLogOn.Name = "btnLogOn";
            this.btnLogOn.Size = new System.Drawing.Size(48, 48);
            this.btnLogOn.TabIndex = 4;
            this.btnLogOn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogOn.UseVisualStyleBackColor = false;
            // 
            // lupCorpCd
            // 
            this.lupCorpCd.DataSource = null;
            this.lupCorpCd.DisplayMember = "";
            this.lupCorpCd.EnterMoveNextControl = true;
            this.lupCorpCd.Location = new System.Drawing.Point(156, 314);
            this.lupCorpCd.Name = "lupCorpCd";
            this.lupCorpCd.NullText = "[EditValue is null]";
            this.lupCorpCd.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupCorpCd.SelectedIndex = -1;
            this.lupCorpCd.Size = new System.Drawing.Size(177, 24);
            this.lupCorpCd.TabIndex = 1;
            this.lupCorpCd.ValueMember = "";
            // 
            // txtLoginId
            // 
            this.txtLoginId.EnterMoveNextControl = true;
            this.txtLoginId.Location = new System.Drawing.Point(156, 340);
            this.txtLoginId.Name = "txtLoginId";
            this.txtLoginId.Properties.NullText = "접속 아이디를 입력하세요";
            this.txtLoginId.Size = new System.Drawing.Size(177, 24);
            this.txtLoginId.TabIndex = 2;
            this.txtLoginId.text = false;
            // 
            // txtPassword
            // 
            this.txtPassword.EnterMoveNextControl = true;
            this.txtPassword.Location = new System.Drawing.Point(156, 367);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Properties.NullText = "비밀번호를 입력하세요";
            this.txtPassword.Properties.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(177, 24);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.text = false;
            // 
            // chkRemember
            // 
            this.chkRemember.EditValue = "N";
            this.chkRemember.EnterMoveNextControl = true;
            this.chkRemember.Location = new System.Drawing.Point(139, 393);
            this.chkRemember.Name = "chkRemember";
            this.chkRemember.NText = null;
            this.chkRemember.Properties.AutoWidth = true;
            this.chkRemember.Properties.Caption = "아이디 저장";
            this.chkRemember.Properties.FullFocusRect = true;
            this.chkRemember.Properties.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked;
            this.chkRemember.Properties.ValueChecked = "Y";
            this.chkRemember.Properties.ValueUnchecked = "N";
            this.chkRemember.Size = new System.Drawing.Size(92, 22);
            this.chkRemember.TabIndex = 5;
            this.chkRemember.YText = null;
            // 
            // LoginForm
            // 
            this.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Tile;
            this.BackgroundImageStore = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImageStore")));
            this.ClientSize = new System.Drawing.Size(599, 450);
            this.Controls.Add(this.lblCancel);
            this.Controls.Add(this.lblSetting);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.lupCorpCd);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.btnLogOn);
            this.Controls.Add(this.txtLoginId);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkRemember);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.lupCorpCd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtLoginId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkRemember.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

		private GMINMES.View.Controls.TextEditEx txtLoginId;
		private GMINMES.View.Controls.TextEditEx txtPassword;
		private GMINMES.View.Controls.CheckEditEx chkRemember;
		private System.Windows.Forms.Button btnLogOn;
		private DevExpress.XtraEditors.LabelControl labelControl1;
		private View.Controls.LookUpEditEx lupCorpCd;
		private DevExpress.XtraEditors.LabelControl labelControl2;
		private DevExpress.XtraEditors.LabelControl labelControl3;
		private DevExpress.XtraEditors.LabelControl lblSetting;
		private DevExpress.XtraEditors.LabelControl lblCancel;
    }
}