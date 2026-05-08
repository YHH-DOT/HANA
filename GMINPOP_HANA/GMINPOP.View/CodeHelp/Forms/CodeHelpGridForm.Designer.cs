namespace GMINPOP.View
{
    partial class CodeHelpGridForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CodeHelpGridForm));
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            this.lc = new DevExpress.XtraLayout.LayoutControl();
            this.btnSelectInput = new GMINPOP.View.Controls.ButtonEx();
            this.lupUseYn = new GMINPOP.View.Controls.LookUpEditEx();
            this.gridList = new GMINPOP.View.GridControls.GridEx();
            this.txtFindText = new GMINPOP.View.Controls.ButtonEditEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcSepFind = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemUseYn = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemSelectInput = new DevExpress.XtraLayout.LayoutControlItem();
            this.esItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcGroupResult = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemGrid = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lupUseYn.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcSepFind)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemUseYn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSelectInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.esItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.btnSelectInput);
            this.lc.Controls.Add(this.lupUseYn);
            this.lc.Controls.Add(this.gridList);
            this.lc.Controls.Add(this.txtFindText);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 0);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(783, 276, 433, 545);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(684, 441);
            this.lc.TabIndex = 0;
            this.lc.Text = "layoutControl1";
            // 
            // btnSelectInput
            // 
            this.btnSelectInput.IsObjectState = GMINPOP.View.Controls.ButtonEx.isObjectState.Off;
            this.btnSelectInput.Location = new System.Drawing.Point(586, 14);
            this.btnSelectInput.Name = "btnSelectInput";
            this.btnSelectInput.Size = new System.Drawing.Size(84, 22);
            this.btnSelectInput.StyleController = this.lc;
            this.btnSelectInput.TabIndex = 11;
            this.btnSelectInput.Text = "선택입력";
            this.btnSelectInput.ViewHot = GMINPOP.View.Controls.ButtonEx.viewHot.Off;
            this.btnSelectInput.ViewType = GMINPOP.View.Controls.ButtonEx.viewType.None;
            // 
            // lupUseYn
            // 
            this.lupUseYn.DataSource = null;
            this.lupUseYn.DisplayMember = "";
            this.lupUseYn.Location = new System.Drawing.Point(521, 14);
            this.lupUseYn.Name = "lupUseYn";
            this.lupUseYn.NullText = "[EditValue is null]";
            this.lupUseYn.Properties.AllowFocused = false;
            this.lupUseYn.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupUseYn.SelectedIndex = -1;
            this.lupUseYn.Size = new System.Drawing.Size(61, 20);
            this.lupUseYn.StyleController = this.lc;
            this.lupUseYn.TabIndex = 10;
            this.lupUseYn.TabStop = false;
            this.lupUseYn.ValueMember = "";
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
            this.gridList.EnableAppearanceFocusedRow = false;
            this.gridList.EnableAppearanceOddRow = true;
            this.gridList.FocusedColumn = null;
            this.gridList.FocusedRowHandle = -2147483648;
            this.gridList.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridList.Landscape = false;
            this.gridList.LayoutFileName = "";
            this.gridList.Location = new System.Drawing.Point(2, 54);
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
            this.gridList.Size = new System.Drawing.Size(680, 385);
            this.gridList.TabIndex = 9;
            this.gridList.ToolTipController = null;
            this.gridList.TotalPages = 0;
            this.gridList.TotalRecords = 0;
            this.gridList.ViewType = GMINPOP.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // txtFindText
            // 
            this.txtFindText.DataValue = null;
            this.txtFindText.Location = new System.Drawing.Point(55, 14);
            this.txtFindText.Name = "txtFindText";
            this.txtFindText.Properties.AllowFocused = false;
            editorButtonImageOptions1.Image = ((System.Drawing.Image)(resources.GetObject("editorButtonImageOptions1.Image")));
            editorButtonImageOptions1.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft;
            this.txtFindText.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "검색", -1, true, true, false, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F5), "검색")});
            this.txtFindText.Size = new System.Drawing.Size(305, 22);
            this.txtFindText.StyleController = this.lc;
            this.txtFindText.TabIndex = 8;
            this.txtFindText.TabStop = false;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcSepFind,
            this.lcGroupSearch,
            this.lcGroupResult});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.lcGroupBase.Size = new System.Drawing.Size(684, 441);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcSepFind
            // 
            this.lcSepFind.AllowHotTrack = false;
            this.lcSepFind.CustomizationFormText = "lcSepFind";
            this.lcSepFind.Location = new System.Drawing.Point(0, 50);
            this.lcSepFind.Name = "lcSepFind";
            this.lcSepFind.Size = new System.Drawing.Size(684, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "Search";
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFindText,
            this.lcItemUseYn,
            this.lcItemSelectInput,
            this.esItem1});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(684, 50);
            this.lcGroupSearch.Text = "Search";
            this.lcGroupSearch.TextVisible = false;
            // 
            // lcItemFindText
            // 
            this.lcItemFindText.Control = this.txtFindText;
            this.lcItemFindText.CustomizationFormText = "검색어";
            this.lcItemFindText.Location = new System.Drawing.Point(0, 0);
            this.lcItemFindText.Name = "lcItemFindText";
            this.lcItemFindText.Size = new System.Drawing.Size(350, 26);
            this.lcItemFindText.Text = "검색어";
            this.lcItemFindText.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lcItemFindText.TextSize = new System.Drawing.Size(36, 14);
            this.lcItemFindText.TextToControlDistance = 5;
            // 
            // lcItemUseYn
            // 
            this.lcItemUseYn.Control = this.lupUseYn;
            this.lcItemUseYn.CustomizationFormText = "lcItemUseYn";
            this.lcItemUseYn.Location = new System.Drawing.Point(433, 0);
            this.lcItemUseYn.Name = "lcItemUseYn";
            this.lcItemUseYn.Size = new System.Drawing.Size(139, 26);
            this.lcItemUseYn.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.lcItemUseYn.TextSize = new System.Drawing.Size(69, 14);
            this.lcItemUseYn.TextToControlDistance = 5;
            // 
            // lcItemSelectInput
            // 
            this.lcItemSelectInput.Control = this.btnSelectInput;
            this.lcItemSelectInput.Location = new System.Drawing.Point(572, 0);
            this.lcItemSelectInput.MaxSize = new System.Drawing.Size(88, 26);
            this.lcItemSelectInput.MinSize = new System.Drawing.Size(88, 26);
            this.lcItemSelectInput.Name = "lcItemSelectInput";
            this.lcItemSelectInput.Size = new System.Drawing.Size(88, 26);
            this.lcItemSelectInput.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemSelectInput.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemSelectInput.TextVisible = false;
            this.lcItemSelectInput.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // esItem1
            // 
            this.esItem1.AllowHotTrack = false;
            this.esItem1.Location = new System.Drawing.Point(350, 0);
            this.esItem1.Name = "esItem1";
            this.esItem1.Size = new System.Drawing.Size(83, 26);
            this.esItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcGroupResult
            // 
            this.lcGroupResult.CustomizationFormText = "Result";
            this.lcGroupResult.GroupBordersVisible = false;
            this.lcGroupResult.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemGrid});
            this.lcGroupResult.Location = new System.Drawing.Point(0, 52);
            this.lcGroupResult.Name = "lcGroupResult";
            this.lcGroupResult.Size = new System.Drawing.Size(684, 389);
            this.lcGroupResult.Text = "Result";
            this.lcGroupResult.TextVisible = false;
            // 
            // lcItemGrid
            // 
            this.lcItemGrid.Control = this.gridList;
            this.lcItemGrid.CustomizationFormText = "lcItemGrid";
            this.lcItemGrid.Location = new System.Drawing.Point(0, 0);
            this.lcItemGrid.Name = "lcItemGrid";
            this.lcItemGrid.Size = new System.Drawing.Size(684, 389);
            this.lcItemGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemGrid.TextVisible = false;
            // 
            // CodeHelpGridForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 466);
            this.Controls.Add(this.lc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "CodeHelpGridForm";
            this.Text = "CodeHelpGridForm";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lupUseYn.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcSepFind)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemUseYn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSelectInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.esItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private DevExpress.XtraLayout.SimpleSeparator lcSepFind;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupResult;
        private Controls.ButtonEditEx txtFindText;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
        private GridControls.GridEx gridList;
        private DevExpress.XtraLayout.LayoutControlItem lcItemGrid;
		private Controls.LookUpEditEx lupUseYn;
		private DevExpress.XtraLayout.LayoutControlItem lcItemUseYn;
        private Controls.ButtonEx btnSelectInput;
        private DevExpress.XtraLayout.LayoutControlItem lcItemSelectInput;
        private DevExpress.XtraLayout.EmptySpaceItem esItem1;
    }
}