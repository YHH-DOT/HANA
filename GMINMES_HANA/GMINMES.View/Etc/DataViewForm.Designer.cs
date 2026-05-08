namespace GMINMES.View
{
	partial class DataViewForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DataViewForm));
			this.lc = new GMINMES.View.Controls.LayoutControlEx();
			this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
			this.gridEx = new GMINMES.View.GridControls.GridEx();
			this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
			((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
			this.lc.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
			this.SuspendLayout();
			// 
			// lc
			// 
			this.lc.AllowCustomizationMenu = false;
			this.lc.Controls.Add(this.gridEx);
			this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lc.Location = new System.Drawing.Point(0, 31);
			this.lc.Name = "lc";
			this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1136, 305, 250, 350);
			this.lc.Root = this.lcGroupBase;
			this.lc.Size = new System.Drawing.Size(549, 346);
			this.lc.TabIndex = 4;
			this.lc.Text = "layoutControlEx1";
			// 
			// lcGroupBase
			// 
			this.lcGroupBase.CustomizationFormText = "Root";
			this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
			this.lcGroupBase.GroupBordersVisible = false;
			this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
			this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
			this.lcGroupBase.Name = "Root";
			this.lcGroupBase.Size = new System.Drawing.Size(549, 346);
			this.lcGroupBase.Text = "Root";
			this.lcGroupBase.TextVisible = false;
			// 
			// gridEx
			// 
			this.gridEx.Appearance.BackColor = System.Drawing.Color.Transparent;
			this.gridEx.Appearance.Options.UseBackColor = true;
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
			this.gridEx.Location = new System.Drawing.Point(12, 12);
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
			this.gridEx.Size = new System.Drawing.Size(525, 322);
			this.gridEx.TabIndex = 4;
			this.gridEx.ToolTipController = null;
			this.gridEx.TotalPages = 1;
			this.gridEx.TotalRecords = 0;
			this.gridEx.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
			// 
			// layoutControlItem1
			// 
			this.layoutControlItem1.Control = this.gridEx;
			this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
			this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
			this.layoutControlItem1.Name = "layoutControlItem1";
			this.layoutControlItem1.Size = new System.Drawing.Size(529, 326);
			this.layoutControlItem1.Text = "layoutControlItem1";
			this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
			this.layoutControlItem1.TextToControlDistance = 0;
			this.layoutControlItem1.TextVisible = false;
			// 
			// DataViewForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(549, 402);
			this.Controls.Add(this.lc);
			this.Name = "DataViewForm";
			this.Text = "";
			this.Controls.SetChildIndex(this.lc, 0);
			((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
			this.lc.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private GMINMES.View.Controls.LayoutControlEx lc;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private GridControls.GridEx gridEx;
		private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
	}
}