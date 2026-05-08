#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : PM510110L10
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
    public partial class PM510110L10 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        DataTable dtData = new DataTable();

        List<string> checkeds = new List<string>();
        int curIndex = 0;

        public PM510110L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += PM510110L10_Shown;

            lc.AllowCustomization = true;


        }
        private void PM510110L10_Shown(object sender, EventArgs e)
        {
            SetData();
        }

        #region // 설비 제품현황 //
        private void MONTYPE1dATA()
        {

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                .DataTableColumnInputData("V_CHK_DT_ST", datChkDt.DateFrEdit.EditValue)
                .DataTableColumnInputData("V_CHK_DT_ED", datChkDt.DateToEdit.EditValue);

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
            datChkDt.EditFrValue = DateTime.Now.ToString("yyyy-MM-dd");
            datChkDt.EditToValue = DateTime.Now.ToString("yyyy-MM-dd");

            InitChart();
        }

        private void SetData()
        {
            ShowWait();
            MONTYPE1dATA();
            if (dtData.Rows.Count != 0)
            {

                DataTable dtItekkm = dtData.DefaultView.ToTable(true, "EQUI_CD");

                if (dtItekkm.Rows.Count == 1 && dtData.DefaultView.ToTable(true, "EQUI_CD").ToString() == "")
                {
                    MsgBox.Show("데이터가 존재하지 않습니다.");
                    return;
                }
                DataTable dtItem = dtData.DefaultView.ToTable(true, "EQUI_CD").AsEnumerable().Where(row => row["EQUI_CD"].ToString() != "").CopyToDataTable();
                //DataTable dtItem = dtData.DefaultView.ToTable(true, "EQUI_CD").AsEnumerable().CopyToDataTable();
                foreach (DataRow rowMaster in dtItem.Rows)
                {
                    UcPivotGridAndChart chart = new UcPivotGridAndChart();

                    DataTable dt = dtData.DefaultView.ToTable(true, "EQUI_CD", "SERIAL_LOT_NO").AsEnumerable().Where(row => row["EQUI_CD"].ToString() != "" && row["SERIAL_LOT_NO"].ToString() != "").CopyToDataTable();
                    //DataTable dt = dtData.DefaultView.ToTable(true, "EQUI_CD", "SERIAL_LOT_NO").AsEnumerable().Where(row => row["SERIAL_LOT_NO"].ToString() != "").CopyToDataTable();

                    chart.grdList.DataSource = dtData.AsEnumerable().Where(row => row["EQUI_CD"].ToString() == rowMaster["EQUI_CD"].ToString()).CopyToDataTable();


                    DataTable dtBad = (chart.grdList.DataSource as DataTable).DefaultView.ToTable(true, "BAD_NM");


                    DataTable dtBad2 = new DataTable();
                    dtBad2.Columns.Add("BAD_NM");
                    dtBad2.Columns.Add("BAD_QTY", typeof(string));


                    foreach (DataRow rowBad in dtBad.Rows)
                    {
                        var sel = (chart.grdList.DataSource as DataTable).AsEnumerable().Where(rowTemp => rowTemp["BAD_NM"].ToString() == rowBad["BAD_NM"].ToString());
                        if (sel.Any())
                        {
                            dtBad2.Rows.Add(rowBad["BAD_NM"].ToString(), string.Format("{0:#,###}", sel.Sum(rowTemp => rowTemp["BAD_QTY"].GetIntNullToZero())));
                        }
                        else
                        {
                            dtBad2.Rows.Add(rowBad["BAD_NM"].ToString(), 0);
                        }

                    }

                    List<Series> list = new List<Series>();
                    foreach (DataRow row in dt.AsEnumerable().Where(row => row["EQUI_CD"].ToString() == rowMaster["EQUI_CD"].ToString()))
                    {
                        DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series();

                        series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                        series1.Name = row["SERIAL_LOT_NO"].ToString();

                        list.Add(series1);
                    }

                    chart.chtData.SeriesSerializable = list.ToArray();

                    DataTable dtTempItem = dtData.AsEnumerable().Where(row => row["EQUI_CD"].ToString() == rowMaster["EQUI_CD"].ToString()).CopyToDataTable();

                    foreach (Series series in chart.chtData.Series)
                    {
                        DataTable badNm = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PM1050", GlobalVar.CorpCd);
                        foreach (DataRow cnt in badNm.Rows)
                        {
                            string SnoName = series.Name;
                            string BadName = cnt["NM"].ToString();

                            var badSearch = dtTempItem.AsEnumerable().Where(row => row["SERIAL_LOT_NO"].ToString() == SnoName && row["BAD_NM"].ToString() == BadName);
                            int qty = 0;
                            if (badSearch.Any())
                            {
                                qty = badSearch.First()["BAD_QTY"].GetIntNullToZero();
                            }
                            series.Points.Add(new SeriesPoint(BadName, qty));
                        }

                    }

                    flwList.Controls.Add(chart);
                }
            }
            else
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
        }
        protected override void DataInit()
        {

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
            UcPivotGridAndChart[] controls = flwList.Controls.OfType<UcPivotGridAndChart>().ToArray();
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
            foreach (UcPivotGridAndChart con in controls)
            {
                PrintableComponentLink link1 = new PrintableComponentLink();
                link1.Component = con.grdList;

                PrintableComponentLink link2 = new PrintableComponentLink();
                link2.Component = con.chtData;

                Link pageBreak = new Link(compositeLink.PrintingSystem);
                pageBreak.CreateDetailArea += (OnCreateAreaEvent);

                compositeLink.Links.Add(link1);
                compositeLink.Links.Add(link2);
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

        private void OnCreateAreaEvent(object sender2, CreateAreaEventArgs e2)
        {
            e2.Graph.PrintingSystem.InsertPageBreak(0);
        }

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
