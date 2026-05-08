namespace GMINPOP.View.POP
{
    partial class LotListForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LotListForm));
            DevExpress.XtraLayout.ColumnDefinition columnDefinition1 = new DevExpress.XtraLayout.ColumnDefinition();
            DevExpress.XtraLayout.ColumnDefinition columnDefinition2 = new DevExpress.XtraLayout.ColumnDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition1 = new DevExpress.XtraLayout.RowDefinition();
            DevExpress.XtraLayout.RowDefinition rowDefinition2 = new DevExpress.XtraLayout.RowDefinition();
            this.layoutControlEx1 = new GMINPOP.View.Controls.LayoutControlEx();
            this.txtLotNo = new GMINPOP.View.Controls.TextEditEx();
            this.btnInput = new GMINPOP.View.Controls.ButtonEx();
            this.btnConfirm = new GMINPOP.View.Controls.ButtonEx();
            this.gridEx = new GMINPOP.View.GridControls.GridEx();
            this.lblScan = new GMINPOP.View.Controls.LabelControlEx();
            this.btnClose = new GMINPOP.View.Controls.ButtonEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup4 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup5 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup6 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupItem = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemLotNo = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.panelControlEx1)).BeginInit();
            this.panelControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).BeginInit();
            this.layoutControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtLotNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemLotNo)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControlEx1
            // 
            this.panelControlEx1.Controls.Add(this.layoutControlEx1);
            // 
            // layoutControlEx1
            // 
            this.layoutControlEx1.AllowCustomization = false;
            this.layoutControlEx1.Controls.Add(this.txtLotNo);
            this.layoutControlEx1.Controls.Add(this.btnInput);
            this.layoutControlEx1.Controls.Add(this.btnConfirm);
            this.layoutControlEx1.Controls.Add(this.gridEx);
            this.layoutControlEx1.Controls.Add(this.lblScan);
            this.layoutControlEx1.Controls.Add(this.btnClose);
            this.layoutControlEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlEx1.Location = new System.Drawing.Point(2, 2);
            this.layoutControlEx1.Name = "layoutControlEx1";
            this.layoutControlEx1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1056, 261, 453, 625);
            this.layoutControlEx1.Root = this.layoutControlGroup1;
            this.layoutControlEx1.Size = new System.Drawing.Size(675, 476);
            this.layoutControlEx1.TabIndex = 0;
            this.layoutControlEx1.Text = "layoutControlEx1";
            // 
            // txtLotNo
            // 
            this.txtLotNo.Location = new System.Drawing.Point(76, 21);
            this.txtLotNo.Name = "txtLotNo";
            this.txtLotNo.Properties.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.txtLotNo.Properties.Appearance.Options.UseForeColor = true;
            this.txtLotNo.Size = new System.Drawing.Size(457, 24);
            this.txtLotNo.StyleController = this.layoutControlEx1;
            this.txtLotNo.TabIndex = 23;
            this.txtLotNo.ViewType = GMINPOP.View.Controls.TextEditEx.viewType.None;
            // 
            // btnInput
            // 
            this.btnInput.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.btnInput.Appearance.Options.UseForeColor = true;
            this.btnInput.IsObjectState = GMINPOP.View.Controls.ButtonEx.isObjectState.Off;
            this.btnInput.Location = new System.Drawing.Point(537, 21);
            this.btnInput.Name = "btnInput";
            this.btnInput.Size = new System.Drawing.Size(117, 27);
            this.btnInput.StyleController = this.layoutControlEx1;
            this.btnInput.TabIndex = 22;
            this.btnInput.Text = "입력";
            this.btnInput.ViewHot = GMINPOP.View.Controls.ButtonEx.viewHot.Off;
            this.btnInput.ViewType = GMINPOP.View.Controls.ButtonEx.viewType.None;
            this.btnInput.Click += new System.EventHandler(this.btnInput_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.btnConfirm.Appearance.Options.UseFont = true;
            this.btnConfirm.Appearance.Options.UseForeColor = true;
            this.btnConfirm.IsObjectState = GMINPOP.View.Controls.ButtonEx.isObjectState.Off;
            this.btnConfirm.Location = new System.Drawing.Point(507, 388);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(163, 39);
            this.btnConfirm.StyleController = this.layoutControlEx1;
            this.btnConfirm.TabIndex = 4;
            this.btnConfirm.Text = "확인";
            this.btnConfirm.ViewHot = GMINPOP.View.Controls.ButtonEx.viewHot.Off;
            this.btnConfirm.ViewType = GMINPOP.View.Controls.ButtonEx.viewType.Popup;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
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
            this.gridEx.Location = new System.Drawing.Point(21, 101);
            this.gridEx.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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
            this.gridEx.Size = new System.Drawing.Size(633, 261);
            this.gridEx.TabIndex = 15;
            this.gridEx.ToolTipController = null;
            this.gridEx.TotalPages = 0;
            this.gridEx.TotalRecords = 0;
            this.gridEx.ViewType = GMINPOP.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // lblScan
            // 
            this.lblScan.Appearance.Font = new System.Drawing.Font("Tahoma", 21F, System.Drawing.FontStyle.Bold);
            this.lblScan.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.lblScan.Appearance.Options.UseFont = true;
            this.lblScan.Appearance.Options.UseForeColor = true;
            this.lblScan.Appearance.Options.UseTextOptions = true;
            this.lblScan.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.lblScan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblScan.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblScan.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblScan.Location = new System.Drawing.Point(5, 388);
            this.lblScan.Name = "lblScan";
            this.lblScan.Size = new System.Drawing.Size(498, 83);
            this.lblScan.StyleController = this.layoutControlEx1;
            this.lblScan.TabIndex = 14;
            this.lblScan.ViewType = GMINPOP.View.Controls.LabelControlEx.viewType.SCanBarcode;
            // 
            // btnClose
            // 
            this.btnClose.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.btnClose.Appearance.Options.UseFont = true;
            this.btnClose.Appearance.Options.UseForeColor = true;
            this.btnClose.IsObjectState = GMINPOP.View.Controls.ButtonEx.isObjectState.Off;
            this.btnClose.Location = new System.Drawing.Point(507, 431);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(163, 40);
            this.btnClose.StyleController = this.layoutControlEx1;
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "닫기";
            this.btnClose.ViewHot = GMINPOP.View.Controls.ButtonEx.viewHot.Off;
            this.btnClose.ViewType = GMINPOP.View.Controls.ButtonEx.viewType.Popup;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup4,
            this.layoutControlGroup5});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup1.Size = new System.Drawing.Size(675, 476);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlGroup4
            // 
            this.layoutControlGroup4.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem5,
            this.layoutControlItem3});
            this.layoutControlGroup4.LayoutMode = DevExpress.XtraLayout.Utils.LayoutMode.Table;
            this.layoutControlGroup4.Location = new System.Drawing.Point(0, 383);
            this.layoutControlGroup4.Name = "layoutControlGroup4";
            columnDefinition1.SizeType = System.Windows.Forms.SizeType.Percent;
            columnDefinition1.Width = 75D;
            columnDefinition2.SizeType = System.Windows.Forms.SizeType.Percent;
            columnDefinition2.Width = 25D;
            this.layoutControlGroup4.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new DevExpress.XtraLayout.ColumnDefinition[] {
            columnDefinition1,
            columnDefinition2});
            rowDefinition1.Height = 50D;
            rowDefinition1.SizeType = System.Windows.Forms.SizeType.Percent;
            rowDefinition2.Height = 50D;
            rowDefinition2.SizeType = System.Windows.Forms.SizeType.Percent;
            this.layoutControlGroup4.OptionsTableLayoutGroup.RowDefinitions.AddRange(new DevExpress.XtraLayout.RowDefinition[] {
            rowDefinition1,
            rowDefinition2});
            this.layoutControlGroup4.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup4.Size = new System.Drawing.Size(675, 93);
            this.layoutControlGroup4.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.btnClose;
            this.layoutControlItem1.Location = new System.Drawing.Point(502, 43);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(51, 33);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.OptionsTableLayoutItem.ColumnIndex = 1;
            this.layoutControlItem1.OptionsTableLayoutItem.RowIndex = 1;
            this.layoutControlItem1.Size = new System.Drawing.Size(167, 44);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.lblScan;
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem5.MinSize = new System.Drawing.Size(16, 18);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.OptionsTableLayoutItem.RowSpan = 2;
            this.layoutControlItem5.Size = new System.Drawing.Size(502, 87);
            this.layoutControlItem5.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem5.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem5.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.btnConfirm;
            this.layoutControlItem3.Location = new System.Drawing.Point(502, 0);
            this.layoutControlItem3.MinSize = new System.Drawing.Size(39, 31);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.OptionsTableLayoutItem.ColumnIndex = 1;
            this.layoutControlItem3.Size = new System.Drawing.Size(167, 43);
            this.layoutControlItem3.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // layoutControlGroup5
            // 
            this.layoutControlGroup5.CustomizationFormText = "layoutControlGroup2";
            this.layoutControlGroup5.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup6,
            this.lcGroupItem});
            this.layoutControlGroup5.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup5.Name = "layoutControlGroup5";
            this.layoutControlGroup5.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4);
            this.layoutControlGroup5.Size = new System.Drawing.Size(675, 383);
            this.layoutControlGroup5.Text = "layoutControlGroup2";
            this.layoutControlGroup5.TextVisible = false;
            // 
            // layoutControlGroup6
            // 
            this.layoutControlGroup6.CustomizationFormText = "Lot리스트";
            this.layoutControlGroup6.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2});
            this.layoutControlGroup6.Location = new System.Drawing.Point(0, 55);
            this.layoutControlGroup6.Name = "layoutControlGroup6";
            this.layoutControlGroup6.Size = new System.Drawing.Size(661, 314);
            this.layoutControlGroup6.Text = "Lot리스트";
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.gridEx;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(637, 265);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // lcGroupItem
            // 
            this.lcGroupItem.CustomizationFormText = "lcGroupItem";
            this.lcGroupItem.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem4,
            this.lcItemLotNo});
            this.lcGroupItem.Location = new System.Drawing.Point(0, 0);
            this.lcGroupItem.Name = "lcGroupItem";
            this.lcGroupItem.Size = new System.Drawing.Size(661, 55);
            this.lcGroupItem.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.btnInput;
            this.layoutControlItem4.Location = new System.Drawing.Point(516, 0);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(121, 31);
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextVisible = false;
            // 
            // lcItemLotNo
            // 
            this.lcItemLotNo.Control = this.txtLotNo;
            this.lcItemLotNo.Location = new System.Drawing.Point(0, 0);
            this.lcItemLotNo.Name = "lcItemLotNo";
            this.lcItemLotNo.Size = new System.Drawing.Size(516, 31);
            this.lcItemLotNo.Text = "로트번호";
            this.lcItemLotNo.TextSize = new System.Drawing.Size(52, 18);
            // 
            // LotListForm
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(705, 552);
            this.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.Name = "LotListForm";
            this.Text = " POP";
            ((System.ComponentModel.ISupportInitialize)(this.panelControlEx1)).EndInit();
            this.panelControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).EndInit();
            this.layoutControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtLotNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemLotNo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.LayoutControlEx layoutControlEx1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private Controls.ButtonEx btnClose;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup4;
        private Controls.LabelControlEx lblScan;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup5;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup6;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupItem;
        private GridControls.GridEx gridEx;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private Controls.ButtonEx btnConfirm;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        private Controls.ButtonEx btnInput;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private Controls.TextEditEx txtLotNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemLotNo;
    }
}