#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : MO108030L10 - 관리자용
// Description  : 일별 자재(현장),생산수량,출고수량을 조회하는 모니터링 화면
// Created		: 2021.02.03
// Author		: 박민지
//
///////////////////////////////////////////////////////////////////////////////
#endregion

#region // Using //////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraLayout;
using GMINMES.Win.Utils;
using GMINMES.Models;
using GMINMES.View.Controls;
using GMINMES.View.GridControls;
using GMINMES.Util;
using GMINMES.View.Bases;
using GMINMES.View;
using DevExpress.XtraEditors.Controls;
using GMINMES.View.UserControls;

#endregion

namespace GMINMES.Win
{
    public partial class MO108030L10 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        List<string> checkeds = new List<string>();
        int curIndex = 0;

        public MO108030L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            this.FormClosing += MO108030L10_FormClosing;

            timData.Interval = spnRefresh.EditValue.GetIntNullToZero() * 1000;
            //쉬프트함수를 열어주면 써야하는 함수.
            //timShift.Interval = spnShiftTerm.EditValue.GetIntNullToZero() * 1000;
            //쉬프트 숨김 & 초기데이터 
            spnShiftTerm.EditValue = 10000000;
            //타이머 시작
            timer1.Start();
            timer1.Tick += timer1_Tick;
            //쉬프트 전체보기
            //rdoViewType.Click += rdoViewType_Click;
            //화면이 열리자마자 실행함수
            this.Shown += MO108030L10_Shown;
            lc.AllowCustomization = true;
        }

        private void MO108030L10_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer2.Stop();
            timShift.Stop();
            timData.Stop();
        }

        private void MO108030L10_Shown(object sender, EventArgs e)
        {
            //쉬프트 화면 체크박스 숨기기
            layoutControlItem4.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //쉬프트 주기 hidden
            layoutControlItem6.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            Shift();
            timData.Start();
            timShift.Start();
        }

        private static readonly Random getrandom = new Random();
        private static readonly object syncLock = new object();

        public int GetRandomNumber(int min, int max)
        {
            return getrandom.Next(min, max);
        }

        void timer1_Tick(object sender, EventArgs e)
        {
            ucrClock.DigitText = DateTime.Now.ToString("yyyy.MM.dd HH:mm:ss");
        }

        //폼이 로드되면 타이머실행
        protected override void LoadForm(object sender, EventArgs e)
        {
            base.LoadForm(sender, e);

            timer1.Interval = 1000;
            timer1.Enabled = true;
            timer1.Start();
        }
        protected override void InitControls()
        {
            InitChart();
        }
        protected override void InitGrid()
        {
            // 주차요일구하기
            DateTime dtToday = DateTime.Now;
            System.Globalization.CultureInfo ciCurrent = System.Threading.Thread.CurrentThread.CurrentCulture;
            DayOfWeek dwFirst = ciCurrent.DateTimeFormat.FirstDayOfWeek;
            DayOfWeek dwToday = ciCurrent.Calendar.GetDayOfWeek(dtToday);
            int iDiff = dwToday - dwFirst;
            DateTime dtFirstDayOfThisWeek = dtToday.AddDays(-iDiff);
            DateTime dtLastDayOfThisWeek = dtFirstDayOfThisWeek.AddDays(5);

            DailyStatus();
        }
        protected override void InitCombo()
        {
        }
        protected override void DataInit()
        {
            rdoViewType.EditValue = "A";
        }

        private void InitChart()
        {
            try
            {
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        FormWindowState LastWindowState = FormWindowState.Minimized;
        private void MO108030L10_Resize(object sender, EventArgs e)
        {
            if (WindowState != LastWindowState)
            {
                LastWindowState = WindowState;
                if (WindowState == FormWindowState.Maximized)
                {
                    SizeChange(true);
                }
                if (WindowState == FormWindowState.Normal)
                {
                    SizeChange(false);
                }
            }
        }

        //시계 더블클릭하면 전체화면 취소
        private void ucrClock_DoubleClick(object sender, EventArgs e)
        {
            Screen screen = Screen.FromPoint(Cursor.Position);
            int width = this.Width;
            int height = this.Height;
            int x = screen.Bounds.X + ((screen.Bounds.Width - width) / 2);
            int y = screen.Bounds.Y + ((screen.Bounds.Height - height) / 2);

            if (this.MdiParent != null)
            {
                (this.MdiParent as MainForm).MdiManager.Float((this.MdiParent as MainForm).MdiManager.Pages[this], new Point(x, y));
            }
            else
            {
                if (this.WindowState == FormWindowState.Maximized)
                {
                    this.WindowState = FormWindowState.Normal;
                }
                else
                {
                    this.WindowState = FormWindowState.Normal;
                    this.FormBorderStyle = FormBorderStyle.None;
                    this.WindowState = FormWindowState.Maximized;
                }
            }
        }

        private void SizeChange(bool isMax)
        {
            if (isMax)
            {
                ToolbarVisible(false);
                FormBorderStyle = FormBorderStyle.None;
                lcGroupConfig.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
            else
            {
                ToolbarVisible(true);
                FormBorderStyle = FormBorderStyle.Sizable;
                lcGroupConfig.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
        }

        private void spnFontSize_EditValueChanged(object sender, EventArgs e)
        {
            Font font = new Font(GlobalVar.FontName, Convert.ToSingle(spnFontSize.EditValue));
            Font font1 = new Font(GlobalVar.FontName, Convert.ToSingle(spnFontSize.EditValue) + 4);

            if (this.ReferData.GetNullToEmpty() == "lcGroupDailyStatus")
            {
                List<LayoutControlItem> items = lcGroupDailyStatus.Items.OfType<LayoutControlItem>().ToList();
                foreach (LayoutControlItem item in items)
                {
                    (item.Control as LabelStyle1).TitleFontSize = spnFontSize.EditValue.GetIntNullToZero() + 10;
                    (item.Control as LabelStyle1).ContentFontSize = spnFontSize.EditValue.GetIntNullToZero() + 10;
                }
            }

            lc.Root.AppearanceGroup.Font = font;
            lc.Root.AppearanceItemCaption.Font = font;

            lc.Root.PaintAppearanceItemCaption.Font = font;
            lc.Appearance.Control.Font = font;
            ucrClock.Font = font1;

            foreach (var control in controls)
            {
                if (control.GetType() == typeof(GridEx))
                {
                    GridEx con = control as GridEx;
                    foreach (AppearanceObject ap in con.MainView.Appearance)
                        ap.Font = font;
                    con.Appearance.Font = font;

                    con.BestFitColumns();
                }
                else if (control.GetType() == typeof(ChartControl))
                {
                    ChartControl con = control as ChartControl;

                    foreach (Series item in con.Series)
                    {
                        item.Label.Font = font;
                    }
                    con.Legend.Font = font;

                    ((XYDiagram)con.Diagram).AxisY.Label.Font = font;
                    ((XYDiagram)con.Diagram).AxisX.Label.Font = font;
                }
                else
                {
                    control.Font = font;
                }
            }
        }

        private void timData_Tick(object sender, EventArgs e)
        {
            DailyStatus();
        }

        /// <summary>
        /// 쉬프트 타이머
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timShift_Tick(object sender, EventArgs e)  // 제품재고현황화면 조절
        {
            Shift();
        }

        private void Shift()
        {
            lc.BeginUpdate();
            lcGroupDailyStatus.BeginUpdate();
            lcGroupDailyStatus.EndUpdate();
            lc.EndUpdate();
        }

        private void spnRefresh_EditValueChanged(object sender, EventArgs e)
        {
            timData.Interval = spnRefresh.EditValue.GetIntNullToZero() * 1000;
        }

        private void spnShiftTerm_EditValueChanged(object sender, EventArgs e)
        {
            timShift.Interval = spnShiftTerm.EditValue.GetIntNullToZero() * 1000;
        }

        private void lc_HideCustomization(object sender, EventArgs e)
        {
            lc.SaveLayoutToXml("layout_MO108030L10.xml");
        }

        //일일 자재출고,생산,제품출하 현황
        private void DailyStatus()
        {
            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");
            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_MO108030L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            chartControl.Series.Clear();

            Series series1 = new Series("자재수량(현장)", ViewType.Bar);
            chartControl.Series.Add(series1);
            series1.DataSource = res.GetData(0);

            series1.ArgumentDataMember = res.GetData(0).Columns["ITEM2_CLS_NM"].ColumnName;
            series1.ValueDataMembers.AddRange(new string[] { res.GetData(0).Columns["QTY"].ColumnName });

            series1.LabelsVisibility = DefaultBoolean.True;
            BarSeriesLabel seriesLabel1 = series1.Label as BarSeriesLabel;
            seriesLabel1.Position = BarSeriesLabelPosition.Top;
            seriesLabel1.Font = new Font("Tahoma", 12);

            Series series2 = new Series("생산수량", ViewType.Bar);
            chartControl.Series.Add(series2);
            series2.DataSource = res.GetData(1);

            series2.ArgumentDataMember = res.GetData(1).Columns["ITEM2_CLS_NM"].ColumnName;
            series2.ValueDataMembers.AddRange(new string[] { res.GetData(1).Columns["QTY"].ColumnName });

            series2.LabelsVisibility = DefaultBoolean.True;
            BarSeriesLabel seriesLabel2 = series2.Label as BarSeriesLabel;
            seriesLabel2.Position = BarSeriesLabelPosition.Top;
            seriesLabel2.Font = new Font("Tahoma", 12);

            Series series3 = new Series("출고수량", ViewType.Bar);
            chartControl.Series.Add(series3);
            series3.DataSource = res.GetData(2);

            series3.ArgumentDataMember = res.GetData(2).Columns["ITEM2_CLS_NM"].ColumnName;
            series3.ValueDataMembers.AddRange(new string[] { res.GetData(2).Columns["QTY"].ColumnName });

            series3.LabelsVisibility = DefaultBoolean.True;
            BarSeriesLabel seriesLabel3 = series3.Label as BarSeriesLabel;
            seriesLabel3.Position = BarSeriesLabelPosition.Top;
            seriesLabel3.Font = new Font("Tahoma", 12);

        }
    }
}