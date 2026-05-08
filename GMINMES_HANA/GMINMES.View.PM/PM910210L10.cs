#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : PM910210L10
// Description  : 수입검사조회
// Created		: 2018.08.22
// Author		: 김영회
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
using DevExpress.XtraPrinting;
using DevExpress.XtraCharts;

#endregion

namespace GMINMES.View.PM
{
    public partial class PM910210L10 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        DataTable dtData = new DataTable();

        List<string> checkeds = new List<string>();
        //int curIndex = 0;

        public PM910210L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += PM910210L10_Shown;

            lc.AllowCustomization = true;
        }

        private void PM910210L10_Shown(object sender, EventArgs e)
        {
            DataLoad(null);
        }

        #region // 검사현황 //
        private void MONTYPE1dATA()
        {
        }
        #endregion

        protected override void LoadForm(object sender, EventArgs e)
        {
            base.LoadForm(sender, e);

        }
        protected override void InitButtons()
        {
            ToolbarVisible(false);

            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Save = false,
                SaveAndClose = false,
                SaveAndNew = false,
                Cancel = false,
                Delete = false,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = false,
                Preview = false
            });
        }
        protected override void InitControls()
        {
            //InitChart();
            lcItemChkYm.Tag = true;
            lcItemMm.Tag = true;
        }

        private void SetData()
        {
            ShowWait();
            MONTYPE1dATA();

            //DataTable dtItem = dtData.DefaultView.ToTable(true, "GRP_NO");
            //if (dtItem.Rows.Count != 0)
            //{
            //    try
            //    {

            //        DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM2040", GlobalVar.CorpCd);
            //        dt = dt.AsEnumerable().Where(row => row["CD_V6"].GetNullToEmpty() == "20").CopyToDataTable();
            //        UcGridAndChart chart = new UcGridAndChart();
            //        chart.AutoSize = false;

            //        XYDiagram diagram = (XYDiagram)chart.chtData.Diagram;
            //        diagram.AxisY.Label.TextPattern = "{V}%";

            //        chart.grdList.Init();
            //        chart.grdList.Editable = false;
            //        chart.grdList.AddColumn("GRP_NM", "구분");
            //        chart.grdList.AddColumn("01라인", "01라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("02라인", "02라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("03라인", "03라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("04라인", "04라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("05라인", "05라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("06라인", "06라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("07라인", "07라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("08라인", "08라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("09라인", "09라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("10라인", "10라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("11라인", "11라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("12라인", "12라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("13라인", "13라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("14라인", "14라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("15라인", "15라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("16라인", "16라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("17라인", "17라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("18라인", "18라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("19라인", "19라인", HorzAlignment.Far, FormatType.Numeric, "N0");
            //        chart.grdList.AddColumn("20라인", "20라인", HorzAlignment.Far, FormatType.Numeric, "N0");

            //        chart.grdList.EmptyDataTableBinding(true);

            //        List<Series> list = new List<Series>();
            //        foreach (DataRow row in dt.Rows)
            //        {
            //            DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
            //            DevExpress.XtraCharts.LineSeriesView lineSeriesView1 = new DevExpress.XtraCharts.LineSeriesView();
            //            SideBySideBarSeriesView sideBySideBarSeriesView = new SideBySideBarSeriesView();

            //            //sideBySideBarSeriesView.BarWidth = 10.0;
            //            series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;                        
            //            series1.Name = row["NM"].ToString();
            //            series1.View = lineSeriesView1; // sideBySideBarSeriesView;

            //            list.Add(series1);
            //        }

            //        chart.chtData.SeriesSerializable = list.ToArray();

            //        DataTable dtTempItem = dtData.AsEnumerable().CopyToDataTable();

            //        chart.grdList.DataSource = dtTempItem;

            //        //마지막날 구하기
            //        int dayInMonth = DateTime.DaysInMonth(Convert.ToInt32(cboChkYm.Text), Convert.ToInt32(cboMm.Text));

            //        foreach (Series series in chart.chtData.Series)
            //        {
            //            string badName = series.Name;
            //            var badSearch = dtTempItem.AsEnumerable().Where(row => row["GRP_NM"].ToString() == "가동율");
            //            int qty = 0;

            //            if (badSearch.Any())
            //            {

            //                for (int i = 1; i <= 20; i++)
            //                {
            //                    string Yname = Convert.ToString(i).PadLeft(2, '0') + "라인";
            //                    string Vname = cboMm.Text + "/" + Convert.ToString(i).PadLeft(2, '0');

            //                    qty = badSearch.First()["" + Yname + ""].GetIntNullToZero();
            //                    series.Points.Add(new SeriesPoint(Yname, qty));
            //                }
            //                //qty = badSearch.First()["" + badName + ""].GetIntNullToZero();
            //                //series.Points.Add(new SeriesPoint(badName, qty));                            
            //            }
            //        }

            //        flwList.Controls.Add(chart);
            //        flwList_SizeChanged(null, null);
            //        chart.grdList.BestFitColumns();
            //    }
            //    catch (Exception ex)
            //    {
            //        ShowErrBox(ex);
            //    }


            //}
            //else
            //{
            //    flwList.Controls.Clear();
            //    MsgBox.Show("데이터가 존재하지 않습니다.");
            //}
            //CloseWait();
        }

        protected override void InitGrid()
        {
            gridEx.Init();
            gridEx.AddColumn("EQUI_CLS_NM", "설비분류", HorzAlignment.Center);
            gridEx.AddColumn("EQUI_CD", "설비코드", HorzAlignment.Center);
            gridEx.AddColumn("EQUI_NM", "설비명", HorzAlignment.Center);
            gridEx.AddColumn("RUN", "가동시간", HorzAlignment.Far);
            gridEx.AddColumn("NRU", "비가동시간", HorzAlignment.Far);
            gridEx.AddColumn("TOT", "합계", HorzAlignment.Far);
            gridEx.AddColumn("RAT", "가동율", HorzAlignment.Far);

            gridEx.SetWidth("TOT", 80);
            gridEx.SetWidth("RAT", 80);

            gridEx.SetMerge(new List<string>
                {
                   "EQUI_CLS_NM"
                });

        }
        protected override void InitCombo()
        {
            DataTable tb = new DataTable();
            tb.Columns.Add("code", typeof(string));
            tb.Columns.Add("name", typeof(string));

            DataRow dr = tb.NewRow();
            dr["code"] = "";
            dr["name"] = "선택";
            tb.Rows.Add(dr);

            for (int i = 2015; i < 2041; i++)
            {
                dr = tb.NewRow();
                dr["code"] = i.ToString();
                dr["name"] = i.ToString();
                tb.Rows.Add(dr);
            }

            cboChkYm.DisplayMember = "name";
            cboChkYm.ValueMember = "code";
            cboChkYm.DataSource = tb;

            DataTable tb2 = new DataTable();
            tb2.Columns.Add("code", typeof(string));
            tb2.Columns.Add("name", typeof(string));

            DataRow dr2 = tb2.NewRow();
            dr2["code"] = "";
            dr2["name"] = "선택";
            tb2.Rows.Add(dr2);

            for (int i = 1; i < 13; i++)
            {
                string strMm = "0" + i.ToString();
                strMm = strMm.Substring(strMm.Length - 2, 2);

                dr2 = tb2.NewRow();
                dr2["code"] = strMm;
                dr2["name"] = strMm;            // i.ToString();
                tb2.Rows.Add(dr2);
            }

            cboMm.Init();
            cboMm.DisplayMember = "name";
            cboMm.ValueMember = "code";
            cboMm.DataSource = tb2;
        }
        protected override void DataInit()
        {
            cboChkYm.EditValue = System.DateTime.Today.Year;
            cboMm.EditValue = System.DateTime.Today.Month.ToString("00");
        }


        protected override void DataLoad(object param)
        {
            //flwList.Controls.Clear();
            //SetData();
            DataRequest req = null;
            DataResult res = null;
            try
            {
            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");

            //마지막날 구하기
            int dayInMonth = DateTime.DaysInMonth(Convert.ToInt32(cboChkYm.Text), Convert.ToInt32(cboMm.Text));

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                .DataTableColumnInputData("V_STUS_STDT", cboChkYm.Text + "-" + cboMm.Text + "-01")
                .DataTableColumnInputData("V_STUS_ENDT", cboChkYm.Text + "-" + cboMm.Text + "-" + dayInMonth);

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_PM910210L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

                Chart.Series.Clear();
         
             Series series1 = new Series("가동시간", ViewType.Bar);
             Chart.Series.Add(series1);
             series1.DataSource = res.GetData(0);

             Series series2 = new Series("비가동시간", ViewType.Bar);
             Chart.Series.Add(series2);
             series2.DataSource = res.GetData(0);

             Series series3 = new Series( "가동율", ViewType.Line);
             Chart.Series.Add(series3);
             series3.DataSource = res.GetData(0);
                
             series1.ArgumentDataMember = res.GetData(0).Columns["EQUI_NM"].ColumnName;
             series1.ValueDataMembers.AddRange(new string[] { res.GetData(0).Columns["RUN"].ColumnName });

                series2.ArgumentDataMember = res.GetData(0).Columns["EQUI_NM"].ColumnName;
                series2.ValueDataMembers.AddRange(new string[] { res.GetData(0).Columns["NRU"].ColumnName });

                series3.ArgumentDataMember = res.GetData(0).Columns["EQUI_NM"].ColumnName;
                series3.ValueDataMembers.AddRange(new string[] { res.GetData(0).Columns["RAT"].ColumnName });




                if (!res.IsError)
            {
                gridEx.DataSource = res.GetData(0);
                gridEx.CurrentRecords = (res.GetData(0) == null) ? 0 : res.GetData(0).Rows.Count;
                    // gridEx.TotalRecords = Convert.ToInt32(res.GetData(0).Rows.Count == 0 ? 0 : res.GetData(0).Rows[0]["TOTAL_CNT"]);
                    //gridEx.SetPaging();
                    //gridEx.BestFitColumns();
                    //SetRecords(gridEx.TotalRecords, gridEx.CurrentRecords);
                    SetChart();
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
                CloseWait();
            }
        }

        private void SetChart()
        {

        }
    }
}




    //private void InitChart()
    //{
    //    try
    //    {


    //    }
    //    catch (Exception ex)
    //    {
    //        ShowErrBox(ex);
    //    }
    //}


    //FormWindowState LastWindowState = FormWindowState.Minimized;

    //private void flwList_SizeChanged(object sender, EventArgs e)
    //{
    //    //flwList.WrapContents
    //    flwList.SuspendLayout();
    //    foreach (Control ctrl in flwList.Controls)
    //    {
    //        ctrl.Width = flwList.ClientSize.Width;
    //        ctrl.Height = flwList.ClientSize.Height;
    //    }
    //    flwList.ResumeLayout();
    //}

    //private void flwList_ControlAdded(object sender, ControlEventArgs e)
    //{
    //        flwList.SetFlowBreak(e.Control as Control, true);
    //}

    //protected override void ActPreview()
    //{
    //    DevExpress.XtraPrintingLinks.CompositeLink compositeLink = PrintLink(false);
    //    compositeLink.ShowPreview();
    //}

    //List<string> sheetName = new List<string>();
    //private DevExpress.XtraPrintingLinks.CompositeLink PrintLink(bool isExcel)
    //{

    //    sheetName.Clear();
    //    UcGridAndChart[] controls = flwList.Controls.OfType<UcGridAndChart>().ToArray();
    //    PrintingSystem ps = new PrintingSystem();
    //    ps.XlSheetCreated += Ps_XlSheetCreated;

    //    DevExpress.XtraPrintingLinks.CompositeLink compositeLink = new DevExpress.XtraPrintingLinks.CompositeLink();
    //    compositeLink.PaperKind = System.Drawing.Printing.PaperKind.Custom;

    //    if (isExcel)
    //    {
    //        compositeLink.CustomPaperSize = new Size(10000, 3000);
    //    }
    //    compositeLink.Landscape = true;
    //    compositeLink.Margins.Bottom = 6;
    //    compositeLink.Margins.Top = 6;
    //    compositeLink.Margins.Left = 6;
    //    compositeLink.Margins.Right = 6;
    //    //compositeLink.BreakSpace = 60;

    //    compositeLink.PrintingSystem = ps;
    //    int i = 0;

    //    foreach (UcGridAndChart con in controls)
    //    {
    //        PrintableComponentLink link1 = new PrintableComponentLink();
    //        link1.Component = con.grdList.MainGrid;

    //        PrintableComponentLink link2 = new PrintableComponentLink();
    //        link2.Component = con.chtData;

    //        Link pageBreak = new Link(compositeLink.PrintingSystem);
    //        pageBreak.CreateDetailArea += (OnCreateAreaEvent);

    //        compositeLink.Links.AddRange(new object[] { link1, link2 });
    //        compositeLink.Links.Add(pageBreak);

    //        i++;
    //        string sName = "Sheet" + i.ToString();
    //        if (con.grdList.DataSource != null && con.grdList.DataSource.GetType() == typeof(DataTable))
    //        {
    //            sName = (con.grdList.DataSource as DataTable).Rows[0]["BAD_CD"].GetNullToEmpty() + "_" + i.ToString();
    //        }
    //        sheetName.Add(sName);
    //    }

    //    compositeLink.CreateDocument();
    //    //ps.Document.PrintingSystem.Document.AutoFitToPagesWidth = 1;
    //    return compositeLink;
    //}


    //private void OnCreateAreaEvent(object sender2, CreateAreaEventArgs e2) { e2.Graph.PrintingSystem.InsertPageBreak(0); }
    //private void Ps_XlSheetCreated(object sender, XlSheetCreatedEventArgs e)
    //{
    //    e.SheetName = sheetName[e.Index];
    //}

    //protected override void ActExport()
    //{
    //    using (SaveFileDialog savefile = new SaveFileDialog())
    //    {
    //        savefile.FileName = this.Text + "_" + DateTime.Now.ToString("yyyyMMdd");

    //        savefile.InitialDirectory = @"C:\";
    //        savefile.Title = "Save Grid Excel File";
    //        savefile.DefaultExt = "xlsx";
    //        savefile.Filter = "xlsx files (*.xlsx)|*.xlsx";
    //        if (savefile.ShowDialog() != DialogResult.OK)
    //            return;
    //        string fileName = savefile.FileName;

    //        DevExpress.XtraPrintingLinks.CompositeLink compositeLink = PrintLink(true);
    //        XlsxExportOptions opt = new XlsxExportOptions(TextExportMode.Value);
    //        opt.ExportMode = XlsxExportMode.SingleFilePageByPage;
    //        compositeLink.ExportToXlsx(fileName, opt);

    //        Process process = new Process();
    //        process.StartInfo.FileName = fileName;
    //        process.Start();

    //        savefile.Dispose();
    //    }
    //}

    
