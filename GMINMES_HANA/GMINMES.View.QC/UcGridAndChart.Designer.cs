namespace GMINMES.View.QC
{
    partial class UcGridAndChart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcGridAndChart));
            DevExpress.XtraCharts.XYDiagram xyDiagram1 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.LineSeriesView lineSeriesView1 = new DevExpress.XtraCharts.LineSeriesView();
            this.grdList = new GMINMES.View.GridControls.GridEx();
            this.chtData = new DevExpress.XtraCharts.ChartControl();
            this.layoutControlEx1 = new GMINMES.View.Controls.LayoutControlEx();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.chtData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).BeginInit();
            this.layoutControlEx1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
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
            this.grdList.Margin = new System.Windows.Forms.Padding(10, 12, 10, 12);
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
           // this.grdList.ReportParam = null;
            this.grdList.ShowColumnHeaders = true;
            this.grdList.ShowDetailButtons = true;
            this.grdList.ShowFooter = false;
            this.grdList.ShowGroupPanel = true;
            this.grdList.ShowPaging = false;
            this.grdList.Size = new System.Drawing.Size(1398, 130);
            this.grdList.TabIndex = 37;
            this.grdList.ToolTipController = null;
            this.grdList.TotalPages = 0;
            this.grdList.TotalRecords = 0;
            this.grdList.ViewRegistered = null;
            this.grdList.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // chtData
            // 
            xyDiagram1.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisY.VisibleInPanesSerializable = "-1";
            this.chtData.Diagram = xyDiagram1;
            this.chtData.Legend.Name = "Default Legend";
            this.chtData.Location = new System.Drawing.Point(12, 146);
            this.chtData.LookAndFeel.SkinName = "Visual Studio 2013 Dark";
            this.chtData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chtData.Name = "chtData";
            this.chtData.PaletteName = "Paper";
            series1.Name = "Series 1";
            series1.View = lineSeriesView1;
            this.chtData.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series1};
            this.chtData.Size = new System.Drawing.Size(1398, 160);
            this.chtData.TabIndex = 38;
            // 
            // layoutControlEx1
            // 
            this.layoutControlEx1.AllowCustomization = false;
            this.layoutControlEx1.Controls.Add(this.chtData);
            this.layoutControlEx1.Controls.Add(this.grdList);
            this.layoutControlEx1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControlEx1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlEx1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.layoutControlEx1.Name = "layoutControlEx1";
            this.layoutControlEx1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(3995, 281, 500, 600);
            this.layoutControlEx1.Root = this.layoutControlGroup1;
            this.layoutControlEx1.Size = new System.Drawing.Size(1422, 318);
            this.layoutControlEx1.TabIndex = 39;
            this.layoutControlEx1.Text = "layoutControlEx1";
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2});
            this.layoutControlGroup1.Name = "Root";
            this.layoutControlGroup1.Size = new System.Drawing.Size(1422, 318);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.grdList;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1402, 134);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.chtData;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 134);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(1402, 164);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // UcGridAndChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.layoutControlEx1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UcGridAndChart";
            this.Size = new System.Drawing.Size(1422, 318);
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chtData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlEx1)).EndInit();
            this.layoutControlEx1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public GridControls.GridEx grdList;
        public DevExpress.XtraCharts.ChartControl chtData;
        private Controls.LayoutControlEx layoutControlEx1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
    }
}
