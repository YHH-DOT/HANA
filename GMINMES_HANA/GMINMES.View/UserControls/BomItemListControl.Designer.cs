namespace GMINMES.View.UserControls
{
    partial class BomItemListControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BomItemListControl));
            this.gridItem = new GMINMES.View.GridControls.GridEx();
            this.SuspendLayout();
            // 
            // gridItem
            // 
            this.gridItem.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.gridItem.Appearance.Options.UseBackColor = true;
            this.gridItem.AutoSize = true;
            this.gridItem.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.gridItem.BlockSize = 10;
            this.gridItem.ColumnAutoWidth = false;
            this.gridItem.CurrentRecords = 0;
            this.gridItem.DataSource = null;
            this.gridItem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridItem.Editable = false;
            this.gridItem.EnableAppearanceEvenRow = true;
            this.gridItem.EnableAppearanceFocusedCell = false;
            this.gridItem.EnableAppearanceFocusedRow = true;
            this.gridItem.EnableAppearanceOddRow = true;
            this.gridItem.FocusedColumn = null;
            this.gridItem.FocusedRowHandle = -2147483648;
            this.gridItem.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.CellFocus;
            this.gridItem.Landscape = false;
            this.gridItem.LayoutFileName = "";
            this.gridItem.Location = new System.Drawing.Point(0, 0);
            this.gridItem.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.gridItem.MultiSelect = true;
            this.gridItem.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridItem.Name = "gridItem";
            this.gridItem.OperCompress = true;
            this.gridItem.PageFooterCenter = "";
            this.gridItem.PageFooterLeft = "";
            this.gridItem.PageFooterRight = "";
            this.gridItem.PageHeaderCenter = "";
            this.gridItem.PageHeaderLeft = "";
            this.gridItem.PageHeaderRight = "";
            this.gridItem.PageNo = 1;
            this.gridItem.PrintFooter = "";
            this.gridItem.PrintHeader = "";
            this.gridItem.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridItem.ReadOnly = true;
            this.gridItem.ReportParam = null;
            this.gridItem.ShowColumnHeaders = true;
            this.gridItem.ShowDetailButtons = false;
            this.gridItem.ShowFooter = false;
            this.gridItem.ShowGroupPanel = false;
            this.gridItem.ShowPaging = false;
            this.gridItem.Size = new System.Drawing.Size(351, 604);
            this.gridItem.TabIndex = 9;
            this.gridItem.ToolTipController = null;
            this.gridItem.TotalPages = 0;
            this.gridItem.TotalRecords = 0;
            this.gridItem.ViewRegistered = null;
            this.gridItem.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // BomItemListControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.Controls.Add(this.gridItem);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "BomItemListControl";
            this.Size = new System.Drawing.Size(351, 604);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private GridControls.GridEx gridItem;
    }
}
