namespace GMINMES.View.SM
{
	partial class SM310110E20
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SM310110E20));
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.gridEx = new GMINMES.View.GridControls.GridEx();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemRordVendNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.txtRordVendNo = new GMINMES.View.UserControls.FindTextEdit();
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.txtRordNo = new GMINMES.View.Controls.TextEditEx();
            this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordVendNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtRordNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
            this.SuspendLayout();
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "layoutControlGroup1";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2,
            this.lcGroupSearch});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(610, 388);
            this.lcGroupBase.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.gridEx;
            this.layoutControlItem2.CustomizationFormText = "layoutControlItem2";
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 67);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(590, 301);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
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
            this.gridEx.EnableAppearanceFocusedRow = true;
            this.gridEx.EnableAppearanceOddRow = true;
            this.gridEx.FocusedColumn = null;
            this.gridEx.FocusedRowHandle = -2147483648;
            this.gridEx.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
            this.gridEx.Landscape = false;
            this.gridEx.LayoutFileName = "";
            this.gridEx.Location = new System.Drawing.Point(12, 79);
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
            this.gridEx.Size = new System.Drawing.Size(586, 297);
            this.gridEx.TabIndex = 5;
            this.gridEx.ToolTipController = null;
            this.gridEx.TotalPages = 0;
            this.gridEx.TotalRecords = 0;
            this.gridEx.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFindText,
            this.lcItemRordVendNo});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(590, 67);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemRordVendNo
            // 
            this.lcItemRordVendNo.Control = this.txtRordVendNo;
            this.lcItemRordVendNo.Location = new System.Drawing.Point(0, 0);
            this.lcItemRordVendNo.Name = "lcItemRordVendNo";
            this.lcItemRordVendNo.OptionsTableLayoutItem.ColumnIndex = 1;
            this.lcItemRordVendNo.Size = new System.Drawing.Size(301, 24);
            this.lcItemRordVendNo.Text = "수주업체코드";
            this.lcItemRordVendNo.TextSize = new System.Drawing.Size(60, 14);
            // 
            // txtRordVendNo
            // 
            this.txtRordVendNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtRordVendNo.Appearance.Options.UseBackColor = true;
            this.txtRordVendNo.CodeField = "ID";
            this.txtRordVendNo.CodeId = null;
            this.txtRordVendNo.CodeName = null;
            this.txtRordVendNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtRordVendNo.EditValue = null;
            this.txtRordVendNo.Location = new System.Drawing.Point(87, 43);
            this.txtRordVendNo.MinimumSize = new System.Drawing.Size(0, 20);
            this.txtRordVendNo.mNameBoxWidth = 90;
            this.txtRordVendNo.mOptionBoxValue = null;
            this.txtRordVendNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtRordVendNo.Name = "txtRordVendNo";
            this.txtRordVendNo.NameField = "NM";
            this.txtRordVendNo.OptionBoxHidden = true;
            this.txtRordVendNo.Parameter = null;
            this.txtRordVendNo.ReturnValue = null;
            this.txtRordVendNo.Size = new System.Drawing.Size(234, 20);
            this.txtRordVendNo.TabIndex = 20;
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.txtRordVendNo);
            this.lc.Controls.Add(this.gridEx);
            this.lc.Controls.Add(this.txtRordNo);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(581, 361, 736, 681);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(610, 388);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControlEx1";
            // 
            // txtRordNo
            // 
            this.txtRordNo.EnterMoveNextControl = true;
            this.txtRordNo.Location = new System.Drawing.Point(388, 43);
            this.txtRordNo.Name = "txtRordNo";
            this.txtRordNo.Size = new System.Drawing.Size(198, 20);
            this.txtRordNo.StyleController = this.lc;
            this.txtRordNo.TabIndex = 4;
            // 
            // lcItemFindText
            // 
            this.lcItemFindText.Control = this.txtRordNo;
            this.lcItemFindText.CustomizationFormText = "lcItemCustNm";
            this.lcItemFindText.Location = new System.Drawing.Point(301, 0);
            this.lcItemFindText.Name = "lcItemFindText";
            this.lcItemFindText.Size = new System.Drawing.Size(265, 24);
            this.lcItemFindText.Text = "검색어";
            this.lcItemFindText.TextSize = new System.Drawing.Size(60, 14);
            // 
            // SM310110E20
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(610, 460);
            this.Controls.Add(this.lc);
            this.Name = "SM310110E20";
            this.Text = "SM310110E20";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemRordVendNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtRordNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private Controls.LayoutControlEx lc;
		private Controls.TextEditEx txtRordNo;
		private GridControls.GridEx gridEx;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private UserControls.FindTextEdit txtRordVendNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemRordVendNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
    }
}