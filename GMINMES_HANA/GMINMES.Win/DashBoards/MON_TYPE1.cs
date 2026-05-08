#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : MON_TYPE1
// Description  : 모니터링 타입1(라인 현황, 제품 재고 현황) 씨앤씨컴
// Created		: 2016.12.05
// Author		: Kang Sang Kyu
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
using DevExpress.XtraGrid.Views.BandedGrid;

#endregion

namespace GMINMES.Win
{
    public partial class MON_TYPE1 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        List<string> checkeds = new List<string>();
        int curIndex = 0;

        public MON_TYPE1()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
            this.FormClosing += MON_TYPE1_FormClosing;

            timData.Interval = spnRefresh.EditValue.GetIntNullToZero() * 1000;
            timShift.Interval = spnShiftTerm.EditValue.GetIntNullToZero() * 1000;

            timer1.Start();
            timer1.Tick += timer1_Tick;
            rdoViewType.Click += rdoViewType_Click;
            chkViews.ItemCheck += ChkViews_ItemCheck;
            this.Shown += MON_TYPE1_Shown;

            lc.AllowCustomization = true;
            checkeds = chkViews.Items.Where(item => item.CheckState == CheckState.Checked).Select(item => item.Value.GetNullToEmpty()).ToList();

        }

        private void MON_TYPE1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            timShift.Stop();
            timData.Stop();
        }

        private void ChkViews_ItemCheck(object sender, DevExpress.XtraEditors.Controls.ItemCheckEventArgs e)
        {
            checkeds = chkViews.Items.Where(item => item.CheckState == CheckState.Checked).Select(item => item.Value.GetNullToEmpty()).ToList();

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

        private void MON_TYPE1_Shown(object sender, EventArgs e)
        {
            timData.Start();
            timShift.Start();
        }

        #region // 설비 제품현황 //
        private void MONTYPE1dATA()
        {

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_MONTYPE_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            DataTable dt = new DataTable();
            dt = res.GetData(0);

            gridEx1.DataSource = res.GetData(0);
            gridEx1.BestFitColumns();

            DrawChart1(dt);
        }
        private void DrawChart1(DataTable dt)
        {
            try
            {
                DataTable dtTemp = new DataTable();

                dtTemp.Columns.Add("EQUI_CD");
                dtTemp.Columns.Add("EQUI_NM");
                dtTemp.Columns.Add("A_PRO_QTY", typeof(int));
                dtTemp.Columns.Add("D_PRO_QTY", typeof(int));
                dtTemp.Columns.Add("T_PDIR_QTY", typeof(int));
                dtTemp.Columns.Add("ACH_RATE", typeof(int));
                dtTemp.Columns.Add("BAD_RATE", typeof(int));

                foreach (var item in dt.AsEnumerable().Select(item => new { EQUI_CD = item["EQUI_CD"].ToString(), EQUI_NM = item["EQUI_NM"].ToString() }).Distinct())
                {
                    dtTemp.Rows.Add(item.EQUI_CD
                        , item.EQUI_NM
                        , Convert.ToInt32(dt.Compute("SUM(A_PRO_QTY)", "EQUI_CD='" + item.EQUI_CD + "'"))
                        , Convert.ToInt32(dt.Compute("SUM(D_PRO_QTY)", "EQUI_CD='" + item.EQUI_CD + "'"))
                        , Convert.ToInt32(dt.Compute("SUM(T_PDIR_QTY)", "EQUI_CD='" + item.EQUI_CD + "'"))
                        , Convert.ToInt32(dt.Compute("SUM(ACH_RATE)", "EQUI_CD='" + item.EQUI_CD + "'"))
                        , Convert.ToInt32(dt.Compute("SUM(BAD_RATE)", "EQUI_CD='" + item.EQUI_CD + "'")));
                }

                for (int i = 0; i < chartControl1.Series.Count; i++)
                    chartControl1.Series[i].Points.Clear();

                if (dtTemp != null && dtTemp.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtTemp.Rows)
                    {
                        chartControl1.Series[0].Points.Add(new SeriesPoint(dr["EQUI_NM"].ToString(), Convert.ToDecimal(dr["A_PRO_QTY"])));
                        chartControl1.Series[1].Points.Add(new SeriesPoint(dr["EQUI_NM"].ToString(), Convert.ToDecimal(dr["D_PRO_QTY"])));
                        chartControl1.Series[2].Points.Add(new SeriesPoint(dr["EQUI_NM"].ToString(), Convert.ToDecimal(dr["ACH_RATE"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion

        #region // 제품 재고현황 //
        private void MONTYPE2dATA()
        {

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R20");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_MONTYPE_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            DataTable dt = new DataTable();
            dt = res.GetData(0);

            gridEx2.DataSource = res.GetData(0);
            gridEx2.BestFitColumns();

            DrawChart2(dt);
        }
        private void DrawChart2(DataTable dt)
        {
            try
            {
                for (int i = 0; i < chartControl2.Series.Count; i++)
                    chartControl2.Series[i].Points.Clear();

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        chartControl2.Series[0].Points.Add(new SeriesPoint(dr["ITEM_NM"].ToString(), Convert.ToDecimal(dr["JQTY"])));
                        chartControl2.Series[1].Points.Add(new SeriesPoint(dr["ITEM_NM"].ToString(), Convert.ToDecimal(dr["EDIR_QTY"])));
                        chartControl2.Series[2].Points.Add(new SeriesPoint(dr["ITEM_NM"].ToString(), Convert.ToDecimal(dr["QTY"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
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


        protected override void LoadForm(object sender, EventArgs e)
        {
            base.LoadForm(sender, e);

            timer1.Interval = 1000;
            timer1.Enabled = true;
            timer1.Start();
        }
        protected override void InitButtons()
        {
            ToolbarVisible(false);
        }
        protected override void InitControls()
        {
            InitChart();
        }
        protected override void InitGrid()
        {
            gridEx1.Init();
            gridEx1.Editable = false;
            gridEx1.AddColumn("ITEM_NM", "제품명");
            gridEx1.AddColumn("ITEM_CD", "제품코드");
            gridEx1.AddColumn("EQUI_NM", "설비");
            gridEx1.AddColumn("A_PRO_QTY", "누적생산수량", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("D_PRO_QTY", "금일생산수량", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("T_PDIR_QTY", "누적지시수량", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("ACH_RATE", "달성률(%)", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("BAD_RATE", "불량공정률(%)", HorzAlignment.Far, FormatType.Numeric, "N1");

            gridEx1.SetMerge(new List<string>
                {
                   "ITEM_NM", "T_PDIR_QTY", "ACH_RATE"
                });

            gridEx1.SetWidth("ITEM_NM", 250);
            gridEx1.SetWidth("EQUI_NM", 130);
            gridEx1.EmptyDataTableBinding(true); 
            gridEx1.BestFitColumns();

            gridEx2.Init();
            gridEx2.ShowGroupPanel = false;
            gridEx2.Editable = false;
            gridEx2.AddColumn("ITEM_NM", "제품명");
            gridEx2.AddColumn("ITEM_CD", "제품코드");
            gridEx2.AddColumn("JQTY", "재고", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx2.AddColumn("EDIR_QTY", "출하지시", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx2.AddColumn("QTY", "납품", HorzAlignment.Far, FormatType.Numeric, "N0");

            gridEx2.EmptyDataTableBinding(true);
            gridEx2.BestFitColumns();

            MONTYPE1dATA();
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
        private void MON_TYPE1_Resize(object sender, EventArgs e)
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

        private void ucrClock_DoubleClick(object sender, EventArgs e)
        {
            //if (this.IsMdiChild == true)
            //{
            //    //this.MdiParent
            //}

            //this.MdiParent = null;


            //(this.MdiParent as MainForm).MdiManager.FloatForms()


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

            //if (this.WindowState == FormWindowState.Maximized)
            //{
            //    this.WindowState = FormWindowState.Normal;
            //}
            //else
            //{
            //    this.WindowState = FormWindowState.Maximized;
            //}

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
            MONTYPE1dATA();
            MONTYPE2dATA();
        }

        private void timShift_Tick(object sender, EventArgs e)  // 제품재고현황화면 조절
        {
            
            if (rdoViewType.EditValue.ToString() == "A")
            {
                if (checkeds.Count == 1)
                {
                    lcGroupLine.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    lcGroupPrdt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

                    foreach (var item in lcGroupBase.Items.OfType<LayoutControlGroup>().Where(item => (checkeds.Contains(item.Name))))
                    {
                        item.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }

                }
                else if (checkeds.Count == 2)
                {
                    if (lcGroupLine.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                    {
                        lcGroupLine.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        lcGroupPrdt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }
                    else
                    {
                        lcGroupLine.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        lcGroupPrdt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    }
                }
                else
                {
                    lcGroupLine.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    lcGroupPrdt.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                }
            }
               
            //lcGroupLine.BestFit();
            //lcGroupPrdt.BestFit();

            //lc.RestoreLayoutFromXml("layout_MON_TYPE1.xml");
        }

        #region // 쉬프트&전체보기
        void rdoViewType_Click(object sender, EventArgs e)
        {
            if (rdoViewType.EditValue.ToString() == "A")
            {
                timShift.Start();
            }
            else if (rdoViewType.EditValue.ToString() == "B")
            {
                timShift.Stop();
       
                var chekcedLayouts =lcGroupBase.Items.OfType<LayoutControlGroup>().Where(item => (checkeds.Contains(item.Name)));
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
        }
        #endregion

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
            lc.SaveLayoutToXml("layout_MON_TYPE1.xml");
        }
    }
}