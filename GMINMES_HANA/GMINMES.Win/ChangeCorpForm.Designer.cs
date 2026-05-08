namespace GMINMES.Win
{
	partial class ChangeCorpForm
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
			this.lupCorpCd = new GMINMES.View.Controls.LookUpEditEx();
			this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
			this.btnConfirm = new GMINMES.View.Controls.ButtonEx();
			this.btnCancel = new GMINMES.View.Controls.ButtonEx();
			((System.ComponentModel.ISupportInitialize)(this.pnlBack)).BeginInit();
			this.pnlBack.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.lupCorpCd.Properties)).BeginInit();
			this.SuspendLayout();
			// 
			// labelControl1
			// 
			this.labelControl1.Location = new System.Drawing.Point(75, 21);
			this.labelControl1.Name = "labelControl1";
			this.labelControl1.Size = new System.Drawing.Size(160, 28);
			this.labelControl1.TabIndex = 4;
			this.labelControl1.Text = "회사코드를 변경합니다.\r\n관리자만 변경할 수 있습니다.";
			// 
			// pnlBack
			// 
			this.pnlBack.Controls.Add(this.btnCancel);
			this.pnlBack.Controls.Add(this.btnConfirm);
			this.pnlBack.Controls.Add(this.labelControl2);
			this.pnlBack.Controls.Add(this.lupCorpCd);
			this.pnlBack.Controls.Add(this.labelControl1);
			this.pnlBack.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlBack.Location = new System.Drawing.Point(5, 5);
			this.pnlBack.Name = "pnlBack";
			this.pnlBack.Size = new System.Drawing.Size(356, 195);
			this.pnlBack.TabIndex = 5;
			// 
			// lupCorpCd
			// 
			this.lupCorpCd.DataSource = null;
			this.lupCorpCd.DisplayMember = "";
			this.lupCorpCd.Location = new System.Drawing.Point(75, 69);
			this.lupCorpCd.Name = "lupCorpCd";
			this.lupCorpCd.NullText = "[EditValue is null]";
			this.lupCorpCd.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
			this.lupCorpCd.SelectedIndex = -1;
			this.lupCorpCd.Size = new System.Drawing.Size(234, 20);
			this.lupCorpCd.TabIndex = 5;
			this.lupCorpCd.ValueMember = "";
			// 
			// labelControl2
			// 
			this.labelControl2.Location = new System.Drawing.Point(21, 72);
			this.labelControl2.Name = "labelControl2";
			this.labelControl2.Size = new System.Drawing.Size(48, 14);
			this.labelControl2.TabIndex = 6;
			this.labelControl2.Text = "회사선택";
			// 
			// btnConfirm
			// 
			this.btnConfirm.Location = new System.Drawing.Point(153, 139);
			this.btnConfirm.Name = "btnConfirm";
			this.btnConfirm.Size = new System.Drawing.Size(75, 23);
			this.btnConfirm.TabIndex = 7;
			this.btnConfirm.Text = "확인";
			// 
			// btnCancel
			// 
			this.btnCancel.Location = new System.Drawing.Point(234, 139);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(75, 23);
			this.btnCancel.TabIndex = 8;
			this.btnCancel.Text = "취소";
			// 
			// ChangeCorpForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(366, 205);
			this.Controls.Add(this.pnlBack);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "ChangeCorpForm";
			this.Padding = new System.Windows.Forms.Padding(5);
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "회사변경";
			this.VisibleStatusbar = false;
			this.VisibleToolbar = false;
			this.Controls.SetChildIndex(this.pnlBack, 0);
			((System.ComponentModel.ISupportInitialize)(this.pnlBack)).EndInit();
			this.pnlBack.ResumeLayout(false);
			this.pnlBack.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.lupCorpCd.Properties)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private DevExpress.XtraEditors.LabelControl labelControl1;
		private DevExpress.XtraEditors.PanelControl pnlBack;
		private View.Controls.LookUpEditEx lupCorpCd;
		private DevExpress.XtraEditors.LabelControl labelControl2;
		private View.Controls.ButtonEx btnCancel;
		private View.Controls.ButtonEx btnConfirm;
	}
}