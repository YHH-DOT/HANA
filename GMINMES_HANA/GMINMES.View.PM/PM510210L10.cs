#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : PM510210L10
// Description  : 품질관리(일일 검사-불량현황)
// Created		: 2017.03.28
// Author		: Ahn Kyung Eun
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

#endregion

namespace GMINMES.View.PM
{
    public partial class PM510210L10 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        DataTable dtData = new DataTable();

        List<string> checkeds = new List<string>();
        int curIndex = 0;

        public PM510210L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += PM510210L10_Shown;

            lc.AllowCustomization = true;


        }
        private void PM510210L10_Shown(object sender, EventArgs e)
        {
            SetData();
        }

        #region // 설비 제품현황 //
        private void MONTYPE1dATA()
        {

            string strYm = cboChkYm.Text + "-" + cboMm.Text;

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R20");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                .DataTableColumnInputData("V_CHK_YM", strYm);

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_PM510110L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            DataTable dt = new DataTable();
            dt = res.GetData(0);

            dtData = res.GetData(0);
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

        protected override void LoadForm(object sender, EventArgs e)
        {
            base.LoadForm(sender, e);

        }
        protected override void InitButtons()
        {
            ToolbarVisible(false);

            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Print = false,
            });
        }
        protected override void InitControls()
        {
           InitChart();
           lcItemChkYm.Tag = true;
           lcItemMm.Tag = true;
        }

        private void SetData()
        {
            ShowWait();
            MONTYPE1dATA();

            DataTable dtItem = dtData.DefaultView.ToTable(true, "ITEM_CD");
            if (dtItem.Rows.Count != 0)
            {

                DataTable dt = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1050", GlobalVar.CorpCd);

                foreach (DataRow rowMaster in dtItem.Rows)
                {
                    UcGridAndChart chart = new UcGridAndChart();
                    chart.AutoSize = false;

                    XYDiagram diagram = (XYDiagram)chart.chtData.Diagram;

                    chart.grdList.Init();
                    chart.grdList.Editable = false;
                    chart.grdList.AddColumn("ITEM_NM", "제품명");
                    chart.grdList.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                    chart.grdList.AddColumn("CHK_QTY", "검사수량", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("BAD_RATE", "불량률(%)", HorzAlignment.Far, FormatType.Numeric, "N2");
                    chart.grdList.AddColumn("BAD_NM", "불량내역", HorzAlignment.Center);
                    chart.grdList.AddColumn("01일", "01일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("02일", "02일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("03일", "03일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("04일", "04일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("05일", "05일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("06일", "06일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("07일", "07일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("08일", "08일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("09일", "09일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("10일", "10일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("11일", "11일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("12일", "12일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("13일", "13일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("14일", "14일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("15일", "15일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("16일", "16일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("17일", "17일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("18일", "18일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("19일", "19일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("20일", "20일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("21일", "21일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("22일", "22일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("23일", "23일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("24일", "24일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("25일", "25일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("26일", "26일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("27일", "27일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("28일", "28일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("29일", "29일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("30일", "30일", HorzAlignment.Far, FormatType.Numeric, "N0");
                    chart.grdList.AddColumn("31일", "31일", HorzAlignment.Far, FormatType.Numeric, "N0");


                    chart.grdList.SetMerge(new List<string>
                    {
                    "ITEM_NM", "ITEM_CD", "CHK_QTY", "BAD_RATE"
                    });
                    chart.grdList.SetWidth("ITEM_NM", 220);
                    chart.grdList.SetWidth("BAD_NM", 100);
                    chart.grdList.EmptyDataTableBinding(true);
                    chart.grdList.BestFitColumns();


                    List<Series> list = new List<Series>();
                    foreach (DataRow row in dt.Rows)
                    {
                        DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();
                        DevExpress.XtraCharts.LineSeriesView lineSeriesView1 = new DevExpress.XtraCharts.LineSeriesView();

                        series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                        //series1.Name = Convert.ToString(i).PadLeft(2,'0');
                        series1.Name = row["NM"].ToString();
                        series1.View = lineSeriesView1;

                        list.Add(series1);
                    }

                    chart.chtData.SeriesSerializable = list.ToArray();

                    DataTable dtTempItem = dtData.AsEnumerable().Where(row => row["ITEM_CD"].ToString() == rowMaster["ITEM_CD"].ToString()).CopyToDataTable();

                    chart.grdList.DataSource = dtTempItem;

                    foreach (Series series in chart.chtData.Series)
                    {
                        string badName = series.Name;
                        var badSearch = dtTempItem.AsEnumerable().Where(row => row["BAD_NM"].ToString() == badName);
                        int qty = 0;

                        if (badSearch.Any())
                        {
                            for (int i = 1; i <= 30; i++)
                            {
                                string Yname = Convert.ToString(i).PadLeft(2, '0') + "일";
                                string Vname = cboMm.Text + "/" + Convert.ToString(i).PadLeft(2, '0');
                                qty = badSearch.First()["" + Yname + ""].GetIntNullToZero();
                                series.Points.Add(new SeriesPoint(Vname, qty));
                            }
                        }
                    }


                    flwList.Controls.Add(chart);

                }
            }else
            {
                flwList.Controls.Clear();
                MsgBox.Show("데이터가 존재하지 않습니다.");
            }
            CloseWait();
        }

        protected override void InitGrid()
        {
                 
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
            flwList.Controls.Clear();
            SetData();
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

        private void flwList_SizeChanged(object sender, EventArgs e)
        {
            //flwList.WrapContents
            flwList.SuspendLayout();
            foreach (Control ctrl in flwList.Controls)
            {
                ctrl.Width = flwList.ClientSize.Width;
            }
            flwList.ResumeLayout();

        }

        private void flwList_ControlAdded(object sender, ControlEventArgs e)
        {
                flwList.SetFlowBreak(e.Control as Control, true);
        }

        protected override void ActPreview()
        {
            DevExpress.XtraPrintingLinks.CompositeLink compositeLink = PrintLink(false);
            compositeLink.ShowPreview();
        }

        List<string> sheetName = new List<string>();
        private DevExpress.XtraPrintingLinks.CompositeLink PrintLink(bool isExcel)
        {

            sheetName.Clear();
            UcGridAndChart[] controls = flwList.Controls.OfType<UcGridAndChart>().ToArray();
            PrintingSystem ps = new PrintingSystem();
            ps.XlSheetCreated += Ps_XlSheetCreated;

            DevExpress.XtraPrintingLinks.CompositeLink compositeLink = new DevExpress.XtraPrintingLinks.CompositeLink();
            compositeLink.PaperKind = System.Drawing.Printing.PaperKind.Custom;

            if (isExcel)
            {
                compositeLink.CustomPaperSize = new Size(10000, 3000);
            }
            compositeLink.Landscape = true;
            compositeLink.Margins.Bottom = 6;
            compositeLink.Margins.Top = 6;
            compositeLink.Margins.Left = 6;
            compositeLink.Margins.Right = 6;
            //compositeLink.BreakSpace = 60;

            compositeLink.PrintingSystem = ps;
            int i = 0;

            foreach (UcGridAndChart con in controls)
            {
                PrintableComponentLink link1 = new PrintableComponentLink();
                link1.Component = con.grdList.MainGrid;

                PrintableComponentLink link2 = new PrintableComponentLink();
                link2.Component = con.chtData;

                Link pageBreak = new Link(compositeLink.PrintingSystem);
                pageBreak.CreateDetailArea += (OnCreateAreaEvent);

                compositeLink.Links.AddRange(new object[] { link1, link2 });
                compositeLink.Links.Add(pageBreak);

                i++;
                string sName = "Sheet" + i.ToString();
                if (con.grdList.DataSource != null && con.grdList.DataSource.GetType() == typeof(DataTable))
                {
                    sName = (con.grdList.DataSource as DataTable).Rows[0]["ITEM_CD"].GetNullToEmpty() + "_" + i.ToString();
                }
                sheetName.Add(sName);
            }

            compositeLink.CreateDocument();
            //ps.Document.PrintingSystem.Document.AutoFitToPagesWidth = 1;
            return compositeLink;
        }


        private void OnCreateAreaEvent(object sender2, CreateAreaEventArgs e2) { e2.Graph.PrintingSystem.InsertPageBreak(0); }
        private void Ps_XlSheetCreated(object sender, XlSheetCreatedEventArgs e)
        {
            e.SheetName = sheetName[e.Index];
        }

        protected override void ActExport()
        {
            using (SaveFileDialog savefile = new SaveFileDialog())
            {
                savefile.FileName = this.Text + "_" + DateTime.Now.ToString("yyyyMMdd");

                savefile.InitialDirectory = @"C:\";
                savefile.Title = "Save Grid Excel File";
                savefile.DefaultExt = "xlsx";
                savefile.Filter = "xlsx files (*.xlsx)|*.xlsx";
                if (savefile.ShowDialog() != DialogResult.OK)
                    return;
                string fileName = savefile.FileName;

                DevExpress.XtraPrintingLinks.CompositeLink compositeLink = PrintLink(true);
                XlsxExportOptions opt = new XlsxExportOptions(TextExportMode.Value);
                opt.ExportMode = XlsxExportMode.SingleFilePageByPage;
                compositeLink.ExportToXlsx(fileName, opt);

                Process process = new Process();
                try
                {
                    process.StartInfo.FileName = fileName;
                    process.Start();
                    process.WaitForInputIdle();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

                savefile.Dispose();
            }


        }

    }
}
