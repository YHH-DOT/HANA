namespace GMINMES.View.UserControls
{
    partial class EditListView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditListView));
            this.barManager = new DevExpress.XtraBars.BarManager();
            this.barTools = new DevExpress.XtraBars.Bar();
            this.barButtonAdd = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonDelete = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonLink = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonUnlink = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonExport = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.gridLink = new GMINMES.View.GridControls.GridEx();
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
            this.SuspendLayout();
            // 
            // barManager
            // 
            this.barManager.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.barTools});
            this.barManager.Categories.AddRange(new DevExpress.XtraBars.BarManagerCategory[] {
            new DevExpress.XtraBars.BarManagerCategory("Edit", new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b"))});
            this.barManager.DockControls.Add(this.barDockControlTop);
            this.barManager.DockControls.Add(this.barDockControlBottom);
            this.barManager.DockControls.Add(this.barDockControlLeft);
            this.barManager.DockControls.Add(this.barDockControlRight);
            this.barManager.Form = this;
            this.barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonAdd,
            this.barButtonDelete,
            this.barButtonLink,
            this.barButtonUnlink,
            this.barButtonExport});
            this.barManager.MaxItemId = 5;
            // 
            // barTools
            // 
            this.barTools.BarName = "Tools";
            this.barTools.DockCol = 0;
            this.barTools.DockRow = 0;
            this.barTools.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.barTools.FloatLocation = new System.Drawing.Point(362, 118);
            this.barTools.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonAdd),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonDelete),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonLink, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonUnlink),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonExport, true)});
            this.barTools.OptionsBar.AllowQuickCustomization = false;
            this.barTools.OptionsBar.DrawDragBorder = false;
            this.barTools.OptionsBar.UseWholeRow = true;
            this.barTools.Text = "Tools";
            // 
            // barButtonAdd
            // 
            this.barButtonAdd.Caption = "추가[Ctrl + Ins]";
            this.barButtonAdd.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
            this.barButtonAdd.Id = 3;
            this.barButtonAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonAdd.ImageOptions.Image")));
            this.barButtonAdd.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonAdd.ImageOptions.LargeImage")));
            this.barButtonAdd.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Insert));
            this.barButtonAdd.Name = "barButtonAdd";
            this.barButtonAdd.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonDelete
            // 
            this.barButtonDelete.Caption = "삭제[Ctrl + Del]";
            this.barButtonDelete.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
            this.barButtonDelete.Id = 4;
            this.barButtonDelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.ImageOptions.Image")));
            this.barButtonDelete.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.ImageOptions.LargeImage")));
            this.barButtonDelete.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete));
            this.barButtonDelete.Name = "barButtonDelete";
            this.barButtonDelete.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonLink
            // 
            this.barButtonLink.Caption = "연결추가";
            this.barButtonLink.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
            this.barButtonLink.Id = 0;
            this.barButtonLink.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonLink.ImageOptions.Image")));
            this.barButtonLink.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonLink.ImageOptions.LargeImage")));
            this.barButtonLink.Name = "barButtonLink";
            this.barButtonLink.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonUnlink
            // 
            this.barButtonUnlink.Caption = "연결제거";
            this.barButtonUnlink.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
            this.barButtonUnlink.Id = 1;
            this.barButtonUnlink.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonUnlink.ImageOptions.Image")));
            this.barButtonUnlink.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonUnlink.ImageOptions.LargeImage")));
            this.barButtonUnlink.Name = "barButtonUnlink";
            this.barButtonUnlink.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonExport
            // 
            this.barButtonExport.Caption = "엑셀변환";
            this.barButtonExport.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
            this.barButtonExport.Id = 2;
            this.barButtonExport.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonExport.ImageOptions.Image")));
            this.barButtonExport.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonExport.ImageOptions.LargeImage")));
            this.barButtonExport.Name = "barButtonExport";
            this.barButtonExport.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager;
            this.barDockControlTop.Size = new System.Drawing.Size(600, 31);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 200);
            this.barDockControlBottom.Manager = this.barManager;
            this.barDockControlBottom.Size = new System.Drawing.Size(600, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 31);
            this.barDockControlLeft.Manager = this.barManager;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 169);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(600, 31);
            this.barDockControlRight.Manager = this.barManager;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 169);
            // 
            // gridLink
            // 
            this.gridLink.BlockSize = 10;
            this.gridLink.ColumnAutoWidth = false;
            this.gridLink.CurrentRecords = 0;
            this.gridLink.DataSource = null;
            this.gridLink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLink.Editable = false;
            this.gridLink.EnableAppearanceEvenRow = true;
            this.gridLink.EnableAppearanceFocusedCell = false;
            this.gridLink.EnableAppearanceFocusedRow = false;
            this.gridLink.EnableAppearanceOddRow = true;
            this.gridLink.FocusedColumn = null;
            this.gridLink.FocusedRowHandle = -2147483648;
            this.gridLink.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridLink.Landscape = false;
            this.gridLink.LayoutFileName = "";
            this.gridLink.Location = new System.Drawing.Point(0, 31);
            this.gridLink.MultiSelect = true;
            this.gridLink.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridLink.Name = "gridLink";
            this.gridLink.OperCompress = true;
            this.gridLink.PageFooterCenter = "";
            this.gridLink.PageFooterLeft = "";
            this.gridLink.PageFooterRight = "";
            this.gridLink.PageHeaderCenter = "";
            this.gridLink.PageHeaderLeft = "";
            this.gridLink.PageHeaderRight = "";
            this.gridLink.PageNo = 1;
            this.gridLink.PrintFooter = "";
            this.gridLink.PrintHeader = "";
            this.gridLink.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridLink.ReadOnly = true;
            this.gridLink.ShowColumnHeaders = true;
            this.gridLink.ShowDetailButtons = false;
            this.gridLink.ShowFooter = false;
            this.gridLink.ShowGroupPanel = false;
            this.gridLink.ShowPaging = false;
            this.gridLink.Size = new System.Drawing.Size(600, 169);
            this.gridLink.TabIndex = 4;
            this.gridLink.ToolTipController = null;
            this.gridLink.TotalPages = 0;
            this.gridLink.TotalRecords = 0;
            this.gridLink.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // EditListView
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridLink);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "EditListView";
            this.Size = new System.Drawing.Size(600, 200);
            ((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager;
        private DevExpress.XtraBars.Bar barTools;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem barButtonLink;
        private DevExpress.XtraBars.BarButtonItem barButtonUnlink;
        private DevExpress.XtraBars.BarButtonItem barButtonExport;
        private GridControls.GridEx gridLink;
        public DevExpress.XtraBars.BarButtonItem barButtonAdd;
        public DevExpress.XtraBars.BarButtonItem barButtonDelete;
    }
}
