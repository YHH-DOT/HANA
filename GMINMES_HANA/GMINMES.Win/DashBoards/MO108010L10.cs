#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : MO108010L10
// Description  : 대진브로아 모니터링 
// Created		: 2017.11.24
// Author		: 정동식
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
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Models;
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
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraRichEdit;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraSpreadsheet.Utils;

#endregion

namespace GMINMES.Win
{
    public partial class MO108010L10 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        List<string> checkeds = new List<string>();
        int curIndex = 0;

        public MO108010L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            this.FormClosing += MO108010L10_FormClosing;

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
            //화면 체크한것만 화면보이기
            chkViews.ItemCheck += ChkViews_ItemCheck;
            //화면이 열리자마자 실행함수
            this.Shown += MO108010L10_Shown;
            lc.AllowCustomization = true;
            //보여주는 체크박스가 여러개일경우
            //checkeds = chkViews.Items.Where(item => item.CheckState == CheckState.Checked).Select(item => item.Value.GetNullToEmpty()).ToList();
        }
        
        private void MO108010L10_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timer2.Stop();
            timShift.Stop();
            timData.Stop();
        }

        private void ChkViews_ItemCheck(object sender, DevExpress.XtraEditors.Controls.ItemCheckEventArgs e)
        {
            //체크박스가 여러개일경우
            //checkeds = chkViews.Items.Where(item => item.CheckState == CheckState.Checked).Select(item => item.Value.GetNullToEmpty()).ToList();

            var chekcedLayouts = lcGroupBase.Items.OfType<LayoutControlGroup>().Where(item => (checkeds.Contains(item.Name)));
            List<string> allItem = chkViews.Items.Select(item => item.Value.GetNullToEmpty()).ToList();
            foreach (LayoutControlGroup item in lcGroupBase.Items.OfType<LayoutControlGroup>())
            {
                if (allItem.Contains(item.Name))
                {
                    item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
            }
            foreach (var item in chekcedLayouts)
            {
                item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
        }

        private void MO108010L10_Shown(object sender, EventArgs e)
        {
            //조회형식 숨기기
            layoutControlItem3.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //쉬프트 화면 체크박스 숨기기
            layoutControlItem4.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //쉬프트 주기 hidden
            layoutControlItem6.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            chkViews.EditValue = this.ReferData;
            Shift();
            timData.Start();
            timShift.Start();
        }

        #region // 주간 납품현황 //
        private void DISP11dATA()
        {
            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");
            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_MO108010L10_R11 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            DataTable dt = new DataTable();
            dt = res.GetData(0);
            gridM11.DataSource = res.GetData(0);
            gridM11.BestFitColumns();
        }
        #endregion

        private static readonly Random getrandom = new Random();
        private static readonly object syncLock = new object();

        public int GetRandomNumber(int min, int max)
        {
            return getrandom.Next(min, max);
        }

        void btnAttachDownload_Click(object sender, EventArgs e)
        {
            ShowMsgBox("준비중입니다...");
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

        /*
        protected override void InitButtons()
        {
            ToolbarVisible(false);
        }
        */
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


            gridM11.Init();
            gridM11.ShowGroupPanel = false;
            gridM11.Editable = false;
            gridM11.AddColumn("TN", "사업부", HorzAlignment.Center);
            gridM11.AddColumn("VN1", dtFirstDayOfThisWeek.ToString("yyyy-MM-dd") + "(일)");
            gridM11.AddColumn("VN2", dtFirstDayOfThisWeek.AddDays(1).ToString("yyyy-MM-dd") + "(월)");
            gridM11.AddColumn("VN3", dtFirstDayOfThisWeek.AddDays(2).ToString("yyyy-MM-dd") + "(화)");
            gridM11.AddColumn("VN4", dtFirstDayOfThisWeek.AddDays(3).ToString("yyyy-MM-dd") + "(수)");
            gridM11.AddColumn("VN5", dtFirstDayOfThisWeek.AddDays(4).ToString("yyyy-MM-dd") + "(목)");
            gridM11.AddColumn("VN6", dtFirstDayOfThisWeek.AddDays(5).ToString("yyyy-MM-dd") + "(금)");
            gridM11.AddColumn("VN7", dtFirstDayOfThisWeek.AddDays(6).ToString("yyyy-MM-dd") + "(토)");

            gridM11.EmptyDataTableBinding(true);

            gridM11.SetWidth("TN",  50);
            gridM11.SetWidth("VN1", 60);
            gridM11.SetWidth("VN2", 60);
            gridM11.SetWidth("VN3", 60);
            gridM11.SetWidth("VN4", 60);
            gridM11.SetWidth("VN5", 60);
            gridM11.SetWidth("VN6", 60);
            gridM11.SetWidth("VN7", 60);

            //gridM11.BestFitColumns();

            Notice();
            DISP11dATA();
            GodBadState();
        }
        protected override void InitCombo()
        {
        }
        protected override void DataInit()
        {
            rdoViewType.EditValue = "A";
        }


        protected override void DataLoad(object param)
        {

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
        private void MO108010L10_Resize(object sender, EventArgs e)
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

            if (this.ReferData.GetNullToEmpty() == "lcGroupGodBadState")
            {
                List<LayoutControlItem> items = lcGroupGodBadState.Items.OfType<LayoutControlItem>().ToList();
                foreach (LayoutControlItem item in items)
                {
                    (item.Control as LabelStyle1).TitleFontSize = spnFontSize.EditValue.GetIntNullToZero() + 10;
                    (item.Control as LabelStyle1).ContentFontSize = spnFontSize.EditValue.GetIntNullToZero() + 10;
                }
            }
            else if (this.ReferData.GetNullToEmpty() == "lcGroupNotice")
            {
                List<LayoutControlItem> items = lcGroupNotice.Items.OfType<LayoutControlItem>().ToList();
                foreach (var item in items)
                {
                    (item.Control as NavigationPane).PageProperties.AppearanceCaption.Font = font;
                    (item.Control as NavigationPane).Appearance.Font = font;
                    gridM10.AppearanceButton.Pressed.Font = font;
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
            Notice();
            DISP11dATA();
            GodBadState();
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
            if (!chkViews.Items.Where(item => item.CheckState == CheckState.Checked).Any())
            {
                return;

            }
            if (chkViews.SelectedIndex < 0)
            {
                chkViews.SelectedIndex = -1;
            }

            var selectedItem = chkViews.Items.Where(item => item.CheckState == CheckState.Checked).SkipWhile(item => item.Value != chkViews.EditValue).Skip(1);

            CheckedListBoxItem thisItem = null;
            if (selectedItem.Count() == 0)
            {
                thisItem = chkViews.Items.Where(item => item.CheckState == CheckState.Checked).First();
            }
            else
            {
                thisItem = selectedItem.First();
            }

            lc.BeginUpdate();
            lcGroupNotice.BeginUpdate();
            lcGroupPrdt.BeginUpdate();
            lcGroupGodBadState.BeginUpdate();

            string selectedControlName = thisItem.Value.GetNullToEmpty();
            chkViews.EditValue = selectedControlName;
            lcGroupNotice.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcGroupPrdt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            lcGroupGodBadState.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            lc.Items.OfType<LayoutControlGroup>().Where(item => item.Name == selectedControlName).First().Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;

            lcGroupNotice.EndUpdate();
            lcGroupPrdt.EndUpdate();
            lcGroupGodBadState.EndUpdate();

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
            lc.SaveLayoutToXml("layout_MO108010L10.xml");
        }

        //생산불량현황
        private void GodBadState()
        {
            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");
            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_MO108010L10_R12 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            DataTable dt = new DataTable();
            dt = res.GetData(0);

            List<LayoutControlItem> items = lcGroupGodBadState.Items.OfType<LayoutControlItem>().ToList();
            foreach (LayoutControlItem item in items)
            {
                (item.Control as LabelStyle1).TitleFontSize = spnFontSize.EditValue.GetIntNullToZero() + 10;

                int rowIndex = item.OptionsTableLayoutItem.RowIndex;
                int columnIndex = item.OptionsTableLayoutItem.ColumnIndex;


                var Searchdata = dt.AsEnumerable()
                    .Where(row => row["SQ"].GetNullToEmpty() == rowIndex.GetNullToEmpty());
                if (Searchdata.Any())
                {
                    //if (columnIndex != 0)
                    if (columnIndex == 1)
                    {
                        (item.Control as LabelStyle1).TitleText = Searchdata.First()["PBCDS" + columnIndex.ToString()].GetNullToEmpty();
                        (item.Control as LabelStyle1).ContentText = Searchdata.First()["PBQTY" + columnIndex.ToString()].GetIntNullToZero().ToString("n0");
                    }
                }
                //if (rowIndex != 1 && rowIndex != 0 && columnIndex != 0)
                if (rowIndex != 1 && rowIndex != 0 && columnIndex == 1)
                {
                    if ((item.Control as LabelStyle1).ContentText.Replace(",", "").GetIntNullToZero() > 0)
                    {
                        (item.Control as LabelStyle1).ContentBackColor = Color.Red;
                    }
                    if ((item.Control as LabelStyle1).ContentText.Replace(",", "").GetIntNullToZero() == 0)
                    {
                        (item.Control as LabelStyle1).ContentBackColor = Color.FromArgb(0, 235, 236, 239);
                    }
                }
            }
        }
        //공지사항
        private void Notice()
        {
            //gridM10.AllowTransitionAnimation = DefaultBoolean.False;

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");
            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_MO108010L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            DataTable dt = new DataTable();
            dt = res.GetData(0);

            int pageCount = gridM10.Pages.Count;

            if (dt.Rows.Count > pageCount)
            {
                for (int i = 0; i < dt.Rows.Count - pageCount; i++)
                {
                    NavigationPage page = new NavigationPage();
                    RichEditControl con = new InnerCommentControl();
                    con.Dock = System.Windows.Forms.DockStyle.Fill;
                    con.ActiveViewType = RichEditViewType.Simple;
                    gridM10.Pages.Add(page);
                    page.Controls.Add(con);
                }
            }
            else if (dt.Rows.Count < pageCount)
            {
                for (int i = dt.Rows.Count - 1; i < pageCount; i++)
                {
                    gridM10.Pages.Remove(gridM10.Pages[dt.Rows.Count - 1]);
                }
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                gridM10.Pages[i].Caption = dt.Rows[i]["NOTI_TITLE"].GetNullToEmpty();
                RichEditControl edit = gridM10.Pages[i].Controls.OfType<RichEditControl>().First();

                edit.RtfText = dt.Rows[i]["NOTI_CONTS"].GetNullToEmpty();

            }

            //gridM10.AllowTransitionAnimation = DefaultBoolean.True;
        }

    }
}