namespace GMINMES.View.PM
{
    partial class PM710110E10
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
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.txtDataRegntNm = new GMINMES.View.Controls.TextEditEx();
            this.txtDataRegdt = new GMINMES.View.Controls.TextEditEx();
            this.gridEx = new GMINMES.View.UserControls.EditListView();
            this.memRemk = new GMINMES.View.Controls.MemoEditEx();
            this.txtMowaNo = new GMINMES.View.Controls.TextEditEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemMowaNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemRemk = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupMoveItemAndPart = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemDataRegdt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemDataRegntNm = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDataRegntNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDataRegdt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.memRemk.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMowaNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMowaNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRemk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMoveItemAndPart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDataRegdt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDataRegntNm)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.txtDataRegntNm);
            this.lc.Controls.Add(this.txtDataRegdt);
            this.lc.Controls.Add(this.gridEx);
            this.lc.Controls.Add(this.memRemk);
            this.lc.Controls.Add(this.txtMowaNo);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1405, 137, 354, 595);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(884, 490);
            this.lc.TabIndex = 4;
            this.lc.Text = "LC";
            // 
            // txtDataRegntNm
            // 
            this.txtDataRegntNm.EnterMoveNextControl = true;
            this.txtDataRegntNm.Location = new System.Drawing.Point(557, 446);
            this.txtDataRegntNm.Name = "txtDataRegntNm";
            this.txtDataRegntNm.Size = new System.Drawing.Size(303, 20);
            this.txtDataRegntNm.StyleController = this.lc;
            this.txtDataRegntNm.TabIndex = 8;
            // 
            // txtDataRegdt
            // 
            this.txtDataRegdt.EnterMoveNextControl = true;
            this.txtDataRegdt.Location = new System.Drawing.Point(137, 446);
            this.txtDataRegdt.Name = "txtDataRegdt";
            this.txtDataRegdt.Size = new System.Drawing.Size(303, 20);
            this.txtDataRegdt.StyleController = this.lc;
            this.txtDataRegdt.TabIndex = 7;
            // 
            // gridEx
            // 
            this.gridEx.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.gridEx.Appearance.Options.UseBackColor = true;
            this.gridEx.BarToolsVisiBle = true;
            this.gridEx.ButtonAddCaption = "추가";
            this.gridEx.ButtonAddEnabled = true;
            this.gridEx.ButtonAddVisible = true;
            this.gridEx.ButtonDeleteCaption = "삭제";
            this.gridEx.ButtonDeleteEnabled = true;
            this.gridEx.ButtonDeleteVisible = true;
            this.gridEx.ButtonExportCaption = "엑셀변환";
            this.gridEx.ButtonExportEnabled = true;
            this.gridEx.ButtonExportVisible = true;
            this.gridEx.ButtonLinkCaption = "연결추가";
            this.gridEx.ButtonLinkEnabled = true;
            this.gridEx.ButtonLinkVisible = true;
            this.gridEx.ButtonUnlinkCaption = "연결제거";
            this.gridEx.ButtonUnlinkEnabled = true;
            this.gridEx.ButtonUnlinkVisible = true;
            this.gridEx.DataSource = null;
            this.gridEx.Location = new System.Drawing.Point(24, 133);
            this.gridEx.Name = "gridEx";
            this.gridEx.Size = new System.Drawing.Size(836, 283);
            this.gridEx.TabIndex = 6;
            this.gridEx.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // memRemk
            // 
            this.memRemk.Location = new System.Drawing.Point(125, 38);
            this.memRemk.Name = "memRemk";
            this.memRemk.Size = new System.Drawing.Size(747, 60);
            this.memRemk.StyleController = this.lc;
            this.memRemk.TabIndex = 5;
            // 
            // txtMowaNo
            // 
            this.txtMowaNo.EnterMoveNextControl = true;
            this.txtMowaNo.Location = new System.Drawing.Point(125, 12);
            this.txtMowaNo.Name = "txtMowaNo";
            this.txtMowaNo.Size = new System.Drawing.Size(315, 20);
            this.txtMowaNo.StyleController = this.lc;
            this.txtMowaNo.TabIndex = 4;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "lcGroupBase";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemMowaNo,
            this.lcItemRemk,
            this.lcGroupMoveItemAndPart,
            this.emptySpaceItem1,
            this.simpleSeparator1,
            this.simpleSeparator2,
            this.layoutControlGroup1});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(884, 490);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcItemMowaNo
            // 
            this.lcItemMowaNo.Control = this.txtMowaNo;
            this.lcItemMowaNo.Location = new System.Drawing.Point(0, 0);
            this.lcItemMowaNo.Name = "lcItemMowaNo";
            this.lcItemMowaNo.Size = new System.Drawing.Size(432, 24);
            this.lcItemMowaNo.TextSize = new System.Drawing.Size(110, 14);
            // 
            // lcItemRemk
            // 
            this.lcItemRemk.Control = this.memRemk;
            this.lcItemRemk.Location = new System.Drawing.Point(0, 26);
            this.lcItemRemk.Name = "lcItemRemk";
            this.lcItemRemk.Size = new System.Drawing.Size(864, 64);
            this.lcItemRemk.TextSize = new System.Drawing.Size(110, 14);
            // 
            // lcGroupMoveItemAndPart
            // 
            this.lcGroupMoveItemAndPart.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem3});
            this.lcGroupMoveItemAndPart.Location = new System.Drawing.Point(0, 90);
            this.lcGroupMoveItemAndPart.Name = "lcGroupMoveItemAndPart";
            this.lcGroupMoveItemAndPart.Size = new System.Drawing.Size(864, 330);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.gridEx;
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(840, 287);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(432, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(432, 24);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 24);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(864, 2);
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.Location = new System.Drawing.Point(0, 420);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(864, 2);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemDataRegdt,
            this.lcItemDataRegntNm});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 422);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(864, 48);
            this.layoutControlGroup1.TextVisible = false;
            this.layoutControlGroup1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lcItemDataRegdt
            // 
            this.lcItemDataRegdt.Control = this.txtDataRegdt;
            this.lcItemDataRegdt.Location = new System.Drawing.Point(0, 0);
            this.lcItemDataRegdt.Name = "lcItemDataRegdt";
            this.lcItemDataRegdt.Size = new System.Drawing.Size(420, 24);
            this.lcItemDataRegdt.TextSize = new System.Drawing.Size(110, 14);
            // 
            // lcItemDataRegntNm
            // 
            this.lcItemDataRegntNm.Control = this.txtDataRegntNm;
            this.lcItemDataRegntNm.Location = new System.Drawing.Point(420, 0);
            this.lcItemDataRegntNm.Name = "lcItemDataRegntNm";
            this.lcItemDataRegntNm.Size = new System.Drawing.Size(420, 24);
            this.lcItemDataRegntNm.TextSize = new System.Drawing.Size(110, 14);
            // 
            // PM710110E10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 562);
            this.Controls.Add(this.lc);
            this.Name = "PM710110E10";
            this.Text = "창고이동";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtDataRegntNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtDataRegdt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.memRemk.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMowaNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMowaNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRemk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMoveItemAndPart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDataRegdt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDataRegntNm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private Controls.MemoEditEx memRemk;
        private Controls.TextEditEx txtMowaNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemMowaNo;
        private UserControls.EditListView gridEx;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRemk;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupMoveItemAndPart;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private Controls.TextEditEx txtDataRegntNm;
        private Controls.TextEditEx txtDataRegdt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemDataRegdt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemDataRegntNm;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
    }
}