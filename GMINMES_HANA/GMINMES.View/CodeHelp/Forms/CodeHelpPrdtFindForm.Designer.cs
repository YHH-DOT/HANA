namespace GMINMES.View
{
	partial class CodeHelpPrdtFindForm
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
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CodeHelpPrdtFindForm));
			DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
			this.lc = new DevExpress.XtraLayout.LayoutControl();
			this.chkInStock = new GMINMES.View.Controls.CheckEditEx();
			this.chkEopurYn = new GMINMES.View.Controls.CheckEditEx();
			this.gridList = new GMINMES.View.GridControls.GridEx();
			this.txtFindText = new GMINMES.View.Controls.ButtonEditEx();
			this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcSepFind = new DevExpress.XtraLayout.SimpleSeparator();
			this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcItemEopurYn = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcItemInStock = new DevExpress.XtraLayout.LayoutControlItem();
			this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
			this.lcGroupResult = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcItemGrid = new DevExpress.XtraLayout.LayoutControlItem();
			((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
			this.lc.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.chkInStock.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.chkEopurYn.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcSepFind)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemEopurYn)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemInStock)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupResult)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemGrid)).BeginInit();
			this.SuspendLayout();
			// 
			// lc
			// 
			this.lc.Controls.Add(this.chkInStock);
			this.lc.Controls.Add(this.chkEopurYn);
			this.lc.Controls.Add(this.gridList);
			this.lc.Controls.Add(this.txtFindText);
			this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lc.Location = new System.Drawing.Point(0, 0);
			this.lc.Name = "lc";
			this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(936, 338, 250, 350);
			this.lc.Root = this.lcGroupBase;
			this.lc.Size = new System.Drawing.Size(984, 541);
			this.lc.TabIndex = 0;
			this.lc.Text = "layoutControl1";
			// 
			// chkInStock
			// 
			this.chkInStock.EditValue = "N";
			this.chkInStock.Location = new System.Drawing.Point(868, 18);
			this.chkInStock.Name = "chkInStock";
			this.chkInStock.Properties.AutoWidth = true;
			this.chkInStock.Properties.Caption = "";
			this.chkInStock.Properties.ValueChecked = "Y";
			this.chkInStock.Properties.ValueUnchecked = "N";
			this.chkInStock.Size = new System.Drawing.Size(19, 19);
			this.chkInStock.StyleController = this.lc;
			this.chkInStock.TabIndex = 11;
			// 
			// chkEopurYn
			// 
			this.chkEopurYn.EditValue = "N";
			this.chkEopurYn.Location = new System.Drawing.Point(692, 18);
			this.chkEopurYn.Name = "chkEopurYn";
			this.chkEopurYn.Properties.AutoWidth = true;
			this.chkEopurYn.Properties.Caption = "";
			this.chkEopurYn.Properties.ValueChecked = "Y";
			this.chkEopurYn.Properties.ValueUnchecked = "N";
			this.chkEopurYn.Size = new System.Drawing.Size(19, 19);
			this.chkEopurYn.StyleController = this.lc;
			this.chkEopurYn.TabIndex = 10;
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
			this.gridList.Location = new System.Drawing.Point(6, 57);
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
			this.gridList.ShowDetailButtons = false;
			this.gridList.ShowFooter = false;
			this.gridList.ShowGroupPanel = false;
			this.gridList.ShowPaging = false;
			this.gridList.Size = new System.Drawing.Size(972, 478);
			this.gridList.TabIndex = 9;
			this.gridList.ToolTipController = null;
			this.gridList.TotalPages = 0;
			this.gridList.TotalRecords = 0;
			// 
			// txtFindText
			// 
			this.txtFindText.Location = new System.Drawing.Point(97, 18);
			this.txtFindText.Name = "txtFindText";
			this.txtFindText.Properties.AllowFocused = false;
			this.txtFindText.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "검색", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleLeft, null, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F5), serializableAppearanceObject1, "검색", null, null, true)});
			this.txtFindText.Size = new System.Drawing.Size(393, 21);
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
			this.lcGroupBase.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4);
			this.lcGroupBase.Size = new System.Drawing.Size(984, 541);
			this.lcGroupBase.Text = "Root";
			this.lcGroupBase.TextVisible = false;
			// 
			// lcSepFind
			// 
			this.lcSepFind.AllowHotTrack = false;
			this.lcSepFind.CustomizationFormText = "lcSepFind";
			this.lcSepFind.Location = new System.Drawing.Point(0, 49);
			this.lcSepFind.Name = "lcSepFind";
			this.lcSepFind.Size = new System.Drawing.Size(976, 2);
			this.lcSepFind.Text = "lcSepFind";
			// 
			// lcGroupSearch
			// 
			this.lcGroupSearch.CustomizationFormText = "Search";
			this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFindText,
            this.lcItemEopurYn,
            this.lcItemInStock,
            this.emptySpaceItem1});
			this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
			this.lcGroupSearch.Name = "lcGroupSearch";
			this.lcGroupSearch.Size = new System.Drawing.Size(976, 49);
			this.lcGroupSearch.Text = "Search";
			this.lcGroupSearch.TextVisible = false;
			// 
			// lcItemFindText
			// 
			this.lcItemFindText.Control = this.txtFindText;
			this.lcItemFindText.CustomizationFormText = "검색어";
			this.lcItemFindText.Location = new System.Drawing.Point(0, 0);
			this.lcItemFindText.Name = "lcItemFindText";
			this.lcItemFindText.Size = new System.Drawing.Size(476, 25);
			this.lcItemFindText.Text = "검색어";
			this.lcItemFindText.TextSize = new System.Drawing.Size(76, 14);
			// 
			// lcItemEopurYn
			// 
			this.lcItemEopurYn.AppearanceItemCaption.Options.UseTextOptions = true;
			this.lcItemEopurYn.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.lcItemEopurYn.Control = this.chkEopurYn;
			this.lcItemEopurYn.CustomizationFormText = "lcItemEopurYn";
			this.lcItemEopurYn.Location = new System.Drawing.Point(595, 0);
			this.lcItemEopurYn.Name = "lcItemEopurYn";
			this.lcItemEopurYn.Size = new System.Drawing.Size(176, 25);
			this.lcItemEopurYn.Text = "단종포함여부:";
			this.lcItemEopurYn.TextSize = new System.Drawing.Size(76, 14);
			// 
			// lcItemInStock
			// 
			this.lcItemInStock.AppearanceItemCaption.Options.UseTextOptions = true;
			this.lcItemInStock.AppearanceItemCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
			this.lcItemInStock.Control = this.chkInStock;
			this.lcItemInStock.CustomizationFormText = "lcItemInStock";
			this.lcItemInStock.Location = new System.Drawing.Point(771, 0);
			this.lcItemInStock.Name = "lcItemInStock";
			this.lcItemInStock.Size = new System.Drawing.Size(181, 25);
			this.lcItemInStock.Text = "재고존재여부:";
			this.lcItemInStock.TextSize = new System.Drawing.Size(76, 14);
			// 
			// emptySpaceItem1
			// 
			this.emptySpaceItem1.AllowHotTrack = false;
			this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
			this.emptySpaceItem1.Location = new System.Drawing.Point(476, 0);
			this.emptySpaceItem1.Name = "emptySpaceItem1";
			this.emptySpaceItem1.Size = new System.Drawing.Size(119, 25);
			this.emptySpaceItem1.Text = "emptySpaceItem1";
			this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
			// 
			// lcGroupResult
			// 
			this.lcGroupResult.CustomizationFormText = "Result";
			this.lcGroupResult.GroupBordersVisible = false;
			this.lcGroupResult.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemGrid});
			this.lcGroupResult.Location = new System.Drawing.Point(0, 51);
			this.lcGroupResult.Name = "lcGroupResult";
			this.lcGroupResult.Size = new System.Drawing.Size(976, 482);
			this.lcGroupResult.Text = "Result";
			this.lcGroupResult.TextVisible = false;
			// 
			// lcItemGrid
			// 
			this.lcItemGrid.Control = this.gridList;
			this.lcItemGrid.CustomizationFormText = "lcItemGrid";
			this.lcItemGrid.Location = new System.Drawing.Point(0, 0);
			this.lcItemGrid.Name = "lcItemGrid";
			this.lcItemGrid.Size = new System.Drawing.Size(976, 482);
			this.lcItemGrid.Text = "lcItemGrid";
			this.lcItemGrid.TextSize = new System.Drawing.Size(0, 0);
			this.lcItemGrid.TextToControlDistance = 0;
			this.lcItemGrid.TextVisible = false;
			// 
			// CodeHelpPrdtFindForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(984, 566);
			this.Controls.Add(this.lc);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			this.Name = "CodeHelpPrdtFindForm";
			this.Text = "상품코드검색";
			this.Controls.SetChildIndex(this.lc, 0);
			((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
			this.lc.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.chkInStock.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.chkEopurYn.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcSepFind)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemEopurYn)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemInStock)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupResult)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemGrid)).EndInit();
			this.ResumeLayout(false);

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
		private Controls.CheckEditEx chkInStock;
		private Controls.CheckEditEx chkEopurYn;
		private DevExpress.XtraLayout.LayoutControlItem lcItemEopurYn;
		private DevExpress.XtraLayout.LayoutControlItem lcItemInStock;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
    }
}