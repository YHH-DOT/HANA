namespace GMINMES.View.MM
{
    partial class MM210250L10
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
            this.btnMenuSelectAll = new GMINMES.View.Controls.ButtonEx();
            this.btnMenuCancelAll = new GMINMES.View.Controls.ButtonEx();
            this.btnMenuSave = new GMINMES.View.Controls.ButtonEx();
            this.lupRoleCls = new GMINMES.View.Controls.LookUpEditEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.tabbedControlGroup2 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.lcGroupMenus = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGroupMenuButtons = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem6 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem10 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem11 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem13 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemRoleCls = new DevExpress.XtraLayout.LayoutControlItem();
            this.MnuTreeList = new GMINMES.View.TreeControls.TreeListEx();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lupRoleCls.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMenus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMenuButtons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRoleCls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MnuTreeList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.MnuTreeList);
            this.lc.Controls.Add(this.btnMenuSelectAll);
            this.lc.Controls.Add(this.btnMenuCancelAll);
            this.lc.Controls.Add(this.btnMenuSave);
            this.lc.Controls.Add(this.lupRoleCls);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 31);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2310, 223, 429, 616);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1033, 504);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // btnMenuSelectAll
            // 
            this.btnMenuSelectAll.Location = new System.Drawing.Point(22, 112);
            this.btnMenuSelectAll.Name = "btnMenuSelectAll";
            this.btnMenuSelectAll.Size = new System.Drawing.Size(76, 22);
            this.btnMenuSelectAll.StyleController = this.lc;
            this.btnMenuSelectAll.TabIndex = 14;
            this.btnMenuSelectAll.Text = "전체선택";
            // 
            // btnMenuCancelAll
            // 
            this.btnMenuCancelAll.Location = new System.Drawing.Point(102, 112);
            this.btnMenuCancelAll.Name = "btnMenuCancelAll";
            this.btnMenuCancelAll.Size = new System.Drawing.Size(76, 22);
            this.btnMenuCancelAll.StyleController = this.lc;
            this.btnMenuCancelAll.TabIndex = 13;
            this.btnMenuCancelAll.Text = "선택취소";
            // 
            // btnMenuSave
            // 
            this.btnMenuSave.Location = new System.Drawing.Point(935, 112);
            this.btnMenuSave.Name = "btnMenuSave";
            this.btnMenuSave.Size = new System.Drawing.Size(76, 22);
            this.btnMenuSave.StyleController = this.lc;
            this.btnMenuSave.TabIndex = 25;
            this.btnMenuSave.Text = "저장";
            // 
            // lupRoleCls
            // 
            this.lupRoleCls.DataSource = null;
            this.lupRoleCls.DisplayMember = "";
            this.lupRoleCls.Location = new System.Drawing.Point(47, 43);
            this.lupRoleCls.Name = "lupRoleCls";
            this.lupRoleCls.NullText = "[EditValue is null]";
            this.lupRoleCls.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupRoleCls.SelectedIndex = -1;
            this.lupRoleCls.Size = new System.Drawing.Size(227, 20);
            this.lupRoleCls.StyleController = this.lc;
            this.lupRoleCls.TabIndex = 16;
            this.lupRoleCls.ValueMember = "";
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.tabbedControlGroup2,
            this.lcGroupSearch});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1033, 504);
            this.lcGroupBase.TextVisible = false;
            // 
            // tabbedControlGroup2
            // 
            this.tabbedControlGroup2.CustomizationFormText = "tabbedControlGroup2";
            this.tabbedControlGroup2.Location = new System.Drawing.Point(0, 67);
            this.tabbedControlGroup2.Name = "tabbedControlGroup2";
            this.tabbedControlGroup2.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.tabbedControlGroup2.SelectedTabPage = this.lcGroupMenus;
            this.tabbedControlGroup2.SelectedTabPageIndex = 0;
            this.tabbedControlGroup2.Size = new System.Drawing.Size(1013, 417);
            this.tabbedControlGroup2.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupMenus});
            // 
            // lcGroupMenus
            // 
            this.lcGroupMenus.CustomizationFormText = "메뉴목록";
            this.lcGroupMenus.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupMenuButtons,
            this.layoutControlItem1});
            this.lcGroupMenus.Location = new System.Drawing.Point(0, 0);
            this.lcGroupMenus.Name = "lcGroupMenus";
            this.lcGroupMenus.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcGroupMenus.Size = new System.Drawing.Size(1003, 384);
            this.lcGroupMenus.Text = "메뉴리스트";
            // 
            // lcGroupMenuButtons
            // 
            this.lcGroupMenuButtons.CustomizationFormText = "lcGroupMenuButtons";
            this.lcGroupMenuButtons.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem6,
            this.layoutControlItem10,
            this.layoutControlItem11,
            this.layoutControlItem13});
            this.lcGroupMenuButtons.Location = new System.Drawing.Point(0, 0);
            this.lcGroupMenuButtons.Name = "lcGroupMenuButtons";
            this.lcGroupMenuButtons.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcGroupMenuButtons.Size = new System.Drawing.Size(1003, 36);
            this.lcGroupMenuButtons.TextVisible = false;
            // 
            // emptySpaceItem6
            // 
            this.emptySpaceItem6.AllowHotTrack = false;
            this.emptySpaceItem6.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem6.Location = new System.Drawing.Point(160, 0);
            this.emptySpaceItem6.Name = "emptySpaceItem6";
            this.emptySpaceItem6.Size = new System.Drawing.Size(753, 26);
            this.emptySpaceItem6.Text = "emptySpaceItem2";
            this.emptySpaceItem6.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem10
            // 
            this.layoutControlItem10.Control = this.btnMenuSelectAll;
            this.layoutControlItem10.CustomizationFormText = "layoutControlItem4";
            this.layoutControlItem10.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem10.MaxSize = new System.Drawing.Size(80, 26);
            this.layoutControlItem10.MinSize = new System.Drawing.Size(80, 26);
            this.layoutControlItem10.Name = "layoutControlItem10";
            this.layoutControlItem10.Size = new System.Drawing.Size(80, 26);
            this.layoutControlItem10.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem10.Text = "layoutControlItem4";
            this.layoutControlItem10.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem10.TextVisible = false;
            // 
            // layoutControlItem11
            // 
            this.layoutControlItem11.Control = this.btnMenuCancelAll;
            this.layoutControlItem11.CustomizationFormText = "layoutControlItem3";
            this.layoutControlItem11.Location = new System.Drawing.Point(80, 0);
            this.layoutControlItem11.MaxSize = new System.Drawing.Size(80, 26);
            this.layoutControlItem11.MinSize = new System.Drawing.Size(80, 26);
            this.layoutControlItem11.Name = "layoutControlItem11";
            this.layoutControlItem11.Size = new System.Drawing.Size(80, 26);
            this.layoutControlItem11.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem11.Text = "layoutControlItem3";
            this.layoutControlItem11.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem11.TextVisible = false;
            // 
            // layoutControlItem13
            // 
            this.layoutControlItem13.Control = this.btnMenuSave;
            this.layoutControlItem13.CustomizationFormText = "layoutControlItem13";
            this.layoutControlItem13.Location = new System.Drawing.Point(913, 0);
            this.layoutControlItem13.MaxSize = new System.Drawing.Size(80, 26);
            this.layoutControlItem13.MinSize = new System.Drawing.Size(80, 26);
            this.layoutControlItem13.Name = "layoutControlItem13";
            this.layoutControlItem13.Size = new System.Drawing.Size(80, 26);
            this.layoutControlItem13.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem13.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem13.TextVisible = false;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem3,
            this.lcItemRoleCls});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1013, 67);
            this.lcGroupSearch.Text = "권한선택";
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(254, 0);
            this.emptySpaceItem3.MaxSize = new System.Drawing.Size(189, 24);
            this.emptySpaceItem3.MinSize = new System.Drawing.Size(189, 24);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(735, 24);
            this.emptySpaceItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemRoleCls
            // 
            this.lcItemRoleCls.Control = this.lupRoleCls;
            this.lcItemRoleCls.CustomizationFormText = "lcItemRoleCls";
            this.lcItemRoleCls.Location = new System.Drawing.Point(0, 0);
            this.lcItemRoleCls.MaxSize = new System.Drawing.Size(254, 24);
            this.lcItemRoleCls.MinSize = new System.Drawing.Size(254, 24);
            this.lcItemRoleCls.Name = "lcItemRoleCls";
            this.lcItemRoleCls.Size = new System.Drawing.Size(254, 24);
            this.lcItemRoleCls.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemRoleCls.Text = "권한";
            this.lcItemRoleCls.TextSize = new System.Drawing.Size(20, 14);
            // 
            // MnuTreeList
            // 
            this.MnuTreeList.Cursor = System.Windows.Forms.Cursors.Default;
            this.MnuTreeList.Location = new System.Drawing.Point(17, 143);
            this.MnuTreeList.Name = "MnuTreeList";
            this.MnuTreeList.OptionsBehavior.AllowExpandOnDblClick = false;
            this.MnuTreeList.OptionsBehavior.PopulateServiceColumns = true;
            this.MnuTreeList.OptionsView.AutoWidth = false;
            this.MnuTreeList.OptionsView.EnableAppearanceEvenRow = true;
            this.MnuTreeList.OptionsView.EnableAppearanceOddRow = true;
            this.MnuTreeList.Size = new System.Drawing.Size(999, 344);
            this.MnuTreeList.TabIndex = 26;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.MnuTreeList;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 36);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1003, 348);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // MM210250L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1033, 560);
            this.Controls.Add(this.lc);
            this.Name = "MM210250L10";
            this.Text = "A/S배정처리";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lupRoleCls.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMenus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMenuButtons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRoleCls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MnuTreeList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private Controls.ButtonEx btnMenuSelectAll;
        private Controls.ButtonEx btnMenuCancelAll;
        private Controls.ButtonEx btnMenuSave;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup2;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupMenus;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupMenuButtons;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem6;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem10;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem11;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem13;
        private Controls.LookUpEditEx lupRoleCls;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRoleCls;
        private TreeControls.TreeListEx MnuTreeList;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
    }
}