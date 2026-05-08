namespace GMINMES.View.PM
{
	partial class PM410110L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PM410110L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.txtPartSerialNo = new GMINMES.View.Controls.TextEditEx();
            this.txtItemSerialNo = new GMINMES.View.Controls.TextEditEx();
            this.txtPartCd = new GMINMES.View.UserControls.FindTextEdit();
            this.gridList = new GMINMES.View.GridControls.GridEx();
            this.datWorkDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.txtPdirEmpNo = new GMINMES.View.UserControls.FindTextEdit();
            this.txtItemCd = new GMINMES.View.UserControls.FindTextEdit();
            this.txtPdirNo = new GMINMES.View.UserControls.FindTextEdit();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemPdirNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemPdirEmpNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemWorkDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemItemCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemPartCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemPartSerialNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemItemSerialNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcGroupMst = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtPartSerialNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemSerialNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPdirNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPdirEmpNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemWorkDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPartCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPartSerialNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemSerialNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.txtPartSerialNo);
            this.lc.Controls.Add(this.txtItemSerialNo);
            this.lc.Controls.Add(this.txtPartCd);
            this.lc.Controls.Add(this.gridList);
            this.lc.Controls.Add(this.datWorkDt);
            this.lc.Controls.Add(this.txtPdirEmpNo);
            this.lc.Controls.Add(this.txtItemCd);
            this.lc.Controls.Add(this.txtPdirNo);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1338, 419, 615, 809);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1222, 565);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // txtPartSerialNo
            // 
            this.txtPartSerialNo.EnterMoveNextControl = true;
            this.txtPartSerialNo.Location = new System.Drawing.Point(430, 91);
            this.txtPartSerialNo.Name = "txtPartSerialNo";
            this.txtPartSerialNo.Size = new System.Drawing.Size(276, 20);
            this.txtPartSerialNo.StyleController = this.lc;
            this.txtPartSerialNo.TabIndex = 25;
            // 
            // txtItemSerialNo
            // 
            this.txtItemSerialNo.EnterMoveNextControl = true;
            this.txtItemSerialNo.Location = new System.Drawing.Point(87, 91);
            this.txtItemSerialNo.Name = "txtItemSerialNo";
            this.txtItemSerialNo.Size = new System.Drawing.Size(276, 20);
            this.txtItemSerialNo.StyleController = this.lc;
            this.txtItemSerialNo.TabIndex = 24;
            // 
            // txtPartCd
            // 
            this.txtPartCd.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtPartCd.Appearance.Options.UseBackColor = true;
            this.txtPartCd.CodeField = "ID";
            this.txtPartCd.CodeId = null;
            this.txtPartCd.CodeName = null;
            this.txtPartCd.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtPartCd.EditValue = null;
            this.txtPartCd.Location = new System.Drawing.Point(430, 67);
            this.txtPartCd.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtPartCd.mNameBoxWidth = 90;
            this.txtPartCd.mOptionBoxValue = null;
            this.txtPartCd.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtPartCd.Name = "txtPartCd";
            this.txtPartCd.NameField = "NM";
            this.txtPartCd.Parameter = null;
            this.txtPartCd.ReturnValue = null;
            this.txtPartCd.Size = new System.Drawing.Size(276, 20);
            this.txtPartCd.TabIndex = 23;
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
            this.gridList.ShowColumnHeaders = true;
            this.gridList.ShowDetailButtons = false;
            this.gridList.ShowFooter = false;
            this.gridList.ShowGroupPanel = false;
            this.gridList.ShowPaging = false;
            this.gridList.Size = new System.Drawing.Size(1174, 379);
            this.gridList.TabIndex = 6;
            this.gridList.ToolTipController = null;
            this.gridList.TotalPages = 0;
            this.gridList.TotalRecords = 0;
            this.gridList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // datWorkDt
            // 
            this.datWorkDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.datWorkDt.Appearance.Options.UseBackColor = true;
            this.datWorkDt.EditFrValue = null;
            this.datWorkDt.EditToValue = null;
            this.datWorkDt.Location = new System.Drawing.Point(87, 43);
            this.datWorkDt.MaximumSize = new System.Drawing.Size(218, 20);
            this.datWorkDt.MinimumSize = new System.Drawing.Size(264, 20);
            this.datWorkDt.Name = "datWorkDt";
            this.datWorkDt.Size = new System.Drawing.Size(264, 20);
            this.datWorkDt.TabIndex = 20;
            // 
            // txtPdirEmpNo
            // 
            this.txtPdirEmpNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtPdirEmpNo.Appearance.Options.UseBackColor = true;
            this.txtPdirEmpNo.CodeField = "ID";
            this.txtPdirEmpNo.CodeId = null;
            this.txtPdirEmpNo.CodeName = null;
            this.txtPdirEmpNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtPdirEmpNo.EditValue = null;
            this.txtPdirEmpNo.Location = new System.Drawing.Point(773, 43);
            this.txtPdirEmpNo.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtPdirEmpNo.mNameBoxWidth = 90;
            this.txtPdirEmpNo.mOptionBoxValue = null;
            this.txtPdirEmpNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtPdirEmpNo.Name = "txtPdirEmpNo";
            this.txtPdirEmpNo.NameField = "NM";
            this.txtPdirEmpNo.Parameter = null;
            this.txtPdirEmpNo.ReturnValue = null;
            this.txtPdirEmpNo.Size = new System.Drawing.Size(276, 20);
            this.txtPdirEmpNo.TabIndex = 19;
            // 
            // txtItemCd
            // 
            this.txtItemCd.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtItemCd.Appearance.Options.UseBackColor = true;
            this.txtItemCd.CodeField = "ID";
            this.txtItemCd.CodeId = null;
            this.txtItemCd.CodeName = null;
            this.txtItemCd.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtItemCd.EditValue = null;
            this.txtItemCd.Location = new System.Drawing.Point(87, 67);
            this.txtItemCd.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtItemCd.mNameBoxWidth = 90;
            this.txtItemCd.mOptionBoxValue = null;
            this.txtItemCd.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtItemCd.Name = "txtItemCd";
            this.txtItemCd.NameField = "NM";
            this.txtItemCd.Parameter = null;
            this.txtItemCd.ReturnValue = null;
            this.txtItemCd.Size = new System.Drawing.Size(276, 20);
            this.txtItemCd.TabIndex = 22;
            // 
            // txtPdirNo
            // 
            this.txtPdirNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtPdirNo.Appearance.Options.UseBackColor = true;
            this.txtPdirNo.CodeField = "ID";
            this.txtPdirNo.CodeId = null;
            this.txtPdirNo.CodeName = null;
            this.txtPdirNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtPdirNo.EditValue = null;
            this.txtPdirNo.Location = new System.Drawing.Point(430, 43);
            this.txtPdirNo.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtPdirNo.mNameBoxWidth = 90;
            this.txtPdirNo.mOptionBoxValue = null;
            this.txtPdirNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtPdirNo.Name = "txtPdirNo";
            this.txtPdirNo.NameField = "NM";
            this.txtPdirNo.Parameter = null;
            this.txtPdirNo.ReturnValue = null;
            this.txtPdirNo.Size = new System.Drawing.Size(276, 20);
            this.txtPdirNo.TabIndex = 22;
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
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1222, 565);
            this.lcGroupBase.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 115);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1202, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemPdirNo,
            this.lcItemPdirEmpNo,
            this.lcItemWorkDt,
            this.lcItemItemCd,
            this.lcItemPartCd,
            this.lcItemPartSerialNo,
            this.lcItemItemSerialNo,
            this.emptySpaceItem1});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1202, 115);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemPdirNo
            // 
            this.lcItemPdirNo.Control = this.txtPdirNo;
            this.lcItemPdirNo.CustomizationFormText = "lcItemPartCd";
            this.lcItemPdirNo.Location = new System.Drawing.Point(343, 0);
            this.lcItemPdirNo.MaxSize = new System.Drawing.Size(343, 24);
            this.lcItemPdirNo.MinSize = new System.Drawing.Size(343, 24);
            this.lcItemPdirNo.Name = "lcItemPdirNo";
            this.lcItemPdirNo.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemPdirNo.Size = new System.Drawing.Size(343, 24);
            this.lcItemPdirNo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemPdirNo.Text = "작업지시";
            this.lcItemPdirNo.TextSize = new System.Drawing.Size(60, 14);
            // 
            // lcItemPdirEmpNo
            // 
            this.lcItemPdirEmpNo.Control = this.txtPdirEmpNo;
            this.lcItemPdirEmpNo.CustomizationFormText = "lcItemPdirEmpNo";
            this.lcItemPdirEmpNo.Location = new System.Drawing.Point(686, 0);
            this.lcItemPdirEmpNo.MaxSize = new System.Drawing.Size(343, 24);
            this.lcItemPdirEmpNo.MinSize = new System.Drawing.Size(343, 24);
            this.lcItemPdirEmpNo.Name = "lcItemPdirEmpNo";
            this.lcItemPdirEmpNo.OptionsTableLayoutItem.ColumnIndex = 2;
            this.lcItemPdirEmpNo.Size = new System.Drawing.Size(343, 72);
            this.lcItemPdirEmpNo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemPdirEmpNo.Text = "지시담당자";
            this.lcItemPdirEmpNo.TextSize = new System.Drawing.Size(60, 14);
            // 
            // lcItemWorkDt
            // 
            this.lcItemWorkDt.Control = this.datWorkDt;
            this.lcItemWorkDt.CustomizationFormText = "lcItemWorkDt";
            this.lcItemWorkDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemWorkDt.MaxSize = new System.Drawing.Size(343, 24);
            this.lcItemWorkDt.MinSize = new System.Drawing.Size(343, 24);
            this.lcItemWorkDt.Name = "lcItemWorkDt";
            this.lcItemWorkDt.Size = new System.Drawing.Size(343, 24);
            this.lcItemWorkDt.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemWorkDt.Text = "지시일자";
            this.lcItemWorkDt.TextLocation = DevExpress.Utils.Locations.Left;
            this.lcItemWorkDt.TextSize = new System.Drawing.Size(60, 14);
            // 
            // lcItemItemCd
            // 
            this.lcItemItemCd.Control = this.txtItemCd;
            this.lcItemItemCd.CustomizationFormText = "lcItemItemCd";
            this.lcItemItemCd.Location = new System.Drawing.Point(0, 24);
            this.lcItemItemCd.MaxSize = new System.Drawing.Size(343, 24);
            this.lcItemItemCd.MinSize = new System.Drawing.Size(343, 24);
            this.lcItemItemCd.Name = "lcItemItemCd";
            this.lcItemItemCd.OptionsTableLayoutItem.RowIndex = 1;
            this.lcItemItemCd.Size = new System.Drawing.Size(343, 24);
            this.lcItemItemCd.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemItemCd.Text = "제품";
            this.lcItemItemCd.TextSize = new System.Drawing.Size(60, 14);
            // 
            // lcItemPartCd
            // 
            this.lcItemPartCd.Control = this.txtPartCd;
            this.lcItemPartCd.Location = new System.Drawing.Point(343, 24);
            this.lcItemPartCd.MaxSize = new System.Drawing.Size(343, 24);
            this.lcItemPartCd.MinSize = new System.Drawing.Size(343, 24);
            this.lcItemPartCd.Name = "lcItemPartCd";
            this.lcItemPartCd.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemPartCd.OptionsTableLayoutItem.RowIndex = 1;
            this.lcItemPartCd.Size = new System.Drawing.Size(343, 24);
            this.lcItemPartCd.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemPartCd.Text = "자재";
            this.lcItemPartCd.TextSize = new System.Drawing.Size(60, 14);
            // 
            // lcItemPartSerialNo
            // 
            this.lcItemPartSerialNo.Control = this.txtPartSerialNo;
            this.lcItemPartSerialNo.Location = new System.Drawing.Point(343, 48);
            this.lcItemPartSerialNo.MaxSize = new System.Drawing.Size(343, 24);
            this.lcItemPartSerialNo.MinSize = new System.Drawing.Size(343, 24);
            this.lcItemPartSerialNo.Name = "lcItemPartSerialNo";
            this.lcItemPartSerialNo.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemPartSerialNo.OptionsTableLayoutItem.RowIndex = 2;
            this.lcItemPartSerialNo.Size = new System.Drawing.Size(343, 24);
            this.lcItemPartSerialNo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemPartSerialNo.Text = "자재로트번호";
            this.lcItemPartSerialNo.TextSize = new System.Drawing.Size(60, 14);
            // 
            // lcItemItemSerialNo
            // 
            this.lcItemItemSerialNo.Control = this.txtItemSerialNo;
            this.lcItemItemSerialNo.Location = new System.Drawing.Point(0, 48);
            this.lcItemItemSerialNo.MaxSize = new System.Drawing.Size(343, 24);
            this.lcItemItemSerialNo.MinSize = new System.Drawing.Size(343, 24);
            this.lcItemItemSerialNo.Name = "lcItemItemSerialNo";
            this.lcItemItemSerialNo.OptionsTableLayoutItem.RowIndex = 2;
            this.lcItemItemSerialNo.Size = new System.Drawing.Size(343, 24);
            this.lcItemItemSerialNo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemItemSerialNo.Text = "제품로트번호";
            this.lcItemItemSerialNo.TextSize = new System.Drawing.Size(60, 14);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(1029, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(149, 72);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcGroupMst
            // 
            this.lcGroupMst.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGrid});
            this.lcGroupMst.Location = new System.Drawing.Point(0, 117);
            this.lcGroupMst.Name = "lcGroupMst";
            this.lcGroupMst.Size = new System.Drawing.Size(1202, 426);
            this.lcGroupMst.Text = "자재처리조회";
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridList;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 0);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1178, 383);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator2.Location = new System.Drawing.Point(0, 543);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(1202, 2);
            this.simpleSeparator2.Text = "simpleSeparator1";
            // 
            // PM410110L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1222, 637);
            this.Controls.Add(this.lc);
            this.Name = "PM410110L10";
            this.Text = "자재처리조회";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtPartSerialNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemSerialNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPdirNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPdirEmpNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemWorkDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPartCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemPartSerialNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemSerialNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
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
        private Controls.DatePeriodEditEx datWorkDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemWorkDt;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupMst;
        private UserControls.FindTextEdit txtPdirEmpNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemPdirEmpNo;
        private UserControls.FindTextEdit txtItemCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemItemCd;
        private UserControls.FindTextEdit txtPdirNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemPdirNo;
        private Controls.TextEditEx txtPartSerialNo;
        private Controls.TextEditEx txtItemSerialNo;
        private UserControls.FindTextEdit txtPartCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemPartCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemItemSerialNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemPartSerialNo;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}