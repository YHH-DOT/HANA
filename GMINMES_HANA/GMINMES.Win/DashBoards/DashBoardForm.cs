#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : ACDpstCB2ListForm
// Description  : 사이버브랜치입금내역
// Created		: 2014.05.20
// Author		: 강상규
//
///////////////////////////////////////////////////////////////////////////////
#endregion

#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;
using System.Reflection;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraCharts;
using DevExpress.XtraLayout;

using GMINMES.View.Interfaces;
using GMINMES.View.Models;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.Win.Utils;
using GMINMES.Win.Utils.Enums;
using GMINMES.Util.Handler;
using GMINMES.View.Handler;
using GMINMES.Models;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View.Controls;
using GMINMES.View.UserControls;
using GMINMES.View.GridControls;
using GMINMES.Util.Resources;
using GMINMES.Util;
using GMINMES.View.Upload;
using GMINMES.View.Bases;
using System.IO;
using GMINMES.View;
using System.Diagnostics;

#endregion

namespace GMINMES.Win
{
    public partial class DashBoardForm : BaseForm
    {
        public DashBoardForm()
        {
            InitializeComponent();

			btnSetting.Click += btnSetting_Click;

			lcGroupChart01.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart02.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart03.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart04.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart05.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart06.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart07.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart08.DoubleClick += lcGroupChart_DoubleClick;
			lcGroupChart11.DoubleClick += lcGroupChart_DoubleClick;

			timer1.Tick += timer1_Tick;
			btnAttachDownload.Click += btnAttachDownload_Click;
			
        }

		void btnAttachDownload_Click(object sender, EventArgs e)
		{
			ShowMsgBox("준비중입니다...");
		}

		void timer1_Tick(object sender, EventArgs e)
		{
			timer1.Enabled = false;

			DataLoad(null);
		}

		void lcGroupChart_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				LayoutControlGroup lcGroup = sender as LayoutControlGroup;
				if (lcGroup.Name.Contains("01"))
				{
					((IMainForm)this.MdiParent).OpenForm(10308, null);
				}
				else if (lcGroup.Name.Contains("02"))
				{
					((IMainForm)this.MdiParent).OpenForm(10309, null);
				}
				else if (lcGroup.Name.Contains("03"))
				{
					((IMainForm)this.MdiParent).OpenForm(10310, null);
				}
				else if (lcGroup.Name.Contains("04"))
				{
					((IMainForm)this.MdiParent).OpenForm(10311, null);
				}
				else if (lcGroup.Name.Contains("05"))
				{
					((IMainForm)this.MdiParent).OpenForm(10312, null);
				}
				else if (lcGroup.Name.Contains("06"))
				{
					((IMainForm)this.MdiParent).OpenForm(10313, null);
				}
				else if (lcGroup.Name.Contains("07"))
				{
					((IMainForm)this.MdiParent).OpenForm(10314, null);
				}
				else if (lcGroup.Name.Contains("08"))
				{
					((IMainForm)this.MdiParent).OpenForm(10315, null);
				}
				else if (lcGroup.Name.Contains("09"))
				{
					((IMainForm)this.MdiParent).OpenForm(10316, null);
				}
				else if (lcGroup.Name.Contains("10"))
				{
					((IMainForm)this.MdiParent).OpenForm(10317, null);
				}
				else if (lcGroup.Name.Contains("11"))
				{
					((IMainForm)this.MdiParent).OpenForm(10318, null);
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		void btnSetting_Click(object sender, EventArgs e)
		{
			try
			{
				using (DashBoardSettingForm form = new DashBoardSettingForm())
				{
					form.SetOpenFormSub(this, true, EditModeEnum.List, null);
					form.Text = "대쉬보드 설정";
					if (form.ShowDialog() == System.Windows.Forms.DialogResult.OK)
					{
						SetDashboard();
					}
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
      
        protected override void LoadForm(object sender, EventArgs e)
        {
            base.LoadForm(sender, e);

			timer1.Interval = 200;
			timer1.Enabled = true;
			timer1.Start();
        }
        protected override void InitButtons()
        {
			SetToolbarButtons(isRefresh: true);
        }
        protected override void InitControls()
        {
            SetDashboard();
			InitChart();
        }
        protected override void InitGrid()
        {
            //공지사항
            gridNotice.AddColumn("NOTICE_ID");
            gridNotice.AddColumn("SUBJECT");
            gridNotice.AddColumn("REG_DTM");
			//gridNotice.AddColumn("READ_YN");
			gridNotice.SetWidth("SUBJECT", 300);

			gridProg.Init();
			gridProg.MainView.OptionsView.ShowFooter = true;
			gridProg.AddColumn("DIVS_CD", false);
			gridProg.AddColumn("DIVS_NM", "본부");
			gridProg.AddColumn("SALES_PLAN", "사업계획", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Average, true);
			gridProg.AddColumn("SALES_RSLT", "현재실적", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Average, true);
			gridProg.AddColumn("SALES_DIFF", "초과달성", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Average, true);
			gridProg.AddColumn("SALES_RATE", "달성률(%)", HorzAlignment.Far, FormatType.Numeric, "n0", true, true, DevExpress.Data.SummaryItemType.Average, true);

			gridProg.BestFitColumns();
        }
        protected override void InitCombo()
        {
        }
        protected override void DataInit()
        {
        }
		

		protected override void DataLoad(object param)
        {
			ShowWait("대시보드를 생성하는 중입니다.. 잠시만..");
			SetMessage("대시보드 데이터를 가져오는 중입니다... 잠시만...");

			DataRequest req = null;
			DataResult res = null;
			try
			{
				req = new DataRequest();

				DataTable dtParams = (new DataParam()
				{
					{"REG_DWGP_CD", GlobalVar.CorpCd},
					{"REG_EMP_NO", GlobalVar.EmpNo}
				}).GetDictionaryToDataTable();

				dynamic sendValue = new ExpandoObject();
				sendValue.USP_SELECT_DASHBOARD_DATA = dtParams;
				req.ProcParam.sendValue = sendValue;

				res = ServerProcRequest(req);
				if (!res.IsError)
				{
					SetMessage("알림 및 공지사항 데이터를 가져오고 있습니다... 잠시만...");

					if (res.Data != null && res.GetData(0).Rows.Count > 0)
					{
						//lblOverdueCnt.Text = res.GetData(0).Rows[0]["OVERDUE_CNT"].ToString();
						//lblRentExtCnt.Text = res.GetData(0).Rows[0]["RENTEXP_CNT"].ToString();
						//lblInvLongAmt.Text = res.GetData(0).Rows[0]["INVLONG_AMT"].ToString();
						//lblEtcEntrCnt.Text = res.GetData(0).Rows[0]["ETCENTR_CNT"].ToString();
						//lblCustRegCnt.Text = res.GetData(0).Rows[0]["CUSTREG_CNT"].ToString();
						//lblBillExtCnt.Text = res.GetData(0).Rows[0]["BILLEXP_CNT"].ToString();
					}

					gridNotice.DataSource = res.GetData(1);
					gridNotice.BestFitColumns();

					gridProg.DataSource = res.GetData(2);
					gridProg.BestFitColumns();

					//파이그래프생성
					DrawChart01(res.GetData(2));
					DrawChart02(res.GetData(2));

					SetMessage("매출 및 이익분석(월별) 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart11(res.GetData(3));
					DrawChart12(res.GetData(4));

					SetMessage("매출 및 이익분석(부서별) 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart21(res.GetData(5));
					DrawChart22(res.GetData(6));

					SetMessage("매출 및 이익분석(분류별) 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart31(res.GetData(7));
					DrawChart32(res.GetData(8));

					SetMessage("매출 및 이익분석(유통별) 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart41(res.GetData(9));
					DrawChart42(res.GetData(10));

					SetMessage("재고자산분석(월별/부서별) 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart51(res.GetData(11));
					DrawChart52(res.GetData(12));

					SetMessage("재고자산분석(분류/유통별) 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart61(res.GetData(13));
					DrawChart62(res.GetData(14));

					SetMessage("매출채권분석(부서별) 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart71(res.GetData(15));
					DrawChart72(res.GetData(16));

					SetMessage("컴코 매출분석 및 업체현황 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart81(res.GetData(17));
					DrawChart82(res.GetData(18));
					DrawChart83(res.GetData(18));

					SetMessage("물류 OTD 현황분석 데이터를 가져오고 있습니다... 잠시만...");
					DrawChart91(res.GetData(19));
					DrawChart92(res.GetData(20));
					DrawChart93(res.GetData(21));
					DrawChart94(res.GetData(22));

					SetMessage("");
				}
				else
				{
					ShowErrBox(res.Message, res.ErrorObject);
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
			finally
			{
				if (res != null) { res.Dispose(); res = null; }
				if (req != null) { req.Dispose(); req = null; }
				CloseWait();
			}
        }

		private void InitChart()
		{
			try
			{
				InitChart01();
				InitChart02();

				InitChart11();
				InitChart12();

				InitChart21();
				InitChart22();

				InitChart31();
				InitChart32();

				InitChart41();
				InitChart42();

				InitChart51();
				InitChart52();

				InitChart61();
				InitChart62();

				InitChart71();
				InitChart72();

				InitChart81();
				InitChart82();
				InitChart83();

				InitChart91();
				InitChart92();
				InitChart93();
				InitChart94();
				
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		private void InitChart01()
		{
			try
			{
				chart01.Series.Clear();
				//Series series = new Series("매출비중(%)", ViewType.Pie);
				//chart01.Series.Add(series);
				//series.Label.PointOptions.PointView = PointView.ArgumentAndValues;
				//series.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Percent;
				//series.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//series.LegendPointOptions.PointView = PointView.ArgumentAndValues;
				//series.LegendPointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//series.LegendPointOptions.ValueNumericOptions.Precision = 0;
				//series.LegendPointOptions.Pattern = "{A}: {V}";

				//((PieSeriesLabel)series.Label).ResolveOverlappingMode = ResolveOverlappingMode.Default;
				//((PieSeriesLabel)series.Label).ResolveOverlappingMinIndent = 5;

				//chart01.Legend.Visible = false;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		private void DrawChart01(DataTable dt)
		{
			try
			{
				chart01.Series[0].Points.Clear();
				if (dt != null && dt.Rows.Count > 0)
				{
					foreach (DataRow dr in dt.Rows)
					{
						chart01.Series[0].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["SALES_RSLT"])));
					}
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		private void InitChart02()
		{
			try
			{
				chart02.Series.Clear();
				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart02.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart02.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;
				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.Label.PointOptions.PointView = PointView.Values;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.PointView = PointView.Values;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.PointView = PointView.Values;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;

				//chart02.Legend.Visible = true;

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		private void DrawChart02(DataTable dt)
		{
			try
			{
				for (int i = 0; i < chart02.Series.Count; i++)
					chart02.Series[i].Points.Clear();

				if (dt != null && dt.Rows.Count > 0)
				{					
					foreach (DataRow dr in dt.Rows)
					{
						chart02.Series[0].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["SALES_PLAN"])));
						chart02.Series[1].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["SALES_RSLT"])));
						chart02.Series[2].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["SALES_RATE"])));
					}
				}
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}

		private void InitChart11()
		{
			try
			{
				chart11.Series.Clear();
				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart11.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart11.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		private void DrawChart11(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart11.Series.Count; i++)
					chart11.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart11.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["SALES_PLAN"])));
						chart11.Series[1].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["SALES_RSLT"])));
						chart11.Series[2].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["SALES_RATE"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart12()
		{
			try
			{
				chart12.Series.Clear();
				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart12.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart12.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
		private void DrawChart12(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart12.Series.Count; i++)
					chart12.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart12.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["MARGIN_PLAN"])));
						chart12.Series[1].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["MARGIN_RSLT"])));
						chart12.Series[2].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["MARGIN_RATE"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart21()
		{
			try
			{
				chart21.Series.Clear();
				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart21.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart21.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart21(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart21.Series.Count; i++)
					chart21.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart21.Series[0].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["SALES_PLAN"])));
						chart21.Series[1].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["SALES_RSLT"])));
						chart21.Series[2].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["SALES_RATE"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart22()
		{
			try
			{
				chart22.Series.Clear();

				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart22.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart22.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart22(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart22.Series.Count; i++)
					chart22.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart22.Series[0].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["MARGIN_PLAN"])));
						chart22.Series[1].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["MARGIN_RSLT"])));
						chart22.Series[2].Points.Add(new SeriesPoint(dr["DIVS_NM"].ToString(), Convert.ToDecimal(dr["MARGIN_RATE"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart31()
		{
			try
			{
				chart31.Series.Clear();

				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart31.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart31.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart31(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart31.Series.Count; i++)
					chart31.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart31.Series[0].Points.Add(new SeriesPoint(dr["ANL_NM"].ToString(), Convert.ToDecimal(dr["SALES_PLAN"])));
						chart31.Series[1].Points.Add(new SeriesPoint(dr["ANL_NM"].ToString(), Convert.ToDecimal(dr["SALES_RSLT"])));
						chart31.Series[2].Points.Add(new SeriesPoint(dr["ANL_NM"].ToString(), Convert.ToDecimal(dr["SALES_RATE"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart32()
		{
			try
			{
				chart32.Series.Clear();

				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart32.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart32.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart32(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart32.Series.Count; i++)
					chart32.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart32.Series[0].Points.Add(new SeriesPoint(dr["ANL_NM"].ToString(), Convert.ToDecimal(dr["PROFIT_PLAN"])));
						chart32.Series[1].Points.Add(new SeriesPoint(dr["ANL_NM"].ToString(), Convert.ToDecimal(dr["PROFIT_RSLT"])));
						chart32.Series[2].Points.Add(new SeriesPoint(dr["ANL_NM"].ToString(), Convert.ToDecimal(dr["PROFIT_RATE"])));
                    }                    
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart41()
		{
			try
			{
				chart41.Series.Clear();

				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart41.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart41.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart41(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart41.Series.Count; i++)
					chart41.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart41.Series[0].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"].ToString(), Convert.ToDecimal(dr["SALES_PLAN"])));
						chart41.Series[1].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"].ToString(), Convert.ToDecimal(dr["SALES_RSLT"])));
						chart41.Series[2].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"].ToString(), Convert.ToDecimal(dr["SALES_RATE"])));
                    }                    
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart42()
		{
			try
			{
				chart42.Series.Clear();

				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart42.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart42.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart42(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart42.Series.Count; i++)
					chart42.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart42.Series[0].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"].ToString(), Convert.ToDecimal(dr["PROFIT_PLAN"])));
						chart42.Series[1].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"].ToString(), Convert.ToDecimal(dr["PROFIT_RSLT"])));
						chart42.Series[2].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"].ToString(), Convert.ToDecimal(dr["PROFIT_RATE"])));
                    }                    
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart51()
		{
			try
			{
				chart51.Series.Clear();

				//Series seriesPlan = new Series("총재고(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("장기재고(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("장기재고율(%)", ViewType.StackedLine);

				//chart51.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart51.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart51(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart51.Series.Count; i++)
					chart51.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    

                    foreach (DataRow dr in dt.Rows)
                    {
						chart51.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["INV_TSUM"])));
						chart51.Series[1].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["INV_LONG"])));
						chart51.Series[2].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["INV_RATE"])));
                    }                    
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart52()
		{
			try
			{
				chart52.Series.Clear();

				//Series seriesInvTsum = new Series("총재고(백만원)", ViewType.Bar);
				//Series seriesInvLong = new Series("장기재고(백만원)", ViewType.Bar);
				//Series seriesInvRate = new Series("장기재고율(%)", ViewType.StackedLine);

				//chart52.Series.AddRange(new Series[] { seriesInvTsum, seriesInvLong, seriesInvRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart52.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesInvRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesInvRate.CrosshairLabelPattern = "{V}%";
				//seriesInvRate.ToolTipPointPattern = "{V}%";
				//seriesInvRate.Label.PointOptions.Pattern = "{V}%";

				//seriesInvTsum.LabelsVisibility = DefaultBoolean.True;
				//seriesInvLong.LabelsVisibility = DefaultBoolean.True;
				//seriesInvRate.LabelsVisibility = DefaultBoolean.True;

				//seriesInvTsum.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvTsum.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesInvLong.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvLong.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesInvRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart52(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart52.Series.Count; i++)
					chart52.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
					foreach (DataRow dr in dt.Rows)
                    {
						chart52.Series[0].Points.Add(new SeriesPoint(dr["DIVS_NM"], Convert.ToDecimal(dr["INV_TSUM"])));
						chart52.Series[1].Points.Add(new SeriesPoint(dr["DIVS_NM"], Convert.ToDecimal(dr["INV_LONG"])));
						chart52.Series[2].Points.Add(new SeriesPoint(dr["DIVS_NM"], Convert.ToDecimal(dr["INV_RATE"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart61()
		{
			try
			{
				chart61.Series.Clear();

				//Series seriesInvTsum = new Series("총재고(백만원)", ViewType.Bar);
				//Series seriesInvLong = new Series("장기재고(백만원)", ViewType.Bar);
				//Series seriesInvRate = new Series("장기재고율(%)", ViewType.StackedLine);

				//chart61.Series.AddRange(new Series[] { seriesInvTsum, seriesInvLong, seriesInvRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart61.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesInvRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesInvRate.CrosshairLabelPattern = "{V}%";
				//seriesInvRate.ToolTipPointPattern = "{V}%";
				//seriesInvRate.Label.PointOptions.Pattern = "{V}%";

				//seriesInvTsum.LabelsVisibility = DefaultBoolean.True;
				//seriesInvLong.LabelsVisibility = DefaultBoolean.True;
				//seriesInvRate.LabelsVisibility = DefaultBoolean.True;

				//seriesInvTsum.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvTsum.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesInvLong.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvLong.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesInvRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart61(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart61.Series.Count; i++)
					chart61.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart61.Series[0].Points.Add(new SeriesPoint(dr["ANL_NM"], Convert.ToDecimal(dr["INV_TSUM"])));
						chart61.Series[1].Points.Add(new SeriesPoint(dr["ANL_NM"], Convert.ToDecimal(dr["INV_LONG"])));
						chart61.Series[2].Points.Add(new SeriesPoint(dr["ANL_NM"], Convert.ToDecimal(dr["INV_RATE"])));
                    }					
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart62()
		{
			try
			{
				chart62.Series.Clear();

				//Series seriesInvTsum = new Series("총재고(백만원)", ViewType.Bar);
				//Series seriesInvLong = new Series("장기재고(백만원)", ViewType.Bar);
				//Series seriesInvRate = new Series("장기재고율(%)", ViewType.StackedLine);

				//chart62.Series.AddRange(new Series[] { seriesInvTsum, seriesInvLong, seriesInvRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart62.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesInvRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesInvRate.CrosshairLabelPattern = "{V}%";
				//seriesInvRate.ToolTipPointPattern = "{V}%";
				//seriesInvRate.Label.PointOptions.Pattern = "{V}%";

				//seriesInvTsum.LabelsVisibility = DefaultBoolean.True;
				//seriesInvLong.LabelsVisibility = DefaultBoolean.True;
				//seriesInvRate.LabelsVisibility = DefaultBoolean.True;

				//seriesInvTsum.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvTsum.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesInvLong.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvLong.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesInvRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesInvRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart62(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart62.Series.Count; i++)
					chart62.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart62.Series[0].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"], Convert.ToDecimal(dr["INV_TSUM"])));
						chart62.Series[1].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"], Convert.ToDecimal(dr["INV_LONG"])));
						chart62.Series[2].Points.Add(new SeriesPoint(dr["BIZ_TP_NM"], Convert.ToDecimal(dr["INV_RATE"])));
                    }                    
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart71()
		{
			try
			{
				chart71.Series.Clear();

				//Series seriesTsumCrdt = new Series("총채권(백만원)", ViewType.Bar);
				//Series seriesOverCrdt = new Series("연체채권(백만원)", ViewType.Bar);
				//Series seriesOverRate = new Series("연체율(%)", ViewType.StackedLine);

				//chart71.Series.AddRange(new Series[] { seriesTsumCrdt, seriesOverCrdt, seriesOverRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart71.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesOverRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesOverRate.CrosshairLabelPattern = "{V}%";
				//seriesOverRate.ToolTipPointPattern = "{V}%";
				//seriesOverRate.Label.PointOptions.Pattern = "{V}%";

				//seriesTsumCrdt.LabelsVisibility = DefaultBoolean.True;
				//seriesOverCrdt.LabelsVisibility = DefaultBoolean.True;
				//seriesOverRate.LabelsVisibility = DefaultBoolean.True;

				//seriesTsumCrdt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesTsumCrdt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesOverCrdt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOverCrdt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesOverRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOverRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart71(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart71.Series.Count; i++)
					chart71.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart71.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["TSUM_CRDT"])));
						chart71.Series[1].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["OVER_CRDT"])));
						chart71.Series[2].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["OVER_RATE"])));
                    }					
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart72()
		{
			try
			{
				chart72.Series.Clear();

				//Series seriesTsumCrdt = new Series("총채권(백만원)", ViewType.Bar);
				//Series seriesOverCrdt = new Series("연체채권(백만원)", ViewType.Bar);
				//Series seriesOverRate = new Series("연체율(%)", ViewType.StackedLine);

				//chart72.Series.AddRange(new Series[] { seriesTsumCrdt, seriesOverCrdt, seriesOverRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart72.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesOverRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesOverRate.CrosshairLabelPattern = "{V}%";
				//seriesOverRate.ToolTipPointPattern = "{V}%";
				//seriesOverRate.Label.PointOptions.Pattern = "{V}%";

				//seriesTsumCrdt.LabelsVisibility = DefaultBoolean.True;
				//seriesOverCrdt.LabelsVisibility = DefaultBoolean.True;
				//seriesOverRate.LabelsVisibility = DefaultBoolean.True;

				//seriesTsumCrdt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesTsumCrdt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesOverCrdt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOverCrdt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesOverRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOverRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart72(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart72.Series.Count; i++)
					chart72.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart72.Series[0].Points.Add(new SeriesPoint(dr["DIVS_NM"], Convert.ToDecimal(dr["TSUM_CRDT"])));
						chart72.Series[1].Points.Add(new SeriesPoint(dr["DIVS_NM"], Convert.ToDecimal(dr["OVER_CRDT"])));
						chart72.Series[2].Points.Add(new SeriesPoint(dr["DIVS_NM"], Convert.ToDecimal(dr["OVER_RATE"])));
                    }					
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart81()
		{
			try
			{
				chart81.Series.Clear();

				//Series seriesPlan = new Series("계획(백만원)", ViewType.Bar);
				//Series seriesRslt = new Series("실적(백만원)", ViewType.Bar);
				//Series seriesRate = new Series("달성률(%)", ViewType.StackedLine);

				//chart81.Series.AddRange(new Series[] { seriesPlan, seriesRslt, seriesRate });

				//SecondaryAxisY secondaryAxisY = new SecondaryAxisY();
				//((XYDiagram)chart81.Diagram).SecondaryAxesY.Add(secondaryAxisY);
				//((LineSeriesView)seriesRate.View).AxisY = secondaryAxisY;

				//secondaryAxisY.Label.EndText = "%";
				//seriesRate.CrosshairLabelPattern = "{V}%";
				//seriesRate.ToolTipPointPattern = "{V}%";
				//seriesRate.Label.PointOptions.Pattern = "{V}%";

				//seriesPlan.LabelsVisibility = DefaultBoolean.True;
				//seriesRslt.LabelsVisibility = DefaultBoolean.True;
				//seriesRate.LabelsVisibility = DefaultBoolean.True;

				//seriesPlan.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesPlan.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRslt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRslt.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesRate.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesRate.Label.PointOptions.ValueNumericOptions.Precision = 1;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart81(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart81.Series.Count; i++)
					chart81.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart81.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["SALES_PLAN"])));
						chart81.Series[1].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["SALES_RSLT"])));
						chart81.Series[2].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["SALES_RATE"])));
                    }                    
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart82()
		{
			try
			{
				chart82.Series.Clear();
				//Series seriesCnt = new Series("협력사수", ViewType.Bar);
				//chart82.Series.AddRange(new Series[] { seriesCnt });
				//seriesCnt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesCnt.Label.PointOptions.ValueNumericOptions.Precision = 0;
				//seriesCnt.LabelsVisibility = DefaultBoolean.True;     
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart82(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart82.Series.Count; i++)
					chart82.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
					foreach (DataRow dr in dt.Rows)
					{
						chart82.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["PT_JOIN_CNT"])));
					}					  
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart83()
		{
			try
			{
				chart83.Series.Clear();

				//Series seriesCnt = new Series("가입자수", ViewType.Bar);
				//chart83.Series.AddRange(new Series[] { seriesCnt });
				//seriesCnt.LabelsVisibility = DefaultBoolean.True;
				//seriesCnt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesCnt.Label.PointOptions.ValueNumericOptions.Precision = 0; seriesCnt.LabelsVisibility = DefaultBoolean.True;
				//seriesCnt.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesCnt.Label.PointOptions.ValueNumericOptions.Precision = 0;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart83(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart83.Series.Count; i++)
					chart83.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
					foreach (DataRow dr in dt.Rows)
					{
						chart83.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"], Convert.ToDecimal(dr["CH_JOIN_CNT"])));
					}
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart91()
		{
			try
			{
				chart91.Series.Clear();
				//Series seriesOtdSec = new Series("총소요시간(분)", ViewType.Line);
				//chart91.Series.AddRange(new Series[] { seriesOtdSec });
				//seriesOtdSec.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOtdSec.Label.PointOptions.ValueNumericOptions.Precision = 0;
				//seriesOtdSec.LabelsVisibility = DefaultBoolean.True;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart91(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart91.Series.Count; i++)
					chart91.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart91.Series[0].Points.Add(new SeriesPoint(dr["BASE_DT"].ToString(), Convert.ToDecimal(dr["OTD_SEC"])));
                    }					
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart92()
		{
			try
			{
				chart92.Series.Clear();
				//Series seriesOtdSec = new Series("총소요시간(분)", ViewType.Line);
				//chart92.Series.AddRange(new Series[] { seriesOtdSec });
				//seriesOtdSec.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOtdSec.Label.PointOptions.ValueNumericOptions.Precision = 0;
				//seriesOtdSec.LabelsVisibility = DefaultBoolean.True; seriesOtdSec.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOtdSec.Label.PointOptions.ValueNumericOptions.Precision = 0;
				//seriesOtdSec.LabelsVisibility = DefaultBoolean.True;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart92(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart92.Series.Count; i++)
					chart92.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart92.Series[0].Points.Add(new SeriesPoint(dr["BASE_YM"].ToString(), Convert.ToDecimal(dr["OTD_SEC"])));
                    }
					
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart93()
		{
			try
			{
				chart93.Series.Clear();
				//Series seriesOtdSec1 = new Series("1구간소요시간(분)\n(주문접 -> 피킹시작)", ViewType.Line);
				//Series seriesOtdSec2 = new Series("2구간소요시간(분)\n(피킹시작->피킹완료)", ViewType.Line);
				//Series seriesOtdSec3 = new Series("3구간소요시간(분)\n(피킹완료->출고확정)", ViewType.Line);
				//Series seriesOtdSec4 = new Series("4구간소요시간(분)\n(출고확정->배송완료)", ViewType.Line);
				//chart93.Series.AddRange(new Series[] { seriesOtdSec1, seriesOtdSec2, seriesOtdSec3, seriesOtdSec4 });
				//seriesOtdSec1.LabelsVisibility = DefaultBoolean.True;
				//seriesOtdSec2.LabelsVisibility = DefaultBoolean.True;
				//seriesOtdSec3.LabelsVisibility = DefaultBoolean.True;
				//seriesOtdSec4.LabelsVisibility = DefaultBoolean.True;

				//seriesOtdSec1.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOtdSec1.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesOtdSec2.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOtdSec2.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesOtdSec3.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOtdSec3.Label.PointOptions.ValueNumericOptions.Precision = 0;

				//seriesOtdSec4.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number;
				//seriesOtdSec4.Label.PointOptions.ValueNumericOptions.Precision = 0;
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart93(DataTable dt)
        {
            try
            {
				for (int i = 0; i < chart93.Series.Count; i++)
					chart93.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
						chart93.Series[0].Points.Add(new SeriesPoint(dr["BASE_DT"].ToString(), Convert.ToDecimal(dr["OTD_SEC_1"])));
						chart93.Series[1].Points.Add(new SeriesPoint(dr["BASE_DT"].ToString(), Convert.ToDecimal(dr["OTD_SEC_2"])));
						chart93.Series[2].Points.Add(new SeriesPoint(dr["BASE_DT"].ToString(), Convert.ToDecimal(dr["OTD_SEC_3"])));
						chart93.Series[3].Points.Add(new SeriesPoint(dr["BASE_DT"].ToString(), Convert.ToDecimal(dr["OTD_SEC_4"])));
                    }					
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

		private void InitChart94()
		{
			try
			{
				chart94.Series.Clear();
			}
			catch (Exception ex)
			{
				ShowErrBox(ex);
			}
		}
        private void DrawChart94(DataTable dt)
        {
            try
            {
				chart94.DataSource = dt;
				chart94.SeriesDataMember = "DELIV_MD_NM";
				chart94.SeriesTemplate.ArgumentDataMember = "BASE_DT";
				chart94.SeriesTemplate.ValueDataMembers.AddRange(new string[] { "OTD_SEC" });
				chart94.SeriesTemplate.View = new LineSeriesView();
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        private void SetDashboard()
        {
            try
            {
				foreach (LayoutControlGroup lcg in lc.Items.OfType<LayoutControlGroup>().Where(x => (x.Name.Contains("lcGroupChart"))))
				{
					lcg.Visibility = GlobalVar.DashBoardItem.GetValue("Item" + lcg.Name.Replace("lcGroupChart", "")).GetNullToEmpty() == "Y" ? DevExpress.XtraLayout.Utils.LayoutVisibility.Always : DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

					if (lcg.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
					{
						lcg.ExpandButtonVisible = true;
						foreach (LayoutControlItem lci in lcg.Items.OfType<LayoutControlItem>().Where(x => (x.Control != null && x.Control.GetType() == typeof(ChartControl))))
						{
							((ChartControl)lci.Control).LookAndFeel.UseDefaultLookAndFeel = true;
							((ChartControl)lci.Control).PaletteName = "Paper";
						}
					}
				}                    
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
    }
}