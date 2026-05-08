namespace GMINMES.View.CD
{
    partial class CD120200L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CD120200L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.spnCloYy = new GMINMES.View.Controls.SpinEditEx();
            this.gridM10 = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemCloYy = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnCloYy.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCloYy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.spnCloYy);
            this.lc.Controls.Add(this.gridM10);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(813, 266, 250, 350);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(753, 418);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // spnCloYy
            // 
            this.spnCloYy.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnCloYy.EnterMoveNextControl = true;
            this.spnCloYy.Location = new System.Drawing.Point(67, 43);
            this.spnCloYy.Name = "spnCloYy";
            this.spnCloYy.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnCloYy.Size = new System.Drawing.Size(128, 20);
            this.spnCloYy.StyleController = this.lc;
            this.spnCloYy.TabIndex = 7;
            // 
            // gridM10
            // 
            this.gridM10.BlockSize = 10;
            this.gridM10.ColumnAutoWidth = false;
            this.gridM10.CurrentRecords = 0;
            this.gridM10.DataSource = null;
            this.gridM10.Editable = false;
            this.gridM10.EnableAppearanceEvenRow = true;
            this.gridM10.EnableAppearanceFocusedCell = false;
            this.gridM10.EnableAppearanceFocusedRow = true;
            this.gridM10.EnableAppearanceOddRow = true;
            this.gridM10.FocusedColumn = null;
            this.gridM10.FocusedRowHandle = -2147483648;
            this.gridM10.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            this.gridM10.Landscape = false;
            this.gridM10.LayoutFileName = "";
            this.gridM10.Location = new System.Drawing.Point(12, 79);
            this.gridM10.MultiSelect = true;
            this.gridM10.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridM10.Name = "gridM10";
            this.gridM10.OperCompress = true;
            this.gridM10.PageFooterCenter = "";
            this.gridM10.PageFooterLeft = "";
            this.gridM10.PageFooterRight = "";
            this.gridM10.PageHeaderCenter = "";
            this.gridM10.PageHeaderLeft = "";
            this.gridM10.PageHeaderRight = "";
            this.gridM10.PageNo = 1;
            this.gridM10.PrintFooter = "";
            this.gridM10.PrintHeader = "";
            this.gridM10.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridM10.ReadOnly = true;
            this.gridM10.ShowColumnHeaders = true;
            this.gridM10.ShowDetailButtons = false;
            this.gridM10.ShowFooter = false;
            this.gridM10.ShowGroupPanel = false;
            this.gridM10.ShowPaging = false;
            this.gridM10.Size = new System.Drawing.Size(729, 327);
            this.gridM10.TabIndex = 6;
            this.gridM10.ToolTipController = null;
            this.gridM10.TotalPages = 0;
            this.gridM10.TotalRecords = 0;
            this.gridM10.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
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
            this.lcGrid.Control = this.gridM10;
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
            this.lcItemCloYy,
            this.emptySpaceItem2});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(733, 67);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemCloYy
            // 
            this.lcItemCloYy.Control = this.spnCloYy;
            this.lcItemCloYy.CustomizationFormText = "lcItemCloYy";
            this.lcItemCloYy.Location = new System.Drawing.Point(0, 0);
            this.lcItemCloYy.MaxSize = new System.Drawing.Size(175, 24);
            this.lcItemCloYy.MinSize = new System.Drawing.Size(175, 24);
            this.lcItemCloYy.Name = "lcItemCloYy";
            this.lcItemCloYy.Size = new System.Drawing.Size(175, 24);
            this.lcItemCloYy.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemCloYy.Text = "마감년도";
            this.lcItemCloYy.TextSize = new System.Drawing.Size(40, 14);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
            this.emptySpaceItem2.Location = new System.Drawing.Point(175, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(534, 24);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // CD120200L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 490);
            this.Controls.Add(this.lc);
            this.Name = "CD120200L10";
            this.Text = "마감관리";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spnCloYy.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemCloYy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private GridControls.GridEx gridM10;
        private DevExpress.XtraLayout.LayoutControlItem lcGrid;
        private Controls.SpinEditEx spnCloYy;
        private DevExpress.XtraLayout.LayoutControlItem lcItemCloYy;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
    }
}