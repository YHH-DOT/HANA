namespace GMINMES.Win
{
	partial class ChangePwdForm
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
			this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
			this.pnlBack = new DevExpress.XtraEditors.PanelControl();
			this.btnCancel = new GMINMES.View.Controls.ButtonEx();
			this.btnConfirm = new GMINMES.View.Controls.ButtonEx();
			this.txtOldPwd = new GMINMES.View.Controls.TextEditEx();
			this.txtNewPwd = new GMINMES.View.Controls.TextEditEx();
			this.txtCnfPwd = new GMINMES.View.Controls.TextEditEx();
			this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
			this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
			this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
			((System.ComponentModel.ISupportInitialize)(this.pnlBack)).BeginInit();
			this.pnlBack.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.txtOldPwd.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtNewPwd.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtCnfPwd.Properties)).BeginInit();
			this.SuspendLayout();
			// 
			// labelControl1
			// 
			this.labelControl1.Location = new System.Drawing.Point(17, 15);
			this.labelControl1.Name = "labelControl1";
			this.labelControl1.Size = new System.Drawing.Size(400, 70);
			this.labelControl1.TabIndex = 4;
			this.labelControl1.Text = "비밀번호를 변경합니다.\r\n[기존 비밀번호]를 입력하고\r\n[변경 비밀번호]를 입력한후\r\n변경 비밀번호를 [확인 비밀번호]에 재 입력하고 [확인]버튼" +
    "을 클릭합니다.\r\n다시 로그인해야 합니다.";
			// 
			// pnlBack
			// 
			this.pnlBack.Controls.Add(this.labelControl4);
			this.pnlBack.Controls.Add(this.labelControl3);
			this.pnlBack.Controls.Add(this.labelControl2);
			this.pnlBack.Controls.Add(this.txtCnfPwd);
			this.pnlBack.Controls.Add(this.txtNewPwd);
			this.pnlBack.Controls.Add(this.txtOldPwd);
			this.pnlBack.Controls.Add(this.btnCancel);
			this.pnlBack.Controls.Add(this.btnConfirm);
			this.pnlBack.Controls.Add(this.labelControl1);
			this.pnlBack.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlBack.Location = new System.Drawing.Point(5, 5);
			this.pnlBack.Name = "pnlBack";
			this.pnlBack.Size = new System.Drawing.Size(441, 245);
			this.pnlBack.TabIndex = 5;
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(234, 204);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 8;
			this.btnCancel.Text = "취소";
			// 
			// btnConfirm
			// 
			this.btnConfirm.Location = new System.Drawing.Point(153, 204);
			this.btnConfirm.Name = "btnConfirm";
			this.btnConfirm.Size = new System.Drawing.Size(75, 23);
			this.btnConfirm.TabIndex = 7;
			this.btnConfirm.Text = "확인";
			// 
			// txtOldPwd
			// 
			this.txtOldPwd.Location = new System.Drawing.Point(109, 107);
			this.txtOldPwd.Name = "txtOldPwd";
			this.txtOldPwd.Properties.PasswordChar = '*';
			this.txtOldPwd.Size = new System.Drawing.Size(303, 20);
			this.txtOldPwd.TabIndex = 9;
			// 
			// txtNewPwd
			// 
			this.txtNewPwd.Location = new System.Drawing.Point(109, 133);
			this.txtNewPwd.Name = "txtNewPwd";
			this.txtNewPwd.Properties.PasswordChar = '*';
			this.txtNewPwd.Size = new System.Drawing.Size(303, 20);
			this.txtNewPwd.TabIndex = 10;
			// 
			// txtCnfPwd
			// 
			this.txtCnfPwd.Location = new System.Drawing.Point(109, 159);
			this.txtCnfPwd.Name = "txtCnfPwd";
			this.txtCnfPwd.Properties.PasswordChar = '*';
			this.txtCnfPwd.Size = new System.Drawing.Size(303, 20);
			this.txtCnfPwd.TabIndex = 11;
			// 
			// labelControl2
			// 
			this.labelControl2.Location = new System.Drawing.Point(27, 110);
			this.labelControl2.Name = "labelControl2";
			this.labelControl2.Size = new System.Drawing.Size(76, 14);
			this.labelControl2.TabIndex = 12;
			this.labelControl2.Text = "기존 비밀번호";
			// 
			// labelControl3
			// 
			this.labelControl3.Location = new System.Drawing.Point(27, 136);
			this.labelControl3.Name = "labelControl3";
			this.labelControl3.Size = new System.Drawing.Size(76, 14);
			this.labelControl3.TabIndex = 13;
			this.labelControl3.Text = "변경 비밀번호";
			// 
			// labelControl4
			// 
			this.labelControl4.Location = new System.Drawing.Point(27, 162);
			this.labelControl4.Name = "labelControl4";
			this.labelControl4.Size = new System.Drawing.Size(76, 14);
			this.labelControl4.TabIndex = 14;
			this.labelControl4.Text = "비밀번호 확인";
			// 
			// ChangePwdForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(451, 255);
			this.Controls.Add(this.pnlBack);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "ChangePwdForm";
			this.Padding = new System.Windows.Forms.Padding(5);
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "비밀번호변경";
			this.VisibleStatusbar = false;
			this.VisibleToolbar = false;
			this.Controls.SetChildIndex(this.pnlBack, 0);
			((System.ComponentModel.ISupportInitialize)(this.pnlBack)).EndInit();
			this.pnlBack.ResumeLayout(false);
			this.pnlBack.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.txtOldPwd.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtNewPwd.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtCnfPwd.Properties)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private DevExpress.XtraEditors.LabelControl labelControl1;
		private DevExpress.XtraEditors.PanelControl pnlBack;
		private View.Controls.ButtonEx btnCancel;
		private View.Controls.ButtonEx btnConfirm;
		private View.Controls.TextEditEx txtOldPwd;
		private View.Controls.TextEditEx txtCnfPwd;
		private View.Controls.TextEditEx txtNewPwd;
		private DevExpress.XtraEditors.LabelControl labelControl2;
		private DevExpress.XtraEditors.LabelControl labelControl3;
		private DevExpress.XtraEditors.LabelControl labelControl4;
	}
}