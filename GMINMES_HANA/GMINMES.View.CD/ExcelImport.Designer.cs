namespace FactMES.View.CD
{
    partial class ExcelImport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExcelImport));
            this.lc = new FactMES.View.Controls.LayoutControlEx();
            this.spnStartData = new FactMES.View.Controls.SpinEditEx();
            this.spnSetRow = new FactMES.View.Controls.SpinEditEx();
            this.gridXls = new FactMES.View.GridControls.GridEx();
            this.btnImport = new FactMES.View.Controls.ButtonEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemSetRow = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemSetData = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spnStartData.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSetRow.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSetRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSetData)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.spnStartData);
            this.lc.Controls.Add(this.spnSetRow);
            this.lc.Controls.Add(this.gridXls);
            this.lc.Controls.Add(this.btnImport);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(3337, 285, 812, 600);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(861, 542);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControlEx1";
            // 
            // spnStartData
            // 
            this.spnStartData.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnStartData.EnterMoveNextControl = true;
            this.spnStartData.Location = new System.Drawing.Point(726, 49);
            this.spnStartData.Name = "spnStartData";
            this.spnStartData.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnStartData.Size = new System.Drawing.Size(111, 24);
            this.spnStartData.StyleController = this.lc;
            this.spnStartData.TabIndex = 5;
            // 
            // spnSetRow
            // 
            this.spnSetRow.EditValue = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.spnSetRow.EnterMoveNextControl = true;
            this.spnSetRow.Location = new System.Drawing.Point(511, 49);
            this.spnSetRow.Name = "spnSetRow";
            this.spnSetRow.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spnSetRow.Properties.IsFloatValue = false;
            this.spnSetRow.Properties.Mask.EditMask = "N00";
            this.spnSetRow.Size = new System.Drawing.Size(148, 24);
            this.spnSetRow.StyleController = this.lc;
            this.spnSetRow.TabIndex = 5;
            // 
            // gridXls
            // 
            this.gridXls.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.gridXls.Appearance.Options.UseBackColor = true;
            this.gridXls.BlockSize = 10;
            this.gridXls.ColumnAutoWidth = false;
            this.gridXls.CurrentRecords = 0;
            this.gridXls.DataSource = null;
            this.gridXls.Editable = false;
            this.gridXls.EnableAppearanceEvenRow = true;
            this.gridXls.EnableAppearanceFocusedCell = false;
            this.gridXls.EnableAppearanceFocusedRow = true;
            this.gridXls.EnableAppearanceOddRow = true;
            this.gridXls.FocusedColumn = null;
            this.gridXls.FocusedRowHandle = -2147483648;
            this.gridXls.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
            this.gridXls.Landscape = false;
            this.gridXls.LayoutFileName = "";
            this.gridXls.Location = new System.Drawing.Point(12, 92);
            this.gridXls.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.gridXls.MultiSelect = true;
            this.gridXls.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridXls.Name = "gridXls";
            this.gridXls.OperCompress = true;
            this.gridXls.PageFooterCenter = "";
            this.gridXls.PageFooterLeft = "";
            this.gridXls.PageFooterRight = "";
            this.gridXls.PageHeaderCenter = "";
            this.gridXls.PageHeaderLeft = "";
            this.gridXls.PageHeaderRight = "";
            this.gridXls.PageNo = 1;
            this.gridXls.PrintFooter = "";
            this.gridXls.PrintHeader = "";
            this.gridXls.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridXls.ReadOnly = true;
            this.gridXls.ReportParam = null;
            this.gridXls.ShowColumnHeaders = true;
            this.gridXls.ShowDetailButtons = false;
            this.gridXls.ShowFooter = false;
            this.gridXls.ShowGroupPanel = false;
            this.gridXls.ShowPaging = false;
            this.gridXls.Size = new System.Drawing.Size(837, 438);
            this.gridXls.TabIndex = 5;
            this.gridXls.ToolTipController = null;
            this.gridXls.TotalPages = 0;
            this.gridXls.TotalRecords = 0;
            this.gridXls.ViewRegistered = null;
            this.gridXls.ViewType = FactMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(24, 49);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(420, 27);
            this.btnImport.StyleController = this.lc;
            this.btnImport.TabIndex = 4;
            this.btnImport.Text = "파일선택";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2,
            this.layoutControlGroup1});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(861, 542);
            this.lcGroupBase.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.gridXls;
            this.layoutControlItem2.ControlAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.layoutControlItem2.CustomizationFormText = "lcItemGridEx";
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 80);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(841, 442);
            this.layoutControlItem2.Text = "lcItemGridEx";
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.lcItemSetRow,
            this.lcItemSetData});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(841, 80);
            this.layoutControlGroup1.Text = "설정";
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.btnImport;
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(424, 31);
            this.layoutControlItem1.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            this.layoutControlItem1.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextToControlDistance = 0;
            this.layoutControlItem1.TextVisible = false;
            // 
            // lcItemSetRow
            // 
            this.lcItemSetRow.Control = this.spnSetRow;
            this.lcItemSetRow.Location = new System.Drawing.Point(424, 0);
            this.lcItemSetRow.Name = "lcItemSetRow";
            this.lcItemSetRow.Size = new System.Drawing.Size(215, 31);
            this.lcItemSetRow.Text = "Set_Row";
            this.lcItemSetRow.TextSize = new System.Drawing.Size(60, 18);
            // 
            // lcItemSetData
            // 
            this.lcItemSetData.Control = this.spnStartData;
            this.lcItemSetData.Location = new System.Drawing.Point(639, 0);
            this.lcItemSetData.Name = "lcItemSetData";
            this.lcItemSetData.Size = new System.Drawing.Size(178, 31);
            this.lcItemSetData.Text = "Set_Data";
            this.lcItemSetData.TextSize = new System.Drawing.Size(60, 18);
            // 
            // ExcelImport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(861, 630);
            this.Controls.Add(this.lc);
            this.Name = "ExcelImport";
            this.Text = "ExcelImport";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spnStartData.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spnSetRow.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSetRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSetData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private GridControls.GridEx gridXls;
        private Controls.ButtonEx btnImport;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private Controls.SpinEditEx spnSetRow;
        private DevExpress.XtraLayout.LayoutControlItem lcItemSetRow;
        private Controls.SpinEditEx spnStartData;
        private DevExpress.XtraLayout.LayoutControlItem lcItemSetData;
    }
}