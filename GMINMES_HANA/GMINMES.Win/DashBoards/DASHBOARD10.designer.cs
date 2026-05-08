namespace GMINMES.Win
{
	partial class DASHBOARD10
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
            this.txtNoteView = new DevExpress.XtraRichEdit.RichEditControl();
            this.cboPatchNoteFile = new GMINMES.View.Controls.ComboBoxEditEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGroupNotice = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcTab = new DevExpress.XtraLayout.TabbedControlGroup();
            this.lcTabMm = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcTabDept = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcTabCustTop10 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.splitterItem3 = new DevExpress.XtraLayout.SplitterItem();
            this.splitterItem4 = new DevExpress.XtraLayout.SplitterItem();
            this.lcGridHq = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboPatchNoteFile.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupNotice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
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
            this.lc.Controls.Add(this.txtNoteView);
            this.lc.Controls.Add(this.cboPatchNoteFile);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(1794, 190, 475, 757);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(984, 656);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControlEx1";
            // 
            // txtNoteView
            // 
            this.txtNoteView.ActiveViewType = DevExpress.XtraRichEdit.RichEditViewType.Simple;
            this.txtNoteView.Location = new System.Drawing.Point(19, 62);
            this.txtNoteView.Name = "txtNoteView";
            this.txtNoteView.Size = new System.Drawing.Size(946, 575);
            this.txtNoteView.TabIndex = 5;
            //this.txtNoteView.Text = "패치노트를 확인 하시려면 상단 노트이력을 선택하여 주십시오.";
            // 
            // cboPatchNoteFile
            // 
            this.cboPatchNoteFile.DisplayMember = null;
            this.cboPatchNoteFile.EnterMoveNextControl = true;
            this.cboPatchNoteFile.Location = new System.Drawing.Point(94, 38);
            this.cboPatchNoteFile.Name = "cboPatchNoteFile";
            this.cboPatchNoteFile.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.cboPatchNoteFile.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboPatchNoteFile.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboPatchNoteFile.SelectedValue = null;
            this.cboPatchNoteFile.Size = new System.Drawing.Size(396, 20);
            this.cboPatchNoteFile.StyleController = this.lc;
            this.cboPatchNoteFile.TabIndex = 4;
            this.cboPatchNoteFile.ValueMember = null;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupNotice});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(984, 656);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGroupNotice
            // 
            this.lcGroupNotice.CustomizationFormText = "공지사항";
            this.lcGroupNotice.ExpandButtonVisible = true;
            this.lcGroupNotice.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.emptySpaceItem2,
            this.layoutControlItem2});
            this.lcGroupNotice.Location = new System.Drawing.Point(0, 0);
            this.lcGroupNotice.Name = "lcGroupNotice";
            this.lcGroupNotice.Padding = new DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4);
            this.lcGroupNotice.Size = new System.Drawing.Size(964, 636);
            this.lcGroupNotice.Text = "패치노트";
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.cboPatchNoteFile;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(475, 24);
            this.layoutControlItem1.Text = "노트이력선택";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(72, 14);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(475, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(475, 24);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.txtNoteView;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(950, 579);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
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
            // DASHBOARD10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(984, 728);
            this.Controls.Add(this.lc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "DASHBOARD10";
            this.Text = "DASHBOARD10";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cboPatchNoteFile.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupNotice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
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
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupNotice;
        private DevExpress.XtraLayout.TabbedControlGroup lcTab;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabMm;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabDept;
        private DevExpress.XtraLayout.LayoutControlGroup lcTabCustTop10;
        private DevExpress.XtraLayout.SplitterItem splitterItem3;
		private DevExpress.XtraLayout.SplitterItem splitterItem4;
		private DevExpress.XtraLayout.LayoutControlItem lcGridHq;
        private DevExpress.XtraRichEdit.RichEditControl txtNoteView;
        private View.Controls.ComboBoxEditEx cboPatchNoteFile;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
    }
}