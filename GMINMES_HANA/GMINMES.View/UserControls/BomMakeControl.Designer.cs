namespace GMINMES.View.UserControls
{
    partial class BomMakeControl
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BomMakeControl));
            this.mList = new GMINMES.View.GridControls.GridEx();
            this.layoutControlEx1 = new GMINMES.View.Controls.LayoutControlEx();
            this.bomList = new GMINMES.View.UserControls.EditTreeView();
            this.txtBomRv = new GMINMES.View.Controls.TextEditEx();
            this.txtBomCd = new GMINMES.View.Controls.TextEditEx();
            this.txtItemRv = new GMINMES.View.Controls.TextEditEx();
            this.txtItemNm = new GMINMES.View.Controls.TextEditEx();
            this.txtItemCd = new GMINMES.View.Controls.TextEditEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup2 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemItemCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemItemNm = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemItemRv = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemBomCd = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lcItemBomRv = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlGroup5 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlEx2 = new GMINMES.View.Controls.LayoutControlEx();
            this.layoutControlGroup3 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlGroup7 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
            this.txtFindText = new GMINMES.View.Controls.TextEditEx();
            this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
            this.btnPartSearh = new GMINMES.View.Controls.ButtonEx();
            this.layoutControlItem6 = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.lupItemmCls = new GMINMES.View.Controls.LookUpEditEx();
            this.lcItemItemmCls = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).BeginInit();
            this.layoutControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtBomRv.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBomCd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemRv.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemCd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemNm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemRv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemBomCd)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemBomRv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx2)).BeginInit();
            this.layoutControlEx2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupItemmCls.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemmCls)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // mList
            // 
            this.mList.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.mList.Appearance.Options.UseBackColor = true;
            this.mList.BlockSize = 10;
            this.mList.ColumnAutoWidth = false;
            this.mList.CurrentRecords = 0;
            this.mList.DataSource = null;
            this.mList.Editable = false;
            this.mList.EnableAppearanceEvenRow = true;
            this.mList.EnableAppearanceFocusedCell = false;
            this.mList.EnableAppearanceFocusedRow = true;
            this.mList.EnableAppearanceOddRow = true;
            this.mList.FocusedColumn = null;
            this.mList.FocusedRowHandle = -2147483648;
            this.mList.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
            this.mList.Landscape = false;
            this.mList.LayoutFileName = "";
            this.mList.Location = new System.Drawing.Point(24, 157);
            this.mList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.mList.MultiSelect = true;
            this.mList.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.mList.Name = "mList";
            this.mList.OperCompress = true;
            this.mList.PageFooterCenter = "";
            this.mList.PageFooterLeft = "";
            this.mList.PageFooterRight = "";
            this.mList.PageHeaderCenter = "";
            this.mList.PageHeaderLeft = "";
            this.mList.PageHeaderRight = "";
            this.mList.PageNo = 1;
            this.mList.PrintFooter = "";
            this.mList.PrintHeader = "";
            this.mList.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.mList.ReadOnly = true;
            this.mList.ReportParam = null;
            this.mList.ShowColumnHeaders = true;
            this.mList.ShowDetailButtons = false;
            this.mList.ShowFooter = false;
            this.mList.ShowGroupPanel = false;
            this.mList.ShowPaging = false;
            this.mList.Size = new System.Drawing.Size(437, 496);
            this.mList.TabIndex = 0;
            this.mList.ToolTipController = null;
            this.mList.TotalPages = 0;
            this.mList.TotalRecords = 0;
            this.mList.ViewRegistered = null;
            this.mList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // layoutControlEx1
            // 
            this.layoutControlEx1.AllowCustomization = false;
            this.layoutControlEx1.Controls.Add(this.bomList);
            this.layoutControlEx1.Controls.Add(this.txtBomRv);
            this.layoutControlEx1.Controls.Add(this.txtBomCd);
            this.layoutControlEx1.Controls.Add(this.txtItemRv);
            this.layoutControlEx1.Controls.Add(this.txtItemNm);
            this.layoutControlEx1.Controls.Add(this.txtItemCd);
            this.layoutControlEx1.Location = new System.Drawing.Point(483, 12);
            this.layoutControlEx1.Name = "layoutControlEx1";
            this.layoutControlEx1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(3176, 373, 817, 600);
            this.layoutControlEx1.Root = this.layoutControlGroup1;
            this.layoutControlEx1.Size = new System.Drawing.Size(810, 653);
            this.layoutControlEx1.TabIndex = 1;
            this.layoutControlEx1.Text = "layoutControlEx1";
            // 
            // bomList
            // 
            this.bomList.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.bomList.Appearance.Options.UseBackColor = true;
            this.bomList.BarVisible = true;
            this.bomList.ButtonDeleteEnabled = true;
            this.bomList.ButtonDeleteVisible = true;
            this.bomList.ButtonDeselectAllEnabled = true;
            this.bomList.ButtonDeselectAllVisible = true;
            this.bomList.ButtonExportEnabled = true;
            this.bomList.ButtonExportVisible = true;
            this.bomList.ButtonNewEnabled = true;
            this.bomList.ButtonNewVisible = true;
            this.bomList.ButtonSaveEnabled = true;
            this.bomList.ButtonSaveVisible = true;
            this.bomList.ButtonSelectAllEnabled = true;
            this.bomList.ButtonSelectAllVisible = true;
            this.bomList.CheckColumnName = "CHK";
            this.bomList.DataSource = null;
            this.bomList.Editable = true;
            this.bomList.KeyFieldName = "ID";
            this.bomList.Location = new System.Drawing.Point(24, 129);
            this.bomList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.bomList.Name = "bomList";
            this.bomList.ParentFieldName = "ParentID";
            this.bomList.PopulateServiceColumns = true;
            this.bomList.Size = new System.Drawing.Size(762, 500);
            this.bomList.TabIndex = 10;
            // 
            // txtBomRv
            // 
            this.txtBomRv.EnterMoveNextControl = true;
            this.txtBomRv.Location = new System.Drawing.Point(622, 52);
            this.txtBomRv.Name = "txtBomRv";
            this.txtBomRv.Size = new System.Drawing.Size(164, 24);
            this.txtBomRv.StyleController = this.layoutControlEx1;
            this.txtBomRv.TabIndex = 9;
            // 
            // txtBomCd
            // 
            this.txtBomCd.EnterMoveNextControl = true;
            this.txtBomCd.Location = new System.Drawing.Point(98, 52);
            this.txtBomCd.Name = "txtBomCd";
            this.txtBomCd.Size = new System.Drawing.Size(203, 24);
            this.txtBomCd.StyleController = this.layoutControlEx1;
            this.txtBomCd.TabIndex = 7;
            // 
            // txtItemRv
            // 
            this.txtItemRv.EnterMoveNextControl = true;
            this.txtItemRv.Location = new System.Drawing.Point(622, 24);
            this.txtItemRv.Name = "txtItemRv";
            this.txtItemRv.Size = new System.Drawing.Size(164, 24);
            this.txtItemRv.StyleController = this.layoutControlEx1;
            this.txtItemRv.TabIndex = 6;
            // 
            // txtItemNm
            // 
            this.txtItemNm.EnterMoveNextControl = true;
            this.txtItemNm.Location = new System.Drawing.Point(379, 24);
            this.txtItemNm.Name = "txtItemNm";
            this.txtItemNm.Size = new System.Drawing.Size(165, 24);
            this.txtItemNm.StyleController = this.layoutControlEx1;
            this.txtItemNm.TabIndex = 5;
            // 
            // txtItemCd
            // 
            this.txtItemCd.EnterMoveNextControl = true;
            this.txtItemCd.Location = new System.Drawing.Point(98, 24);
            this.txtItemCd.Name = "txtItemCd";
            this.txtItemCd.Size = new System.Drawing.Size(203, 24);
            this.txtItemCd.StyleController = this.layoutControlEx1;
            this.txtItemCd.TabIndex = 4;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlGroup2,
            this.layoutControlGroup5});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(810, 653);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlGroup2
            // 
            this.layoutControlGroup2.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemItemCd,
            this.lcItemItemNm,
            this.lcItemItemRv,
            this.lcItemBomCd,
            this.emptySpaceItem1,
            this.lcItemBomRv});
            this.layoutControlGroup2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup2.Name = "layoutControlGroup2";
            this.layoutControlGroup2.Size = new System.Drawing.Size(790, 80);
            this.layoutControlGroup2.TextVisible = false;
            // 
            // lcItemItemCd
            // 
            this.lcItemItemCd.Control = this.txtItemCd;
            this.lcItemItemCd.Location = new System.Drawing.Point(0, 0);
            this.lcItemItemCd.Name = "lcItemItemCd";
            this.lcItemItemCd.Size = new System.Drawing.Size(281, 28);
            this.lcItemItemCd.Text = "제품코드";
            this.lcItemItemCd.TextSize = new System.Drawing.Size(71, 18);
            // 
            // lcItemItemNm
            // 
            this.lcItemItemNm.Control = this.txtItemNm;
            this.lcItemItemNm.Location = new System.Drawing.Point(281, 0);
            this.lcItemItemNm.Name = "lcItemItemNm";
            this.lcItemItemNm.Size = new System.Drawing.Size(243, 28);
            this.lcItemItemNm.Text = "품목명";
            this.lcItemItemNm.TextSize = new System.Drawing.Size(71, 18);
            // 
            // lcItemItemRv
            // 
            this.lcItemItemRv.Control = this.txtItemRv;
            this.lcItemItemRv.Location = new System.Drawing.Point(524, 0);
            this.lcItemItemRv.Name = "lcItemItemRv";
            this.lcItemItemRv.Size = new System.Drawing.Size(242, 28);
            this.lcItemItemRv.Text = "품목리비전";
            this.lcItemItemRv.TextSize = new System.Drawing.Size(71, 18);
            // 
            // lcItemBomCd
            // 
            this.lcItemBomCd.Control = this.txtBomCd;
            this.lcItemBomCd.Location = new System.Drawing.Point(0, 28);
            this.lcItemBomCd.Name = "lcItemBomCd";
            this.lcItemBomCd.Size = new System.Drawing.Size(281, 28);
            this.lcItemBomCd.Text = "BOM코드";
            this.lcItemBomCd.TextSize = new System.Drawing.Size(71, 18);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(281, 28);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(243, 28);
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lcItemBomRv
            // 
            this.lcItemBomRv.Control = this.txtBomRv;
            this.lcItemBomRv.Location = new System.Drawing.Point(524, 28);
            this.lcItemBomRv.Name = "lcItemBomRv";
            this.lcItemBomRv.Size = new System.Drawing.Size(242, 28);
            this.lcItemBomRv.Text = "BOM리비전";
            this.lcItemBomRv.TextSize = new System.Drawing.Size(71, 18);
            // 
            // layoutControlGroup5
            // 
            this.layoutControlGroup5.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem2});
            this.layoutControlGroup5.Location = new System.Drawing.Point(0, 80);
            this.layoutControlGroup5.Name = "layoutControlGroup5";
            this.layoutControlGroup5.Size = new System.Drawing.Size(790, 553);
            this.layoutControlGroup5.Text = "BOM리스트";
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.bomList;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(766, 504);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlEx2
            // 
            this.layoutControlEx2.AllowCustomization = false;
            this.layoutControlEx2.Controls.Add(this.lupItemmCls);
            this.layoutControlEx2.Controls.Add(this.btnPartSearh);
            this.layoutControlEx2.Controls.Add(this.txtFindText);
            this.layoutControlEx2.Controls.Add(this.layoutControlEx1);
            this.layoutControlEx2.Controls.Add(this.mList);
            this.layoutControlEx2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlEx2.Location = new System.Drawing.Point(0, 0);
            this.layoutControlEx2.Name = "layoutControlEx2";
            this.layoutControlEx2.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(3440, 211, 869, 600);
            this.layoutControlEx2.Root = this.layoutControlGroup3;
            this.layoutControlEx2.Size = new System.Drawing.Size(1305, 677);
            this.layoutControlEx2.TabIndex = 2;
            this.layoutControlEx2.Text = "layoutControlEx2";
            // 
            // layoutControlGroup3
            // 
            this.layoutControlGroup3.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup3.GroupBordersVisible = false;
            this.layoutControlGroup3.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.splitterItem1,
            this.layoutControlItem3,
            this.layoutControlGroup7});
            this.layoutControlGroup3.Name = "Root";
            this.layoutControlGroup3.Size = new System.Drawing.Size(1305, 677);
            this.layoutControlGroup3.TextVisible = false;
            // 
            // layoutControlGroup7
            // 
            this.layoutControlGroup7.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupSearch,
            this.layoutControlItem1});
            this.layoutControlGroup7.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup7.Name = "layoutControlGroup7";
            this.layoutControlGroup7.Size = new System.Drawing.Size(465, 657);
            this.layoutControlGroup7.Text = "자재리스트";
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.mList;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 108);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(441, 500);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // splitterItem1
            // 
            this.splitterItem1.AllowHotTrack = true;
            this.splitterItem1.Location = new System.Drawing.Point(465, 0);
            this.splitterItem1.Name = "splitterItem1";
            this.splitterItem1.Size = new System.Drawing.Size(6, 657);
            // 
            // txtFindText
            // 
            this.txtFindText.EnterMoveNextControl = true;
            this.txtFindText.Location = new System.Drawing.Point(91, 114);
            this.txtFindText.Name = "txtFindText";
            this.txtFindText.Size = new System.Drawing.Size(263, 24);
            this.txtFindText.StyleController = this.layoutControlEx2;
            this.txtFindText.TabIndex = 5;
            // 
            // lcItemFindText
            // 
            this.lcItemFindText.Control = this.txtFindText;
            this.lcItemFindText.Location = new System.Drawing.Point(0, 28);
            this.lcItemFindText.Name = "lcItemFindText";
            this.lcItemFindText.Size = new System.Drawing.Size(322, 31);
            this.lcItemFindText.Text = "검색어";
            this.lcItemFindText.TextSize = new System.Drawing.Size(52, 18);
            // 
            // btnPartSearh
            // 
            this.btnPartSearh.Location = new System.Drawing.Point(358, 114);
            this.btnPartSearh.Name = "btnPartSearh";
            this.btnPartSearh.Size = new System.Drawing.Size(91, 27);
            this.btnPartSearh.StyleController = this.layoutControlEx2;
            this.btnPartSearh.TabIndex = 6;
            this.btnPartSearh.Text = "품목검색";
            this.btnPartSearh.Click += new System.EventHandler(this.btnPartSearh_Click);
            // 
            // layoutControlItem6
            // 
            this.layoutControlItem6.Control = this.btnPartSearh;
            this.layoutControlItem6.Location = new System.Drawing.Point(322, 28);
            this.layoutControlItem6.Name = "layoutControlItem6";
            this.layoutControlItem6.Size = new System.Drawing.Size(95, 31);
            this.layoutControlItem6.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem6.TextVisible = false;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFindText,
            this.layoutControlItem6,
            this.emptySpaceItem2,
            this.lcItemItemmCls});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(441, 108);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.Location = new System.Drawing.Point(322, 0);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(95, 28);
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // lupItemmCls
            // 
            this.lupItemmCls.DataSource = null;
            this.lupItemmCls.DisplayMember = "";
            this.lupItemmCls.EnterMoveNextControl = true;
            this.lupItemmCls.Location = new System.Drawing.Point(91, 86);
            this.lupItemmCls.Name = "lupItemmCls";
            this.lupItemmCls.NullText = "[EditValue is null]";
            this.lupItemmCls.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
            this.lupItemmCls.SelectedIndex = -1;
            this.lupItemmCls.Size = new System.Drawing.Size(263, 24);
            this.lupItemmCls.StyleController = this.layoutControlEx2;
            this.lupItemmCls.TabIndex = 7;
            this.lupItemmCls.ValueMember = "";
            // 
            // lcItemItemmCls
            // 
            this.lcItemItemmCls.Control = this.lupItemmCls;
            this.lcItemItemmCls.Location = new System.Drawing.Point(0, 0);
            this.lcItemItemmCls.Name = "lcItemItemmCls";
            this.lcItemItemmCls.Size = new System.Drawing.Size(322, 28);
            this.lcItemItemmCls.Text = "품목구분";
            this.lcItemItemmCls.TextSize = new System.Drawing.Size(52, 18);
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.layoutControlEx1;
            this.layoutControlItem3.Location = new System.Drawing.Point(471, 0);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(814, 657);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // MakeBomControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControlEx2);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MakeBomControl";
            this.Size = new System.Drawing.Size(1305, 677);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).EndInit();
            this.layoutControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtBomRv.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtBomCd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemRv.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtItemCd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemNm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemRv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemBomCd)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemBomRv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx2)).EndInit();
            this.layoutControlEx2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lupItemmCls.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemItemmCls)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GridControls.GridEx mList;
        private Controls.LayoutControlEx layoutControlEx1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup2;
        private Controls.LayoutControlEx layoutControlEx2;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup3;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup7;
        private Controls.TextEditEx txtBomRv;
        private Controls.TextEditEx txtBomCd;
        private Controls.TextEditEx txtItemRv;
        private Controls.TextEditEx txtItemNm;
        private Controls.TextEditEx txtItemCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemItemCd;
        private DevExpress.XtraLayout.LayoutControlItem lcItemItemNm;
        private DevExpress.XtraLayout.LayoutControlItem lcItemItemRv;
        private DevExpress.XtraLayout.LayoutControlItem lcItemBomCd;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem lcItemBomRv;
        private DevExpress.XtraLayout.SplitterItem splitterItem1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup5;
        private EditTreeView bomList;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private Controls.TextEditEx txtFindText;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
        private Controls.ButtonEx btnPartSearh;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem6;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private Controls.LookUpEditEx lupItemmCls;
        private DevExpress.XtraLayout.LayoutControlItem lcItemItemmCls;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
    }
}
