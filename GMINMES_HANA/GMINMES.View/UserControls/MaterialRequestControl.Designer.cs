namespace GMINMES.View.UserControls
{
    partial class MaterialRequestControl
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaterialRequestControl));
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.barTools = new DevExpress.XtraBars.Bar();
            this.barButtonAdd = new DevExpress.XtraBars.BarButtonItem();
            this.barButtonDelete = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.lupFromWacd = new GMINMES.View.Controls.LookUpEditEx();
            this.lcEx = new GMINMES.View.Controls.LayoutControlEx();
            this.txtMtrqRemk = new GMINMES.View.Controls.TextEditEx();
            this.txtMtrqNm = new GMINMES.View.Controls.TextEditEx();
            this.lupToWacd = new GMINMES.View.Controls.LookUpEditEx();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemFromWacd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemToWacd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemMtrqRemk = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemMtrqNm = new DevExpress.XtraLayout.LayoutControlItem();
            this.gridLink = new GMINMES.View.GridControls.GridEx();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupFromWacd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcEx)).BeginInit();
            this.lcEx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMtrqRemk.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMtrqNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupToWacd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFromWacd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemToWacd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMtrqRemk)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMtrqNm)).BeginInit();
            this.SuspendLayout();
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.barTools});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonAdd,
            this.barButtonDelete});
            this.barManager1.MaxItemId = 2;
            // 
            // barTools
            // 
            this.barTools.BarName = "Tools";
            this.barTools.DockCol = 0;
            this.barTools.DockRow = 0;
            this.barTools.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.barTools.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonAdd),
            new DevExpress.XtraBars.LinkPersistInfo(this.barButtonDelete)});
            this.barTools.OptionsBar.AllowQuickCustomization = false;
            this.barTools.OptionsBar.DrawDragBorder = false;
            this.barTools.OptionsBar.UseWholeRow = true;
            this.barTools.Text = "Tools";
            // 
            // barButtonAdd
            // 
            this.barButtonAdd.Caption = "추가[Ctrl + Ins]";
            this.barButtonAdd.Id = 0;
            this.barButtonAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonAdd.ImageOptions.Image")));
            this.barButtonAdd.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonAdd.ImageOptions.LargeImage")));
            this.barButtonAdd.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Insert));
            this.barButtonAdd.Name = "barButtonAdd";
            this.barButtonAdd.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barButtonDelete
            // 
            this.barButtonDelete.Caption = "삭제[Ctrl + Del]";
            this.barButtonDelete.Id = 1;
            this.barButtonDelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.ImageOptions.Image")));
            this.barButtonDelete.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("barButtonDelete.ImageOptions.LargeImage")));
            this.barButtonDelete.ItemShortcut = new DevExpress.XtraBars.BarShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete));
            this.barButtonDelete.Name = "barButtonDelete";
            this.barButtonDelete.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Manager = this.barManager1;
            this.barDockControlTop.Size = new System.Drawing.Size(678, 37);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 494);
            this.barDockControlBottom.Manager = this.barManager1;
            this.barDockControlBottom.Size = new System.Drawing.Size(678, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 37);
            this.barDockControlLeft.Manager = this.barManager1;
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 457);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(678, 37);
            this.barDockControlRight.Manager = this.barManager1;
            this.barDockControlRight.Size = new System.Drawing.Size(0, 457);
            // 
            // lupFromWacd
            // 
            this.lupFromWacd.DataSource = null;
            this.lupFromWacd.DisplayMember = "";
            this.lupFromWacd.EnterMoveNextControl = true;
            this.lupFromWacd.Location = new System.Drawing.Point(67, 12);
            this.lupFromWacd.MenuManager = this.barManager1;
            this.lupFromWacd.Name = "lupFromWacd";
            this.lupFromWacd.NullText = "[EditValue is null]";
            this.lupFromWacd.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupFromWacd.SelectedIndex = -1;
            this.lupFromWacd.Size = new System.Drawing.Size(269, 24);
            this.lupFromWacd.StyleController = this.lcEx;
            this.lupFromWacd.TabIndex = 5;
            this.lupFromWacd.ValueMember = "";
            // 
            // lcEx
            // 
            this.lcEx.AllowCustomization = false;
            this.lcEx.Controls.Add(this.txtMtrqRemk);
            this.lcEx.Controls.Add(this.txtMtrqNm);
            this.lcEx.Controls.Add(this.lupToWacd);
            this.lcEx.Controls.Add(this.lupFromWacd);
            this.lcEx.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lcEx.Location = new System.Drawing.Point(0, 410);
            this.lcEx.Name = "lcEx";
            this.lcEx.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(738, 112, 500, 600);
            this.lcEx.Root = this.Root;
            this.lcEx.Size = new System.Drawing.Size(678, 84);
            this.lcEx.TabIndex = 4;
            this.lcEx.Text = "layoutControlEx2";
            // 
            // txtMtrqRemk
            // 
            this.txtMtrqRemk.EnterMoveNextControl = true;
            this.txtMtrqRemk.Location = new System.Drawing.Point(395, 40);
            this.txtMtrqRemk.MenuManager = this.barManager1;
            this.txtMtrqRemk.Name = "txtMtrqRemk";
            this.txtMtrqRemk.Size = new System.Drawing.Size(271, 24);
            this.txtMtrqRemk.StyleController = this.lcEx;
            this.txtMtrqRemk.TabIndex = 9;
            // 
            // txtMtrqNm
            // 
            this.txtMtrqNm.EnterMoveNextControl = true;
            this.txtMtrqNm.Location = new System.Drawing.Point(67, 40);
            this.txtMtrqNm.MenuManager = this.barManager1;
            this.txtMtrqNm.Name = "txtMtrqNm";
            this.txtMtrqNm.Size = new System.Drawing.Size(269, 24);
            this.txtMtrqNm.StyleController = this.lcEx;
            this.txtMtrqNm.TabIndex = 10;
            // 
            // lupToWacd
            // 
            this.lupToWacd.DataSource = null;
            this.lupToWacd.DisplayMember = "";
            this.lupToWacd.EnterMoveNextControl = true;
            this.lupToWacd.Location = new System.Drawing.Point(395, 12);
            this.lupToWacd.MenuManager = this.barManager1;
            this.lupToWacd.Name = "lupToWacd";
            this.lupToWacd.NullText = "[EditValue is null]";
            this.lupToWacd.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupToWacd.SelectedIndex = -1;
            this.lupToWacd.Size = new System.Drawing.Size(271, 24);
            this.lupToWacd.StyleController = this.lcEx;
            this.lupToWacd.TabIndex = 6;
            this.lupToWacd.ValueMember = "";
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFromWacd,
            this.lcItemToWacd,
            this.lcItemMtrqRemk,
            this.lcItemMtrqNm});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(678, 84);
            this.Root.TextVisible = false;
            // 
            // lcItemFromWacd
            // 
            this.lcItemFromWacd.Control = this.lupFromWacd;
            this.lcItemFromWacd.Location = new System.Drawing.Point(0, 0);
            this.lcItemFromWacd.Name = "lcItemFromWacd";
            this.lcItemFromWacd.Size = new System.Drawing.Size(328, 28);
            this.lcItemFromWacd.Text = "자재창고";
            this.lcItemFromWacd.TextSize = new System.Drawing.Size(52, 18);
            // 
            // lcItemToWacd
            // 
            this.lcItemToWacd.Control = this.lupToWacd;
            this.lcItemToWacd.Location = new System.Drawing.Point(328, 0);
            this.lcItemToWacd.Name = "lcItemToWacd";
            this.lcItemToWacd.Size = new System.Drawing.Size(330, 28);
            this.lcItemToWacd.Text = "현장창고";
            this.lcItemToWacd.TextSize = new System.Drawing.Size(52, 18);
            // 
            // lcItemMtrqRemk
            // 
            this.lcItemMtrqRemk.Control = this.txtMtrqRemk;
            this.lcItemMtrqRemk.Location = new System.Drawing.Point(328, 28);
            this.lcItemMtrqRemk.Name = "lcItemMtrqRemk";
            this.lcItemMtrqRemk.Size = new System.Drawing.Size(330, 36);
            this.lcItemMtrqRemk.Text = "비고";
            this.lcItemMtrqRemk.TextSize = new System.Drawing.Size(52, 18);
            // 
            // lcItemMtrqNm
            // 
            this.lcItemMtrqNm.Control = this.txtMtrqNm;
            this.lcItemMtrqNm.Location = new System.Drawing.Point(0, 28);
            this.lcItemMtrqNm.Name = "lcItemMtrqNm";
            this.lcItemMtrqNm.Size = new System.Drawing.Size(328, 36);
            this.lcItemMtrqNm.Text = "요청명";
            this.lcItemMtrqNm.TextSize = new System.Drawing.Size(52, 18);
            // 
            // gridLink
            // 
            this.gridLink.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.gridLink.Appearance.Options.UseBackColor = true;
            this.gridLink.AutoSize = true;
            this.gridLink.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.gridLink.BlockSize = 10;
            this.gridLink.ColumnAutoWidth = false;
            this.gridLink.CurrentRecords = 0;
            this.gridLink.DataSource = null;
            this.gridLink.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLink.Editable = false;
            this.gridLink.EnableAppearanceEvenRow = true;
            this.gridLink.EnableAppearanceFocusedCell = false;
            this.gridLink.EnableAppearanceFocusedRow = true;
            this.gridLink.EnableAppearanceOddRow = true;
            this.gridLink.FocusedColumn = null;
            this.gridLink.FocusedRowHandle = -2147483648;
            this.gridLink.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
            this.gridLink.Landscape = false;
            this.gridLink.LayoutFileName = "";
            this.gridLink.Location = new System.Drawing.Point(0, 37);
            this.gridLink.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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
            this.gridLink.ReportParam = null;
            this.gridLink.ShowColumnHeaders = true;
            this.gridLink.ShowDetailButtons = false;
            this.gridLink.ShowFooter = false;
            this.gridLink.ShowGroupPanel = false;
            this.gridLink.ShowPaging = false;
            this.gridLink.Size = new System.Drawing.Size(678, 373);
            this.gridLink.TabIndex = 9;
            this.gridLink.ToolTipController = null;
            this.gridLink.TotalPages = 1;
            this.gridLink.TotalRecords = 0;
            this.gridLink.ViewRegistered = null;
            this.gridLink.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // MaterialRequestControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.Controls.Add(this.gridLink);
            this.Controls.Add(this.lcEx);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "MaterialRequestControl";
            this.Size = new System.Drawing.Size(678, 494);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupFromWacd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcEx)).EndInit();
            this.lcEx.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtMtrqRemk.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMtrqNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupToWacd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFromWacd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemToWacd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMtrqRemk)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemMtrqNm)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar barTools;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        public DevExpress.XtraBars.BarButtonItem barButtonAdd;
        public DevExpress.XtraBars.BarButtonItem barButtonDelete;
        private Controls.LookUpEditEx lupToWacd;
        private Controls.LookUpEditEx lupFromWacd;
        private Controls.LayoutControlEx lcEx;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFromWacd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemToWacd;
        private Controls.TextEditEx txtMtrqRemk;
        private Controls.TextEditEx txtMtrqNm;
        private DevExpress.XtraLayout.LayoutControlItem lcItemMtrqRemk;
        private DevExpress.XtraLayout.LayoutControlItem lcItemMtrqNm;
        public GridControls.GridEx gridLink;
    }
}
