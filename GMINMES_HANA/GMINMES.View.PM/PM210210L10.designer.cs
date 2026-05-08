namespace GMINMES.View.PM
{
	partial class PM210210L10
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PM210210L10));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.datTranDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.lupTrsProcCd = new GMINMES.View.Controls.LookUpEditEx();
            this.lupSouProcCd = new GMINMES.View.Controls.LookUpEditEx();
            this.txtFindText = new GMINMES.View.Controls.TextEditEx();
            this.gridM10 = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.simpleSeparator1 = new DevExpress.XtraLayout.SimpleSeparator();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem3 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemSouProcCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemTrsProcCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemTranDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupMst = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGrid = new DevExpress.XtraLayout.LayoutControlItem();
            this.simpleSeparator2 = new DevExpress.XtraLayout.SimpleSeparator();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lupTrsProcCd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupSouProcCd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSouProcCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemTrsProcCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemTranDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.datTranDt);
            this.lc.Controls.Add(this.lupTrsProcCd);
            this.lc.Controls.Add(this.lupSouProcCd);
            this.lc.Controls.Add(this.txtFindText);
            this.lc.Controls.Add(this.gridM10);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(3698, 611, 762, 639);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1102, 731);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // datTranDt
            // 
            this.datTranDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.datTranDt.Appearance.Options.UseBackColor = true;
            this.datTranDt.EditFrValue = new System.DateTime(2018, 9, 16, 18, 31, 48, 338);
            this.datTranDt.EditToValue = new System.DateTime(2018, 9, 16, 18, 31, 48, 338);
            this.datTranDt.Location = new System.Drawing.Point(105, 49);
            this.datTranDt.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.datTranDt.MinimumSize = new System.Drawing.Size(302, 26);
            this.datTranDt.Name = "datTranDt";
            this.datTranDt.Size = new System.Drawing.Size(302, 26);
            this.datTranDt.TabIndex = 23;
            // 
            // lupTrsProcCd
            // 
            this.lupTrsProcCd.DataSource = null;
            this.lupTrsProcCd.DisplayMember = "";
            this.lupTrsProcCd.EnterMoveNextControl = true;
            this.lupTrsProcCd.Location = new System.Drawing.Point(740, 49);
            this.lupTrsProcCd.Name = "lupTrsProcCd";
            this.lupTrsProcCd.NullText = "[EditValue is null]";
            this.lupTrsProcCd.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupTrsProcCd.SelectedIndex = -1;
            this.lupTrsProcCd.Size = new System.Drawing.Size(166, 24);
            this.lupTrsProcCd.StyleController = this.lc;
            this.lupTrsProcCd.TabIndex = 22;
            this.lupTrsProcCd.ValueMember = "";
            // 
            // lupSouProcCd
            // 
            this.lupSouProcCd.DataSource = null;
            this.lupSouProcCd.DisplayMember = "";
            this.lupSouProcCd.EnterMoveNextControl = true;
            this.lupSouProcCd.Location = new System.Drawing.Point(492, 49);
            this.lupSouProcCd.Name = "lupSouProcCd";
            this.lupSouProcCd.NullText = "[EditValue is null]";
            this.lupSouProcCd.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupSouProcCd.SelectedIndex = -1;
            this.lupSouProcCd.Size = new System.Drawing.Size(163, 24);
            this.lupSouProcCd.StyleController = this.lc;
            this.lupSouProcCd.TabIndex = 21;
            this.lupSouProcCd.ValueMember = "";
            // 
            // txtFindText
            // 
            this.txtFindText.EnterMoveNextControl = true;
            this.txtFindText.Location = new System.Drawing.Point(105, 79);
            this.txtFindText.Name = "txtFindText";
            this.txtFindText.Size = new System.Drawing.Size(302, 24);
            this.txtFindText.StyleController = this.lc;
            this.txtFindText.TabIndex = 19;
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
            this.gridM10.Location = new System.Drawing.Point(24, 158);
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
            this.gridM10.Size = new System.Drawing.Size(1054, 547);
            this.gridM10.TabIndex = 6;
            this.gridM10.ToolTipController = null;
            this.gridM10.TotalPages = 0;
            this.gridM10.TotalRecords = 0;
            this.gridM10.ViewRegistered = null;
            this.gridM10.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.simpleSeparator1,
            this.lcGroupSearch,
            this.lcGroupMst,
            this.simpleSeparator2});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1102, 731);
            this.lcGroupBase.TextVisible = false;
            // 
            // simpleSeparator1
            // 
            this.simpleSeparator1.AllowHotTrack = false;
            this.simpleSeparator1.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator1.Location = new System.Drawing.Point(0, 107);
            this.simpleSeparator1.Name = "simpleSeparator1";
            this.simpleSeparator1.Size = new System.Drawing.Size(1082, 2);
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem2,
            this.emptySpaceItem3,
            this.lcItemFindText,
            this.lcItemSouProcCd,
            this.lcItemTrsProcCd,
            this.lcItemTranDt});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(1082, 107);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(886, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(172, 30);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.AllowHotTrack = false;
            this.emptySpaceItem3.Location = new System.Drawing.Point(387, 30);
            this.emptySpaceItem3.Name = "emptySpaceItem3";
            this.emptySpaceItem3.Size = new System.Drawing.Size(671, 28);
            this.emptySpaceItem3.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemFindText
            // 
            this.lcItemFindText.Control = this.txtFindText;
            this.lcItemFindText.Location = new System.Drawing.Point(0, 30);
            this.lcItemFindText.Name = "lcItemFindText";
            this.lcItemFindText.Size = new System.Drawing.Size(387, 28);
            this.lcItemFindText.Text = "검색어";
            this.lcItemFindText.TextSize = new System.Drawing.Size(78, 18);
            // 
            // lcItemSouProcCd
            // 
            this.lcItemSouProcCd.Control = this.lupSouProcCd;
            this.lcItemSouProcCd.Location = new System.Drawing.Point(387, 0);
            this.lcItemSouProcCd.Name = "lcItemSouProcCd";
            this.lcItemSouProcCd.Size = new System.Drawing.Size(248, 30);
            this.lcItemSouProcCd.Text = "지시공정";
            this.lcItemSouProcCd.TextSize = new System.Drawing.Size(78, 18);
            // 
            // lcItemTrsProcCd
            // 
            this.lcItemTrsProcCd.Control = this.lupTrsProcCd;
            this.lcItemTrsProcCd.Location = new System.Drawing.Point(635, 0);
            this.lcItemTrsProcCd.Name = "lcItemTrsProcCd";
            this.lcItemTrsProcCd.Size = new System.Drawing.Size(251, 30);
            this.lcItemTrsProcCd.Text = "이동지시공정";
            this.lcItemTrsProcCd.TextSize = new System.Drawing.Size(78, 18);
            // 
            // lcItemTranDt
            // 
            this.lcItemTranDt.Control = this.datTranDt;
            this.lcItemTranDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemTranDt.Name = "lcItemTranDt";
            this.lcItemTranDt.Size = new System.Drawing.Size(387, 30);
            this.lcItemTranDt.Text = "이동일자";
            this.lcItemTranDt.TextSize = new System.Drawing.Size(78, 18);
            // 
            // lcGroupMst
            // 
            this.lcGroupMst.CustomizationFormText = "지급등록";
            this.lcGroupMst.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGrid});
            this.lcGroupMst.Location = new System.Drawing.Point(0, 109);
            this.lcGroupMst.Name = "lcGroupMst";
            this.lcGroupMst.Size = new System.Drawing.Size(1082, 600);
            this.lcGroupMst.Text = "생산실적이동현황";
            // 
            // lcGrid
            // 
            this.lcGrid.Control = this.gridM10;
            this.lcGrid.CustomizationFormText = "lcGrid";
            this.lcGrid.Location = new System.Drawing.Point(0, 0);
            this.lcGrid.Name = "lcGrid";
            this.lcGrid.Size = new System.Drawing.Size(1058, 551);
            this.lcGrid.TextSize = new System.Drawing.Size(0, 0);
            this.lcGrid.TextVisible = false;
            // 
            // simpleSeparator2
            // 
            this.simpleSeparator2.AllowHotTrack = false;
            this.simpleSeparator2.CustomizationFormText = "simpleSeparator1";
            this.simpleSeparator2.Location = new System.Drawing.Point(0, 709);
            this.simpleSeparator2.Name = "simpleSeparator2";
            this.simpleSeparator2.Size = new System.Drawing.Size(1082, 2);
            this.simpleSeparator2.Text = "simpleSeparator1";
            // 
            // PM210210L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1102, 819);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "PM210210L10";
            this.Text = "생산실적이동";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lupTrsProcCd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupSouProcCd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSouProcCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemTrsProcCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemTranDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.simpleSeparator2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Controls.LayoutControlEx lc;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
		private DevExpress.XtraLayout.SimpleSeparator simpleSeparator1;
		private GridControls.GridEx gridM10;
		private DevExpress.XtraLayout.LayoutControlItem lcGrid;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private DevExpress.XtraLayout.SimpleSeparator simpleSeparator2;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupMst;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem3;
        private Controls.TextEditEx txtFindText;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
        private Controls.LookUpEditEx lupTrsProcCd;
        private Controls.LookUpEditEx lupSouProcCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemSouProcCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemTrsProcCd;
        private Controls.DatePeriodEditEx datTranDt;
        private DevExpress.XtraLayout.LayoutControlItem lcItemTranDt;
    }
}