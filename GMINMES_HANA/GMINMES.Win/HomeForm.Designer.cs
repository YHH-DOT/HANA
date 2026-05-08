namespace GMINMES.Win
{
    partial class HomeForm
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
            DevExpress.XtraCharts.SimpleDiagram simpleDiagram1 = new DevExpress.XtraCharts.SimpleDiagram();
            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.DoughnutSeriesLabel doughnutSeriesLabel1 = new DevExpress.XtraCharts.DoughnutSeriesLabel();
            DevExpress.XtraCharts.PiePointOptions piePointOptions1 = new DevExpress.XtraCharts.PiePointOptions();
            DevExpress.XtraCharts.DoughnutSeriesView doughnutSeriesView1 = new DevExpress.XtraCharts.DoughnutSeriesView();
            DevExpress.XtraCharts.DoughnutSeriesLabel doughnutSeriesLabel2 = new DevExpress.XtraCharts.DoughnutSeriesLabel();
            DevExpress.XtraCharts.PiePointOptions piePointOptions2 = new DevExpress.XtraCharts.PiePointOptions();
            DevExpress.XtraCharts.DoughnutSeriesView doughnutSeriesView2 = new DevExpress.XtraCharts.DoughnutSeriesView();
            DevExpress.XtraCharts.XYDiagram xyDiagram1 = new DevExpress.XtraCharts.XYDiagram();
            DevExpress.XtraCharts.Series series2 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.Series series3 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.Series series4 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.LineSeriesView lineSeriesView1 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.Series series5 = new DevExpress.XtraCharts.Series();
            DevExpress.XtraCharts.LineSeriesView lineSeriesView2 = new DevExpress.XtraCharts.LineSeriesView();
            DevExpress.XtraCharts.LineSeriesView lineSeriesView3 = new DevExpress.XtraCharts.LineSeriesView();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            this.lc = new DevExpress.XtraLayout.LayoutControl();
            this.chartState = new DevExpress.XtraCharts.ChartControl();
            this.chartMonthly = new DevExpress.XtraCharts.ChartControl();
            this.gridNotice = new GMINMES.View.GridControls.GridEx();
            this.lcGroupBase = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcGroupChart = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemChartDonut = new DevExpress.XtraLayout.LayoutControlItem();
            this.lcGroupNotice = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemNotice = new DevExpress.XtraLayout.LayoutControlItem();
            this.splitterItem1 = new DevExpress.XtraLayout.SplitterItem();
            this.splitterItem2 = new DevExpress.XtraLayout.SplitterItem();
            this.lcGroupMonthly = new DevExpress.XtraLayout.LayoutControlGroup();
            this.lcItemSalesChart = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.lc)).BeginInit();
            this.lc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartState)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(simpleDiagram1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupChart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemChartDonut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupNotice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemNotice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMonthly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSalesChart)).BeginInit();
            this.SuspendLayout();
            // 
            // lc
            // 
            this.lc.Controls.Add(this.chartState);
            this.lc.Controls.Add(this.chartMonthly);
            this.lc.Controls.Add(this.gridNotice);
            this.lc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lc.Location = new System.Drawing.Point(0, 31);
            this.lc.Name = "lc";
            this.lc.Root = this.lcGroupBase;
            this.lc.Size = new System.Drawing.Size(973, 502);
            this.lc.TabIndex = 0;
            this.lc.Text = "layoutControl1";
            // 
            // chartState
            // 
            simpleDiagram1.EqualPieSize = false;
            this.chartState.Diagram = simpleDiagram1;
            this.chartState.Location = new System.Drawing.Point(17, 37);
            this.chartState.Name = "chartState";
            piePointOptions1.ValueNumericOptions.Format = DevExpress.XtraCharts.NumericFormat.Percent;
            //doughnutSeriesLabel1.PointOptions = piePointOptions1;
            series1.Label = doughnutSeriesLabel1;
            series1.Name = "Series 1";
            doughnutSeriesView1.RuntimeExploding = false;
            series1.View = doughnutSeriesView1;
            this.chartState.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series1};
            piePointOptions2.ValueNumericOptions.Format = DevExpress.XtraCharts.NumericFormat.General;
            //doughnutSeriesLabel2.PointOptions = piePointOptions2;
            this.chartState.SeriesTemplate.Label = doughnutSeriesLabel2;
            doughnutSeriesView2.RuntimeExploding = false;
            this.chartState.SeriesTemplate.View = doughnutSeriesView2;
            this.chartState.Size = new System.Drawing.Size(460, 182);
            this.chartState.TabIndex = 6;
            // 
            // chartMonthly
            // 
            xyDiagram1.AxisX.VisibleInPanesSerializable = "-1";
            xyDiagram1.AxisY.VisibleInPanesSerializable = "-1";
            this.chartMonthly.Diagram = xyDiagram1;
            this.chartMonthly.Location = new System.Drawing.Point(24, 265);
            this.chartMonthly.Name = "chartMonthly";
            series2.LegendText = "개발지연 ";
            series2.Name = "seriesDevDelay";
            series3.LegendText = "완료지연 ";
            series3.Name = "seriesEndDelay";
            series4.LegendText = "개발지연율";
            series4.Name = "seriesDevDelayRate";
            series4.View = lineSeriesView1;
            series5.LegendText = "완료지연율";
            series5.Name = "seriesEndDelayRate";
            series5.View = lineSeriesView2;
            this.chartMonthly.SeriesSerializable = new DevExpress.XtraCharts.Series[] {
        series2,
        series3,
        series4,
        series5};
            this.chartMonthly.SeriesTemplate.View = lineSeriesView3;
            this.chartMonthly.Size = new System.Drawing.Size(925, 213);
            this.chartMonthly.TabIndex = 5;
            // 
            // gridNotice
            // 
            this.gridNotice.BlockSize = 10;
            this.gridNotice.ColumnAutoWidth = false;
            this.gridNotice.CurrentRecords = 0;
            this.gridNotice.DataSource = null;
            this.gridNotice.Editable = false;
            this.gridNotice.EnableAppearanceEvenRow = true;
            this.gridNotice.EnableAppearanceFocusedCell = false;
            this.gridNotice.EnableAppearanceFocusedRow = true;
            this.gridNotice.EnableAppearanceOddRow = true;
            this.gridNotice.FocusedColumn = null;
            this.gridNotice.FocusedRowHandle = -2147483648;
            this.gridNotice.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFullFocus;
            this.gridNotice.Landscape = false;
            this.gridNotice.LayoutFileName = "";
            this.gridNotice.Location = new System.Drawing.Point(496, 37);
            this.gridNotice.MultiSelect = true;
            this.gridNotice.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.RowSelect;
            this.gridNotice.Name = "gridNotice";
            this.gridNotice.OperCompress = true;
            this.gridNotice.PageFooterCenter = "";
            this.gridNotice.PageFooterLeft = "";
            this.gridNotice.PageFooterRight = "";
            this.gridNotice.PageHeaderCenter = "";
            this.gridNotice.PageHeaderLeft = "";
            this.gridNotice.PageHeaderRight = "";
            this.gridNotice.PageNo = 1;
            this.gridNotice.PrintFooter = "";
            this.gridNotice.PrintHeader = "";
            this.gridNotice.PrintMargins = new System.Drawing.Printing.Margins(100, 100, 100, 100);
            this.gridNotice.ReadOnly = true;
            this.gridNotice.ShowColumnHeaders = true;
            this.gridNotice.ShowDetailButtons = false;
            this.gridNotice.ShowFooter = false;
            this.gridNotice.ShowGroupPanel = false;
            this.gridNotice.ShowPaging = false;
            this.gridNotice.Size = new System.Drawing.Size(460, 182);
            this.gridNotice.TabIndex = 4;
            this.gridNotice.ToolTipController = null;
            this.gridNotice.TotalPages = 0;
            this.gridNotice.TotalRecords = 0;
            this.gridNotice.ViewType = GMINMES.View.GridControls.GridEx.GridViewType.GridView;
            // 
            // lcGroupBase
            // 
            this.lcGroupBase.CustomizationFormText = "GroupBase";
            this.lcGroupBase.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.lcGroupBase.GroupBordersVisible = false;
            this.lcGroupBase.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcGroupChart,
            this.lcGroupNotice,
            this.splitterItem1,
            this.splitterItem2,
            this.lcGroupMonthly});
            this.lcGroupBase.Location = new System.Drawing.Point(0, 0);
            this.lcGroupBase.Name = "Root";
            this.lcGroupBase.Size = new System.Drawing.Size(973, 502);
            this.lcGroupBase.Text = "GroupBase";
            this.lcGroupBase.TextVisible = false;
            // 
            // lcGroupChart
            // 
            this.lcGroupChart.CustomizationFormText = "GroupChart";
            this.lcGroupChart.ExpandButtonVisible = true;
            this.lcGroupChart.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemChartDonut});
            this.lcGroupChart.Location = new System.Drawing.Point(0, 0);
            this.lcGroupChart.Name = "lcGroupChart";
            this.lcGroupChart.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcGroupChart.Size = new System.Drawing.Size(474, 216);
            this.lcGroupChart.Text = "전체 개발진척통계";
            // 
            // lcItemChartDonut
            // 
            this.lcItemChartDonut.Control = this.chartState;
            this.lcItemChartDonut.CustomizationFormText = "lcItemChartDonut";
            this.lcItemChartDonut.Location = new System.Drawing.Point(0, 0);
            this.lcItemChartDonut.Name = "lcItemChartDonut";
            this.lcItemChartDonut.Size = new System.Drawing.Size(464, 186);
            this.lcItemChartDonut.Text = "lcItemChartDonut";
            this.lcItemChartDonut.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemChartDonut.TextToControlDistance = 0;
            this.lcItemChartDonut.TextVisible = false;
            // 
            // lcGroupNotice
            // 
            this.lcGroupNotice.CustomizationFormText = "Notice";
            this.lcGroupNotice.ExpandButtonVisible = true;
            this.lcGroupNotice.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemNotice});
            this.lcGroupNotice.Location = new System.Drawing.Point(479, 0);
            this.lcGroupNotice.Name = "lcGroupNotice";
            this.lcGroupNotice.Padding = new DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2);
            this.lcGroupNotice.Size = new System.Drawing.Size(474, 216);
            this.lcGroupNotice.Text = "공지사항";
            // 
            // lcItemNotice
            // 
            this.lcItemNotice.Control = this.gridNotice;
            this.lcItemNotice.CustomizationFormText = "lcItemNotice";
            this.lcItemNotice.Location = new System.Drawing.Point(0, 0);
            this.lcItemNotice.Name = "lcItemNotice";
            this.lcItemNotice.Size = new System.Drawing.Size(464, 186);
            this.lcItemNotice.Text = "lcItemNotice";
            this.lcItemNotice.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemNotice.TextToControlDistance = 0;
            this.lcItemNotice.TextVisible = false;
            // 
            // splitterItem1
            // 
            this.splitterItem1.AllowHotTrack = true;
            this.splitterItem1.CustomizationFormText = "splitterItem1";
            this.splitterItem1.Location = new System.Drawing.Point(474, 0);
            this.splitterItem1.Name = "splitterItem1";
            this.splitterItem1.Size = new System.Drawing.Size(5, 216);
            // 
            // splitterItem2
            // 
            this.splitterItem2.AllowHotTrack = true;
            this.splitterItem2.CustomizationFormText = "splitterItem2";
            this.splitterItem2.Location = new System.Drawing.Point(0, 216);
            this.splitterItem2.Name = "splitterItem2";
            this.splitterItem2.Size = new System.Drawing.Size(953, 5);
            // 
            // lcGroupMonthly
            // 
            this.lcGroupMonthly.CustomizationFormText = "매출추이";
            this.lcGroupMonthly.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.lcItemSalesChart});
            this.lcGroupMonthly.Location = new System.Drawing.Point(0, 221);
            this.lcGroupMonthly.Name = "lcGroupMonthly";
            this.lcGroupMonthly.Size = new System.Drawing.Size(953, 261);
            this.lcGroupMonthly.Text = "월별 개발현황";
            // 
            // lcItemSalesChart
            // 
            this.lcItemSalesChart.Control = this.chartMonthly;
            this.lcItemSalesChart.CustomizationFormText = "lcItemSalesChart";
            this.lcItemSalesChart.Location = new System.Drawing.Point(0, 0);
            this.lcItemSalesChart.Name = "lcItemSalesChart";
            this.lcItemSalesChart.Size = new System.Drawing.Size(929, 217);
            this.lcItemSalesChart.Text = "lcItemSalesChart";
            this.lcItemSalesChart.TextSize = new System.Drawing.Size(0, 0);
            this.lcItemSalesChart.TextToControlDistance = 0;
            this.lcItemSalesChart.TextVisible = false;
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(973, 558);
            this.Controls.Add(this.lc);
            this.Name = "HomeForm";
            this.Text = "HomeForm";
            this.Controls.SetChildIndex(this.lc, 0);
            ((System.ComponentModel.ISupportInitialize)(this.lc)).EndInit();
            this.lc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(simpleDiagram1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(doughnutSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartState)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(xyDiagram1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(series5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(lineSeriesView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMonthly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupBase)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupChart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemChartDonut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupNotice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemNotice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitterItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcGroupMonthly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lcItemSalesChart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl lc;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupBase;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupChart;
        private DevExpress.XtraLayout.LayoutControlGroup lcGroupNotice;
        private View.GridControls.GridEx gridNotice;
        private DevExpress.XtraLayout.LayoutControlItem lcItemNotice;
        private DevExpress.XtraLayout.SplitterItem splitterItem1;
		private DevExpress.XtraLayout.SplitterItem splitterItem2;
		private DevExpress.XtraLayout.LayoutControlGroup lcGroupMonthly;
        private DevExpress.XtraCharts.ChartControl chartMonthly;
		private DevExpress.XtraLayout.LayoutControlItem lcItemSalesChart;
		private DevExpress.XtraCharts.ChartControl chartState;
		private DevExpress.XtraLayout.LayoutControlItem lcItemChartDonut;


    }
}