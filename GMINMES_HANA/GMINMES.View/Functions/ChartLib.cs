using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

using DevExpress.XtraCharts;

namespace GMINMES.View
{
	public static class ChartLib
	{
		public static void Init(this ChartControl chart, ChartSeries[] series)
		{
			chart.Series.Clear();
			if (series != null & series.Length > 0)
			{
				
			}
		}
		public static void Binding(this ChartControl chart, DataTable dt)
		{
		}
	}
	public class ChartSeries
	{
		public string Name { get; set; }
		public string FieldName { get; set; }
		public Type DataType { get; set; }
		public ViewType ViewType { get; set; }
		public bool IsSecondary { get; set; }
	}
}
