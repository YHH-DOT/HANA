namespace GMINMES.View.PM
{
    partial class SbGrid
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SbGrid));
            this.grdList = new GMINMES.View.GridControls.GridEx();
            this.layoutControlEx1 = new GMINMES.View.Controls.LayoutControlEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).BeginInit();
            this.layoutControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // grdList
            // 
            this.grdList.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.grdList.Appearance.Font = new System.Drawing.Font("Tahoma", 30F);
            this.grdList.Appearance.Options.UseBackColor = true;
            this.grdList.Appearance.Options.UseFont = true;
            this.grdList.BlockSize = 10;
            this.grdList.ColumnAutoWidth = true;
            this.grdList.CurrentRecords = 0;
            this.grdList.DataSource = null;
            this.grdList.Editable = true;
            this.grdList.EnableAppearanceEvenRow = false;
            this.grdList.EnableAppearanceFocusedCell = true;
            this.grdList.EnableAppearanceFocusedRow = true;
            this.grdList.EnableAppearanceOddRow = false;
            this.grdList.FocusedColumn = null;
            this.grdList.FocusedRowHandle = -2147483648;
            this.grdList.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
            this.grdList.Landscape = false;
            this.grdList.LayoutFileName = "";
            this.grdList.Location = new System.Drawing.Point(12, 12);
            this.grdList.Margin = new System.Windows.Forms.Padding(9, 10, 9, 10);
            this.grdList.MultiSelect = false;
            this.grdList.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.grdList.Name = "grdList";
            this.grdList.OperCompress = true;
            this.grdList.PageFooterCenter = "";
            this.grdList.PageFooterLeft = "";
            this.grdList.PageFooterRight = "";
            this.grdList.PageHeaderCenter = "";
            this.grdList.PageHeaderLeft = "";
            this.grdList.PageHeaderRight = "";
            this.grdList.PageNo = 1;
            this.grdList.PrintFooter = "";
            this.grdList.PrintHeader = "";
            this.grdList.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.grdList.ReadOnly = false;
            this.grdList.ShowColumnHeaders = true;
            this.grdList.ShowDetailButtons = true;
            this.grdList.ShowFooter = false;
            this.grdList.ShowGroupPanel = true;
            this.grdList.ShowPaging = false;
            this.grdList.Size = new System.Drawing.Size(1220, 230);
            this.grdList.TabIndex = 37;
            this.grdList.ToolTipController = null;
            this.grdList.TotalPages = 0;
            this.grdList.TotalRecords = 0;
            this.grdList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // layoutControlEx1
            // 
            this.layoutControlEx1.AllowCustomization = false;
            this.layoutControlEx1.Controls.Add(this.grdList);
            this.layoutControlEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlEx1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlEx1.Name = "layoutControlEx1";
            this.layoutControlEx1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(2799, 378, 511, 350);
            this.layoutControlEx1.Root = this.layoutControlGroup1;
            this.layoutControlEx1.Size = new System.Drawing.Size(1244, 254);
            this.layoutControlEx1.TabIndex = 39;
            this.layoutControlEx1.Text = "layoutControlEx1";
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1244, 254);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.grdList;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1224, 234);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // SbGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControlEx1);
            this.Name = "SbGrid";
            this.Size = new System.Drawing.Size(1244, 254);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).EndInit();
            this.layoutControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public GridControls.GridEx grdList;
        private Controls.LayoutControlEx layoutControlEx1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
    }
}
