namespace GMINMES.View.UserControls
{
	partial class FindTextEdit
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
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            this.lblEtcLabel = new DevExpress.XtraEditors.LabelControl();
            this.pnlSeperator = new DevExpress.XtraEditors.PanelControl();
            this.txtCodeNm = new GMINMES.View.Controls.ButtonEditEx();
            this.txtCodeId = new GMINMES.View.Controls.TextEditEx();
            this.txtEtcValue = new GMINMES.View.Controls.TextEditEx();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSeperator)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeId.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEtcValue.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblEtcLabel
            // 
            this.lblEtcLabel.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblEtcLabel.Location = new System.Drawing.Point(391, 0);
            this.lblEtcLabel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lblEtcLabel.MinimumSize = new System.Drawing.Size(0, 26);
            this.lblEtcLabel.Name = "lblEtcLabel";
            this.lblEtcLabel.Padding = new System.Windows.Forms.Padding(3, 4, 3, 0);
            this.lblEtcLabel.Size = new System.Drawing.Size(32, 26);
            this.lblEtcLabel.TabIndex = 0;
            this.lblEtcLabel.Text = "명칭";
            // 
            // pnlSeperator
            // 
            this.pnlSeperator.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlSeperator.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSeperator.Location = new System.Drawing.Point(287, 0);
            this.pnlSeperator.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlSeperator.MinimumSize = new System.Drawing.Size(0, 26);
            this.pnlSeperator.Name = "pnlSeperator";
            this.pnlSeperator.Size = new System.Drawing.Size(1, 26);
            this.pnlSeperator.TabIndex = 3;
            // 
            // txtCodeNm
            // 
            this.txtCodeNm.DataValue = null;
            this.txtCodeNm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCodeNm.EnterMoveNextControl = true;
            this.txtCodeNm.Location = new System.Drawing.Point(0, 0);
            this.txtCodeNm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCodeNm.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtCodeNm.Name = "txtCodeNm";
            this.txtCodeNm.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete, "Delete", -1, true, true, false, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "Delete", null, null, DevExpress.Utils.ToolTipAnchor.Default)});
            this.txtCodeNm.Size = new System.Drawing.Size(287, 24);
            this.txtCodeNm.TabIndex = 2;
            // 
            // txtCodeId
            // 
            this.txtCodeId.Dock = System.Windows.Forms.DockStyle.Right;
            this.txtCodeId.EnterMoveNextControl = true;
            this.txtCodeId.Location = new System.Drawing.Point(288, 0);
            this.txtCodeId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCodeId.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtCodeId.Name = "txtCodeId";
            this.txtCodeId.Properties.AllowFocused = false;
            this.txtCodeId.Size = new System.Drawing.Size(103, 24);
            this.txtCodeId.TabIndex = 1;
            this.txtCodeId.TabStop = false;
            // 
            // txtEtcValue
            // 
            this.txtEtcValue.Dock = System.Windows.Forms.DockStyle.Right;
            this.txtEtcValue.EnterMoveNextControl = true;
            this.txtEtcValue.Location = new System.Drawing.Point(423, 0);
            this.txtEtcValue.Margin = new System.Windows.Forms.Padding(0);
            this.txtEtcValue.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtEtcValue.Name = "txtEtcValue";
            this.txtEtcValue.Properties.AllowFocused = false;
            this.txtEtcValue.Properties.ReadOnly = true;
            this.txtEtcValue.Size = new System.Drawing.Size(34, 24);
            this.txtEtcValue.TabIndex = 2;
            this.txtEtcValue.TabStop = false;
            // 
            // FindTextEdit
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.txtCodeNm);
            this.Controls.Add(this.pnlSeperator);
            this.Controls.Add(this.txtCodeId);
            this.Controls.Add(this.lblEtcLabel);
            this.Controls.Add(this.txtEtcValue);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(0, 26);
            this.Name = "FindTextEdit";
            this.Size = new System.Drawing.Size(457, 26);
            ((System.ComponentModel.ISupportInitialize)(this.pnlSeperator)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeId.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEtcValue.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		public Controls.ButtonEditEx txtCodeNm;
		private DevExpress.XtraEditors.PanelControl pnlSeperator;
        public DevExpress.XtraEditors.LabelControl lblEtcLabel;
        public Controls.TextEditEx txtEtcValue;
        public Controls.TextEditEx txtCodeId;
    }
}
