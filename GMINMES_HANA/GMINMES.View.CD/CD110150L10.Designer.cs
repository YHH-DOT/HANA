namespace GMINMES.View.CD
{
    partial class CD110150L10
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
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.rdoDispCond = new GMINMES.View.Controls.RadioGroupEx();
            this.txtOrgNm = new GMINMES.View.Controls.TextEditEx();
            this.treeList = new GMINMES.View.TreeControls.TreeListEx(this.components);
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemTree = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemOrgNm = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcItemDispCond = new DevExpress.XtraLayout.LayoutControlItem();
            this.emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            this.emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rdoDispCond)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOrgNm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.treeList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemTree)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemOrgNm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDispCond)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.rdoDispCond);
            this.lc.Controls.Add(this.txtOrgNm);
            this.lc.Controls.Add(this.treeList);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 47);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2456, 278, 500, 600);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(951, 418);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // rdoDispCond
            // 
            this.rdoDispCond.CheckOnClick = true;
            this.rdoDispCond.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.Radio;
            this.rdoDispCond.ColumnWidth = 120;
            this.rdoDispCond.Cursor = System.Windows.Forms.Cursors.Default;
            this.rdoDispCond.EditValue = null;
            this.rdoDispCond.Items.AddRange(new DevExpress.XtraEditors.Controls.CheckedListBoxItem[] {
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("0", "현조직", System.Windows.Forms.CheckState.Checked),
            new DevExpress.XtraEditors.Controls.CheckedListBoxItem("1", "전체")});
            this.rdoDispCond.Location = new System.Drawing.Point(370, 43);
            this.rdoDispCond.MinimumSize = new System.Drawing.Size(120, 20);
            this.rdoDispCond.MultiColumn = true;
            this.rdoDispCond.Name = "rdoDispCond";
            this.rdoDispCond.Size = new System.Drawing.Size(256, 20);
            this.rdoDispCond.StyleController = this.lc;
            this.rdoDispCond.TabIndex = 16;
            // 
            // txtOrgNm
            // 
            this.txtOrgNm.EnterMoveNextControl = true;
            this.txtOrgNm.Location = new System.Drawing.Point(67, 43);
            this.txtOrgNm.Name = "txtOrgNm";
            this.txtOrgNm.Size = new System.Drawing.Size(198, 20);
            this.txtOrgNm.StyleController = this.lc;
            this.txtOrgNm.TabIndex = 13;
            // 
            // treeList
            // 
            this.treeList.Appearance.FocusedRow.BackColor = System.Drawing.Color.Gold;
            this.treeList.Appearance.FocusedRow.Options.UseBackColor = true;
            this.treeList.Cursor = System.Windows.Forms.Cursors.Default;
            this.treeList.KeyFieldName = "ORG_NO";
            this.treeList.Location = new System.Drawing.Point(12, 79);
            this.treeList.Name = "treeList";
            this.treeList.OptionsView.AutoWidth = false;
            this.treeList.OptionsView.EnableAppearanceEvenRow = true;
            this.treeList.OptionsView.EnableAppearanceOddRow = true;
            this.treeList.ParentFieldName = "UP_ORG_NO";
            this.treeList.RootValue = "*";
            this.treeList.Size = new System.Drawing.Size(927, 327);
            this.treeList.TabIndex = 5;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "Root";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemTree,
            this.lcGroupSearch});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(951, 418);
            this.lcGroupBase.TextVisible = false;
            // 
            // lcItemTree
            // 
            this.lcItemTree.Control = this.treeList;
            this.lcItemTree.CustomizationFormText = "lcItemTree";
            this.lcItemTree.Location = new System.Drawing.Point(0, 67);
            this.lcItemTree.Name = "lcItemTree";
            this.lcItemTree.Size = new System.Drawing.Size(931, 331);
            this.lcItemTree.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemTree.TextVisible = false;
            // 
            // lcGroupSearch
            // 
            this.lcGroupSearch.CustomizationFormText = "검색조건";
            this.lcGroupSearch.ExpandButtonVisible = true;
            this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemOrgNm,
            this.lcItemDispCond,
            this.emptySpaceItem1,
            this.emptySpaceItem2});
            this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
            this.lcGroupSearch.Name = "lcGroupSearch";
            this.lcGroupSearch.Size = new System.Drawing.Size(931, 67);
            this.lcGroupSearch.Text = "검색조건";
            // 
            // lcItemOrgNm
            // 
            this.lcItemOrgNm.Control = this.txtOrgNm;
            this.lcItemOrgNm.CustomizationFormText = "lcItemOrgNm";
            this.lcItemOrgNm.Location = new System.Drawing.Point(0, 0);
            this.lcItemOrgNm.MaxSize = new System.Drawing.Size(245, 24);
            this.lcItemOrgNm.MinSize = new System.Drawing.Size(245, 24);
            this.lcItemOrgNm.Name = "lcItemOrgNm";
            this.lcItemOrgNm.Size = new System.Drawing.Size(245, 24);
            this.lcItemOrgNm.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemOrgNm.Text = "조직명칭";
            this.lcItemOrgNm.TextSize = new System.Drawing.Size(40, 14);
            // 
            // lcItemDispCond
            // 
            this.lcItemDispCond.Control = this.rdoDispCond;
            this.lcItemDispCond.ControlAlignment = System.Drawing.ContentAlignment.TopCenter;
            this.lcItemDispCond.Location = new System.Drawing.Point(303, 0);
            this.lcItemDispCond.MaxSize = new System.Drawing.Size(303, 24);
            this.lcItemDispCond.MinSize = new System.Drawing.Size(303, 24);
            this.lcItemDispCond.Name = "lcItemDispCond";
            this.lcItemDispCond.Size = new System.Drawing.Size(303, 24);
            this.lcItemDispCond.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.lcItemDispCond.Text = "조회구분";
            this.lcItemDispCond.TextSize = new System.Drawing.Size(40, 14);
            // 
            // emptySpaceItem1
            // 
            this.emptySpaceItem1.AllowHotTrack = false;
            this.emptySpaceItem1.Location = new System.Drawing.Point(606, 0);
            this.emptySpaceItem1.MaxSize = new System.Drawing.Size(301, 24);
            this.emptySpaceItem1.MinSize = new System.Drawing.Size(301, 24);
            this.emptySpaceItem1.Name = "emptySpaceItem1";
            this.emptySpaceItem1.Size = new System.Drawing.Size(301, 24);
            this.emptySpaceItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem1.TextSize = new System.Drawing.Size(0, 0);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.AllowHotTrack = false;
            this.emptySpaceItem2.CustomizationFormText = "emptySpaceItem1";
            this.emptySpaceItem2.Location = new System.Drawing.Point(245, 0);
            this.emptySpaceItem2.MaxSize = new System.Drawing.Size(58, 24);
            this.emptySpaceItem2.MinSize = new System.Drawing.Size(58, 24);
            this.emptySpaceItem2.Name = "emptySpaceItem2";
            this.emptySpaceItem2.Size = new System.Drawing.Size(58, 24);
            this.emptySpaceItem2.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.emptySpaceItem2.Text = "emptySpaceItem1";
            this.emptySpaceItem2.TextSize = new System.Drawing.Size(0, 0);
            // 
            // CD110150L10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(951, 490);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "CD110150L10";
            this.Text = "조직등록";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.rdoDispCond)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtOrgNm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.treeList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemTree)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemOrgNm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemDispCond)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private TreeControls.TreeListEx treeList;
        private DevExpress.XtraLayout.LayoutControlItem lcItemTree;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
        private Controls.LayoutControlEx lc;
        private Controls.TextEditEx txtOrgNm;
        private DevExpress.XtraLayout.LayoutControlItem lcItemOrgNm;
        private Controls.RadioGroupEx rdoDispCond;
        private DevExpress.XtraLayout.LayoutControlItem lcItemDispCond;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
    }
}