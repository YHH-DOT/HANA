namespace GMINMES.View.PM
{
    partial class PM710110L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PM710110L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.dteDataRegdt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.txtItemPartCd = new GMINMES.View.UserControls.FindTextEdit();
            this.txtMowaNo = new GMINMES.View.Controls.TextEditEx();
            this.gridEx = new GMINMES.View.GridControls.GridEx();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemDataRegdt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemItemPartCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemMowaNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMowaNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDataRegdt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemPartCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMowaNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.dteDataRegdt);
            this.lc.Controls.Add(this.txtItemPartCd);
            this.lc.Controls.Add(this.txtMowaNo);
            this.lc.Controls.Add(this.gridEx);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1059, 187, 456, 597);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1183, 418);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // dteDataRegdt
            // 
            this.dteDataRegdt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.dteDataRegdt.Appearance.Options.UseBackColor = true;
            this.dteDataRegdt.EditFrValue = new System.DateTime(2017, 7, 19, 19, 22, 26, 585);
            this.dteDataRegdt.EditToValue = new System.DateTime(2017, 7, 19, 19, 22, 26, 585);
            this.dteDataRegdt.Location = new System.Drawing.Point(503, 43);
            this.dteDataRegdt.MinimumSize = new System.Drawing.Size(264, 20);
            this.dteDataRegdt.Name = "dteDataRegdt";
            this.dteDataRegdt.Size = new System.Drawing.Size(276, 20);
            this.dteDataRegdt.TabIndex = 16;
            // 
            // txtItemPartCd
            // 
            this.txtItemPartCd.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtItemPartCd.Appearance.Options.UseBackColor = true;
            this.txtItemPartCd.CodeField = "ID";
            this.txtItemPartCd.CodeId = null;
            this.txtItemPartCd.CodeName = null;
            this.txtItemPartCd.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtItemPartCd.EditValue = null;
            this.txtItemPartCd.Location = new System.Drawing.Point(123, 67);
            this.txtItemPartCd.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtItemPartCd.mNameBoxWidth = 90;
            this.txtItemPartCd.mOptionBoxValue = null;
            this.txtItemPartCd.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtItemPartCd.Name = "txtItemPartCd";
            this.txtItemPartCd.NameField = "NM";
            this.txtItemPartCd.OptionBoxHidden = true;
            this.txtItemPartCd.Parameter = null;
            this.txtItemPartCd.ReturnValue = null;
            this.txtItemPartCd.Size = new System.Drawing.Size(277, 20);
            this.txtItemPartCd.TabIndex = 9;
            // 
            // txtMowaNo
            // 
            this.txtMowaNo.EnterMoveNextControl = true;
            this.txtMowaNo.Location = new System.Drawing.Point(123, 43);
            this.txtMowaNo.Name = "txtMowaNo";
            this.txtMowaNo.Size = new System.Drawing.Size(277, 20);
            this.txtMowaNo.StyleController = this.lc;
            this.txtMowaNo.TabIndex = 7;
            // 
            // gridEx
            // 
            this.gridEx.BlockSize = 10;
            this.gridEx.ColumnAutoWidth = false;
            this.gridEx.CurrentRecords = 0;
            this.gridEx.DataSource = null;
            this.gridEx.Editable = false;
            this.gridEx.EnableAppearanceEvenRow = true;
            this.gridEx.EnableAppearanceFocusedCell = false;
            this.gridEx.EnableAppearanceFocusedRow = false;
            this.gridEx.EnableAppearanceOddRow = true;
            this.gridEx.FocusedColumn = null;
            this.gridEx.FocusedRowHandle = -2147483648;
            this.gridEx.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridEx.Landscape = false;
            this.gridEx.LayoutFileName = "";
            this.gridEx.Location = new System.Drawing.Point(12, 103);
            this.gridEx.MultiSelect = true;
            this.gridEx.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridEx.Name = "gridEx";
            this.gridEx.OperCompress = true;
            this.gridEx.PageFooterCenter = "";
            this.gridEx.PageFooterLeft = "";
            this.gridEx.PageFooterRight = "";
            this.gridEx.PageHeaderCenter = "";
            this.gridEx.PageHeaderLeft = "";
            this.gridEx.PageHeaderRight = "";
            this.gridEx.PageNo = 1;
            this.gridEx.PrintFooter = "";
            this.gridEx.PrintHeader = "";
            this.gridEx.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridEx.ReadOnly = true;
            this.gridEx.ShowColumnHeaders = true;
            this.gridEx.ShowDetailButtons = false;
            this.gridEx.ShowFooter = false;
            this.gridEx.ShowGroupPanel = false;
            this.gridEx.ShowPaging = false;
            this.gridEx.Size = new System.Drawing.Size(1159, 303);
            this.gridEx.TabIndex = 6;
            this.gridEx.ToolTipController = null;
            this.gridEx.TotalPages = 0;
            this.gridEx.TotalRecords = 0;
            this.gridEx.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 26);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(733, 388);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(105, 14);
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2,
            this.lcGroupSearch});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1183, 418);
            this.lcGroupBase.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.gridEx;
            this.layoutControlItem2.CustomizationFormText = "layoutControlItem2";
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 91);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1163, 307);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemMowaNo,
            this.emptySpaceItem1,
            this.emptySpaceItem2,
            this.lcItemItemPartCd,
            this.lcItemDataRegdt});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1163, 91);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemDataRegdt
            // 
            this.lcItemDataRegdt.Control = this.dteDataRegdt;
            this.lcItemDataRegdt.Location = new System.Drawing.Point(380, 0);
            this.lcItemDataRegdt.Name = "lcItemDataRegdt";
            this.lcItemDataRegdt.Size = new System.Drawing.Size(379, 24);
            this.lcItemDataRegdt.TextSize = new System.Drawing.Size(96, 14);
            // 
            // lcItemItemPartCd
            // 
            this.lcItemItemPartCd.Control = this.txtItemPartCd;
            this.lcItemItemPartCd.Location = new System.Drawing.Point(0, 24);
            this.lcItemItemPartCd.Name = "lcItemItemPartCd";
            this.lcItemItemPartCd.Size = new System.Drawing.Size(380, 24);
            this.lcItemItemPartCd.TextSize = new System.Drawing.Size(96, 14);
            // 
            // lcItemMowaNo
            // 
            this.lcItemMowaNo.Control = this.txtMowaNo;
            this.lcItemMowaNo.Location = new System.Drawing.Point(0, 0);
            this.lcItemMowaNo.Name = "lcItemMowaNo";
            this.lcItemMowaNo.Size = new System.Drawing.Size(380, 24);
            this.lcItemMowaNo.TextSize = new System.Drawing.Size(96, 14);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(380, 24);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(379, 24);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(759, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(380, 48);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // PM710110L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1183, 490);
            this.Controls.Add(this.lc);
            this.Name = "PM710110L10";
            this.Text = "창고이동리스트";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtMowaNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDataRegdt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemPartCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMowaNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private GridControls.GridEx gridEx;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private Controls.LayoutControlEx lc;
        private Controls.TextEditEx txtMowaNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemMowaNo;
        private UserControls.FindTextEdit txtItemPartCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemItemPartCd;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private Controls.DatePeriodEditEx dteDataRegdt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemDataRegdt;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}