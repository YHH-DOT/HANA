namespace GMINMES.View.MM
{
    partial class MM210110L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MM210110L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.gridEx = new GMINMES.View.GridControls.GridEx();
            this.txtModuleNm = new GMINMES.View.Controls.TextEditEx();
            this.chkUseYn = new GMINMES.View.Controls.CheckEditSearchEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemModuleNm = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemUseYn = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtModuleNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseYn.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemModuleNm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemUseYn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.gridEx);
            this.lc.Controls.Add(this.txtModuleNm);
            this.lc.Controls.Add(this.chkUseYn);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 31);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(813, 266, 250, 350);
            this.lc.Root = this.layoutControlGroup1;
            this.lc.Size = new System.Drawing.Size(929, 434);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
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
            this.gridEx.Location = new System.Drawing.Point(12, 81);
            this.gridEx.MultiSelect = false;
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
            this.gridEx.Size = new System.Drawing.Size(905, 341);
            this.gridEx.TabIndex = 5;
            this.gridEx.ToolTipController = null;
            this.gridEx.TotalPages = 0;
            this.gridEx.TotalRecords = 0;
            this.gridEx.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // txtModuleNm
            // 
            this.txtModuleNm.Location = new System.Drawing.Point(67, 43);
            this.txtModuleNm.Name = "txtModuleNm";
            this.txtModuleNm.Size = new System.Drawing.Size(177, 20);
            this.txtModuleNm.StyleController = this.lc;
            this.txtModuleNm.TabIndex = 4;
            // 
            // chkUseYn
            // 
            this.chkUseYn.AllText = "전체";
            this.chkUseYn.EditValue = "Y";
            this.chkUseYn.Location = new System.Drawing.Point(346, 43);
            this.chkUseYn.Name = "chkUseYn";
            this.chkUseYn.NText = "미사용";
            this.chkUseYn.Properties.AllowGrayed = true;
            this.chkUseYn.Properties.AutoWidth = true;
            this.chkUseYn.Properties.Caption = "사용";
            this.chkUseYn.Properties.ValueChecked = "Y";
            this.chkUseYn.Properties.ValueUnchecked = "N";
            this.chkUseYn.Size = new System.Drawing.Size(42, 19);
            this.chkUseYn.StyleController = this.lc;
            this.chkUseYn.TabIndex = 61;
            this.chkUseYn.YText = "사용";
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "Root";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemGrid,
            this.simpleSeparator1,
            this.lcGroupSearch});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(929, 434);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // lcItemGrid
            // 
            this.lcItemGrid.Control = this.gridEx;
            this.lcItemGrid.CustomizationFormText = "lcItemGrid";
            this.lcItemGrid.Location = new System.Drawing.Point(0, 69);
            this.lcItemGrid.Name = "lcItemGrid";
            this.lcItemGrid.Size = new System.Drawing.Size(909, 345);
            this.lcItemGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemGrid.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 67);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(909, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem4,
            this.lcItemModuleNm,
            this.lcItemUseYn,
            this.emptySpaceItem1});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(909, 67);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem4
            // 
            this.emptySpaceItem4.AllowHotTrack = false;
            this.emptySpaceItem4.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem4.Location = new System.Drawing.Point(224, 0);
            this.emptySpaceItem4.MaxSize = new System.Drawing.Size(55, 24);
            this.emptySpaceItem4.MinSize = new System.Drawing.Size(55, 24);
            this.emptySpaceItem4.Name = "emptySpaceItem4";
            this.emptySpaceItem4.Size = new System.Drawing.Size(55, 24);
            this.emptySpaceItem4.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem4.Text = "emptySpaceItem2";
            this.emptySpaceItem4.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemModuleNm
            // 
            this.lcItemModuleNm.Control = this.txtModuleNm;
            this.lcItemModuleNm.CustomizationFormText = "lcItemModuleNm";
            this.lcItemModuleNm.Location = new System.Drawing.Point(0, 0);
            this.lcItemModuleNm.MaxSize = new System.Drawing.Size(224, 24);
            this.lcItemModuleNm.MinSize = new System.Drawing.Size(224, 24);
            this.lcItemModuleNm.Name = "lcItemModuleNm";
            this.lcItemModuleNm.Size = new System.Drawing.Size(224, 24);
            this.lcItemModuleNm.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemModuleNm.Text = "모듈명";
            this.lcItemModuleNm.TextSize = new System.Drawing.Size(40, 14);
            // 
            // lcItemUseYn
            // 
            this.lcItemUseYn.Control = this.chkUseYn;
            this.lcItemUseYn.CustomizationFormText = "lcItemUseYn";
            this.lcItemUseYn.Location = new System.Drawing.Point(279, 0);
            this.lcItemUseYn.MaxSize = new System.Drawing.Size(224, 24);
            this.lcItemUseYn.MinSize = new System.Drawing.Size(224, 24);
            this.lcItemUseYn.Name = "lcItemUseYn";
            this.lcItemUseYn.Size = new System.Drawing.Size(224, 24);
            this.lcItemUseYn.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemUseYn.Text = "사용여부";
            this.lcItemUseYn.TextSize = new System.Drawing.Size(40, 14);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem1.Location = new System.Drawing.Point(503, 0);
            this.emptySpaceItem1.MaxSize = new System.Drawing.Size(55, 24);
            this.emptySpaceItem1.MinSize = new System.Drawing.Size(55, 24);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(382, 24);
            this.emptySpaceItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem1.Text = "emptySpaceItem2";
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // MM210110L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(929, 490);
            this.Controls.Add(this.lc);
            this.Name = "MM210110L10";
            this.Text = "MM210110L10";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            this.lc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtModuleNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkUseYn.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemModuleNm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemUseYn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private GMINMES.View.Controls.TextEditEx txtModuleNm;
        private DevExpress.XtraLayout.LayoutControlItem lcItemModuleNm;
        private GMINMES.View.GridControls.GridEx gridEx;
        private DevExpress.XtraLayout.LayoutControlItem lcItemGrid;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
        private Controls.CheckEditSearchEx chkUseYn;
        private DevExpress.XtraLayout.LayoutControlItem lcItemUseYn;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}