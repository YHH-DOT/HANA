namespace GMINMES.View.QC
{
    partial class QC610110L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QC610110L10));
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemPbadCls = new DevExpress.XtraLayout.LayoutControlItem();
            this.lupPbadCls = new GMINMES.View.Controls.LookUpEditEx();
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.lupJurCls = new GMINMES.View.Controls.LookUpEditEx();
            this.txtFindText = new GMINMES.View.Controls.TextEditEx();
            this.dteInsDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.grid11 = new GMINMES.View.GridControls.GridEx();
            this.lcItemInsDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemJurCls = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.tabbedControlGroup2 = new DevExpress.XtraLayout.TabbedControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPbadCls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupPbadCls.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lupJurCls.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInsDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemJurCls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "layoutControlGroup1";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupSearch,
            this.tabbedControlGroup2});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1207, 708);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemPbadCls,
            this.lcItemInsDt,
            this.lcItemFindText,
            this.lcItemJurCls,
            this.emptySpaceItem1,
            this.emptySpaceItem2,
            this.emptySpaceItem3});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1187, 91);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemPbadCls
            // 
            this.lcItemPbadCls.Control = this.lupPbadCls;
            this.lcItemPbadCls.Location = new System.Drawing.Point(460, 0);
            this.lcItemPbadCls.Name = "lcItemPbadCls";
            this.lcItemPbadCls.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemPbadCls.OptionsTableLayoutItem.RowIndex = 1;
            this.lcItemPbadCls.Size = new System.Drawing.Size(370, 24);
            this.lcItemPbadCls.TextSize = new System.Drawing.Size(82, 14);
            // 
            // lupPbadCls
            // 
            this.lupPbadCls.DataSource = null;
            this.lupPbadCls.DisplayMember = "";
            this.lupPbadCls.EnterMoveNextControl = true;
            this.lupPbadCls.Location = new System.Drawing.Point(569, 43);
            this.lupPbadCls.Name = "lupPbadCls";
            this.lupPbadCls.NullText = "[EditValue is null]";
            this.lupPbadCls.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupPbadCls.SelectedIndex = -1;
            this.lupPbadCls.Size = new System.Drawing.Size(281, 20);
            this.lupPbadCls.StyleController = this.lc;
            this.lupPbadCls.TabIndex = 17;
            this.lupPbadCls.ValueMember = "";
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.lupJurCls);
            this.lc.Controls.Add(this.lupPbadCls);
            this.lc.Controls.Add(this.txtFindText);
            this.lc.Controls.Add(this.dteInsDt);
            this.lc.Controls.Add(this.grid11);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1296, 271, 500, 600);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1207, 708);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControlEx1";
            // 
            // lupJurCls
            // 
            this.lupJurCls.DataSource = null;
            this.lupJurCls.DisplayMember = "";
            this.lupJurCls.EnterMoveNextControl = true;
            this.lupJurCls.Location = new System.Drawing.Point(569, 67);
            this.lupJurCls.Name = "lupJurCls";
            this.lupJurCls.NullText = "[EditValue is null]";
            this.lupJurCls.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupJurCls.SelectedIndex = -1;
            this.lupJurCls.Size = new System.Drawing.Size(281, 20);
            this.lupJurCls.StyleController = this.lc;
            this.lupJurCls.TabIndex = 23;
            this.lupJurCls.ValueMember = "";
            // 
            // txtFindText
            // 
            this.txtFindText.EnterMoveNextControl = true;
            this.txtFindText.Location = new System.Drawing.Point(109, 67);
            this.txtFindText.Name = "txtFindText";
            this.txtFindText.Size = new System.Drawing.Size(326, 20);
            this.txtFindText.StyleController = this.lc;
            this.txtFindText.TabIndex = 4;
            this.txtFindText.text = false;
            // 
            // dteInsDt
            // 
            this.dteInsDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.dteInsDt.Appearance.Options.UseBackColor = true;
            this.dteInsDt.EditFrValue = new System.DateTime(2016, 11, 10, 16, 29, 35, 541);
            this.dteInsDt.EditToValue = new System.DateTime(2016, 11, 10, 16, 29, 35, 541);
            this.dteInsDt.Location = new System.Drawing.Point(109, 43);
            this.dteInsDt.MinimumSize = new System.Drawing.Size(0, 20);
            this.dteInsDt.Name = "dteInsDt";
            this.dteInsDt.Size = new System.Drawing.Size(371, 20);
            this.dteInsDt.TabIndex = 26;
            // 
            // grid11
            // 
            this.grid11.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.grid11.Appearance.Options.UseBackColor = true;
            this.grid11.BlockSize = 10;
            this.grid11.ColumnAutoWidth = false;
            this.grid11.CurrentRecords = 0;
            this.grid11.DataSource = null;
            this.grid11.Editable = false;
            this.grid11.EnableAppearanceEvenRow = true;
            this.grid11.EnableAppearanceFocusedCell = false;
            this.grid11.EnableAppearanceFocusedRow = true;
            this.grid11.EnableAppearanceOddRow = true;
            this.grid11.FocusedColumn = null;
            this.grid11.FocusedRowHandle = -2147483648;
            this.grid11.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
            this.grid11.Landscape = false;
            this.grid11.LayoutFileName = "";
            this.grid11.Location = new System.Drawing.Point(24, 138);
            this.grid11.MultiSelect = true;
            this.grid11.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.grid11.Name = "grid11";
            this.grid11.OperCompress = true;
            this.grid11.PageFooterCenter = "";
            this.grid11.PageFooterLeft = "";
            this.grid11.PageFooterRight = "";
            this.grid11.PageHeaderCenter = "";
            this.grid11.PageHeaderLeft = "";
            this.grid11.PageHeaderRight = "";
            this.grid11.PageNo = 1;
            this.grid11.PrintFooter = "";
            this.grid11.PrintHeader = "";
            this.grid11.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.grid11.ReadOnly = true;
            this.grid11.ReportParam = null;
            this.grid11.ShowColumnHeaders = true;
            this.grid11.ShowDetailButtons = false;
            this.grid11.ShowFooter = false;
            this.grid11.ShowGroupPanel = false;
            this.grid11.ShowPaging = false;
            this.grid11.Size = new System.Drawing.Size(1159, 546);
            this.grid11.TabIndex = 28;
            this.grid11.ToolTipController = null;
            this.grid11.TotalPages = 0;
            this.grid11.TotalRecords = 0;
            this.grid11.ViewRegistered = null;
            this.grid11.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // lcItemInsDt
            // 
            this.lcItemInsDt.Control = this.dteInsDt;
            this.lcItemInsDt.CustomizationFormText = "lcItemRordDt";
            this.lcItemInsDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemInsDt.Name = "lcItemInsDt";
            this.lcItemInsDt.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemInsDt.Size = new System.Drawing.Size(460, 24);
            this.lcItemInsDt.TextSize = new System.Drawing.Size(82, 14);
            // 
            // lcItemFindText
            // 
            this.lcItemFindText.Control = this.txtFindText;
            this.lcItemFindText.CustomizationFormText = "lcItemCustNm";
            this.lcItemFindText.Location = new System.Drawing.Point(0, 24);
            this.lcItemFindText.Name = "lcItemFindText";
            this.lcItemFindText.Size = new System.Drawing.Size(415, 24);
            this.lcItemFindText.TextSize = new System.Drawing.Size(82, 14);
            // 
            // lcItemJurCls
            // 
            this.lcItemJurCls.Control = this.lupJurCls;
            this.lcItemJurCls.Location = new System.Drawing.Point(460, 24);
            this.lcItemJurCls.Name = "lcItemJurCls";
            this.lcItemJurCls.OptionsTableLayoutItem.ColumnIndex = 2;
            this.lcItemJurCls.Size = new System.Drawing.Size(370, 24);
            this.lcItemJurCls.TextSize = new System.Drawing.Size(82, 14);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(830, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(333, 24);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(830, 24);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(333, 24);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(415, 24);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(45, 24);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // tabbedControlGroup2
            // 
            this.tabbedControlGroup2.CustomizationFormText = "tabbedControlGroup1";
            this.tabbedControlGroup2.Location = new System.Drawing.Point(0, 91);
            this.tabbedControlGroup2.Name = "tabbedControlGroup2";
            this.tabbedControlGroup2.SelectedTabPage = this.layoutControlGroup2;
            this.tabbedControlGroup2.SelectedTabPageIndex = 0;
            this.tabbedControlGroup2.Size = new System.Drawing.Size(1187, 597);
            this.tabbedControlGroup2.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup2});
            this.tabbedControlGroup2.Text = "tabbedControlGroup1";
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.CustomizationFormText = "생산불량내역";
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.Size = new System.Drawing.Size(1163, 550);
            this.layoutControlGroup2.Text = "생산LOSS내역";
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.grid11;
            this.layoutControlItem2.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1163, 550);
            this.layoutControlItem2.Text = "layoutControlItem1";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // QC610110L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1207, 780);
            this.Controls.Add(this.lc);
            this.Name = "QC610110L10";
            this.Text = "QC410110L10";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPbadCls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupPbadCls.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lupJurCls.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInsDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemJurCls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tabbedControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private Controls.LayoutControlEx lc;
        private Controls.TextEditEx txtFindText;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private Controls.LookUpEditEx lupPbadCls;
        private Controls.LookUpEditEx lupJurCls;
        private DevExpress.XtraLayout.LayoutControlItem lcItemJurCls;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
        private DevExpress.XtraLayout.LayoutControlItem lcItemPbadCls;
        private Controls.DatePeriodEditEx dteInsDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemInsDt;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private GridControls.GridEx grid11;
        private DevExpress.XtraLayout.TabbedControlGroup tabbedControlGroup2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
    }
}