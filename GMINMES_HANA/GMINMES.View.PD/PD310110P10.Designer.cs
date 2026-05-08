namespace GMINMES.View.PD
{
	partial class PD310110P10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PD310110P10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.fteRordVendNo = new GMINMES.View.UserControls.FindTextEdit();
            this.txtRordNo = new GMINMES.View.Controls.TextEditEx();
            this.lueRordCls = new GMINMES.View.Controls.LookUpEditEx();
            this.dteRordDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.gridList = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemRordDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemRordVendNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemRordCls = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemRordNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRordNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueRordCls.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordVendNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordCls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.fteRordVendNo);
            this.lc.Controls.Add(this.txtRordNo);
            this.lc.Controls.Add(this.lueRordCls);
            this.lc.Controls.Add(this.dteRordDt);
            this.lc.Controls.Add(this.gridList);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(667, 245, 429, 616);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1147, 483);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // fteRordVendNo
            // 
            this.fteRordVendNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.fteRordVendNo.Appearance.Options.UseBackColor = true;
            this.fteRordVendNo.CodeField = "ID";
            this.fteRordVendNo.CodeId = null;
            this.fteRordVendNo.CodeName = null;
            this.fteRordVendNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.fteRordVendNo.EditValue = null;
            this.fteRordVendNo.Location = new System.Drawing.Point(67, 67);
            this.fteRordVendNo.MinimumSize = new System.Drawing.Size(0, 20);
            this.fteRordVendNo.mNameBoxWidth = 90;
            this.fteRordVendNo.mOptionBoxValue = null;
            this.fteRordVendNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.fteRordVendNo.Name = "fteRordVendNo";
            this.fteRordVendNo.NameField = "NM";
            this.fteRordVendNo.OptionBoxHidden = true;
            this.fteRordVendNo.Parameter = null;
            this.fteRordVendNo.ReturnValue = null;
            this.fteRordVendNo.Size = new System.Drawing.Size(355, 20);
            this.fteRordVendNo.TabIndex = 19;
            // 
            // txtRordNo
            // 
            this.txtRordNo.EnterMoveNextControl = true;
            this.txtRordNo.Location = new System.Drawing.Point(469, 67);
            this.txtRordNo.Name = "txtRordNo";
            this.txtRordNo.Size = new System.Drawing.Size(192, 20);
            this.txtRordNo.StyleController = this.lc;
            this.txtRordNo.TabIndex = 26;
            // 
            // lueRordCls
            // 
            this.lueRordCls.DataSource = null;
            this.lueRordCls.DisplayMember = "";
            this.lueRordCls.EnterMoveNextControl = true;
            this.lueRordCls.Location = new System.Drawing.Point(708, 67);
            this.lueRordCls.Name = "lueRordCls";
            this.lueRordCls.NullText = "[EditValue is null]";
            this.lueRordCls.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lueRordCls.SelectedIndex = -1;
            this.lueRordCls.Size = new System.Drawing.Size(217, 20);
            this.lueRordCls.StyleController = this.lc;
            this.lueRordCls.TabIndex = 24;
            this.lueRordCls.ValueMember = "";
            // 
            // dteRordDt
            // 
            this.dteRordDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.dteRordDt.Appearance.Options.UseBackColor = true;
            this.dteRordDt.EditFrValue = new System.DateTime(2016, 11, 14, 19, 51, 1, 870);
            this.dteRordDt.EditToValue = new System.DateTime(2016, 11, 14, 19, 51, 1, 870);
            this.dteRordDt.Location = new System.Drawing.Point(67, 43);
            this.dteRordDt.MinimumSize = new System.Drawing.Size(0, 20);
            this.dteRordDt.Name = "dteRordDt";
            this.dteRordDt.Size = new System.Drawing.Size(1056, 20);
            this.dteRordDt.TabIndex = 19;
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
            this.gridList.Location = new System.Drawing.Point(12, 105);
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
            this.gridList.Size = new System.Drawing.Size(1123, 366);
            this.gridList.TabIndex = 6;
            this.gridList.ToolTipController = null;
            this.gridList.TotalPages = 0;
            this.gridList.TotalRecords = 0;
            this.gridList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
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
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1147, 483);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridList;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 93);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1127, 370);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 91);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1127, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemRordDt,
            this.lcItemRordVendNo,
            this.lcItemRordCls,
            this.lcItemRordNo,
            this.emptySpaceItem1});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1127, 91);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemRordDt
            // 
            this.lcItemRordDt.Control = this.dteRordDt;
            this.lcItemRordDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemRordDt.Name = "lcItemRordDt";
            this.lcItemRordDt.Size = new System.Drawing.Size(1103, 24);
            this.lcItemRordDt.Text = "수주기간";
            this.lcItemRordDt.TextSize = new System.Drawing.Size(40, 14);
            // 
            // lcItemRordVendNo
            // 
            this.lcItemRordVendNo.Control = this.fteRordVendNo;
            this.lcItemRordVendNo.Location = new System.Drawing.Point(0, 24);
            this.lcItemRordVendNo.MaxSize = new System.Drawing.Size(402, 24);
            this.lcItemRordVendNo.MinSize = new System.Drawing.Size(402, 24);
            this.lcItemRordVendNo.Name = "lcItemRordVendNo";
            this.lcItemRordVendNo.OptionsTableLayoutItem.ColumnIndex = 2;
            this.lcItemRordVendNo.OptionsTableLayoutItem.RowIndex = 1;
            this.lcItemRordVendNo.Size = new System.Drawing.Size(402, 24);
            this.lcItemRordVendNo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemRordVendNo.Text = "수주처";
            this.lcItemRordVendNo.TextSize = new System.Drawing.Size(40, 14);
            // 
            // lcItemRordCls
            // 
            this.lcItemRordCls.Control = this.lueRordCls;
            this.lcItemRordCls.Location = new System.Drawing.Point(641, 24);
            this.lcItemRordCls.MaxSize = new System.Drawing.Size(264, 24);
            this.lcItemRordCls.MinSize = new System.Drawing.Size(264, 24);
            this.lcItemRordCls.Name = "lcItemRordCls";
            this.lcItemRordCls.OptionsTableLayoutItem.ColumnIndex = 2;
            this.lcItemRordCls.Size = new System.Drawing.Size(264, 24);
            this.lcItemRordCls.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemRordCls.Text = "수주구분";
            this.lcItemRordCls.TextSize = new System.Drawing.Size(40, 14);
            // 
            // lcItemRordNo
            // 
            this.lcItemRordNo.Control = this.txtRordNo;
            this.lcItemRordNo.Location = new System.Drawing.Point(402, 24);
            this.lcItemRordNo.MaxSize = new System.Drawing.Size(239, 24);
            this.lcItemRordNo.MinSize = new System.Drawing.Size(239, 24);
            this.lcItemRordNo.Name = "lcItemRordNo";
            this.lcItemRordNo.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemRordNo.Size = new System.Drawing.Size(239, 24);
            this.lcItemRordNo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemRordNo.Text = "수주번호";
            this.lcItemRordNo.TextSize = new System.Drawing.Size(40, 14);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(905, 24);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(198, 24);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // PD310110P10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1147, 555);
            this.Controls.Add(this.lc);
            this.Name = "PD310110P10";
            this.Text = "수주검색";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtRordNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lueRordCls.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordVendNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordCls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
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
        private Controls.LookUpEditEx lueRordCls;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRordCls;
        private Controls.TextEditEx txtRordNo;
        private Controls.DatePeriodEditEx dteRordDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRordNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRordDt;
        private UserControls.FindTextEdit fteRordVendNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRordVendNo;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}