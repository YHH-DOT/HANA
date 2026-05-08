namespace GMINMES.View.PM
{
	partial class PM310130L10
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
            this.lupRunsCls = new GMINMES.View.Controls.LookUpEditEx();
            this.txtEquiCd = new GMINMES.View.UserControls.FindTextEdit();
            this.gridM10 = new GMINMES.View.UserControls.EditListView();
            this.txtFEquiCd = new GMINMES.View.UserControls.FindTextEdit();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemRunsCls = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemEquiCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupMst = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcTab = new DevExpress.XtraLayout.TabbedControlGroup();
            this.lcTabPagePrdt = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcTabPageItem = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGridItemList = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemFEquiCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            this.datWorkDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.lcItemWorkDt = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lupRunsCls.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRunsCls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEquiCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTab)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabPagePrdt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabPageItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGridItemList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFEquiCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemWorkDt)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.datWorkDt);
            this.lc.Controls.Add(this.lupRunsCls);
            this.lc.Controls.Add(this.txtEquiCd);
            this.lc.Controls.Add(this.gridM10);
            this.lc.Controls.Add(this.txtFEquiCd);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2693, 300, 500, 600);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1324, 731);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // lupRunsCls
            // 
            this.lupRunsCls.DataSource = null;
            this.lupRunsCls.DisplayMember = "";
            this.lupRunsCls.EnterMoveNextControl = true;
            this.lupRunsCls.Location = new System.Drawing.Point(581, 79);
            this.lupRunsCls.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lupRunsCls.Name = "lupRunsCls";
            this.lupRunsCls.NullText = "[EditValue is null]";
            this.lupRunsCls.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupRunsCls.SelectedIndex = -1;
            this.lupRunsCls.Size = new System.Drawing.Size(158, 24);
            this.lupRunsCls.StyleController = this.lc;
            this.lupRunsCls.TabIndex = 18;
            this.lupRunsCls.ValueMember = "";
            // 
            // txtEquiCd
            // 
            this.txtEquiCd.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtEquiCd.Appearance.Options.UseBackColor = true;
            this.txtEquiCd.CodeField = "ID";
            this.txtEquiCd.CodeId = null;
            this.txtEquiCd.CodeName = null;
            this.txtEquiCd.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtEquiCd.EditValue = null;
            this.txtEquiCd.Location = new System.Drawing.Point(117, 81);
            this.txtEquiCd.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtEquiCd.MinimumSize = new System.Drawing.Size(0, 26);
            this.txtEquiCd.mNameBoxWidth = 103;
            this.txtEquiCd.mOptionBoxValue = null;
            this.txtEquiCd.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtEquiCd.Name = "txtEquiCd";
            this.txtEquiCd.NameField = "NM";
            this.txtEquiCd.OptionBoxHidden = true;
            this.txtEquiCd.Parameter = null;
            this.txtEquiCd.ReturnValue = null;
            this.txtEquiCd.Size = new System.Drawing.Size(367, 26);
            this.txtEquiCd.TabIndex = 76;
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
            this.gridM10.Location = new System.Drawing.Point(43, 285);
            this.gridM10.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gridM10.Name = "gridM10";
            this.gridM10.Size = new System.Drawing.Size(1237, 392);
            this.gridM10.TabIndex = 105;
            this.gridM10.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // txtFEquiCd
            // 
            this.txtFEquiCd.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtFEquiCd.Appearance.Options.UseBackColor = true;
            this.txtFEquiCd.CodeField = "ID";
            this.txtFEquiCd.CodeId = null;
            this.txtFEquiCd.CodeName = null;
            this.txtFEquiCd.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtFEquiCd.EditValue = null;
            this.txtFEquiCd.Location = new System.Drawing.Point(122, 205);
            this.txtFEquiCd.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtFEquiCd.MinimumSize = new System.Drawing.Size(0, 26);
            this.txtFEquiCd.mNameBoxWidth = 103;
            this.txtFEquiCd.mOptionBoxValue = null;
            this.txtFEquiCd.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtFEquiCd.Name = "txtFEquiCd";
            this.txtFEquiCd.NameField = "NM";
            this.txtFEquiCd.OptionBoxHidden = true;
            this.txtFEquiCd.Parameter = null;
            this.txtFEquiCd.ReturnValue = null;
            this.txtFEquiCd.Size = new System.Drawing.Size(453, 26);
            this.txtFEquiCd.TabIndex = 76;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.simpleSeparator1,
            this.lcGroupSearch,
            this.lcGroupMst,
            this.simpleSeparator2});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1324, 731);
            this.lcGroupBase.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 113);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1304, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem4,
            this.emptySpaceItem1,
            this.lcItemRunsCls,
            this.lcItemEquiCd,
            this.lcItemWorkDt});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1304, 113);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem4
            // 
            this.emptySpaceItem4.AllowHotTrack = false;
            this.emptySpaceItem4.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem4.Location = new System.Drawing.Point(719, 30);
            this.emptySpaceItem4.Name = "emptySpaceItem4";
            this.emptySpaceItem4.Size = new System.Drawing.Size(561, 34);
            this.emptySpaceItem4.Text = "emptySpaceItem1";
            this.emptySpaceItem4.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem1.Location = new System.Drawing.Point(399, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(881, 30);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemRunsCls
            // 
            this.lcItemRunsCls.Control = this.lupRunsCls;
            this.lcItemRunsCls.CustomizationFormText = "lcItemPdirCls";
            this.lcItemRunsCls.Location = new System.Drawing.Point(464, 30);
            this.lcItemRunsCls.Name = "lcItemRunsCls";
            this.lcItemRunsCls.Size = new System.Drawing.Size(255, 34);
            this.lcItemRunsCls.Text = "가동구분";
            this.lcItemRunsCls.TextSize = new System.Drawing.Size(90, 18);
            // 
            // lcItemEquiCd
            // 
            this.lcItemEquiCd.Control = this.txtEquiCd;
            this.lcItemEquiCd.CustomizationFormText = "인수자";
            this.lcItemEquiCd.Location = new System.Drawing.Point(0, 30);
            this.lcItemEquiCd.Name = "lcItemEquiCd";
            this.lcItemEquiCd.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 4, 4);
            this.lcItemEquiCd.Size = new System.Drawing.Size(464, 34);
            this.lcItemEquiCd.Text = "설비";
            this.lcItemEquiCd.TextSize = new System.Drawing.Size(90, 18);
            // 
            // lcGroupMst
            // 
            this.lcGroupMst.CustomizationFormText = "lcGroupMst";
            this.lcGroupMst.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcTab});
            this.lcGroupMst.Location = new System.Drawing.Point(0, 115);
            this.lcGroupMst.Name = "lcGroupMst";
            this.lcGroupMst.Size = new System.Drawing.Size(1304, 594);
            this.lcGroupMst.Text = "가동/비가동";
            // 
            // lcTab
            // 
            this.lcTab.CustomizationFormText = "lcTab";
            this.lcTab.Location = new System.Drawing.Point(0, 0);
            this.lcTab.Name = "lcTab";
            this.lcTab.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 4, 4);
            this.lcTab.SelectedTabPage = this.lcTabPagePrdt;
            this.lcTab.SelectedTabPageIndex = 0;
            this.lcTab.Size = new System.Drawing.Size(1280, 545);
            this.lcTab.Spacing = new DevExpress.XtraLayout.Utils.Padding(2, -2, 4, -4);
            this.lcTab.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcTabPagePrdt});
            // 
            // lcTabPagePrdt
            // 
            this.lcTabPagePrdt.CustomizationFormText = "생산실적";
            this.lcTabPagePrdt.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcTabPageItem,
            this.lcItemFEquiCd,
            this.emptySpaceItem2});
            this.lcTabPagePrdt.Location = new System.Drawing.Point(0, 0);
            this.lcTabPagePrdt.Name = "lcTabPagePrdt";
            this.lcTabPagePrdt.Padding = new DevExpress.XtraLayout.Utils.Padding(11, 11, 15, 15);
            this.lcTabPagePrdt.Size = new System.Drawing.Size(1269, 501);
            this.lcTabPagePrdt.Spacing = new DevExpress.XtraLayout.Utils.Padding(2, 2, 4, 4);
            this.lcTabPagePrdt.Text = "가동/비가동등록";
            // 
            // lcTabPageItem
            // 
            this.lcTabPageItem.CustomizationFormText = "제품정보";
            this.lcTabPageItem.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGridItemList});
            this.lcTabPageItem.Location = new System.Drawing.Point(0, 36);
            this.lcTabPageItem.Name = "lcTabPageItem";
            this.lcTabPageItem.Padding = new DevExpress.XtraLayout.Utils.Padding(11, 11, 15, 15);
            this.lcTabPageItem.Size = new System.Drawing.Size(1269, 465);
            this.lcTabPageItem.Spacing = new DevExpress.XtraLayout.Utils.Padding(2, 2, 4, 4);
            this.lcTabPageItem.Text = "리스트";
            // 
            // lcGridItemList
            // 
            this.lcGridItemList.Control = this.gridM10;
            this.lcGridItemList.CustomizationFormText = "layoutControlItem1";
            this.lcGridItemList.Location = new System.Drawing.Point(0, 0);
            this.lcGridItemList.Name = "lcGridItemList";
            this.lcGridItemList.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 4, 4);
            this.lcGridItemList.Size = new System.Drawing.Size(1241, 400);
            this.lcGridItemList.Text = "lcGridList";
            this.lcGridItemList.TextSize = new System.Drawing.Size(0, 0);
            this.lcGridItemList.TextVisible = false;
            // 
            // lcItemFEquiCd
            // 
            this.lcItemFEquiCd.Control = this.txtFEquiCd;
            this.lcItemFEquiCd.CustomizationFormText = "인수자";
            this.lcItemFEquiCd.Location = new System.Drawing.Point(0, 0);
            this.lcItemFEquiCd.Name = "lcItemFEquiCd";
            this.lcItemFEquiCd.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 5, 5);
            this.lcItemFEquiCd.Size = new System.Drawing.Size(550, 36);
            this.lcItemFEquiCd.Text = "설비";
            this.lcItemFEquiCd.TextSize = new System.Drawing.Size(90, 18);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(550, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(719, 36);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator2.Location = new System.Drawing.Point(0, 709);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(1304, 2);
            this.simpleSeparator2.Text = "simpleSeparator1";
            // 
            // datWorkDt
            // 
            this.datWorkDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.datWorkDt.Appearance.Options.UseBackColor = true;
            this.datWorkDt.EditFrValue = new System.DateTime(2021, 2, 25, 10, 25, 54, 501);
            this.datWorkDt.EditToValue = new System.DateTime(2021, 2, 25, 10, 25, 54, 502);
            this.datWorkDt.Location = new System.Drawing.Point(117, 49);
            this.datWorkDt.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.datWorkDt.MinimumSize = new System.Drawing.Size(302, 26);
            this.datWorkDt.Name = "datWorkDt";
            this.datWorkDt.Size = new System.Drawing.Size(302, 26);
            this.datWorkDt.TabIndex = 106;
            // 
            // lcItemWorkDt
            // 
            this.lcItemWorkDt.Control = this.datWorkDt;
            this.lcItemWorkDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemWorkDt.Name = "lcItemWorkDt";
            this.lcItemWorkDt.Size = new System.Drawing.Size(399, 30);
            this.lcItemWorkDt.TextSize = new System.Drawing.Size(90, 18);
            // 
            // PM310130L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1324, 819);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "PM310130L10";
            this.Text = "가동비가동등록";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lupRunsCls.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRunsCls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEquiCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTab)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabPagePrdt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabPageItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGridItemList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFEquiCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemWorkDt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private Controls.LookUpEditEx lupRunsCls;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRunsCls;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupMst;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private UserControls.FindTextEdit txtEquiCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEquiCd;
        private UserControls.EditListView gridM10;
        private DevExpress.XtraLayout.TabbedControlGroup lcTab;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabPagePrdt;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabPageItem;
        private DevExpress.XtraLayout.LayoutControlItem lcGridItemList;
        private UserControls.FindTextEdit txtFEquiCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFEquiCd;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private Controls.DatePeriodEditEx datWorkDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemWorkDt;
    }
}