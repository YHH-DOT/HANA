namespace GMINMES.View.ZipCode
{
	partial class ZipCodeEditEx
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ZipCodeEditEx));
			DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
			this.lbl1 = new DevExpress.XtraEditors.LabelControl();
			this.txtZipCode = new GMINMES.View.Controls.ButtonEditEx();
			this.txtAddr1 = new GMINMES.View.Controls.TextEditEx();
			this.lbl2 = new DevExpress.XtraEditors.LabelControl();
			this.lbl3 = new DevExpress.XtraEditors.LabelControl();
			this.txtAddr2 = new GMINMES.View.Controls.TextEditEx();
			((System.ComponentModel.ISupportInitialize)(this.txtZipCode.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtAddr1.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtAddr2.Properties)).BeginInit();
			this.SuspendLayout();
			// 
			// lbl1
			// 
			this.lbl1.Location = new System.Drawing.Point(18, 6);
			this.lbl1.Name = "lbl1";
			this.lbl1.Size = new System.Drawing.Size(52, 14);
			this.lbl1.TabIndex = 0;
			this.lbl1.Text = "우편번호:";
			// 
			// txtZipCode
			// 
			this.txtZipCode.Location = new System.Drawing.Point(76, 2);
			this.txtZipCode.Name = "txtZipCode";
			this.txtZipCode.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "검색", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleLeft, ((System.Drawing.Image)(resources.GetObject("txtZipCode.Properties.Buttons"))), new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)), serializableAppearanceObject1, "", null, null, true)});
			this.txtZipCode.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
			this.txtZipCode.Size = new System.Drawing.Size(133, 22);
			this.txtZipCode.TabIndex = 1;
			// 
			// txtAddr1
			// 
			this.txtAddr1.Enabled = false;
			this.txtAddr1.Location = new System.Drawing.Point(76, 26);
			this.txtAddr1.Name = "txtAddr1";
			this.txtAddr1.Size = new System.Drawing.Size(344, 20);
			this.txtAddr1.TabIndex = 2;
			// 
			// lbl2
			// 
			this.lbl2.Location = new System.Drawing.Point(42, 29);
			this.lbl2.Name = "lbl2";
			this.lbl2.Size = new System.Drawing.Size(28, 14);
			this.lbl2.TabIndex = 3;
			this.lbl2.Text = "주소:";
			// 
			// lbl3
			// 
			this.lbl3.Location = new System.Drawing.Point(18, 51);
			this.lbl3.Name = "lbl3";
			this.lbl3.Size = new System.Drawing.Size(52, 14);
			this.lbl3.TabIndex = 4;
			this.lbl3.Text = "상세주소:";
			// 
			// txtAddr2
			// 
			this.txtAddr2.Location = new System.Drawing.Point(76, 48);
			this.txtAddr2.Name = "txtAddr2";
			this.txtAddr2.Size = new System.Drawing.Size(344, 20);
			this.txtAddr2.TabIndex = 5;
			// 
			// ZipCodeEditEx
			// 
			this.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.Appearance.Options.UseBackColor = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.txtAddr2);
			this.Controls.Add(this.lbl3);
			this.Controls.Add(this.lbl2);
			this.Controls.Add(this.txtAddr1);
			this.Controls.Add(this.txtZipCode);
			this.Controls.Add(this.lbl1);
			this.Name = "ZipCodeEditEx";
			this.Size = new System.Drawing.Size(420, 70);
			((System.ComponentModel.ISupportInitialize)(this.txtZipCode.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtAddr1.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtAddr2.Properties)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private DevExpress.XtraEditors.LabelControl lbl1;
		private Controls.ButtonEditEx txtZipCode;
		private Controls.TextEditEx txtAddr1;
		private DevExpress.XtraEditors.LabelControl lbl2;
		private DevExpress.XtraEditors.LabelControl lbl3;
		private Controls.TextEditEx txtAddr2;


	}
}
