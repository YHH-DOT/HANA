namespace GMINPOP.View.POP
{
    partial class LogForm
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
            this.layoutControlEx1 = new GMINPOP.View.Controls.LayoutControlEx();
            this.choFile = new GMINPOP.View.Controls.ComboBoxEditEx();
            this.cboPath = new GMINPOP.View.Controls.ComboBoxEditEx();
            this.btnClose = new GMINPOP.View.Controls.ButtonEx();
            this.memLog = new GMINPOP.View.Controls.MemoEditEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.panelControlEx1)).BeginInit();
            this.panelControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).BeginInit();
            this.layoutControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.choFile.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPath.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memLog.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControlEx1
            // 
            this.panelControlEx1.Controls.Add(this.layoutControlEx1);
            // 
            // layoutControlEx1
            // 
            this.layoutControlEx1.AllowCustomization = false;
            this.layoutControlEx1.Controls.Add(this.choFile);
            this.layoutControlEx1.Controls.Add(this.cboPath);
            this.layoutControlEx1.Controls.Add(this.btnClose);
            this.layoutControlEx1.Controls.Add(this.memLog);
            this.layoutControlEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlEx1.Location = new System.Drawing.Point(2, 2);
            this.layoutControlEx1.Name = "layoutControlEx1";
            this.layoutControlEx1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(902, 505, 931, 574);
            this.layoutControlEx1.Root = this.layoutControlGroup1;
            this.layoutControlEx1.Size = new System.Drawing.Size(656, 416);
            this.layoutControlEx1.TabIndex = 0;
            this.layoutControlEx1.Text = "layoutControlEx1";
            // 
            // choFile
            // 
            this.choFile.DisplayMember = null;
            this.choFile.Location = new System.Drawing.Point(253, 12);
            this.choFile.Name = "choFile";
            this.choFile.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.choFile.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.choFile.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.choFile.SelectedValue = null;
            this.choFile.Size = new System.Drawing.Size(391, 20);
            this.choFile.StyleController = this.layoutControlEx1;
            this.choFile.TabIndex = 7;
            this.choFile.ValueMember = null;
            // 
            // cboPath
            // 
            this.cboPath.DisplayMember = null;
            this.cboPath.Location = new System.Drawing.Point(63, 12);
            this.cboPath.Name = "cboPath";
            this.cboPath.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.cboPath.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboPath.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboPath.SelectedValue = null;
            this.cboPath.Size = new System.Drawing.Size(186, 20);
            this.cboPath.StyleController = this.layoutControlEx1;
            this.cboPath.TabIndex = 6;
            this.cboPath.ValueMember = null;
            // 
            // btnClose
            // 
            this.btnClose.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.btnClose.Appearance.Options.UseForeColor = true;
            this.btnClose.Location = new System.Drawing.Point(490, 382);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(154, 22);
            this.btnClose.StyleController = this.layoutControlEx1;
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "닫기";
            this.btnClose.ViewType = GMINPOP.View.Controls.ButtonEx.viewType.None;
            // 
            // memLog
            // 
            this.memLog.Location = new System.Drawing.Point(12, 36);
            this.memLog.Name = "memLog";
            this.memLog.Size = new System.Drawing.Size(632, 342);
            this.memLog.StyleController = this.layoutControlEx1;
            this.memLog.TabIndex = 4;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.emptySpaceItem1,
            this.emptySpaceItem2,
            this.layoutControlItem3,
            this.layoutControlItem4});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(656, 416);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.memLog;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(122, 20);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(636, 346);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.btnClose;
            this.layoutControlItem2.Location = new System.Drawing.Point(478, 370);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(158, 26);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 370);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(318, 26);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(318, 370);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(160, 26);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.cboPath;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(241, 24);
            this.layoutControlItem3.Text = "로그날짜";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(48, 14);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.choFile;
            this.layoutControlItem4.Location = new System.Drawing.Point(241, 0);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(395, 24);
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextVisible = false;
            // 
            // LogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 462);
            this.Name = "LogForm";
            this.Text = "메세지";
            this.Title = "메세지";
            ((System.ComponentModel.ISupportInitialize)(this.panelControlEx1)).EndInit();
            this.panelControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).EndInit();
            this.layoutControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.choFile.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboPath.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memLog.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.LayoutControlEx layoutControlEx1;
        private Controls.ButtonEx btnClose;
        private Controls.MemoEditEx memLog;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private Controls.ComboBoxEditEx choFile;
        private Controls.ComboBoxEditEx cboPath;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
    }
}