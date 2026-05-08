namespace GMINPOP.View
{
    partial class CodeHelpTreeForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CodeHelpTreeForm));
			DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
			this.lc = new DevExpress.XtraLayout.LayoutControl();
			this.lupUseYn = new GMINPOP.View.Controls.LookUpEditEx();
			this.txtFindText = new GMINPOP.View.Controls.ButtonEditEx();
			this.treeList = new GMINPOP.View.TreeControls.TreeListEx();
			this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcSepFind = new DevExpress.XtraLayout.SimpleSeparator();
			this.lcGroupSearch = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcItemFindText = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcItemUseYn = new DevExpress.XtraLayout.LayoutControlItem();
			this.lcGroupResult = new DevExpress.XtraLayout.LayoutControlGroup();
			this.lcItemTree = new DevExpress.XtraLayout.LayoutControlItem();
			((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
			this.lc.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.lupUseYn.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.treeList)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcSepFind)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemUseYn)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupResult)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemTree)).BeginInit();
			this.SuspendLayout();
			// 
			// lc
			// 
			this.lc.Controls.Add(this.lupUseYn);
			this.lc.Controls.Add(this.txtFindText);
			this.lc.Controls.Add(this.treeList);
			this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lc.Location = new System.Drawing.Point(0, 0);
			this.lc.Name = "lc";
			this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(794, 238, 250, 350);
			this.lc.Root = this.lcGroupBase;
			this.lc.Size = new System.Drawing.Size(484, 441);
			this.lc.TabIndex = 0;
			this.lc.Text = "layoutControl1";
			// 
			// lupUseYn
			// 
			this.lupUseYn.DataSource = null;
			this.lupUseYn.DisplayMember = "";
			this.lupUseYn.Location = new System.Drawing.Point(316, 14);
			this.lupUseYn.Name = "lupUseYn";
			this.lupUseYn.NullText = "[EditValue is null]";
			this.lupUseYn.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Delete)});
			this.lupUseYn.SelectedIndex = -1;
			this.lupUseYn.Size = new System.Drawing.Size(154, 20);
			this.lupUseYn.StyleController = this.lc;
			this.lupUseYn.TabIndex = 9;
			this.lupUseYn.ValueMember = "";
			// 
			// txtFindText
			// 
			this.txtFindText.Location = new System.Drawing.Point(55, 14);
			this.txtFindText.Name = "txtFindText";
			this.txtFindText.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "검색", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleLeft, ((System.Drawing.Image)(resources.GetObject("txtFindText.Properties.Buttons"))), new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.F5), serializableAppearanceObject1, "검색", null, null, true)});
			this.txtFindText.Size = new System.Drawing.Size(185, 22);
			this.txtFindText.StyleController = this.lc;
			this.txtFindText.TabIndex = 8;
			// 
			// treeList
			// 
			this.treeList.Appearance.FocusedRow.BackColor = System.Drawing.Color.Gold;
			this.treeList.Appearance.FocusedRow.Options.UseBackColor = true;
			this.treeList.Location = new System.Drawing.Point(2, 54);
			this.treeList.Name = "treeList";
			this.treeList.OptionsView.AutoWidth = false;
			this.treeList.OptionsView.EnableAppearanceEvenRow = true;
			this.treeList.OptionsView.EnableAppearanceOddRow = true;
			this.treeList.Size = new System.Drawing.Size(480, 385);
			this.treeList.TabIndex = 5;
			// 
			// lcGroupBase
			// 
			this.lcGroupBase.CustomizationFormText = "Root";
			this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
			this.lcGroupBase.GroupBordersVisible = false;
			this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcSepFind,
            this.lcGroupSearch,
            this.lcGroupResult});
			this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
			this.lcGroupBase.Name = "lcGroupBase";
			this.lcGroupBase.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
			this.lcGroupBase.Size = new System.Drawing.Size(484, 441);
			this.lcGroupBase.Text = "lcGroupBase";
			this.lcGroupBase.TextVisible = false;
			// 
			// lcSepFind
			// 
			this.lcSepFind.AllowHotTrack = false;
			this.lcSepFind.CustomizationFormText = "simpleSeparator1";
			this.lcSepFind.Location = new System.Drawing.Point(0, 50);
			this.lcSepFind.Name = "lcSepFind";
			this.lcSepFind.Size = new System.Drawing.Size(484, 2);
			this.lcSepFind.Text = "lcSepFind";
			// 
			// lcGroupSearch
			// 
			this.lcGroupSearch.CustomizationFormText = "Search";
			this.lcGroupSearch.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemFindText,
            this.lcItemUseYn});
			this.lcGroupSearch.Location = new System.Drawing.Point(0, 0);
			this.lcGroupSearch.Name = "lcGroupSearch";
			this.lcGroupSearch.Size = new System.Drawing.Size(484, 50);
			this.lcGroupSearch.Text = "Search";
			this.lcGroupSearch.TextVisible = false;
			// 
			// lcItemFindText
			// 
			this.lcItemFindText.Control = this.txtFindText;
			this.lcItemFindText.CustomizationFormText = "검색어";
			this.lcItemFindText.Location = new System.Drawing.Point(0, 0);
			this.lcItemFindText.Name = "lcItemFindText";
			this.lcItemFindText.Size = new System.Drawing.Size(230, 26);
			this.lcItemFindText.Text = "검색어";
			this.lcItemFindText.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
			this.lcItemFindText.TextSize = new System.Drawing.Size(36, 14);
			this.lcItemFindText.TextToControlDistance = 5;
			// 
			// lcItemUseYn
			// 
			this.lcItemUseYn.Control = this.lupUseYn;
			this.lcItemUseYn.CustomizationFormText = "lcItemUseYn";
			this.lcItemUseYn.Location = new System.Drawing.Point(230, 0);
			this.lcItemUseYn.Name = "lcItemUseYn";
			this.lcItemUseYn.Size = new System.Drawing.Size(230, 26);
			this.lcItemUseYn.Text = "lcItemUseYn";
			this.lcItemUseYn.TextSize = new System.Drawing.Size(69, 14);
			// 
			// lcGroupResult
			// 
			this.lcGroupResult.CustomizationFormText = "Result";
			this.lcGroupResult.GroupBordersVisible = false;
			this.lcGroupResult.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemTree});
			this.lcGroupResult.Location = new System.Drawing.Point(0, 52);
			this.lcGroupResult.Name = "lcGroupResult";
			this.lcGroupResult.Size = new System.Drawing.Size(484, 389);
			this.lcGroupResult.Text = "Result";
			this.lcGroupResult.TextVisible = false;
			// 
			// lcItemTree
			// 
			this.lcItemTree.Control = this.treeList;
			this.lcItemTree.CustomizationFormText = "lcItemTree";
			this.lcItemTree.Location = new System.Drawing.Point(0, 0);
			this.lcItemTree.Name = "lcItemTree";
			this.lcItemTree.Size = new System.Drawing.Size(484, 389);
			this.lcItemTree.Text = "lcItemTree";
			this.lcItemTree.TextSize = new System.Drawing.Size(0, 0);
			this.lcItemTree.TextToControlDistance = 0;
			this.lcItemTree.TextVisible = false;
			// 
			// CodeHelpTreeForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 466);
			this.Controls.Add(this.lc);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
			this.Name = "CodeHelpTreeForm";
			this.Text = "CodeHelpTreeForm";
			this.Controls.SetChildIndex(this.lc, 0);
			((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
			this.lc.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.lupUseYn.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.txtFindText.Properties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.treeList)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcSepFind)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupSearch)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemFindText)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemUseYn)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcGroupResult)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.lcItemTree)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl lc;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private TreeControls.TreeListEx treeList;
        private DevExpress.XtraLayout.SimpleSeparator lcSepFind;
		private DevExpress.XtraLayout.LayoutControlItem lcItemTree;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupSearch;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupResult;
        private Controls.ButtonEditEx txtFindText;
        private DevExpress.XtraLayout.LayoutControlItem lcItemFindText;
		private Controls.LookUpEditEx lupUseYn;
		private DevExpress.XtraLayout.LayoutControlItem lcItemUseYn;
    }
}