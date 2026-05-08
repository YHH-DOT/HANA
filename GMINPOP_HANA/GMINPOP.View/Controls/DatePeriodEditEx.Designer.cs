namespace GMINPOP.View.Controls
{
	partial class DatePeriodEditEx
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

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.lbl = new DevExpress.XtraEditors.LabelControl();
            this.datDateTo = new GMINPOP.View.Controls.DateEditEx();
            this.datDateFr = new GMINPOP.View.Controls.DateEditEx();
            ((System.ComponentModel.ISupportInitialize)(this.datDateTo.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDateTo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDateFr.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDateFr.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl
            // 
            this.lbl.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Horizontal;
            this.lbl.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbl.Location = new System.Drawing.Point(88, 0);
            this.lbl.MinimumSize = new System.Drawing.Size(0, 20);
            this.lbl.Name = "lbl";
            this.lbl.Padding = new System.Windows.Forms.Padding(3, 1, 3, 0);
            this.lbl.Size = new System.Drawing.Size(14, 20);
            this.lbl.TabIndex = 1;
            this.lbl.Text = "--";
            // 
            // datDateTo
            // 
            this.datDateTo.Dock = System.Windows.Forms.DockStyle.Left;
            this.datDateTo.EditValue = "2014-02-20";
            this.datDateTo.EditValueChar10Dash = "2014-02-20";
            this.datDateTo.EditValueChar8 = "20140220";
            this.datDateTo.Location = new System.Drawing.Point(102, 0);
            this.datDateTo.MinimumSize = new System.Drawing.Size(0, 20);
            this.datDateTo.Name = "datDateTo";
            this.datDateTo.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datDateTo.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datDateTo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            this.datDateTo.Size = new System.Drawing.Size(88, 20);
            this.datDateTo.TabIndex = 2;
            // 
            // datDateFr
            // 
            this.datDateFr.Dock = System.Windows.Forms.DockStyle.Left;
            this.datDateFr.EditValue = "2014-02-20";
            this.datDateFr.EditValueChar10Dash = "2014-02-20";
            this.datDateFr.EditValueChar8 = "20140220";
            this.datDateFr.Location = new System.Drawing.Point(0, 0);
            this.datDateFr.MinimumSize = new System.Drawing.Size(0, 20);
            this.datDateFr.Name = "datDateFr";
            this.datDateFr.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datDateFr.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.datDateFr.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            this.datDateFr.Size = new System.Drawing.Size(88, 20);
            this.datDateFr.TabIndex = 0;
            // 
            // DatePeriodEditEx
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.datDateTo);
            this.Controls.Add(this.lbl);
            this.Controls.Add(this.datDateFr);
            this.MinimumSize = new System.Drawing.Size(0, 20);
            this.Name = "DatePeriodEditEx";
            this.Size = new System.Drawing.Size(190, 20);
            ((System.ComponentModel.ISupportInitialize)(this.datDateTo.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDateTo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDateFr.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datDateFr.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private DateEditEx datDateFr;
		private DevExpress.XtraEditors.LabelControl lbl;
		private DateEditEx datDateTo;
	}
}
