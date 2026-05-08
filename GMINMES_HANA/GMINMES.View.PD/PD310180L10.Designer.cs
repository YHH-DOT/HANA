namespace GMINMES.View.PD
{
	partial class PD310180L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PD310180L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.txtEiobVendNo = new GMINMES.View.UserControls.FindTextEdit();
            this.datEiobDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.gridList = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemEiobDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemEiobVendNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupMst = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobVendNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.txtEiobVendNo);
            this.lc.Controls.Add(this.datEiobDt);
            this.lc.Controls.Add(this.gridList);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(3698, 611, 762, 639);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1102, 731);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // txtEiobVendNo
            // 
            this.txtEiobVendNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtEiobVendNo.Appearance.Options.UseBackColor = true;
            this.txtEiobVendNo.CodeField = "ID";
            this.txtEiobVendNo.CodeId = null;
            this.txtEiobVendNo.CodeName = null;
            this.txtEiobVendNo.CodeType = GMINMES.View.CodeHelpTypeEnum.None;
            this.txtEiobVendNo.EditValue = null;
            this.txtEiobVendNo.Location = new System.Drawing.Point(92, 79);
            this.txtEiobVendNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEiobVendNo.MinimumSize = new System.Drawing.Size(0, 26);
            this.txtEiobVendNo.mNameBoxWidth = 103;
            this.txtEiobVendNo.mOptionBoxValue = null;
            this.txtEiobVendNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtEiobVendNo.Name = "txtEiobVendNo";
            this.txtEiobVendNo.NameField = "NM";
            this.txtEiobVendNo.OptionBoxHidden = true;
            this.txtEiobVendNo.Parameter = null;
            this.txtEiobVendNo.ReturnValue = null;
            this.txtEiobVendNo.Size = new System.Drawing.Size(302, 26);
            this.txtEiobVendNo.TabIndex = 8;
            // 
            // datEiobDt
            // 
            this.datEiobDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.datEiobDt.Appearance.Options.UseBackColor = true;
            this.datEiobDt.EditFrValue = new System.DateTime(2018, 10, 24, 10, 44, 59, 197);
            this.datEiobDt.EditToValue = new System.DateTime(2018, 10, 24, 10, 44, 59, 197);
            this.datEiobDt.Location = new System.Drawing.Point(92, 49);
            this.datEiobDt.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.datEiobDt.MinimumSize = new System.Drawing.Size(302, 26);
            this.datEiobDt.Name = "datEiobDt";
            this.datEiobDt.Size = new System.Drawing.Size(302, 26);
            this.datEiobDt.TabIndex = 7;
            // 
            // gridList
            // 
            this.gridList.BlockSize = 10;
            this.gridList.ColumnAutoWidth = false;
            this.gridList.CurrentRecords = 0;
            this.gridList.DataSource = null;
            this.gridList.Editable = false;
            this.gridList.EnableAppearanceEvenRow = true;
            this.gridList.EnableAppearanceFocusedCell = false;
            this.gridList.EnableAppearanceFocusedRow = true;
            this.gridList.EnableAppearanceOddRow = true;
            this.gridList.FocusedColumn = null;
            this.gridList.FocusedRowHandle = -2147483648;
            this.gridList.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            this.gridList.Landscape = false;
            this.gridList.LayoutFileName = "";
            this.gridList.Location = new System.Drawing.Point(24, 160);
            this.gridList.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gridList.MultiSelect = true;
            this.gridList.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridList.Name = "gridList";
            this.gridList.OperCompress = true;
            this.gridList.PageFooterCenter = "";
            this.gridList.PageFooterLeft = "";
            this.gridList.PageFooterRight = "";
            this.gridList.PageHeaderCenter = "";
            this.gridList.PageHeaderLeft = "";
            this.gridList.PageHeaderRight = "";
            this.gridList.PageNo = 1;
            this.gridList.PrintFooter = "";
            this.gridList.PrintHeader = "";
            this.gridList.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridList.ReadOnly = true;
            this.gridList.ReportParam = null;
            this.gridList.ShowColumnHeaders = true;
            this.gridList.ShowDetailButtons = false;
            this.gridList.ShowFooter = false;
            this.gridList.ShowGroupPanel = false;
            this.gridList.ShowPaging = false;
            this.gridList.Size = new System.Drawing.Size(1054, 545);
            this.gridList.TabIndex = 6;
            this.gridList.ToolTipController = null;
            this.gridList.TotalPages = 0;
            this.gridList.TotalRecords = 0;
            this.gridList.ViewRegistered = null;
            this.gridList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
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
            this.lcGroupBase.Size = new System.Drawing.Size(1102, 731);
            this.lcGroupBase.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 109);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1082, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem2,
            this.emptySpaceItem3,
            this.lcItemEiobDt,
            this.lcItemEiobVendNo});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1082, 109);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(374, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(684, 30);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(374, 30);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(684, 30);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemEiobDt
            // 
            this.lcItemEiobDt.Control = this.datEiobDt;
            this.lcItemEiobDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemEiobDt.Name = "lcItemEiobDt";
            this.lcItemEiobDt.Size = new System.Drawing.Size(374, 30);
            this.lcItemEiobDt.Text = "수불일자";
            this.lcItemEiobDt.TextSize = new System.Drawing.Size(65, 18);
            // 
            // lcItemEiobVendNo
            // 
            this.lcItemEiobVendNo.Control = this.txtEiobVendNo;
            this.lcItemEiobVendNo.Location = new System.Drawing.Point(0, 30);
            this.lcItemEiobVendNo.Name = "lcItemEiobVendNo";
            this.lcItemEiobVendNo.Size = new System.Drawing.Size(374, 30);
            this.lcItemEiobVendNo.Text = "수불업체명";
            this.lcItemEiobVendNo.TextSize = new System.Drawing.Size(65, 18);
            // 
            // lcGroupMst
            // 
            this.lcGroupMst.CustomizationFormText = "매입매출집계표";
            this.lcGroupMst.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGrid});
            this.lcGroupMst.Location = new System.Drawing.Point(0, 111);
            this.lcGroupMst.Name = "lcGroupMst";
            this.lcGroupMst.Size = new System.Drawing.Size(1082, 598);
            this.lcGroupMst.Text = "매입매출집계표";
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridList;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 0);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1058, 549);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator2.Location = new System.Drawing.Point(0, 709);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(1082, 2);
            this.simpleSeparator2.Text = "simpleSeparator1";
            // 
            // PD310180L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1102, 819);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "PD310180L10";
            this.Text = "회사문서등록";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobVendNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
		private GridControls.GridEx gridList;
		private DevExpress.XtraLayout.LayoutControlItem lcGrid;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupMst;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private Controls.DatePeriodEditEx datEiobDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobDt;
        private UserControls.FindTextEdit txtEiobVendNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobVendNo;
    }
}