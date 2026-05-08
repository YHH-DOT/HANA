namespace GMINMES.View.Bases
{
	partial class BaseFindForm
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
			this.barManager = new DevExpress.XtraBars.BarManager();
			this.barStatusbar = new DevExpress.XtraBars.Bar();
			this.barStaticItemMessage = new DevExpress.XtraBars.BarStaticItem();
			this.barStaticItemRecordCount = new DevExpress.XtraBars.BarStaticItem();
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
			this.SuspendLayout();
			// 
			// barManager
			// 
			this.barManager.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.barStatusbar});
			this.barManager.DockControls.Add(this.barDockControlTop);
			this.barManager.DockControls.Add(this.barDockControlBottom);
			this.barManager.DockControls.Add(this.barDockControlLeft);
			this.barManager.DockControls.Add(this.barDockControlRight);
			this.barManager.Form = this;
			this.barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barStaticItemMessage,
            this.barStaticItemRecordCount});
			this.barManager.MaxItemId = 2;
			this.barManager.StatusBar = this.barStatusbar;
			// 
			// barStatusbar
			// 
			this.barStatusbar.BarName = "Status bar";
			this.barStatusbar.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
			this.barStatusbar.DockCol = 0;
			this.barStatusbar.DockRow = 0;
			this.barStatusbar.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
			this.barStatusbar.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barStaticItemMessage),
            new DevExpress.XtraBars.LinkPersistInfo(this.barStaticItemRecordCount)});
			this.barStatusbar.OptionsBar.AllowQuickCustomization = false;
			this.barStatusbar.OptionsBar.DrawDragBorder = false;
			this.barStatusbar.OptionsBar.UseWholeRow = true;
			this.barStatusbar.Text = "Status bar";
			// 
			// barStaticItemMessage
			// 
			this.barStaticItemMessage.AutoSize = DevExpress.XtraBars.BarStaticItemSize.Spring;
			this.barStaticItemMessage.Caption = "[메시지]";
			this.barStaticItemMessage.Id = 0;
			this.barStaticItemMessage.Name = "barStaticItemMessage";
			this.barStaticItemMessage.TextAlignment = System.Drawing.StringAlignment.Near;
			this.barStaticItemMessage.Width = 32;
			// 
			// barStaticItemRecordCount
			// 
			this.barStaticItemRecordCount.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
			this.barStaticItemRecordCount.Caption = "[조회건수]";
			this.barStaticItemRecordCount.Id = 1;
			this.barStaticItemRecordCount.Name = "barStaticItemRecordCount";
			this.barStaticItemRecordCount.TextAlignment = System.Drawing.StringAlignment.Near;
			// 
			// barDockControlTop
			// 
			this.barDockControlTop.CausesValidation = false;
			this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
			this.barDockControlTop.Size = new System.Drawing.Size(584, 0);
			// 
			// barDockControlBottom
			// 
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 337);
			this.barDockControlBottom.Size = new System.Drawing.Size(584, 25);
			// 
			// barDockControlLeft
			// 
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 0);
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 337);
			// 
			// barDockControlRight
			// 
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(584, 0);
			this.barDockControlRight.Size = new System.Drawing.Size(0, 337);
			// 
			// BaseFindForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(584, 362);
			this.Controls.Add(this.barDockControlLeft);
			this.Controls.Add(this.barDockControlRight);
			this.Controls.Add(this.barDockControlBottom);
			this.Controls.Add(this.barDockControlTop);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "BaseFindForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "BaseFindForm";
			((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private DevExpress.XtraBars.BarManager barManager;
		private DevExpress.XtraBars.Bar barStatusbar;
		private DevExpress.XtraBars.BarStaticItem barStaticItemMessage;
		private DevExpress.XtraBars.BarStaticItem barStaticItemRecordCount;
		private DevExpress.XtraBars.BarDockControl barDockControlTop;
		private DevExpress.XtraBars.BarDockControl barDockControlBottom;
		private DevExpress.XtraBars.BarDockControl barDockControlLeft;
		private DevExpress.XtraBars.BarDockControl barDockControlRight;
	}
}