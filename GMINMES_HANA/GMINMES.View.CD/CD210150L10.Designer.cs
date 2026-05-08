namespace GMINMES.View.CD
{
    partial class CD210150L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CD210150L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.cboMonth = new GMINMES.View.Controls.ComboBoxEditEx();
            this.spnStYear = new GMINMES.View.Controls.SpinEditEx();
            this.gridList = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemStYear = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemMonth = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboMonth.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnStYear.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemStYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMonth)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.cboMonth);
            this.lc.Controls.Add(this.spnStYear);
            this.lc.Controls.Add(this.gridList);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(813, 266, 250, 350);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(753, 418);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // cboMonth
            // 
            this.cboMonth.DisplayMember = null;
            this.cboMonth.EnterMoveNextControl = true;
            this.cboMonth.Location = new System.Drawing.Point(242, 43);
            this.cboMonth.Name = "cboMonth";
            this.cboMonth.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.cboMonth.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboMonth.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboMonth.SelectedValue = null;
            this.cboMonth.Size = new System.Drawing.Size(93, 20);
            this.cboMonth.StyleController = this.lc;
            this.cboMonth.TabIndex = 9;
            this.cboMonth.ValueMember = null;
            // 
            // spnStYear
            // 
            this.spnStYear.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnStYear.EnterMoveNextControl = true;
            this.spnStYear.Location = new System.Drawing.Point(67, 43);
            this.spnStYear.Name = "spnStYear";
            this.spnStYear.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnStYear.Size = new System.Drawing.Size(128, 20);
            this.spnStYear.StyleController = this.lc;
            this.spnStYear.TabIndex = 7;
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
            this.gridList.Location = new System.Drawing.Point(12, 79);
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
            this.gridList.Size = new System.Drawing.Size(729, 327);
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
            this.lcGroupSearch});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(753, 418);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridList;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 67);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(733, 331);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemStYear,
            this.emptySpaceItem2,
            this.lcItemMonth});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(733, 67);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemStYear
            // 
            this.lcItemStYear.Control = this.spnStYear;
            this.lcItemStYear.CustomizationFormText = "lcItemStYear";
            this.lcItemStYear.Location = new System.Drawing.Point(0, 0);
            this.lcItemStYear.MaxSize = new System.Drawing.Size(175, 24);
            this.lcItemStYear.MinSize = new System.Drawing.Size(175, 24);
            this.lcItemStYear.Name = "lcItemStYear";
            this.lcItemStYear.Size = new System.Drawing.Size(175, 24);
            this.lcItemStYear.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemStYear.Text = "근무년도";
            this.lcItemStYear.TextSize = new System.Drawing.Size(40, 14);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem2.Location = new System.Drawing.Point(315, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(394, 24);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemMonth
            // 
            this.lcItemMonth.Control = this.cboMonth;
            this.lcItemMonth.Location = new System.Drawing.Point(175, 0);
            this.lcItemMonth.MaxSize = new System.Drawing.Size(140, 24);
            this.lcItemMonth.MinSize = new System.Drawing.Size(140, 24);
            this.lcItemMonth.Name = "lcItemMonth";
            this.lcItemMonth.Size = new System.Drawing.Size(140, 24);
            this.lcItemMonth.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemMonth.Text = "근무월";
            this.lcItemMonth.TextSize = new System.Drawing.Size(40, 14);
            // 
            // CD210150L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 490);
            this.Controls.Add(this.lc);
            this.Name = "CD210150L10";
            this.Text = "근무월력관리";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cboMonth.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnStYear.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemStYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMonth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private GridControls.GridEx gridList;
        private DevExpress.XtraLayout.LayoutControlItem lcGrid;
        private Controls.SpinEditEx spnStYear;
        private DevExpress.XtraLayout.LayoutControlItem lcItemStYear;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private Controls.ComboBoxEditEx cboMonth;
        private DevExpress.XtraLayout.LayoutControlItem lcItemMonth;
    }
}