namespace GMINMES.View.CD
{
    partial class PatternProcessing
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PatternProcessing));
            this.lc = new GMINMES.View.Controls.LayoutControlEx();
            this.txtDir = new GMINMES.View.Controls.TextEditEx();
            this.btnFoundFolder = new GMINMES.View.Controls.ButtonEx();
            this.picEdit = new DevExpress.XtraEditors.PictureEdit();
            this.gridM10 = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem4 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem5 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDir.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.AllowCustomization = false;
            this.lc.Controls.Add(this.txtDir);
            this.lc.Controls.Add(this.btnFoundFolder);
            this.lc.Controls.Add(this.picEdit);
            this.lc.Controls.Add(this.gridM10);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 57);
            this.lc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lc.Name = "lc";
            this.lc.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2456, 278, 500, 600);
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(1087, 537);
            this.lc.TabIndex = 4;
            this.lc.Text = "layoutControl1";
            // 
            // txtDir
            // 
            this.txtDir.EnterMoveNextControl = true;
            this.txtDir.Location = new System.Drawing.Point(12, 12);
            this.txtDir.Name = "txtDir";
            this.txtDir.Size = new System.Drawing.Size(972, 24);
            this.txtDir.StyleController = this.lc;
            this.txtDir.TabIndex = 15;
            // 
            // btnFoundFolder
            // 
            this.btnFoundFolder.Location = new System.Drawing.Point(988, 12);
            this.btnFoundFolder.Name = "btnFoundFolder";
            this.btnFoundFolder.Size = new System.Drawing.Size(87, 27);
            this.btnFoundFolder.StyleController = this.lc;
            this.btnFoundFolder.TabIndex = 14;
            this.btnFoundFolder.Text = "폴더찾기";
            // 
            // picEdit
            // 
            this.picEdit.Location = new System.Drawing.Point(542, 43);
            this.picEdit.Name = "picEdit";
            this.picEdit.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.picEdit.Size = new System.Drawing.Size(533, 482);
            this.picEdit.StyleController = this.lc;
            this.picEdit.TabIndex = 12;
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
            this.gridM10.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridM10.Landscape = false;
            this.gridM10.LayoutFileName = "";
            this.gridM10.Location = new System.Drawing.Point(12, 43);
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
            this.gridM10.Size = new System.Drawing.Size(526, 482);
            this.gridM10.TabIndex = 11;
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
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem4,
            this.layoutControlItem5});
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(1087, 537);
            this.lcGroupBase.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.gridM10;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 31);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(530, 486);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.picEdit;
            this.layoutControlItem2.Location = new System.Drawing.Point(530, 31);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(537, 486);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem4
            // 
            this.layoutControlItem4.Control = this.btnFoundFolder;
            this.layoutControlItem4.Location = new System.Drawing.Point(976, 0);
            this.layoutControlItem4.Name = "layoutControlItem4";
            this.layoutControlItem4.Size = new System.Drawing.Size(91, 31);
            this.layoutControlItem4.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem4.TextVisible = false;
            // 
            // layoutControlItem5
            // 
            this.layoutControlItem5.Control = this.txtDir;
            this.layoutControlItem5.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem5.Name = "layoutControlItem5";
            this.layoutControlItem5.Size = new System.Drawing.Size(976, 31);
            this.layoutControlItem5.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem5.TextVisible = false;
            // 
            // PatternProcessing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1087, 625);
            this.Controls.Add(this.lc);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "PatternProcessing";
            this.Text = "구성원등록";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtDir.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private Controls.LayoutControlEx lc;
        private GridControls.GridEx gridM10;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.PictureEdit picEdit;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private Controls.ButtonEx btnFoundFolder;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem4;
        private Controls.TextEditEx txtDir;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem5;
    }
}