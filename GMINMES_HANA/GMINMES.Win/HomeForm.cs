#region DocumentHeader
#endregion

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using DevExpress.XtraCharts;
using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Helper;

namespace GMINMES.Win
{
    public partial class HomeForm : BaseForm
    {
        public HomeForm()
        {
            InitializeComponent();
        }

		protected override void InitButtons()
		{
			SetToolbarButtons(new View.Models.ToolbarButtons()
			{
				New = false,
				Save = false,
				SaveAndClose = false,
				SaveAndNew = false,
				Cancel = false,
				Delete = false,
				Confirm = false,
				Previous = false,
				Next = false,
				Download = false,
				Export = false,
				Preview = false,
				Print = false
			});
		}

        protected override void InitControls()
        {
			InitMonthlyChart();
        }

        protected override void InitGrid()
        {
            //공지사항
            gridNotice.AddColumn("NOTICE_NO");
            gridNotice.AddColumn("TITLE");
            gridNotice.AddColumn("UPD_DTM");
            gridNotice.AddColumn("UPD_USER_NM");
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            DataLoad(null);
        }

        protected override void DataLoad(object param)
        {
			try
			{
				SetStateChart();
				SetMonthlyChart();
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
        }

		//파이차트 데이터를 서버에서 받아온다.
		private void SetStateChart()
		{
			DataRequest req = null;
			DataResult res = null;
			try
			{
				req = new DataRequest();
				req.ServiceId = "ITProjectStatBLL";
				req.ProcId = "GetPieChartList";
				req.SqlId = "Select";
				req.SetParam("PROJECT_PID", 14010001);

				res = (new ITHttpClient()).Execute(req);
				if (!res.IsError)
				{
					if (res.GetData(0) != null)
					{
						DrawStateChart(res.GetData(0));
					}
				}
				else
				{
					MsgBox.ErrorShow(res.Message, res.ErrorObject);
				}
			}
			catch (Exception ex)
			{
				MsgBox.ErrorShow(ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
				if (res != null) { res.Dispose(); res = null; }
			}
		}

		private void DrawStateChart(DataTable dt)
		{
			try
			{
				chartState.Series.Clear();
				
				if (dt != null && dt.Rows.Count > 0)
				{
					Series series = new Series("개발상태별 집계", ViewType.Pie);

					foreach (DataRow dr in dt.Rows)
					{
						series.Points.Add(new SeriesPoint(dr["STATE_NM"].ToString(), Convert.ToInt32(dr["VALUE"])));
					}

					chartState.Series.Add(series);

					//series.Label.PointOptions.PointView = PointView.ArgumentAndValues;
					//series.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Percent;
					//series.Label.PointOptions.ValueNumericOptions.Precision = 0;

					((PieSeriesLabel)series.Label).ResolveOverlappingMode = ResolveOverlappingMode.Default;
					((PieSeriesLabel)series.Label).ResolveOverlappingMinIndent = 5;

					//((DoughnutSeriesView)series.View).Titles.Add(new SeriesTitle());
					//((DoughnutSeriesView)series.View).Titles[0].Text = series.Name;

					//((DoughnutSeriesView)series.View).ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Value_1, DataFilterCondition.GreaterThanOrEqual, 9));
					//((DoughnutSeriesView)series.View).ExplodedPointsFilters.Add(new SeriesPointFilter(SeriesPointKey.Argument, DataFilterCondition.NotEqual, "Other"));
					//((DoughnutSeriesView)series.View).ExplodeMode = PieExplodeMode.UseFilters;
					//((DoughnutSeriesView)series.View).ExplodedDistancePercentage = 30;
					//((DoughnutSeriesView)series.View).RuntimeExploding = true;
					//((DoughnutSeriesView)series.View).HeightToWidthRatio = 0.75;
					
					//chartState.Legend.Visible = false;
					
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		//바차트와 라인차트를 활용해서 개발진척 지연율을 보여준다.
		private void SetMonthlyChart()
		{
			DataRequest req = null;
			DataResult res = null;
			try
			{
				req = new DataRequest();
				req.ServiceId = "ITProjectStatBLL";
				req.ProcId = "GetMonthlyChartData";
				req.SqlId = "Select";
				req.SetParam("ROOT_PROJECT_ID", 14010001);

				res = (new ITHttpClient()).Execute(req);
				if (!res.IsError)
				{
					if (res.GetData(0) != null)
					{
						chartMonthly.DataSource = res.GetData(0);
					}
				}
				else
				{
					MsgBox.ErrorShow(res.Message, res.ErrorObject);
				}
			}
			catch (Exception ex)
			{
				MsgBox.ErrorShow(ex);
			}
			finally
			{
				if (req != null) { req.Dispose(); req = null; }
				if (res != null) { res.Dispose(); res = null; }
			}
		}
		
		private void InitMonthlyChart()
		{
			try
			{
				chartMonthly.Series.Clear();

				chartMonthly.Series.Add(GetSeries("A", "전체건수", ViewType.Bar));
				chartMonthly.Series.Add(GetSeries("B", "개발대기", ViewType.Bar));
				chartMonthly.Series.Add(GetSeries("C", "개발진행", ViewType.Bar));
				chartMonthly.Series.Add(GetSeries("D", "개발완료", ViewType.Bar));
				chartMonthly.Series.Add(GetSeries("E", "수정보완", ViewType.Bar));
				chartMonthly.Series.Add(GetSeries("F", "최종완료", ViewType.Bar));


				//chartMonthly.Series.Add(GetSeries("G", "개발지연건수", ViewType.Bar));
				//chartMonthly.Series.Add(GetSeries("H", "완료지연건수", ViewType.Bar));

				//chartMonthly.Series.Add(GetSeries("I", "개발지연일수", ViewType.Line));
				//chartMonthly.Series.Add(GetSeries("J", "완료지연일수", ViewType.Line));

				//chartMonthly.Series.Add(GetSeries("K", "개발지연율", ViewType.Line));
				//chartMonthly.Series.Add(GetSeries("L", "완료지연율", ViewType.Line));

				//XYDiagram diagramDelayCnt = chartMonthly.Diagram as XYDiagram;
				//XYDiagramPane delayPane = new XYDiagramPane("지연건수");
				//diagramDelayCnt.Panes.Add(delayPane);
				//((XYDiagramSeriesViewBase)chartMonthly.Series[6].View).Pane = delayPane;
				//((XYDiagramSeriesViewBase)chartMonthly.Series[7].View).Pane = delayPane;
				//((XYDiagramSeriesViewBase)chartMonthly.Series[10].View).Pane = delayPane;
				//((XYDiagramSeriesViewBase)chartMonthly.Series[11].View).Pane = delayPane;

				//XYDiagram diagramDelayDays = chartMonthly.Diagram as XYDiagram;
				//XYDiagramPane delayDaysPane = new XYDiagramPane("지연일수");
				//diagramDelayDays.Panes.Add(delayDaysPane);
				//((XYDiagramSeriesViewBase)chartMonthly.Series[8].View).Pane = delayDaysPane;
				//((XYDiagramSeriesViewBase)chartMonthly.Series[9].View).Pane = delayDaysPane;
				
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		private Series GetSeries(string key, string caption, ViewType view)
		{
			Series series = new Series(caption, view) 
			{ 
				LegendText = caption, 
				ArgumentDataMember = "MONTH_ID" 
			};
			series.ValueDataMembers[0] = "VALUE";
			series.DataFilters.Add(new DataFilter("SERIES_ID", "System.String", DataFilterCondition.Equal, key));

			return series;
		}
    }
}