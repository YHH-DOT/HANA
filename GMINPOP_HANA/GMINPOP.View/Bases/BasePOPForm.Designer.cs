namespace GMINPOP.View.Bases
{
    partial class BasePOPForm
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
            this.lcPOPRoot = new GMINPOP.View.Controls.LayoutControlEx();
            this.panelControlEx1 = new GMINPOP.View.Controls.PanelControlEx();
            this.lblTitle = new GMINPOP.View.Controls.LabelControlEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lcPOPRoot)).BeginInit();
            this.lcPOPRoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControlEx1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lcPOPRoot
            // 
            this.lcPOPRoot.AllowCustomization = false;
            this.lcPOPRoot.BackColor = System.Drawing.Color.Black;
            this.lcPOPRoot.Controls.Add(this.panelControlEx1);
            this.lcPOPRoot.Controls.Add(this.lblTitle);
            this.lcPOPRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lcPOPRoot.Location = new System.Drawing.Point(0, 0);
            this.lcPOPRoot.Name = "lcPOPRoot";
            this.lcPOPRoot.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(798, 200, 250, 350);
            this.lcPOPRoot.Root = this.layoutControlGroup1;
            this.lcPOPRoot.Size = new System.Drawing.Size(617, 429);
            this.lcPOPRoot.TabIndex = 0;
            this.lcPOPRoot.Text = "layoutControlEx1";
            this.lcPOPRoot.Paint += new System.Windows.Forms.PaintEventHandler(this.lcPOPRoot_Paint);
            // 
            // panelControlEx1
            // 
            this.panelControlEx1.Location = new System.Drawing.Point(12, 44);
            this.panelControlEx1.Margin = new System.Windows.Forms.Padding(0);
            this.panelControlEx1.Name = "panelControlEx1";
            this.panelControlEx1.Size = new System.Drawing.Size(593, 373);
            this.panelControlEx1.TabIndex = 5;
            // 
            // lblTitle
            // 
            this.lblTitle.Appearance.Font = new System.Drawing.Font("Tahoma", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.lblTitle.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblTitle.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(593, 28);
            this.lblTitle.StyleController = this.lcPOPRoot;
            this.lblTitle.TabIndex = 4;
            this.lblTitle.ViewType = GMINPOP.View.Controls.LabelControlEx.viewType.PopupFormTitle;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.AppearanceGroup.BorderColor = System.Drawing.Color.Red;
            this.layoutControlGroup1.AppearanceGroup.Options.UseBorderColor = true;
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(617, 429);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.lblTitle;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(597, 32);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.panelControlEx1;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 32);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(597, 377);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // BasePOPForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(617, 429);
            this.Controls.Add(this.lcPOPRoot);
            this.Name = "BasePOPForm";
            this.Text = "BasePOPForm";
            ((System.ComponentModel.ISupportInitialize)(this.lcPOPRoot)).EndInit();
            this.lcPOPRoot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.panelControlEx1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.LayoutControlEx lcPOPRoot;
        private Controls.LabelControlEx lblTitle;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        protected Controls.PanelControlEx panelControlEx1;
    }
}