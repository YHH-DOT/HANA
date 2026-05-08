namespace GMINMES.View.UserControls
{
    partial class EditInfo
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
            this.lc = new DevExpress.XtraLayout.LayoutControl();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGroupEditInfo = new DevExpress.XtraLayout.LayoutControlGroup();
            this.txtModifyTime = new GMINMES.View.Controls.TextEditEx();
            this.txtCreateTime = new GMINMES.View.Controls.TextEditEx();
            this.txtModifyUser = new GMINMES.View.Controls.TextEditEx();
            this.txtCreateUser = new GMINMES.View.Controls.TextEditEx();
            this.lcItemCreateBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemCreateTime = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemModifyBy = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemModifyTime = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupEditInfo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtModifyTime.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreateTime.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtModifyUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreateUser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCreateBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCreateTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemModifyBy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemModifyTime)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.txtModifyTime);
            this.lc.Controls.Add(this.txtCreateTime);
            this.lc.Controls.Add(this.txtModifyUser);
            this.lc.Controls.Add(this.txtCreateUser);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 0);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(760, 227, 250, 350);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(750, 49);
            this.lc.TabIndex = 0;
            this.lc.Text = "layoutControl1";
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "lcGroupBase";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupEditInfo});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "lcGroupBase";
            this.lcGroupBase.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.lcGroupBase.Size = new System.Drawing.Size(750, 49);
            this.lcGroupBase.Text = "lcGroupBase";
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGroupEditInfo
            // 
            this.lcGroupEditInfo.CustomizationFormText = "lcGroupEditInfo";
            this.lcGroupEditInfo.GroupBordersVisible = false;
            this.lcGroupEditInfo.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemCreateBy,
            this.lcItemCreateTime,
            this.lcItemModifyBy,
            this.lcItemModifyTime});
            this.lcGroupEditInfo.Location = new System.Drawing.Point(0, 0);
            this.lcGroupEditInfo.Name = "lcGroupEditInfo";
            this.lcGroupEditInfo.Padding = new DevExpress.XtraLayout.Utils.Padding(9, 9, 9, 9);
            this.lcGroupEditInfo.Size = new System.Drawing.Size(750, 49);
            this.lcGroupEditInfo.Text = "lcGroupEditInfo";
            this.lcGroupEditInfo.TextVisible = false;
            // 
            // txtModifyTime
            // 
            this.txtModifyTime.Location = new System.Drawing.Point(230, 26);
            this.txtModifyTime.Name = "txtModifyTime";
            this.txtModifyTime.Size = new System.Drawing.Size(518, 20);
            this.txtModifyTime.StyleController = this.lc;
            this.txtModifyTime.TabIndex = 7;
            // 
            // txtCreateTime
            // 
            this.txtCreateTime.Location = new System.Drawing.Point(230, 2);
            this.txtCreateTime.Name = "txtCreateTime";
            this.txtCreateTime.Size = new System.Drawing.Size(518, 20);
            this.txtCreateTime.StyleController = this.lc;
            this.txtCreateTime.TabIndex = 6;
            // 
            // txtModifyUser
            // 
            this.txtModifyUser.Location = new System.Drawing.Point(61, 26);
            this.txtModifyUser.Name = "txtModifyUser";
            this.txtModifyUser.Size = new System.Drawing.Size(165, 20);
            this.txtModifyUser.StyleController = this.lc;
            this.txtModifyUser.TabIndex = 5;
            // 
            // txtCreateUser
            // 
            this.txtCreateUser.Location = new System.Drawing.Point(61, 2);
            this.txtCreateUser.Name = "txtCreateUser";
            this.txtCreateUser.Properties.AllowFocused = false;
            this.txtCreateUser.Properties.ReadOnly = true;
            this.txtCreateUser.Size = new System.Drawing.Size(165, 20);
            this.txtCreateUser.StyleController = this.lc;
            this.txtCreateUser.TabIndex = 4;
            this.txtCreateUser.TabStop = false;
            // 
            // lcItemCreateBy
            // 
            this.lcItemCreateBy.Control = this.txtCreateUser;
            this.lcItemCreateBy.CustomizationFormText = "최초생성: ";
            this.lcItemCreateBy.Location = new System.Drawing.Point(0, 0);
            this.lcItemCreateBy.MaxSize = new System.Drawing.Size(0, 24);
            this.lcItemCreateBy.MinSize = new System.Drawing.Size(114, 24);
            this.lcItemCreateBy.Name = "lcItemCreateBy";
            this.lcItemCreateBy.Size = new System.Drawing.Size(228, 24);
            this.lcItemCreateBy.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemCreateBy.Text = "최초생성: ";
            this.lcItemCreateBy.TextSize = new System.Drawing.Size(56, 14);
            // 
            // lcItemCreateTime
            // 
            this.lcItemCreateTime.Control = this.txtCreateTime;
            this.lcItemCreateTime.CustomizationFormText = "최초생성일시: ";
            this.lcItemCreateTime.Location = new System.Drawing.Point(228, 0);
            this.lcItemCreateTime.MaxSize = new System.Drawing.Size(0, 24);
            this.lcItemCreateTime.MinSize = new System.Drawing.Size(54, 24);
            this.lcItemCreateTime.Name = "lcItemCreateTime";
            this.lcItemCreateTime.Size = new System.Drawing.Size(522, 24);
            this.lcItemCreateTime.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemCreateTime.Text = "최초생성일시: ";
            this.lcItemCreateTime.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemCreateTime.TextToControlDistance = 0;
            this.lcItemCreateTime.TextVisible = false;
            // 
            // lcItemModifyBy
            // 
            this.lcItemModifyBy.Control = this.txtModifyUser;
            this.lcItemModifyBy.CustomizationFormText = "최종수정: ";
            this.lcItemModifyBy.Location = new System.Drawing.Point(0, 24);
            this.lcItemModifyBy.MaxSize = new System.Drawing.Size(0, 25);
            this.lcItemModifyBy.MinSize = new System.Drawing.Size(114, 25);
            this.lcItemModifyBy.Name = "lcItemModifyBy";
            this.lcItemModifyBy.Size = new System.Drawing.Size(228, 25);
            this.lcItemModifyBy.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemModifyBy.Text = "최종수정: ";
            this.lcItemModifyBy.TextSize = new System.Drawing.Size(56, 14);
            // 
            // lcItemModifyTime
            // 
            this.lcItemModifyTime.Control = this.txtModifyTime;
            this.lcItemModifyTime.CustomizationFormText = "최종수정일시: ";
            this.lcItemModifyTime.Location = new System.Drawing.Point(228, 24);
            this.lcItemModifyTime.MaxSize = new System.Drawing.Size(0, 25);
            this.lcItemModifyTime.MinSize = new System.Drawing.Size(54, 25);
            this.lcItemModifyTime.Name = "lcItemModifyTime";
            this.lcItemModifyTime.Size = new System.Drawing.Size(522, 25);
            this.lcItemModifyTime.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemModifyTime.Text = "최종수정일시: ";
            this.lcItemModifyTime.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemModifyTime.TextToControlDistance = 0;
            this.lcItemModifyTime.TextVisible = false;
            // 
            // EditInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lc);
            this.Name = "EditInfo";
            this.Size = new System.Drawing.Size(750, 49);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupEditInfo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtModifyTime.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreateTime.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtModifyUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCreateUser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCreateBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCreateTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemModifyBy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemModifyTime)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private Controls.TextEditEx txtCreateUser;
        private DevExpress.XtraLayout.LayoutControlItem lcItemCreateBy;
        private Controls.TextEditEx txtModifyUser;
        private DevExpress.XtraLayout.LayoutControlItem lcItemModifyBy;
        private Controls.TextEditEx txtCreateTime;
        private DevExpress.XtraLayout.LayoutControlItem lcItemCreateTime;
        private Controls.TextEditEx txtModifyTime;
        private DevExpress.XtraLayout.LayoutControlItem lcItemModifyTime;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupEditInfo;
    }
}
