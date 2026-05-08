namespace GMINMES.View.EM
{
	partial class EM110110L30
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EM110110L30));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.txtEquiNm = new GMINMES.View.Controls.TextEditEx();
            this.gridList = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemEquiNm = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtEquiNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEquiNm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.txtEquiNm);
            this.lc.Controls.Add(this.gridList);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(3483, 414, 429, 616);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1092, 418);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // txtEquiNm
            // 
            this.txtEquiNm.EnterMoveNextControl = true;
            this.txtEquiNm.Location = new System.Drawing.Point(65, 39);
            this.txtEquiNm.Name = "txtEquiNm";
            this.txtEquiNm.Size = new System.Drawing.Size(224, 20);
            this.txtEquiNm.StyleController = this.lc;
            this.txtEquiNm.TabIndex = 14;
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
            this.gridList.Location = new System.Drawing.Point(11, 75);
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
            this.gridList.Size = new System.Drawing.Size(1070, 333);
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
            this.lcGrid,
            this.simpleSeparator1,
            this.lcGroupSearch});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1092, 418);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridList;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 65);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1074, 337);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 63);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1074, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemEquiNm,
            this.emptySpaceItem3});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1074, 63);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemEquiNm
            // 
            this.lcItemEquiNm.Control = this.txtEquiNm;
            this.lcItemEquiNm.CustomizationFormText = "lcItemEquiNm";
            this.lcItemEquiNm.Location = new System.Drawing.Point(0, 0);
            this.lcItemEquiNm.Name = "lcItemEquiNm";
            this.lcItemEquiNm.Size = new System.Drawing.Size(271, 24);
            this.lcItemEquiNm.Text = "설비명칭";
            this.lcItemEquiNm.TextSize = new System.Drawing.Size(40, 14);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem3.Location = new System.Drawing.Point(271, 0);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(781, 24);
            this.emptySpaceItem3.Text = "emptySpaceItem2";
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // EM110110L30
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1092, 490);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "EM110110L30";
            this.Text = "설비등록";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtEquiNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemEquiNm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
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
        private Controls.TextEditEx txtEquiNm;
        private DevExpress.XtraLayout.LayoutControlItem lcItemEquiNm;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
    }
}