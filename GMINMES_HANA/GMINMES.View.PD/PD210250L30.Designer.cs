namespace GMINMES.View.PD
{
    partial class PD210250L30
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PD210250L30));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.btnInp = new GMINMES.View.Controls.ButtonEx();
            this.gridM10 = new GMINMES.View.GridControls.GridEx();
            this.txtInpNo = new GMINMES.View.Controls.TextEditEx();
            this.txtInpVendNo = new GMINMES.View.UserControls.FindTextEdit();
            this.txtFindText = new GMINMES.View.Controls.TextEditEx();
            this.chkComYn = new GMINMES.View.Controls.CheckEditSearchEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemInpNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemInpVendNo = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemComYn = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem4 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem5 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem9 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.datInpDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.lcItemInpDt = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtInpNo.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkComYn.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInpNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInpVendNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemComYn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInpDt)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.datInpDt);
            this.lc.Controls.Add(this.btnInp);
            this.lc.Controls.Add(this.gridM10);
            this.lc.Controls.Add(this.txtInpNo);
            this.lc.Controls.Add(this.txtInpVendNo);
            this.lc.Controls.Add(this.txtFindText);
            this.lc.Controls.Add(this.chkComYn);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2959, 274, 429, 616);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1287, 650);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // btnInp
            // 
            this.btnInp.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(31)))), ((int)(((byte)(53)))));
            this.btnInp.Appearance.Options.UseForeColor = true;
            this.btnInp.IsObjectState = GMINMES.View.Controls.ButtonEx.isObjectState.Off;
            this.btnInp.Location = new System.Drawing.Point(1169, 118);
            this.btnInp.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnInp.Name = "btnInp";
            this.btnInp.Size = new System.Drawing.Size(92, 27);
            this.btnInp.StyleController = this.lc;
            this.btnInp.TabIndex = 75;
            this.btnInp.Text = "입고 검사일지";
            this.btnInp.ViewHot = GMINMES.View.Controls.ButtonEx.viewHot.Off;
            this.btnInp.ViewType = GMINMES.View.Controls.ButtonEx.viewType.None;
            this.btnInp.Click += new System.EventHandler(this.btnInp_Click);
            // 
            // gridM10
            // 
            this.gridM10.BlockSize = 10;
            this.gridM10.ColumnAutoWidth = false;
            this.gridM10.CurrentRecords = 0;
            this.gridM10.DataSource = null;
            this.gridM10.Editable = false;
            this.gridM10.EnableAppearanceEvenRow = true;
            this.gridM10.EnableAppearanceFocusedCell = false;
            this.gridM10.EnableAppearanceFocusedRow = true;
            this.gridM10.EnableAppearanceOddRow = true;
            this.gridM10.FocusedColumn = null;
            this.gridM10.FocusedRowHandle = -2147483648;
            this.gridM10.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            this.gridM10.Landscape = false;
            this.gridM10.LayoutFileName = "";
            this.gridM10.Location = new System.Drawing.Point(13, 167);
            this.gridM10.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gridM10.MultiSelect = true;
            this.gridM10.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridM10.Name = "gridM10";
            this.gridM10.OperCompress = true;
            this.gridM10.PageFooterCenter = "";
            this.gridM10.PageFooterLeft = "";
            this.gridM10.PageFooterRight = "";
            this.gridM10.PageHeaderCenter = "";
            this.gridM10.PageHeaderLeft = "";
            this.gridM10.PageHeaderRight = "";
            this.gridM10.PageNo = 1;
            this.gridM10.PrintFooter = "";
            this.gridM10.PrintHeader = "";
            this.gridM10.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridM10.ReadOnly = true;
            this.gridM10.ReportParam = null;
            this.gridM10.ShowColumnHeaders = true;
            this.gridM10.ShowDetailButtons = false;
            this.gridM10.ShowFooter = false;
            this.gridM10.ShowGroupPanel = false;
            this.gridM10.ShowPaging = false;
            this.gridM10.Size = new System.Drawing.Size(1261, 467);
            this.gridM10.TabIndex = 6;
            this.gridM10.ToolTipController = null;
            this.gridM10.TotalPages = 0;
            this.gridM10.TotalRecords = 0;
            this.gridM10.ViewRegistered = null;
            this.gridM10.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // txtInpNo
            // 
            this.txtInpNo.EnterMoveNextControl = true;
            this.txtInpNo.Location = new System.Drawing.Point(107, 91);
            this.txtInpNo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtInpNo.Name = "txtInpNo";
            this.txtInpNo.Size = new System.Drawing.Size(237, 24);
            this.txtInpNo.StyleController = this.lc;
            this.txtInpNo.TabIndex = 19;
            this.txtInpNo.text = false;
            // 
            // txtInpVendNo
            // 
            this.txtInpVendNo.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.txtInpVendNo.Appearance.Options.UseBackColor = true;
            this.txtInpVendNo.CodeField = "ID";
            this.txtInpVendNo.CodeId = null;
            this.txtInpVendNo.CodeName = null;
            this.txtInpVendNo.CodeType = GMINMES.View.CodeHelpTypeEnum.GetCommonCode;
            this.txtInpVendNo.EditValue = null;
            this.txtInpVendNo.Location = new System.Drawing.Point(540, 91);
            this.txtInpVendNo.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtInpVendNo.MinimumSize = new System.Drawing.Size(0, 26);
            this.txtInpVendNo.mNameBoxWidth = 103;
            this.txtInpVendNo.mOptionBoxValue = null;
            this.txtInpVendNo.mOptionSearchType = GMINMES.View.UserControls.FindTextEdit.OptionSearType.None;
            this.txtInpVendNo.Name = "txtInpVendNo";
            this.txtInpVendNo.NameField = "NM";
            this.txtInpVendNo.OptionBoxHidden = true;
            this.txtInpVendNo.Parameter = null;
            this.txtInpVendNo.ReturnValue = null;
            this.txtInpVendNo.Size = new System.Drawing.Size(302, 26);
            this.txtInpVendNo.TabIndex = 19;
            // 
            // txtFindText
            // 
            this.txtFindText.EnterMoveNextControl = true;
            this.txtFindText.Location = new System.Drawing.Point(107, 121);
            this.txtFindText.Name = "txtFindText";
            this.txtFindText.Size = new System.Drawing.Size(237, 24);
            this.txtFindText.StyleController = this.lc;
            this.txtFindText.TabIndex = 74;
            this.txtFindText.text = false;
            // 
            // chkComYn
            // 
            this.chkComYn.AllText = "전체";
            this.chkComYn.EditValue = "N";
            this.chkComYn.EnterMoveNextControl = true;
            this.chkComYn.Location = new System.Drawing.Point(927, 118);
            this.chkComYn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chkComYn.Name = "chkComYn";
            this.chkComYn.NText = "진행";
            this.chkComYn.Properties.AllowGrayed = true;
            this.chkComYn.Properties.AutoWidth = true;
            this.chkComYn.Properties.Caption = "진행";
            this.chkComYn.Properties.ValueChecked = "Y";
            this.chkComYn.Properties.ValueUnchecked = "N";
            this.chkComYn.Size = new System.Drawing.Size(48, 22);
            this.chkComYn.StyleController = this.lc;
            this.chkComYn.TabIndex = 61;
            this.chkComYn.YText = "완료";
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGrid,
            this.simpleSeparator1,
            this.lcGroupSearch});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1287, 650);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridM10;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 151);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1265, 473);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 0);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1265, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem3,
            this.lcItemInpNo,
            this.emptySpaceItem1,
            this.lcItemInpVendNo,
            this.lcItemFindText,
            this.lcItemComYn,
            this.emptySpaceItem2,
            this.emptySpaceItem4,
            this.emptySpaceItem5,
            this.emptySpaceItem9,
            this.layoutControlItem1,
            this.lcItemInpDt});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 2);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1265, 149);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem3.Location = new System.Drawing.Point(820, 32);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(419, 27);
            this.emptySpaceItem3.Text = "emptySpaceItem1";
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemInpNo
            // 
            this.lcItemInpNo.Control = this.txtInpNo;
            this.lcItemInpNo.CustomizationFormText = "lcInpNo";
            this.lcItemInpNo.Location = new System.Drawing.Point(0, 32);
            this.lcItemInpNo.Name = "lcItemInpNo";
            this.lcItemInpNo.Size = new System.Drawing.Size(322, 30);
            this.lcItemInpNo.Text = "입고번호";
            this.lcItemInpNo.TextSize = new System.Drawing.Size(78, 18);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem1.Location = new System.Drawing.Point(999, 59);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(144, 33);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemInpVendNo
            // 
            this.lcItemInpVendNo.Control = this.txtInpVendNo;
            this.lcItemInpVendNo.CustomizationFormText = "lcItemInpVendNo";
            this.lcItemInpVendNo.Location = new System.Drawing.Point(433, 32);
            this.lcItemInpVendNo.Name = "lcItemInpVendNo";
            this.lcItemInpVendNo.OptionsTableLayoutItem.RowIndex = 9;
            this.lcItemInpVendNo.Size = new System.Drawing.Size(387, 32);
            this.lcItemInpVendNo.Text = "입고업체코드";
            this.lcItemInpVendNo.TextSize = new System.Drawing.Size(78, 18);
            // 
            // lcItemFindText
            // 
            this.lcItemFindText.Control = this.txtFindText;
            this.lcItemFindText.CustomizationFormText = "검색어";
            this.lcItemFindText.Location = new System.Drawing.Point(0, 62);
            this.lcItemFindText.Name = "lcItemFindText";
            this.lcItemFindText.Size = new System.Drawing.Size(322, 30);
            this.lcItemFindText.Text = "검색어";
            this.lcItemFindText.TextSize = new System.Drawing.Size(78, 18);
            // 
            // lcItemComYn
            // 
            this.lcItemComYn.Control = this.chkComYn;
            this.lcItemComYn.CustomizationFormText = "사용여부";
            this.lcItemComYn.Enabled = false;
            this.lcItemComYn.Location = new System.Drawing.Point(820, 59);
            this.lcItemComYn.Name = "lcItemComYn";
            this.lcItemComYn.Size = new System.Drawing.Size(179, 33);
            this.lcItemComYn.Text = "완료여부";
            this.lcItemComYn.TextSize = new System.Drawing.Size(78, 18);
            this.lcItemComYn.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(322, 64);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(498, 28);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem4
            // 
            this.emptySpaceItem4.AllowHotTrack = false;
            this.emptySpaceItem4.Location = new System.Drawing.Point(322, 32);
            this.emptySpaceItem4.Name = "emptySpaceItem4";
            this.emptySpaceItem4.Size = new System.Drawing.Size(111, 32);
            this.emptySpaceItem4.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem5
            // 
            this.emptySpaceItem5.AllowHotTrack = false;
            this.emptySpaceItem5.Location = new System.Drawing.Point(820, 0);
            this.emptySpaceItem5.Name = "emptySpaceItem5";
            this.emptySpaceItem5.Size = new System.Drawing.Size(419, 32);
            this.emptySpaceItem5.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem9
            // 
            this.emptySpaceItem9.AllowHotTrack = false;
            this.emptySpaceItem9.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem9.Location = new System.Drawing.Point(433, 0);
            this.emptySpaceItem9.Name = "emptySpaceItem9";
            this.emptySpaceItem9.Size = new System.Drawing.Size(387, 32);
            this.emptySpaceItem9.Text = "emptySpaceItem1";
            this.emptySpaceItem9.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.btnInp;
            this.layoutControlItem1.Location = new System.Drawing.Point(1143, 59);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(96, 33);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // datInpDt
            // 
            this.datInpDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.datInpDt.Appearance.Options.UseBackColor = true;
            this.datInpDt.EditFrValue = new System.DateTime(2021, 2, 25, 10, 51, 13, 383);
            this.datInpDt.EditToValue = new System.DateTime(2021, 2, 25, 10, 51, 13, 383);
            this.datInpDt.Location = new System.Drawing.Point(107, 59);
            this.datInpDt.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.datInpDt.MinimumSize = new System.Drawing.Size(302, 26);
            this.datInpDt.Name = "datInpDt";
            this.datInpDt.Size = new System.Drawing.Size(348, 26);
            this.datInpDt.TabIndex = 76;
            // 
            // lcItemInpDt
            // 
            this.lcItemInpDt.Control = this.datInpDt;
            this.lcItemInpDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemInpDt.Name = "lcItemInpDt";
            this.lcItemInpDt.Size = new System.Drawing.Size(433, 32);
            this.lcItemInpDt.TextSize = new System.Drawing.Size(78, 18);
            // 
            // PD210250L30
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 738);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "PD210250L30";
            this.Text = "구매입고조회";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtInpNo.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chkComYn.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInpNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInpVendNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemComYn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemInpDt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
        private GridControls.GridEx gridM10;
        private DevExpress.XtraLayout.LayoutControlItem lcGrid;
        private Controls.TextEditEx txtInpNo;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private DevExpress.XtraLayout.LayoutControlItem lcItemInpNo;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem9;
        private UserControls.FindTextEdit txtInpVendNo;
        private DevExpress.XtraLayout.LayoutControlItem lcItemInpVendNo;
        private Controls.TextEditEx txtFindText;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private Controls.CheckEditSearchEx chkComYn;
        private DevExpress.XtraLayout.LayoutControlItem lcItemComYn;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem4;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem5;
        private Controls.ButtonEx btnInp;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private Controls.DatePeriodEditEx datInpDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemInpDt;
    }
}