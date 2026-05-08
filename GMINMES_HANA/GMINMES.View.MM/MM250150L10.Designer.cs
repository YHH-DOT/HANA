namespace GMINMES.View.MM
{
	partial class MM250150L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MM250150L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.gridEx = new GMINMES.View.GridControls.GridEx();
            this.txtFindText = new GMINMES.View.Controls.TextEditEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcItemGridEx = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGridEx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.gridEx);
            this.lc.Controls.Add(this.txtFindText);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2591, 464, 594, 350);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(753, 418);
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
            this.gridEx.Size = new System.Drawing.Size(729, 325);
            this.gridEx.TabIndex = 5;
            this.gridEx.ToolTipController = null;
            this.gridEx.TotalPages = 0;
            this.gridEx.TotalRecords = 0;
            this.gridEx.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // txtFindText
            // 
            this.txtFindText.EnterMoveNextControl = true;
            this.txtFindText.Location = new System.Drawing.Point(87, 43);
            this.txtFindText.Name = "txtFindText";
            this.txtFindText.Size = new System.Drawing.Size(450, 20);
            this.txtFindText.StyleController = this.lc;
            this.txtFindText.TabIndex = 4;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.simpleSeparator1,
            this.lcItemGridEx,
            this.lcGroupSearch});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(753, 418);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcItemFindText
            // 
            this.lcItemFindText.Control = this.txtFindText;
            this.lcItemFindText.CustomizationFormText = "Find Text: ";
            this.lcItemFindText.Location = new System.Drawing.Point(0, 0);
            this.lcItemFindText.Name = "lcItemFindText";
            this.lcItemFindText.Size = new System.Drawing.Size(517, 24);
            this.lcItemFindText.Text = "Find Text: ";
            this.lcItemFindText.TextSize = new System.Drawing.Size(60, 14);
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 67);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(733, 2);
            // 
            // lcItemGridEx
            // 
            this.lcItemGridEx.Control = this.gridEx;
            this.lcItemGridEx.CustomizationFormText = "lcItemGridEx";
            this.lcItemGridEx.Location = new System.Drawing.Point(0, 69);
            this.lcItemGridEx.Name = "lcItemGridEx";
            this.lcItemGridEx.Size = new System.Drawing.Size(733, 329);
            this.lcItemGridEx.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemGridEx.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem1.Location = new System.Drawing.Point(517, 0);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(192, 24);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFindText,
            this.emptySpaceItem1});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(733, 67);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // MM250150L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(753, 490);
            this.Controls.Add(this.lc);
            this.Name = "MM250150L10";
            this.Text = "코드헬프";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGridEx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private GMINMES.View.Controls.TextEditEx txtFindText;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
        private GMINMES.View.GridControls.GridEx gridEx;
		private DevExpress.XtraLayout.LayoutControlItem lcItemGridEx;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
    }
}