namespace GMINMES.View.PD
{
	partial class PD310160L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PD310160L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.ReportbuttonEx = new GMINMES.View.Controls.ButtonEx();
            this.rdoCls = new GMINMES.View.Controls.RadioGroupEx();
            this.dteEiobDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.gridList = new GMINMES.View.GridControls.GridEx();
            this.txtEiobEmpNo = new GMINMES.View.UserControls.FindTextEdit();
            this.txtEiobOrgNo = new GMINMES.View.UserControls.FindTextEdit();
            this.txtEiobVendNo = new GMINMES.View.UserControls.FindTextEdit();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemEiobDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemGubun = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemEiobEmpNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemEiobOrgNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemEiobVendNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoCls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGubun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobEmpNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobOrgNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobVendNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.ReportbuttonEx);
            this.lc.Controls.Add(this.rdoCls);
            this.lc.Controls.Add(this.dteEiobDt);
            this.lc.Controls.Add(this.gridList);
            this.lc.Controls.Add(this.txtEiobEmpNo);
            this.lc.Controls.Add(this.txtEiobOrgNo);
            this.lc.Controls.Add(this.txtEiobVendNo);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1325, 245, 429, 616);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1169, 650);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // ReportbuttonEx
            // 
            this.ReportbuttonEx.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.ReportbuttonEx.Appearance.Options.UseForeColor = true;
            this.ReportbuttonEx.IsObjectState = GMINMES.View.Controls.ButtonEx.isObjectState.Off;
            this.ReportbuttonEx.Location = new System.Drawing.Point(1025, 89);
            this.ReportbuttonEx.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ReportbuttonEx.Name = "ReportbuttonEx";
            this.ReportbuttonEx.Size = new System.Drawing.Size(118, 27);
            this.ReportbuttonEx.StyleController = this.lc;
            this.ReportbuttonEx.TabIndex = 28;
            this.ReportbuttonEx.Text = "출고내역 관리일지";
            this.ReportbuttonEx.ViewHot = GMINMES.View.Controls.ButtonEx.viewHot.Off;
            this.ReportbuttonEx.ViewType = GMINMES.View.Controls.ButtonEx.viewType.None;
            this.ReportbuttonEx.Visible = false;
            this.ReportbuttonEx.Click += new System.EventHandler(this.ReportbuttonEX01);
            // 
            // rdoCls
            // 
            this.rdoCls.CheckOnClick = true;
            this.rdoCls.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.Radio;
            this.rdoCls.Cursor = System.Windows.Forms.Cursors.Default;
            this.rdoCls.EditValue = null;
            this.rdoCls.Items.AddRange(new DevExpress.XtraEditors.Controls.CheckedListBoxItem[] {
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("1", "품목별", System.Windows.Forms.CheckState.Checked),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("2", "수불일자별")});
            this.rdoCls.Location = new System.Drawing.Point(845, 57);
            this.rdoCls.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rdoCls.MinimumSize = new System.Drawing.Size(137, 26);
            this.rdoCls.MultiColumn = true;
            this.rdoCls.Name = "rdoCls";
            this.rdoCls.Size = new System.Drawing.Size(298, 26);
            this.rdoCls.StyleController = this.lc;
            this.rdoCls.TabIndex = 27;
            // 
            // dteEiobDt
            // 
            this.dteEiobDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.dteEiobDt.Appearance.Options.UseBackColor = true;
            this.dteEiobDt.EditFrValue = new System.DateTime(2016, 11, 14, 19, 51, 1, 870);
            this.dteEiobDt.EditToValue = new System.DateTime(2016, 11, 14, 19, 51, 1, 870);
            this.dteEiobDt.Location = new System.Drawing.Point(94, 57);
            this.dteEiobDt.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.dteEiobDt.MinimumSize = new System.Drawing.Size(0, 26);
            this.dteEiobDt.Name = "dteEiobDt";
            this.dteEiobDt.Size = new System.Drawing.Size(309, 26);
            this.dteEiobDt.TabIndex = 19;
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
            this.gridList.Location = new System.Drawing.Point(13, 140);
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
            this.gridList.Size = new System.Drawing.Size(1143, 494);
            this.gridList.TabIndex = 6;
            this.gridList.ToolTipController = null;
            this.gridList.TotalPages = 0;
            this.gridList.TotalRecords = 0;
            this.gridList.ViewRegistered = null;
            this.gridList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // txtEiobEmpNo
            // 
            this.txtEiobEmpNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtEiobEmpNo.Appearance.Options.UseBackColor = true;
            this.txtEiobEmpNo.CodeField = "ID";
            this.txtEiobEmpNo.CodeId = null;
            this.txtEiobEmpNo.CodeName = null;
            this.txtEiobEmpNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtEiobEmpNo.EditValue = null;
            this.txtEiobEmpNo.Location = new System.Drawing.Point(94, 89);
            this.txtEiobEmpNo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtEiobEmpNo.MinimumSize = new System.Drawing.Size(0, 26);
            this.txtEiobEmpNo.mNameBoxWidth = 103;
            this.txtEiobEmpNo.mOptionBoxValue = null;
            this.txtEiobEmpNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtEiobEmpNo.Name = "txtEiobEmpNo";
            this.txtEiobEmpNo.NameField = "NM";
            this.txtEiobEmpNo.OptionBoxHidden = true;
            this.txtEiobEmpNo.Parameter = null;
            this.txtEiobEmpNo.ReturnValue = null;
            this.txtEiobEmpNo.Size = new System.Drawing.Size(309, 26);
            this.txtEiobEmpNo.TabIndex = 27;
            // 
            // txtEiobOrgNo
            // 
            this.txtEiobOrgNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtEiobOrgNo.Appearance.Options.UseBackColor = true;
            this.txtEiobOrgNo.CodeField = "ID";
            this.txtEiobOrgNo.CodeId = null;
            this.txtEiobOrgNo.CodeName = null;
            this.txtEiobOrgNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtEiobOrgNo.EditValue = null;
            this.txtEiobOrgNo.Location = new System.Drawing.Point(475, 89);
            this.txtEiobOrgNo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtEiobOrgNo.MinimumSize = new System.Drawing.Size(0, 26);
            this.txtEiobOrgNo.mNameBoxWidth = 103;
            this.txtEiobOrgNo.mOptionBoxValue = null;
            this.txtEiobOrgNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtEiobOrgNo.Name = "txtEiobOrgNo";
            this.txtEiobOrgNo.NameField = "NM";
            this.txtEiobOrgNo.OptionBoxHidden = true;
            this.txtEiobOrgNo.Parameter = null;
            this.txtEiobOrgNo.ReturnValue = null;
            this.txtEiobOrgNo.Size = new System.Drawing.Size(546, 26);
            this.txtEiobOrgNo.TabIndex = 19;
            // 
            // txtEiobVendNo
            // 
            this.txtEiobVendNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtEiobVendNo.Appearance.Options.UseBackColor = true;
            this.txtEiobVendNo.CodeField = "ID";
            this.txtEiobVendNo.CodeId = null;
            this.txtEiobVendNo.CodeName = null;
            this.txtEiobVendNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtEiobVendNo.EditValue = null;
            this.txtEiobVendNo.Location = new System.Drawing.Point(475, 57);
            this.txtEiobVendNo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtEiobVendNo.MinimumSize = new System.Drawing.Size(0, 26);
            this.txtEiobVendNo.mNameBoxWidth = 103;
            this.txtEiobVendNo.mOptionBoxValue = null;
            this.txtEiobVendNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtEiobVendNo.Name = "txtEiobVendNo";
            this.txtEiobVendNo.NameField = "NM";
            this.txtEiobVendNo.OptionBoxHidden = true;
            this.txtEiobVendNo.Parameter = null;
            this.txtEiobVendNo.ReturnValue = null;
            this.txtEiobVendNo.Size = new System.Drawing.Size(298, 26);
            this.txtEiobVendNo.TabIndex = 19;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGrid,
            this.simpleSeparator1,
            this.lcGroupSearch});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1169, 650);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridList;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 124);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1147, 500);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 122);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1147, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemEiobDt,
            this.lcItemEiobEmpNo,
            this.lcItemEiobOrgNo,
            this.lcItemEiobVendNo,
            this.lcItemGubun,
            this.layoutControlItem1});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1147, 122);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemEiobDt
            // 
            this.lcItemEiobDt.Control = this.dteEiobDt;
            this.lcItemEiobDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemEiobDt.Name = "lcItemEiobDt";
            this.lcItemEiobDt.Size = new System.Drawing.Size(381, 32);
            this.lcItemEiobDt.Text = "수불기간";
            this.lcItemEiobDt.TextSize = new System.Drawing.Size(65, 18);
            // 
            // lcItemGubun
            // 
            this.lcItemGubun.Control = this.rdoCls;
            this.lcItemGubun.Location = new System.Drawing.Point(751, 0);
            this.lcItemGubun.Name = "lcItemGubun";
            this.lcItemGubun.OptionsTableLayoutItem.ColumnIndex = 2;
            this.lcItemGubun.OptionsTableLayoutItem.RowIndex = 2;
            this.lcItemGubun.Size = new System.Drawing.Size(370, 32);
            this.lcItemGubun.Text = "조회구분";
            this.lcItemGubun.TextSize = new System.Drawing.Size(65, 18);
            // 
            // lcItemEiobEmpNo
            // 
            this.lcItemEiobEmpNo.Control = this.txtEiobEmpNo;
            this.lcItemEiobEmpNo.CustomizationFormText = "출고지시담당자";
            this.lcItemEiobEmpNo.Location = new System.Drawing.Point(0, 32);
            this.lcItemEiobEmpNo.Name = "lcItemEiobEmpNo";
            this.lcItemEiobEmpNo.OptionsTableLayoutItem.RowIndex = 2;
            this.lcItemEiobEmpNo.Size = new System.Drawing.Size(381, 33);
            this.lcItemEiobEmpNo.Text = "수불담당자";
            this.lcItemEiobEmpNo.TextSize = new System.Drawing.Size(65, 18);
            this.lcItemEiobEmpNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lcItemEiobOrgNo
            // 
            this.lcItemEiobOrgNo.Control = this.txtEiobOrgNo;
            this.lcItemEiobOrgNo.CustomizationFormText = "출고지시부서";
            this.lcItemEiobOrgNo.Location = new System.Drawing.Point(381, 32);
            this.lcItemEiobOrgNo.Name = "lcItemEiobOrgNo";
            this.lcItemEiobOrgNo.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemEiobOrgNo.OptionsTableLayoutItem.RowIndex = 2;
            this.lcItemEiobOrgNo.OptionsToolTip.EnableIconToolTip = false;
            this.lcItemEiobOrgNo.Size = new System.Drawing.Size(618, 33);
            this.lcItemEiobOrgNo.Text = "수불부서";
            this.lcItemEiobOrgNo.TextSize = new System.Drawing.Size(65, 18);
            this.lcItemEiobOrgNo.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lcItemEiobVendNo
            // 
            this.lcItemEiobVendNo.Control = this.txtEiobVendNo;
            this.lcItemEiobVendNo.CustomizationFormText = "수불업체";
            this.lcItemEiobVendNo.Location = new System.Drawing.Point(381, 0);
            this.lcItemEiobVendNo.Name = "lcItemEiobVendNo";
            this.lcItemEiobVendNo.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemEiobVendNo.OptionsToolTip.EnableIconToolTip = false;
            this.lcItemEiobVendNo.Size = new System.Drawing.Size(370, 32);
            this.lcItemEiobVendNo.Text = "수불업체";
            this.lcItemEiobVendNo.TextSize = new System.Drawing.Size(65, 18);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.ReportbuttonEx;
            this.layoutControlItem1.Location = new System.Drawing.Point(999, 32);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(122, 33);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            this.layoutControlItem1.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // PD310160L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1169, 738);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "PD310160L10";
            this.Text = "수불전표조회";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rdoCls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGubun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobEmpNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobOrgNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobVendNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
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
        private Controls.DatePeriodEditEx dteEiobDt;
        private Controls.RadioGroupEx rdoCls;
        private DevExpress.XtraLayout.LayoutControlItem lcItemGubun;
        private UserControls.FindTextEdit txtEiobEmpNo;
        private UserControls.FindTextEdit txtEiobOrgNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobEmpNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobOrgNo;
        private UserControls.FindTextEdit txtEiobVendNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobVendNo;
        private Controls.ButtonEx ReportbuttonEx;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobDt;
    }
}