#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : MON_TYPE2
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
    public partial class MON_TYPE2 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        public MON_TYPE2()
        {
            InitializeComponent();

            controls = lc.GetAllControls(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            timer1.Tick += timer1_Tick;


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
            gridEx1.AddColumn("TEAM_CLS_NM", "설비");
            gridEx1.AddColumn("T_PDIR_QTY", "지시", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("T_GOD_QTY", "생산", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("T_BAD_QTY", "불량", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("Y_PDIR_QTY", "지시", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("Y_GOD_QTY", "생산", HorzAlignment.Far, FormatType.Numeric, "N0");
            gridEx1.AddColumn("Y_BAD_QTY", "불량", HorzAlignment.Far, FormatType.Numeric, "N0");

            List<string> pC1 = new List<string>() {
                "T_PDIR_QTY",
                "T_GOD_QTY",
                "T_BAD_QTY",
                };

            List<string> pC2 = new List<string>() {
                "Y_PDIR_QTY",
                "Y_GOD_QTY",
                "Y_BAD_QTY",
                };

            gridEx1.BandedView.Bands.Cast<GridBand>().ToList().ForEach(delegate (GridBand band) { band.Caption = ""; });
            gridEx1.BandedView.SetGridBandAddedEx("금일수량", "TO-DAY",
                pC1.ToArray()
                );

            gridEx1.BandedView.SetGridBandAddedEx("전일수량", "YES-DAY",
             pC2.ToArray()

             );


            //gridEx1.SetMerge(new List<string>
            //    {
            //       "ITEM_NM", "T_PDIR_QTY", "ACH_RATE"
            //    });

            gridEx1.SetWidth("TEAM_CLS_NM", 150);
            gridEx1.SetWidth("T_PDIR_QTY", 100);
            gridEx1.SetWidth("T_GOD_QTY", 100);
            gridEx1.SetWidth("T_BAD_QTY", 100);
            gridEx1.SetWidth("Y_PDIR_QTY", 100);
            gridEx1.SetWidth("Y_GOD_QTY", 100);
            gridEx1.SetWidth("Y_BAD_QTY", 100);
            gridEx1.EmptyDataTableBinding(true);
            gridEx1.BestFitColumns();

            MONTYPE1dATA();

        }

        #region // 생산현황 //
        private void MONTYPE1dATA()
        {

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_MONTYPE2_R10 = dtParams;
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

                dtTemp.Columns.Add("TEAM_CLS");
                dtTemp.Columns.Add("TEAM_CLS_NM");
                dtTemp.Columns.Add("T_PDIR_QTY", typeof(int));
                dtTemp.Columns.Add("T_GOD_QTY", typeof(int));
                dtTemp.Columns.Add("T_BAD_QTY", typeof(int));

                foreach (var item in dt.AsEnumerable().Select(item => new { TEAM_CLS = item["TEAM_CLS"].ToString(), TEAM_CLS_NM = item["TEAM_CLS_NM"].ToString() }).Distinct())
                {
                    dtTemp.Rows.Add(item.TEAM_CLS
                        , item.TEAM_CLS_NM
                        , Convert.ToInt32(dt.Compute("SUM(T_PDIR_QTY)", "TEAM_CLS='" + item.TEAM_CLS + "'"))
                        , Convert.ToInt32(dt.Compute("SUM(T_GOD_QTY)", "TEAM_CLS='" + item.TEAM_CLS + "'"))
                        , Convert.ToInt32(dt.Compute("SUM(T_BAD_QTY)", "TEAM_CLS='" + item.TEAM_CLS + "'"))

                        );
                }

                for (int i = 0; i < chartControl1.Series.Count; i++)
                    chartControl1.Series[i].Points.Clear();

                if (dtTemp != null && dtTemp.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtTemp.Rows)
                    {
                        chartControl1.Series[0].Points.Add(new SeriesPoint(dr["TEAM_CLS_NM"].ToString(), Convert.ToInt32(dr["T_PDIR_QTY"])));
                        chartControl1.Series[1].Points.Add(new SeriesPoint(dr["TEAM_CLS_NM"].ToString(), Convert.ToInt32(dr["T_GOD_QTY"])));
                        chartControl1.Series[2].Points.Add(new SeriesPoint(dr["TEAM_CLS_NM"].ToString(), Convert.ToInt32(dr["T_BAD_QTY"])));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        #endregion
        protected override void InitCombo()
        {
        }
        protected override void DataInit()
        {
        }

        private void timData_Tick(object sender, EventArgs e)
        {
            MONTYPE1dATA();
        }
        protected override void DataLoad(object param)
        {
            MONTYPE1dATA();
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
        private void MON_TYPE2_Resize(object sender, EventArgs e)
        {
            // When window state changes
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
            //this.Font = new Font(GlobalVar.FontName, Convert.ToSingle(spnFontSize.EditValue));
            Font font = new Font(GlobalVar.FontName, Convert.ToSingle(spnFontSize.EditValue));
            Font font1 = new Font(GlobalVar.FontName, Convert.ToSingle(spnFontSize.EditValue) + 4);



            DevExpress.Utils.AppearanceObject.DefaultFont = font;



            //lc.Root.AppearanceGroup.Font = font;
            //lc.Root.AppearanceItemCaption.Font = font;
            //lc.Root.PaintAppearanceItemCaption.Font = font;
            //lc.Appearance.Control.Font = font;
            //ucrClock.Font = font1;

            ////DevExpress.XtraEditors.WindowsFormsSettings.DefaultFont = font;

            //foreach (var control in controls)
            //{
            //    if (control.GetType() == typeof(GridEx))
            //    {
            //        GridEx con = control as GridEx;
            //        foreach (AppearanceObject ap in con.MainView.Appearance)
            //            ap.Font = font;
            //        con.Appearance.Font = font;

            //        con.BestFitColumns();
            //    }
            //    else if (control.GetType() == typeof(ChartControl))
            //    {
            //        ChartControl con = control as ChartControl;

            //        foreach (Series item in con.Series)
            //        {
            //            item.Label.Font = font;
            //        }
            //        con.Legend.Font = font;
            //    }
            //    else
            //    {
            //        control.Font = font;
            //    }

            //}

            foreach (var control in controls)
            {
                if (control.GetType() == typeof(GridEx))
                {
                    GridEx con = control as GridEx;

                    con.BestFitColumns();
                }

            }
        }
    }
}