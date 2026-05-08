namespace GMINMES.View.PD
{
	partial class PD310110L20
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PD310110L20));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.buttonEx1 = new GMINMES.View.Controls.ButtonEx();
            this.dteEiobDt = new GMINMES.View.Controls.DateEditEx();
            this.txtEiobNo = new GMINMES.View.Controls.TextEditEx();
            this.gridList = new GMINMES.View.GridControls.GridEx();
            this.txtEiobVendNo = new GMINMES.View.UserControls.FindTextEdit();
            this.chkSelect = new GMINMES.View.Controls.CheckEditEx();
            this.lcItemEiobNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemEiobVendNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemEiobDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dteEiobDt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteEiobDt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEiobNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkSelect.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobVendNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.buttonEx1);
            this.lc.Controls.Add(this.dteEiobDt);
            this.lc.Controls.Add(this.txtEiobNo);
            this.lc.Controls.Add(this.gridList);
            this.lc.Controls.Add(this.txtEiobVendNo);
            this.lc.Controls.Add(this.chkSelect);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemEiobNo});
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(898, 245, 429, 616);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1022, 502);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // buttonEx1
            // 
            this.buttonEx1.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.buttonEx1.Appearance.Options.UseForeColor = true;
            this.buttonEx1.IsObjectState = GMINMES.View.Controls.ButtonEx.isObjectState.Off;
            this.buttonEx1.Location = new System.Drawing.Point(679, 43);
            this.buttonEx1.Name = "buttonEx1";
            this.buttonEx1.Size = new System.Drawing.Size(157, 22);
            this.buttonEx1.StyleController = this.lc;
            this.buttonEx1.TabIndex = 22;
            this.buttonEx1.Text = "거래명세표 출력";
            this.buttonEx1.ViewHot = GMINMES.View.Controls.ButtonEx.viewHot.Off;
            this.buttonEx1.ViewType = GMINMES.View.Controls.ButtonEx.viewType.None;
            this.buttonEx1.Click += new System.EventHandler(this.buttonEx1_Click);
            // 
            // dteEiobDt
            // 
            this.dteEiobDt.EditValue = null;
            this.dteEiobDt.EditValueChar10Dash = "";
            this.dteEiobDt.EditValueChar8 = "";
            this.dteEiobDt.EnterMoveNextControl = true;
            this.dteEiobDt.Location = new System.Drawing.Point(97, 43);
            this.dteEiobDt.Name = "dteEiobDt";
            this.dteEiobDt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteEiobDt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dteEiobDt.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTimeAdvancingCaret;
            this.dteEiobDt.Size = new System.Drawing.Size(184, 20);
            this.dteEiobDt.StyleController = this.lc;
            this.dteEiobDt.TabIndex = 21;
            // 
            // txtEiobNo
            // 
            this.txtEiobNo.EnterMoveNextControl = true;
            this.txtEiobNo.Location = new System.Drawing.Point(87, 67);
            this.txtEiobNo.Name = "txtEiobNo";
            this.txtEiobNo.Size = new System.Drawing.Size(266, 20);
            this.txtEiobNo.StyleController = this.lc;
            this.txtEiobNo.TabIndex = 20;
            this.txtEiobNo.text = false;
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
            this.gridList.Location = new System.Drawing.Point(12, 111);
            this.gridList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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
            this.gridList.Size = new System.Drawing.Size(998, 379);
            this.gridList.TabIndex = 6;
            this.gridList.ToolTipController = null;
            this.gridList.TotalPages = 0;
            this.gridList.TotalRecords = 0;
            this.gridList.ViewRegistered = null;
            this.gridList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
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
            this.txtEiobVendNo.Location = new System.Drawing.Point(358, 43);
            this.txtEiobVendNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtEiobVendNo.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtEiobVendNo.mNameBoxWidth = 90;
            this.txtEiobVendNo.mOptionBoxValue = null;
            this.txtEiobVendNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtEiobVendNo.Name = "txtEiobVendNo";
            this.txtEiobVendNo.NameField = "NM";
            this.txtEiobVendNo.OptionBoxHidden = true;
            this.txtEiobVendNo.Parameter = null;
            this.txtEiobVendNo.ReturnValue = null;
            this.txtEiobVendNo.Size = new System.Drawing.Size(317, 20);
            this.txtEiobVendNo.TabIndex = 15;
            // 
            // chkSelect
            // 
            this.chkSelect.EditValue = "Y";
            this.chkSelect.EnterMoveNextControl = true;
            this.chkSelect.Location = new System.Drawing.Point(12, 83);
            this.chkSelect.Name = "chkSelect";
            this.chkSelect.NText = null;
            this.chkSelect.Properties.AutoWidth = true;
            this.chkSelect.Properties.Caption = "전체선택";
            this.chkSelect.Properties.ValueChecked = "Y";
            this.chkSelect.Properties.ValueUnchecked = "N";
            this.chkSelect.Size = new System.Drawing.Size(62, 19);
            this.chkSelect.StyleController = this.lc;
            this.chkSelect.TabIndex = 79;
            this.chkSelect.YText = null;
            // 
            // lcItemEiobNo
            // 
            this.lcItemEiobNo.Control = this.txtEiobNo;
            this.lcItemEiobNo.Location = new System.Drawing.Point(0, 24);
            this.lcItemEiobNo.MaxSize = new System.Drawing.Size(333, 24);
            this.lcItemEiobNo.MinSize = new System.Drawing.Size(333, 24);
            this.lcItemEiobNo.Name = "lcItemEiobNo";
            this.lcItemEiobNo.OptionsTableLayoutItem.RowIndex = 1;
            this.lcItemEiobNo.Size = new System.Drawing.Size(333, 24);
            this.lcItemEiobNo.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemEiobNo.Text = "수불전표번호";
            this.lcItemEiobNo.TextSize = new System.Drawing.Size(60, 14);
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGrid,
            this.simpleSeparator1,
            this.lcGroupSearch,
            this.layoutControlItem3,
            this.emptySpaceItem2});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1022, 502);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridList;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 99);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1002, 383);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 69);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1002, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem1,
            this.lcItemEiobVendNo,
            this.lcItemEiobDt,
            this.layoutControlItem2});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1002, 69);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(816, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(162, 26);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemEiobVendNo
            // 
            this.lcItemEiobVendNo.Control = this.txtEiobVendNo;
            this.lcItemEiobVendNo.CustomizationFormText = "lcItemEiobVendNo";
            this.lcItemEiobVendNo.Location = new System.Drawing.Point(261, 0);
            this.lcItemEiobVendNo.Name = "lcItemEiobVendNo";
            this.lcItemEiobVendNo.Size = new System.Drawing.Size(394, 26);
            this.lcItemEiobVendNo.Text = "거래처";
            this.lcItemEiobVendNo.TextSize = new System.Drawing.Size(70, 14);
            // 
            // lcItemEiobDt
            // 
            this.lcItemEiobDt.Control = this.dteEiobDt;
            this.lcItemEiobDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemEiobDt.Name = "lcItemEiobDt";
            this.lcItemEiobDt.Size = new System.Drawing.Size(261, 26);
            this.lcItemEiobDt.TextSize = new System.Drawing.Size(70, 14);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.buttonEx1;
            this.layoutControlItem2.Location = new System.Drawing.Point(655, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(161, 26);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.chkSelect;
            this.layoutControlItem3.CustomizationFormText = "layoutControlItem3";
            this.layoutControlItem3.Location = new System.Drawing.Point(0, 71);
            this.layoutControlItem3.MaxSize = new System.Drawing.Size(85, 28);
            this.layoutControlItem3.MinSize = new System.Drawing.Size(85, 28);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(85, 28);
            this.layoutControlItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem2.Location = new System.Drawing.Point(85, 71);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(917, 28);
            this.emptySpaceItem2.Text = "emptySpaceItem1";
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // PD310110L20
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1022, 574);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "PD310110L20";
            this.Text = "수불전표내역";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dteEiobDt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dteEiobDt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtEiobNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkSelect.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobVendNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEiobDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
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
        private Controls.TextEditEx txtEiobNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobNo;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private UserControls.FindTextEdit txtEiobVendNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobVendNo;
        private Controls.ButtonEx buttonEx1;
        private Controls.DateEditEx dteEiobDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEiobDt;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private Controls.CheckEditEx chkSelect;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
    }
}