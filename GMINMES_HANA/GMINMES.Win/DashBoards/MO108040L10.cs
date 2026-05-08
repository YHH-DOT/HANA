#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : MO108040L10 - 현장용
// Description  : 일별 자재(현장),생산예정수량,출고예정수량을 조회하는 모니터링 화면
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
using DevExpress.XtraGrid.Columns;
using GMINMES.View.Helper;
using GMINMES.Util.Resources;

#endregion

namespace GMINMES.Win
{
    public partial class MO108040L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        List<string> checkeds = new List<string>();
        string sTimePoint = "";
        int curIndex = 0;

        #endregion



        public MO108040L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            this.FormClosing += MO108040L10_FormClosing;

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
            this.Shown += MO108040L10_Shown;
            lc.AllowCustomization = true;
        }

        private void MO108040L10_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer2.Stop();
            timShift.Stop();
            timData.Stop();
        }

        private void MO108040L10_Shown(object sender, EventArgs e)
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
            LoadWashState();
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
        private void MO108040L10_Resize(object sender, EventArgs e)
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
            timData.Stop();
            DailyStatus();
            LoadWashState();
            CheckWashState();
            timData.Start();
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
            lc.SaveLayoutToXml("layout_MO108040L10.xml");
        }
        /// <summary>
        /// 세척기 한계기준 이탈 확인
        /// </summary>
        private void CheckWashState()
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                DataParam data = new DataParam();
                data.Add("R_CRUD", "R12");
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_EM310410L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                //모바일공지사항등록
                DataTable dtParam_Notice = new DataTable();
                dtParam_Notice.Columns.Add("R_CRUD");
                dtParam_Notice.Columns.Add("V_NOTI_TITLE");
                dtParam_Notice.Columns.Add("V_NOTI_CONTS");
                dtParam_Notice.Columns.Add("V_NOTI_DT_ST");
                dtParam_Notice.Columns.Add("V_NOTI_DT_ED");

                DataTable dtMst = null;
                string msg = "";
                dtMst = res.GetData(0);

                int i = 0;
                //세척기 이탈알림 세척기 연동 완료 시까지 해제
                /*
                foreach (DataRow row in dtMst.Rows)
                {
                    if ((row["LMT_OUT_1"].ToString().Equals("Y") || row["LMT_OUT_2"].ToString().Equals("Y") || row["LMT_OUT_3"].ToString().Equals("Y")) && row["EQUI_STATUS"].ToString().Equals("Y")) //이탈 알림 발생 
                    {
                        //메시지 반복 팝업되지 않도록 타이머 중지
                        timer1.Stop();
                        timer2.Stop();
                        timShift.Stop();
                        timData.Stop();
                        msg = row["EQUI_NM"].ToString() + " 설비에서 이탈이 발생되었습니다.";
                        //발생 시각 기준으로 동일 이탈 알림일 경우 최초 1번 알림 후 띄우지 않음
                        if (sTimePoint == "" || sTimePoint != row["TIME_POINT"].GetNullToEmpty())
                        {
                            sTimePoint = row["TIME_POINT"].GetNullToEmpty();
                            //모바일공지사항등록
                            dtParam_Notice.RowAdd();
                            dtParam_Notice.Rows[i]["R_CRUD"] = "I10";// row["R_CRUD"].GetNullToEmpty();
                            dtParam_Notice.Rows[i]["V_NOTI_TITLE"] = string.Format("{0} 설비 이탈 발생", row["EQUI_NM"].ToString());
                            dtParam_Notice.Rows[i]["V_NOTI_CONTS"] = string.Format("{0} (발생시각:{1})", msg, sTimePoint);
                            dtParam_Notice.Rows[i]["V_NOTI_DT_ST"] = DateTime.Now.GetDateTimeConvert("yyyy-MM-dd");
                            dtParam_Notice.Rows[i]["V_NOTI_DT_ED"] = DateTime.Now.GetDateTimeConvert("yyyy-MM-dd");

                            i++;
                            if (MsgBox.Show(msg, "HELP", MessageBoxButtons.OK) == DialogResult.OK)
                            {
                                //메시지 확인 클릭되었을 경우 타이머 시작
                                timer1.Start();
                                timer2.Start();
                                timShift.Start();
                                timData.Start();
                            }
                        }
                        else
                        {
                            timer1.Start();
                            timer2.Start();
                            timShift.Start();
                            timData.Start();
                        }
                    }
                }*/
                if (dtParam_Notice.Rows.Count > 0)
                {
                    List<SendDataV2> list = new List<SendDataV2>();
                     list.Add(new SendDataV2("USP_CD310210E10_A20", dtParam_Notice));

                    ReturnData rtn = ProcCall(list);

                    if (!rtn.success)
                    {
                        ShowErrBox(rtn.errorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
                CloseWait();
            }
        }
        /// <summary>
        /// 세척기현황 세척시간, 초기세척수량, 분당급수량 데이터 가져오기
        /// </summary>
        private void LoadWashState()
        {
            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R11");
            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_EM310410L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            this.cardView1.CardCaptionFormat = "{1}";            
            gridControl1.DataSource = res.GetData(0);
            this.cardView1.Columns["설비명"].Visible = false;
            this.cardView1.Columns["세척시간"].SetFormat(HorzAlignment.Center, FormatType.None, null);
            this.cardView1.Columns["초기세척수량"].SetFormat(HorzAlignment.Center, FormatType.None, null);
            this.cardView1.Columns["분당급수량"].SetFormat(HorzAlignment.Center, FormatType.None, null);
            gridControl1.EndUpdate();

            //this.cardView2.CardCaptionFormat = "{1}";
            //gridControl2.DataSource = res.GetData(0);
            //this.cardView2.Columns["설비명"].Visible = false;
            //this.cardView2.Columns["초기세척수량"].SetFormat(HorzAlignment.Center, FormatType.Numeric, "n2");
            //gridControl2.EndUpdate();

            //this.cardView3.CardCaptionFormat = "{1}";
            //gridControl3.DataSource = res.GetData(0);
            //this.cardView3.Columns["설비명"].Visible = false;
            //this.cardView3.Columns["분당급수량"].SetFormat(HorzAlignment.Center, FormatType.Numeric, "n2");
            //gridControl3.EndUpdate();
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
            sendValue.USP_MO108040L10_R10 = dtParams;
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

            Series series2 = new Series("생산예정수량", ViewType.Bar);
            chartControl.Series.Add(series2);
            series2.DataSource = res.GetData(1);

            series2.ArgumentDataMember = res.GetData(1).Columns["ITEM2_CLS_NM"].ColumnName;
            series2.ValueDataMembers.AddRange(new string[] { res.GetData(0).Columns["QTY"].ColumnName });

            series2.LabelsVisibility = DefaultBoolean.True;
            BarSeriesLabel seriesLabel2 = series2.Label as BarSeriesLabel;
            seriesLabel2.Position = BarSeriesLabelPosition.Top;
            seriesLabel2.Font = new Font("Tahoma", 12);

            Series series3 = new Series("출고예정수량", ViewType.Bar);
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