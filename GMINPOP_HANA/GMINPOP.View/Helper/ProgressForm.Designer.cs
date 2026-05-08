namespace GMINPOP.View.Helper
{
	partial class ProgressForm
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
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.lblCaption = new DevExpress.XtraEditors.LabelControl();
			this.lblMessage = new DevExpress.XtraEditors.LabelControl();
			this.progBar = new DevExpress.XtraEditors.ProgressBarControl();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.progBar.Properties)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.Location = new System.Drawing.Point(12, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(184, 69);
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			// 
			// lblCaption
			// 
			this.lblCaption.Appearance.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
			this.lblCaption.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
			this.lblCaption.Location = new System.Drawing.Point(202, 12);
			this.lblCaption.Name = "lblCaption";
			this.lblCaption.Size = new System.Drawing.Size(366, 20);
			this.lblCaption.TabIndex = 1;
			this.lblCaption.Text = "labelControl1";
			// 
			// lblMessage
			// 
			this.lblMessage.Appearance.Font = new System.Drawing.Font("맑은 고딕", 9F);
			this.lblMessage.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
			this.lblMessage.Location = new System.Drawing.Point(202, 38);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new System.Drawing.Size(366, 15);
			this.lblMessage.TabIndex = 2;
			this.lblMessage.Text = "labelControl1";
			// 
			// progBar
			// 
			this.progBar.Location = new System.Drawing.Point(12, 87);
			this.progBar.Name = "progBar";
			this.progBar.Properties.ShowTitle = true;
			this.progBar.Size = new System.Drawing.Size(556, 28);
			this.progBar.TabIndex = 3;
			// 
			// ProgressForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(580, 130);
			this.ControlBox = true;
			this.Controls.Add(this.progBar);
			this.Controls.Add(this.lblMessage);
			this.Controls.Add(this.lblCaption);
			this.Controls.Add(this.pictureBox1);
			this.Name = "ProgressForm";
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.progBar.Properties)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.PictureBox pictureBox1;
		private DevExpress.XtraEditors.LabelControl lblCaption;
		private DevExpress.XtraEditors.LabelControl lblMessage;
		private DevExpress.XtraEditors.ProgressBarControl progBar;
	}
}