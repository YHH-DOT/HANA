namespace GMINMES.View.PM
{
	partial class PM510110L10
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
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.flwList = new System.Windows.Forms.FlowLayoutPanel();
            this.datChkDt = new GMINMES.View.Controls.DatePeriodEditEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGroupLine = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem8 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemChkDt = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcTab = new DevExpress.XtraLayout.TabbedControlGroup();
            this.lcTabMm = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcTabDept = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcTabCustTop10 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.splitterItem3 = new DevExpress.XtraLayout.SplitterItem();
            this.splitterItem4 = new DevExpress.XtraLayout.SplitterItem();
            this.lcGridHq = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupLine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemChkDt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTab)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabMm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabDept)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabCustTop10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGridHq)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.flwList);
            this.lc.Controls.Add(this.datChkDt);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2654, 201, 616, 651);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(984, 418);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControlEx1";
            // 
            // flwList
            // 
            this.flwList.AutoScroll = true;
            this.flwList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.flwList.Location = new System.Drawing.Point(19, 105);
            this.flwList.Name = "flwList";
            this.flwList.Size = new System.Drawing.Size(946, 294);
            this.flwList.TabIndex = 4;
            this.flwList.SizeChanged += new System.EventHandler(this.flwList_SizeChanged);
            this.flwList.ControlAdded += new System.Windows.Forms.ControlEventHandler(this.flwList_ControlAdded);
            // 
            // datChkDt
            // 
            this.datChkDt.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.datChkDt.Appearance.Options.UseBackColor = true;
            this.datChkDt.EditFrValue = null;
            this.datChkDt.EditToValue = null;
            this.datChkDt.Location = new System.Drawing.Point(67, 43);
            this.datChkDt.MaximumSize = new System.Drawing.Size(218, 20);
            this.datChkDt.MinimumSize = new System.Drawing.Size(264, 20);
            this.datChkDt.Name = "datChkDt";
            this.datChkDt.Size = new System.Drawing.Size(264, 20);
            this.datChkDt.TabIndex = 20;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupLine,
            this.lcGroupSearch});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(984, 418);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGroupLine
            // 
            this.lcGroupLine.CustomizationFormText = "진도현황";
            this.lcGroupLine.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.lcGroupLine.Location = new System.Drawing.Point(0, 67);
            this.lcGroupLine.Name = "lcGroupLine";
            this.lcGroupLine.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4);
            this.lcGroupLine.Size = new System.Drawing.Size(964, 331);
            this.lcGroupLine.Text = "일별 검사현황";
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.flwList;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(104, 24);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(950, 298);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.emptySpaceItem8,
            this.lcItemChkDt});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(964, 67);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem8
            // 
            this.emptySpaceItem8.AllowHotTrack = false;
            this.emptySpaceItem8.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem8.Location = new System.Drawing.Point(311, 0);
            this.emptySpaceItem8.MaxSize = new System.Drawing.Size(31, 24);
            this.emptySpaceItem8.MinSize = new System.Drawing.Size(31, 24);
            this.emptySpaceItem8.Name = "emptySpaceItem8";
            this.emptySpaceItem8.Size = new System.Drawing.Size(629, 24);
            this.emptySpaceItem8.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem8.Text = "emptySpaceItem1";
            this.emptySpaceItem8.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemChkDt
            // 
            this.lcItemChkDt.Control = this.datChkDt;
            this.lcItemChkDt.CustomizationFormText = "lcItemChkDt";
            this.lcItemChkDt.Location = new System.Drawing.Point(0, 0);
            this.lcItemChkDt.MaxSize = new System.Drawing.Size(311, 24);
            this.lcItemChkDt.MinSize = new System.Drawing.Size(311, 24);
            this.lcItemChkDt.Name = "lcItemChkDt";
            this.lcItemChkDt.Size = new System.Drawing.Size(311, 24);
            this.lcItemChkDt.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemChkDt.Text = "검사일자";
            this.lcItemChkDt.TextLocation = DevExpress.Utils.Locations.Left;
            this.lcItemChkDt.TextSize = new System.Drawing.Size(40, 14);
            // 
            // lcTab
            // 
            this.lcTab.CustomizationFormText = "lcTab";
            this.lcTab.Location = new System.Drawing.Point(0, 116);
            this.lcTab.Name = "lcTab";
            this.lcTab.SelectedTabPage = this.lcTabMm;
            this.lcTab.SelectedTabPageIndex = 0;
            this.lcTab.Size = new System.Drawing.Size(1164, 370);
            this.lcTab.TabPages.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcTabMm,
            this.lcTabDept,
            this.lcTabCustTop10});
            // 
            // lcTabMm
            // 
            this.lcTabMm.CustomizationFormText = "본부별 매출";
            this.lcTabMm.Location = new System.Drawing.Point(0, 0);
            this.lcTabMm.Name = "lcTabMm";
            this.lcTabMm.Size = new System.Drawing.Size(1140, 323);
            this.lcTabMm.Text = "달별매출현황";
            // 
            // lcTabDept
            // 
            this.lcTabDept.CustomizationFormText = "사업부매출";
            this.lcTabDept.Location = new System.Drawing.Point(0, 0);
            this.lcTabDept.Name = "lcTabDept";
            this.lcTabDept.Size = new System.Drawing.Size(1140, 323);
            this.lcTabDept.Text = "매출총이익";
            // 
            // lcTabCustTop10
            // 
            this.lcTabCustTop10.CustomizationFormText = "거래처연체(TOP10)";
            this.lcTabCustTop10.Location = new System.Drawing.Point(0, 0);
            this.lcTabCustTop10.Name = "lcTabCustTop10";
            this.lcTabCustTop10.Size = new System.Drawing.Size(1140, 323);
            this.lcTabCustTop10.Text = "재고현황";
            // 
            // splitterItem3
            // 
            this.splitterItem3.AllowHotTrack = true;
            this.splitterItem3.CustomizationFormText = "splitterItem3";
            this.splitterItem3.Location = new System.Drawing.Point(385, 0);
            this.splitterItem3.Name = "splitterItem3";
            this.splitterItem3.Size = new System.Drawing.Size(5, 195);
            // 
            // splitterItem4
            // 
            this.splitterItem4.AllowHotTrack = true;
            this.splitterItem4.CustomizationFormText = "splitterItem4";
            this.splitterItem4.Location = new System.Drawing.Point(0, 134);
            this.splitterItem4.Name = "splitterItem4";
            this.splitterItem4.Size = new System.Drawing.Size(740, 5);
            // 
            // lcGridHq
            // 
            this.lcGridHq.CustomizationFormText = "lcGridHq";
            this.lcGridHq.Location = new System.Drawing.Point(0, 0);
            this.lcGridHq.Name = "lcGridHq";
            this.lcGridHq.Size = new System.Drawing.Size(467, 121);
            this.lcGridHq.Text = "사업계획대비 매출달성 도표";
            this.lcGridHq.TextLocation = DevExpress.Utils.Locations.Top;
            this.lcGridHq.TextSize = new System.Drawing.Size(152, 14);
            // 
            // PM510110L10
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(984, 490);
            this.Controls.Add(this.lc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "PM510110L10";
            this.Text = "PM510110L10";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupLine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemChkDt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTab)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabMm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabDept)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcTabCustTop10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGridHq)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private View.Controls.LayoutControlEx lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.TabbedControlGroup lcTab;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabMm;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabDept;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabCustTop10;
        private DevExpress.XtraLayout.SplitterItem splitterItem3;
		private DevExpress.XtraLayout.SplitterItem splitterItem4;
		private DevExpress.XtraLayout.LayoutControlItem lcGridHq;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupLine;
        private System.Windows.Forms.FlowLayoutPanel flwList;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private Controls.DatePeriodEditEx datChkDt;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem8;
        private DevExpress.XtraLayout.LayoutControlItem lcItemChkDt;
    }
}