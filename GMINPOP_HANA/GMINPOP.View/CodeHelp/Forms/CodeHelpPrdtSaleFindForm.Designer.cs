namespace GMINPOP.View
{
	partial class CodeHelpPrdtSaleFindForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CodeHelpPrdtSaleFindForm));
			this.lc = new GMINPOP.View.Controls.LayoutControlEx();
			this.chkIsResv = new GMINPOP.View.Controls.CheckEditEx();
			this.chkIsDeal = new GMINPOP.View.Controls.CheckEditEx();
			this.btnSearch = new GMINPOP.View.Controls.ButtonEx();
			this.txtFindText = new GMINPOP.View.Controls.TextEditEx();
			this.gridList = new GMINPOP.View.GridControls.GridEx();
			this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcGridList = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
			this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
			this.lcButtonSearch = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcItemIsDeal = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcItemIsResv = new DevExpress.XtraLayout.LayoutControlItem();
			((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
			this.lc.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.chkIsResv.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.chkIsDeal.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGridList)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcButtonSearch)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemIsDeal)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemIsResv)).BeginInit();
			this.SuspendLayout();
			// 
			// lc
			// 
			this.lc.AllowCustomizationMenu = false;
			this.lc.Controls.Add(this.chkIsResv);
			this.lc.Controls.Add(this.chkIsDeal);
			this.lc.Controls.Add(this.btnSearch);
			this.lc.Controls.Add(this.txtFindText);
			this.lc.Controls.Add(this.gridList);
			this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lc.Location = new System.Drawing.Point(0, 0);
			this.lc.Name = "lc";
			this.lc.Root = this.lcGroupBase;
			this.lc.Size = new System.Drawing.Size(984, 537);
			this.lc.TabIndex = 4;
			this.lc.Text = "layoutControlEx1";
			// 
			// chkIsResv
			// 
			this.chkIsResv.EditValue = "N";
			this.chkIsResv.Location = new System.Drawing.Point(633, 44);
			this.chkIsResv.Name = "chkIsResv";
			this.chkIsResv.Properties.AutoWidth = true;
			this.chkIsResv.Properties.Caption = "예약건만 조회";
			this.chkIsResv.Properties.ValueChecked = "Y";
			this.chkIsResv.Properties.ValueUnchecked = "N";
			this.chkIsResv.Size = new System.Drawing.Size(98, 19);
			this.chkIsResv.StyleController = this.lc;
			this.chkIsResv.TabIndex = 8;
			// 
			// chkIsDeal
			// 
			this.chkIsDeal.EditValue = "N";
			this.chkIsDeal.Location = new System.Drawing.Point(494, 44);
			this.chkIsDeal.Name = "chkIsDeal";
			this.chkIsDeal.Properties.AutoWidth = true;
			this.chkIsDeal.Properties.Caption = "딜건만 조회";
			this.chkIsDeal.Properties.ValueChecked = "Y";
			this.chkIsDeal.Properties.ValueUnchecked = "N";
			this.chkIsDeal.Size = new System.Drawing.Size(86, 19);
			this.chkIsDeal.StyleController = this.lc;
			this.chkIsDeal.TabIndex = 7;
			// 
			// btnSearch
			// 
			this.btnSearch.Location = new System.Drawing.Point(875, 44);
			this.btnSearch.Name = "btnSearch";
			this.btnSearch.Size = new System.Drawing.Size(85, 22);
			this.btnSearch.StyleController = this.lc;
			this.btnSearch.TabIndex = 6;
			this.btnSearch.Text = "조회";
			// 
			// txtFindText
			// 
			this.txtFindText.Location = new System.Drawing.Point(109, 44);
			this.txtFindText.Name = "txtFindText";
			this.txtFindText.Size = new System.Drawing.Size(381, 20);
			this.txtFindText.StyleController = this.lc;
			this.txtFindText.TabIndex = 5;
			// 
			// gridList
			// 
			this.gridList.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.gridList.Appearance.Options.UseBackColor = true;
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
			this.gridList.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
			this.gridList.Landscape = false;
			this.gridList.LayoutFileName = "";
			this.gridList.Location = new System.Drawing.Point(12, 82);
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
			this.gridList.Size = new System.Drawing.Size(960, 443);
			this.gridList.TabIndex = 4;
			this.gridList.ToolTipController = null;
			this.gridList.TotalPages = 0;
			this.gridList.TotalRecords = 0;
			this.gridList.ViewType = GMINPOP.View.GridControls.GridEx.GridViewType.GridView;
			// 
			// lcGroupBase
			// 
			this.lcGroupBase.CustomizationFormText = "Root";
			this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
			this.lcGroupBase.GroupBordersVisible = false;
			this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGridList,
            this.lcGroupSearch});
			this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
			this.lcGroupBase.Name = "Root";
			this.lcGroupBase.Size = new System.Drawing.Size(984, 537);
			this.lcGroupBase.Text = "Root";
			this.lcGroupBase.TextVisible = false;
			// 
			// lcGridList
			// 
			this.lcGridList.Control = this.gridList;
			this.lcGridList.CustomizationFormText = "lcGridList";
			this.lcGridList.Location = new System.Drawing.Point(0, 70);
			this.lcGridList.Name = "lcGridList";
			this.lcGridList.Size = new System.Drawing.Size(964, 447);
			this.lcGridList.Text = "lcGridList";
			this.lcGridList.TextSize = new System.Drawing.Size(0, 0);
			this.lcGridList.TextToControlDistance = 0;
			this.lcGridList.TextVisible = false;
			// 
			// lcGroupSearch
			// 
			this.lcGroupSearch.CustomizationFormText = "검색조건";
			this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFindText,
            this.emptySpaceItem2,
            this.lcButtonSearch,
            this.lcItemIsDeal,
            this.lcItemIsResv});
			this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
			this.lcGroupSearch.Name = "lcGroupSearch";
			this.lcGroupSearch.Size = new System.Drawing.Size(964, 70);
			this.lcGroupSearch.Text = "검색조건";
			// 
			// lcItemFindText
			// 
			this.lcItemFindText.Control = this.txtFindText;
			this.lcItemFindText.CustomizationFormText = "lcItemFindText";
			this.lcItemFindText.Location = new System.Drawing.Point(0, 0);
			this.lcItemFindText.Name = "lcItemFindText";
			this.lcItemFindText.Size = new System.Drawing.Size(470, 26);
			this.lcItemFindText.Text = "lcItemFindText";
			this.lcItemFindText.TextSize = new System.Drawing.Size(82, 14);
			// 
			// emptySpaceItem2
			// 
			this.emptySpaceItem2.AllowHotTrack = false;
			this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem2";
			this.emptySpaceItem2.Location = new System.Drawing.Point(758, 0);
			this.emptySpaceItem2.Name = "emptySpaceItem2";
			this.emptySpaceItem2.Size = new System.Drawing.Size(93, 26);
			this.emptySpaceItem2.Text = "emptySpaceItem2";
			this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
			// 
			// lcButtonSearch
			// 
			this.lcButtonSearch.Control = this.btnSearch;
			this.lcButtonSearch.CustomizationFormText = "조회";
			this.lcButtonSearch.Location = new System.Drawing.Point(851, 0);
			this.lcButtonSearch.Name = "lcButtonSearch";
			this.lcButtonSearch.Size = new System.Drawing.Size(89, 26);
			this.lcButtonSearch.Text = "조회";
			this.lcButtonSearch.TextSize = new System.Drawing.Size(0, 0);
			this.lcButtonSearch.TextToControlDistance = 0;
			this.lcButtonSearch.TextVisible = false;
			// 
			// lcItemIsDeal
			// 
			this.lcItemIsDeal.Control = this.chkIsDeal;
			this.lcItemIsDeal.CustomizationFormText = "layoutControlItem1";
			this.lcItemIsDeal.Location = new System.Drawing.Point(470, 0);
			this.lcItemIsDeal.Name = "lcItemIsDeal";
			this.lcItemIsDeal.Size = new System.Drawing.Size(139, 26);
			this.lcItemIsDeal.Text = "lcItemIsDeal";
			this.lcItemIsDeal.TextSize = new System.Drawing.Size(0, 0);
			this.lcItemIsDeal.TextToControlDistance = 0;
			this.lcItemIsDeal.TextVisible = false;
			// 
			// lcItemIsResv
			// 
			this.lcItemIsResv.Control = this.chkIsResv;
			this.lcItemIsResv.CustomizationFormText = "layoutControlItem2";
			this.lcItemIsResv.Location = new System.Drawing.Point(609, 0);
			this.lcItemIsResv.Name = "lcItemIsResv";
			this.lcItemIsResv.Size = new System.Drawing.Size(149, 26);
			this.lcItemIsResv.Text = "lcItemIsResv";
			this.lcItemIsResv.TextSize = new System.Drawing.Size(0, 0);
			this.lcItemIsResv.TextToControlDistance = 0;
			this.lcItemIsResv.TextVisible = false;
			// 
			// CodeHelpPrdtSaleFindForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(984, 562);
			this.Controls.Add(this.lc);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			this.Name = "CodeHelpPrdtSaleFindForm";
			this.Text = "상품검색(매출오더)";
			this.Controls.SetChildIndex(this.lc, 0);
			((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
			this.lc.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.chkIsResv.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.chkIsDeal.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGridList)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcButtonSearch)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemIsDeal)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemIsResv)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private Controls.LayoutControlEx lc;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private GridControls.GridEx gridList;
		private DevExpress.XtraLayout.LayoutControlItem lcGridList;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
		private Controls.TextEditEx txtFindText;
		private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
		private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
		private Controls.ButtonEx btnSearch;
		private DevExpress.XtraLayout.LayoutControlItem lcButtonSearch;
		private Controls.CheckEditEx chkIsResv;
		private Controls.CheckEditEx chkIsDeal;
		private DevExpress.XtraLayout.LayoutControlItem lcItemIsDeal;
		private DevExpress.XtraLayout.LayoutControlItem lcItemIsResv;
	}
}