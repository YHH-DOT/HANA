namespace GMINMES.View.UserControls
{
    partial class EditTreeView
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditTreeView));
			this.barManager = new DevExpress.XtraBars.BarManager();
			this.bar = new DevExpress.XtraBars.Bar();
			this.barButtonNew = new DevExpress.XtraBars.BarButtonItem();
			this.barButtonSave = new DevExpress.XtraBars.BarButtonItem();
			this.barButtonDelete = new DevExpress.XtraBars.BarButtonItem();
			this.barButtonSelectAll = new DevExpress.XtraBars.BarButtonItem();
			this.barButtonDeselectAll = new DevExpress.XtraBars.BarButtonItem();
			this.barButtonExport = new DevExpress.XtraBars.BarButtonItem();
			this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
			this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
			this.treeLink = new GMINMES.View.TreeControls.TreeListEx();
			((System.ComponentModel.ISupportInitialize)(this.barManager)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.treeLink)).BeginInit();
			this.SuspendLayout();
			// 
			// barManager
			// 
			this.barManager.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar});
			this.barManager.Categories.AddRange(new DevExpress.XtraBars.BarManagerCategory[] {
            new DevExpress.XtraBars.BarManagerCategory("Edit", new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b"))});
			this.barManager.DockControls.Add(this.barDockControlTop);
			this.barManager.DockControls.Add(this.barDockControlBottom);
			this.barManager.DockControls.Add(this.barDockControlLeft);
			this.barManager.DockControls.Add(this.barDockControlRight);
			this.barManager.Form = this;
			this.barManager.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonNew,
            this.barButtonSave,
            this.barButtonDelete,
            this.barButtonSelectAll,
            this.barButtonDeselectAll,
            this.barButtonExport});
			this.barManager.MaxItemId = 6;
			// 
			// bar
			// 
			this.bar.BarName = "Tools";
			this.bar.DockCol = 0;
			this.bar.DockRow = 0;
			this.bar.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
			this.bar.FloatLocation = new System.Drawing.Point(370, 115);
			this.bar.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonNew),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonSave, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonDelete, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonSelectAll, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonDeselectAll),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonExport, true)});
			this.bar.OptionsBar.AllowQuickCustomization = false;
			this.bar.OptionsBar.DrawDragBorder = false;
			this.bar.OptionsBar.UseWholeRow = true;
			this.bar.Text = "Tools";
			// 
			// barButtonNew
			// 
			this.barButtonNew.Caption = "추가";
			this.barButtonNew.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
			this.barButtonNew.Glyph = ((System.Drawing.Image)(resources.GetObject("barButtonNew.Glyph")));
			this.barButtonNew.Id = 3;
			this.barButtonNew.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("barButtonNew.LargeGlyph")));
			this.barButtonNew.Name = "barButtonNew";
			this.barButtonNew.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			// 
			// barButtonSave
			// 
			this.barButtonSave.Caption = "저장";
			this.barButtonSave.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
			this.barButtonSave.Glyph = ((System.Drawing.Image)(resources.GetObject("barButtonSave.Glyph")));
			this.barButtonSave.Id = 0;
			this.barButtonSave.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("barButtonSave.LargeGlyph")));
			this.barButtonSave.Name = "barButtonSave";
			this.barButtonSave.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			// 
			// barButtonDelete
			// 
			this.barButtonDelete.Caption = "삭제";
			this.barButtonDelete.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
			this.barButtonDelete.Glyph = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.Glyph")));
			this.barButtonDelete.Id = 1;
			this.barButtonDelete.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.LargeGlyph")));
			this.barButtonDelete.Name = "barButtonDelete";
			this.barButtonDelete.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			// 
			// barButtonSelectAll
			// 
			this.barButtonSelectAll.Caption = "전체선택";
			this.barButtonSelectAll.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
			this.barButtonSelectAll.Glyph = ((System.Drawing.Image)(resources.GetObject("barButtonSelectAll.Glyph")));
			this.barButtonSelectAll.Id = 4;
			this.barButtonSelectAll.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("barButtonSelectAll.LargeGlyph")));
			this.barButtonSelectAll.Name = "barButtonSelectAll";
			this.barButtonSelectAll.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			// 
			// barButtonDeselectAll
			// 
			this.barButtonDeselectAll.Caption = "선택해제";
			this.barButtonDeselectAll.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
			this.barButtonDeselectAll.Glyph = ((System.Drawing.Image)(resources.GetObject("barButtonDeselectAll.Glyph")));
			this.barButtonDeselectAll.Id = 5;
			this.barButtonDeselectAll.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("barButtonDeselectAll.LargeGlyph")));
			this.barButtonDeselectAll.Name = "barButtonDeselectAll";
			this.barButtonDeselectAll.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			// 
			// barButtonExport
			// 
			this.barButtonExport.Caption = "엑셀변환";
			this.barButtonExport.CategoryGuid = new System.Guid("8d0f1cc1-0ef5-435a-82af-93c8b3a9840b");
			this.barButtonExport.Glyph = ((System.Drawing.Image)(resources.GetObject("barButtonExport.Glyph")));
			this.barButtonExport.Id = 2;
			this.barButtonExport.LargeGlyph = ((System.Drawing.Image)(resources.GetObject("barButtonExport.LargeGlyph")));
			this.barButtonExport.Name = "barButtonExport";
			this.barButtonExport.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
			// 
			// barDockControlTop
			// 
			this.barDockControlTop.CausesValidation = false;
			this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
			this.barDockControlTop.Size = new System.Drawing.Size(600, 31);
			// 
			// barDockControlBottom
			// 
			this.barDockControlBottom.CausesValidation = false;
			this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.barDockControlBottom.Location = new System.Drawing.Point(0, 200);
			this.barDockControlBottom.Size = new System.Drawing.Size(600, 0);
			// 
			// barDockControlLeft
			// 
			this.barDockControlLeft.CausesValidation = false;
			this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.barDockControlLeft.Location = new System.Drawing.Point(0, 31);
			this.barDockControlLeft.Size = new System.Drawing.Size(0, 169);
			// 
			// barDockControlRight
			// 
			this.barDockControlRight.CausesValidation = false;
			this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
			this.barDockControlRight.Location = new System.Drawing.Point(600, 31);
			this.barDockControlRight.Size = new System.Drawing.Size(0, 169);
			// 
			// treeLink
			// 
			this.treeLink.Appearance.FocusedRow.BackColor = System.Drawing.Color.Gold;
			this.treeLink.Appearance.FocusedRow.Options.UseBackColor = true;
			this.treeLink.Dock = System.Windows.Forms.DockStyle.Fill;
			this.treeLink.Location = new System.Drawing.Point(0, 31);
			this.treeLink.Name = "treeLink";
			this.treeLink.OptionsView.AutoWidth = false;
			this.treeLink.OptionsView.EnableAppearanceEvenRow = true;
			this.treeLink.OptionsView.EnableAppearanceOddRow = true;
			this.treeLink.Size = new System.Drawing.Size(600, 169);
			this.treeLink.TabIndex = 9;
			// 
			// EditTreeView
			// 
			this.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.Appearance.Options.UseBackColor = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.treeLink);
			this.Controls.Add(this.barDockControlLeft);
			this.Controls.Add(this.barDockControlRight);
			this.Controls.Add(this.barDockControlBottom);
			this.Controls.Add(this.barDockControlTop);
			this.Name = "EditTreeView";
			this.Size = new System.Drawing.Size(600, 200);
			((System.ComponentModel.ISupportInitialize)(this.barManager)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.treeLink)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager;
        private DevExpress.XtraBars.Bar bar;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem barButtonSave;
        private DevExpress.XtraBars.BarButtonItem barButtonDelete;
        private DevExpress.XtraBars.BarButtonItem barButtonExport;
        private TreeControls.TreeListEx treeLink;
        private DevExpress.XtraBars.BarButtonItem barButtonNew;
        private DevExpress.XtraBars.BarButtonItem barButtonSelectAll;
        private DevExpress.XtraBars.BarButtonItem barButtonDeselectAll;
    }
}
