namespace GMINMES.View.CD
{
    partial class CD140110L10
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
            this.components = new System.ComponentModel.Container();
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.txtParentCdDs = new GMINMES.View.Controls.MemoEditEx();
            this.gridM01 = new GMINMES.View.UserControls.EditListView();
            this.btnDelete = new GMINMES.View.Controls.ButtonEx();
            this.txtCodeParentNm = new GMINMES.View.Controls.TextEditEx();
            this.txtCodeParentCd = new GMINMES.View.Controls.TextEditEx();
            this.gridM10 = new GMINMES.View.UserControls.EditListView();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
            this.lcGroupParent = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGroupParentSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupChild = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupChildSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemCodeParentCd2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemCodeParentNm = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemParentCdDs = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtParentCdDs.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeParentNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeParentCd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupParent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupParentSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupChild)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupChildSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCodeParentCd2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCodeParentNm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemParentCdDs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.txtParentCdDs);
            this.lc.Controls.Add(this.gridM01);
            this.lc.Controls.Add(this.btnDelete);
            this.lc.Controls.Add(this.txtCodeParentNm);
            this.lc.Controls.Add(this.txtCodeParentCd);
            this.lc.Controls.Add(this.gridM10);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem5});
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(729, 330, 805, 562);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1125, 635);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // txtParentCdDs
            // 
            this.txtParentCdDs.Location = new System.Drawing.Point(408, 77);
            this.txtParentCdDs.Name = "txtParentCdDs";
            this.txtParentCdDs.Size = new System.Drawing.Size(461, 46);
            this.txtParentCdDs.StyleController = this.lc;
            this.txtParentCdDs.TabIndex = 45;
            // 
            // gridM01
            // 
            this.gridM01.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.gridM01.Appearance.Options.UseBackColor = true;
            this.gridM01.BarToolsVisiBle = false;
            this.gridM01.ButtonAddCaption = "추가[Ctrl + Ins]";
            this.gridM01.ButtonAddEnabled = true;
            this.gridM01.ButtonAddVisible = true;
            this.gridM01.ButtonDeleteCaption = "삭제[Ctrl + Del]";
            this.gridM01.ButtonDeleteEnabled = true;
            this.gridM01.ButtonDeleteVisible = true;
            this.gridM01.ButtonExportCaption = "엑셀변환";
            this.gridM01.ButtonExportEnabled = true;
            this.gridM01.ButtonExportVisible = true;
            this.gridM01.ButtonLinkCaption = "연결추가";
            this.gridM01.ButtonLinkEnabled = true;
            this.gridM01.ButtonLinkVisible = true;
            this.gridM01.ButtonUnlinkCaption = "연결제거";
            this.gridM01.ButtonUnlinkEnabled = true;
            this.gridM01.ButtonUnlinkVisible = true;
            this.gridM01.DataSource = null;
            this.gridM01.Location = new System.Drawing.Point(24, 80);
            this.gridM01.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gridM01.Name = "gridM01";
            this.gridM01.Size = new System.Drawing.Size(275, 531);
            this.gridM01.TabIndex = 43;
            this.gridM01.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(229, 44);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 27);
            this.btnDelete.StyleController = this.lc;
            this.btnDelete.TabIndex = 41;
            this.btnDelete.Text = "삭제";
            // 
            // txtCodeParentNm
            // 
            this.txtCodeParentNm.EnterMoveNextControl = true;
            this.txtCodeParentNm.Location = new System.Drawing.Point(678, 49);
            this.txtCodeParentNm.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCodeParentNm.Name = "txtCodeParentNm";
            this.txtCodeParentNm.Size = new System.Drawing.Size(191, 24);
            this.txtCodeParentNm.StyleController = this.lc;
            this.txtCodeParentNm.TabIndex = 17;
            // 
            // txtCodeParentCd
            // 
            this.txtCodeParentCd.EnterMoveNextControl = true;
            this.txtCodeParentCd.Location = new System.Drawing.Point(408, 49);
            this.txtCodeParentCd.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCodeParentCd.Name = "txtCodeParentCd";
            this.txtCodeParentCd.Size = new System.Drawing.Size(185, 24);
            this.txtCodeParentCd.StyleController = this.lc;
            this.txtCodeParentCd.TabIndex = 16;
            // 
            // gridM10
            // 
            this.gridM10.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.gridM10.Appearance.Options.UseBackColor = true;
            this.gridM10.BarToolsVisiBle = true;
            this.gridM10.ButtonAddCaption = "추가[Ctrl + Ins]";
            this.gridM10.ButtonAddEnabled = true;
            this.gridM10.ButtonAddVisible = true;
            this.gridM10.ButtonDeleteCaption = "삭제[Ctrl + Del]";
            this.gridM10.ButtonDeleteEnabled = true;
            this.gridM10.ButtonDeleteVisible = true;
            this.gridM10.ButtonExportCaption = "엑셀변환";
            this.gridM10.ButtonExportEnabled = true;
            this.gridM10.ButtonExportVisible = true;
            this.gridM10.ButtonLinkCaption = "연결추가";
            this.gridM10.ButtonLinkEnabled = true;
            this.gridM10.ButtonLinkVisible = true;
            this.gridM10.ButtonUnlinkCaption = "연결제거";
            this.gridM10.ButtonUnlinkEnabled = true;
            this.gridM10.ButtonUnlinkVisible = true;
            this.gridM10.DataSource = null;
            this.gridM10.Location = new System.Drawing.Point(322, 132);
            this.gridM10.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gridM10.Name = "gridM10";
            this.gridM10.Size = new System.Drawing.Size(784, 478);
            this.gridM10.TabIndex = 40;
            this.gridM10.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 84);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(238, 369);
            this.layoutControlItem5.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem5.TextVisible = false;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.splitterItem1,
            this.lcGroupParent,
            this.lcGroupChild});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1125, 635);
            this.lcGroupBase.TextVisible = false;
            // 
            // splitterItem1
            // 
            this.splitterItem1.AllowHotTrack = true;
            this.splitterItem1.CustomizationFormText = "splitterItem1";
            this.splitterItem1.Location = new System.Drawing.Point(303, 609);
            this.splitterItem1.Name = "splitterItem1";
            this.splitterItem1.Size = new System.Drawing.Size(802, 6);
            // 
            // lcGroupParent
            // 
            this.lcGroupParent.CustomizationFormText = "코드그룹";
            this.lcGroupParent.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupParentSearch,
            this.emptySpaceItem1,
            this.layoutControlItem4});
            this.lcGroupParent.Location = new System.Drawing.Point(0, 0);
            this.lcGroupParent.Name = "lcGroupParent";
            this.lcGroupParent.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4);
            this.lcGroupParent.Size = new System.Drawing.Size(303, 615);
            this.lcGroupParent.Text = "코드그룹";
            // 
            // lcGroupParentSearch
            // 
            this.lcGroupParentSearch.CustomizationFormText = "검색조건";
            this.lcGroupParentSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem6});
            this.lcGroupParentSearch.Location = new System.Drawing.Point(0, 31);
            this.lcGroupParentSearch.Name = "lcGroupParentSearch";
            this.lcGroupParentSearch.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcGroupParentSearch.Size = new System.Drawing.Size(289, 545);
            this.lcGroupParentSearch.Text = "검색조건";
            this.lcGroupParentSearch.TextVisible = false;
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.gridM01;
            this.layoutControlItem6.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(279, 535);
            this.layoutControlItem6.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem6.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem1.Location = new System.Drawing.Point(0, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(210, 31);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.btnDelete;
            this.layoutControlItem4.Location = new System.Drawing.Point(210, 0);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(79, 31);
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextVisible = false;
            // 
            // lcGroupChild
            // 
            this.lcGroupChild.CustomizationFormText = "상세코드";
            this.lcGroupChild.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem3,
            this.lcGroupChildSearch});
            this.lcGroupChild.Location = new System.Drawing.Point(303, 0);
            this.lcGroupChild.Name = "lcGroupChild";
            this.lcGroupChild.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4);
            this.lcGroupChild.Size = new System.Drawing.Size(802, 609);
            this.lcGroupChild.Text = "상세코드";
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.gridM10;
            this.layoutControlItem3.CustomizationFormText = "layoutControlItem2";
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 88);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(788, 482);
            this.layoutControlItem3.Text = "layoutControlItem2";
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // lcGroupChildSearch
            // 
            this.lcGroupChildSearch.CustomizationFormText = "lcGroupChildSearch";
            this.lcGroupChildSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemCodeParentCd2,
            this.lcItemCodeParentNm,
            this.emptySpaceItem2,
            this.lcItemParentCdDs,
            this.emptySpaceItem3});
            this.lcGroupChildSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupChildSearch.Name = "lcGroupChildSearch";
            this.lcGroupChildSearch.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcGroupChildSearch.Size = new System.Drawing.Size(788, 88);
            this.lcGroupChildSearch.TextVisible = false;
            // 
            // lcItemCodeParentCd2
            // 
            this.lcItemCodeParentCd2.Control = this.txtCodeParentCd;
            this.lcItemCodeParentCd2.Location = new System.Drawing.Point(0, 0);
            this.lcItemCodeParentCd2.Name = "lcItemCodeParentCd2";
            this.lcItemCodeParentCd2.Size = new System.Drawing.Size(270, 28);
            this.lcItemCodeParentCd2.Text = "코드";
            this.lcItemCodeParentCd2.TextSize = new System.Drawing.Size(78, 18);
            // 
            // lcItemCodeParentNm
            // 
            this.lcItemCodeParentNm.Control = this.txtCodeParentNm;
            this.lcItemCodeParentNm.Location = new System.Drawing.Point(270, 0);
            this.lcItemCodeParentNm.Name = "lcItemCodeParentNm";
            this.lcItemCodeParentNm.Size = new System.Drawing.Size(276, 28);
            this.lcItemCodeParentNm.Text = "코드명";
            this.lcItemCodeParentNm.TextSize = new System.Drawing.Size(78, 18);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(546, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(232, 28);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemParentCdDs
            // 
            this.lcItemParentCdDs.Control = this.txtParentCdDs;
            this.lcItemParentCdDs.Location = new System.Drawing.Point(0, 28);
            this.lcItemParentCdDs.Name = "lcItemParentCdDs";
            this.lcItemParentCdDs.Size = new System.Drawing.Size(546, 50);
            this.lcItemParentCdDs.Text = "그룹코드설명";
            this.lcItemParentCdDs.TextSize = new System.Drawing.Size(78, 18);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(546, 28);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(232, 50);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // CD140110L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1125, 723);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "CD140110L10";
            this.Text = "공통코드등록";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtParentCdDs.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeParentNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodeParentCd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupParent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupParentSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupChild)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupChildSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCodeParentCd2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCodeParentNm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemParentCdDs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.SplitterItem splitterItem1;
        private Controls.TextEditEx txtCodeParentNm;
        private Controls.TextEditEx txtCodeParentCd;
        private UserControls.EditListView gridM10;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private Controls.ButtonEx btnDelete;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupChild;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupChildSearch;
        private DevExpress.XtraLayout.LayoutControlItem lcItemCodeParentCd2;
        private DevExpress.XtraLayout.LayoutControlItem lcItemCodeParentNm;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupParent;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupParentSearch;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private UserControls.EditListView gridM01;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private Controls.MemoEditEx txtParentCdDs;
        private DevExpress.XtraLayout.LayoutControlItem lcItemParentCdDs;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
    }
}