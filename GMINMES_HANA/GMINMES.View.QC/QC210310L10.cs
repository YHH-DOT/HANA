#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : QC210310L10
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

#endregion

namespace GMINMES.View.QC
{
    public partial class QC210310L10 : BaseForm
    {
        #region Member
        Control[] controls = null;

        #endregion

        DataTable dtData = new DataTable();

        List<string> checkeds = new List<string>();
        //int curIndex = 0;

        public QC210310L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += QC210310L10_Shown;

            lc.AllowCustomization = true;
        }

        private void QC210310L10_Shown(object sender, EventArgs e)
        {
            SetData();
        }

        private void cboMm_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetData();
        }

        #region // 검사현황 //
        private void MONTYPE1dATA()
        {
            //년월
            string strYm = cboChkYm.Text + "-" + cboMm.Text;

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                .DataTableColumnInputData("V_CHK_YM", strYm);

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_QC210310L10_R10 = dtParams;
            req.ProcParam.sendValue = sendValue;
            res = ServerProcRequest(req);

            DataTable dt = new DataTable();
            dt = res.GetData(0);

            dtData = res.GetData(0);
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
           InitChart();
           lcItemChkYm.Tag = true;
           lcItemMm.Tag = true;
        }

        private void SetData()
        {
            ShowWait();
            MONTYPE1dATA();

            DataTable dtItem = dtData.DefaultView.ToTable(true, "ITEM_NM");
            if (dtItem.Rows.Count != 0)
            {
                
                UcGridAndChart chart = new UcGridAndChart();
                chart.AutoSize = false;
                

                chart.grdList.Init();
                chart.grdList.Editable = false;
                chart.grdList.AddColumn("ITEM_NM", "품목명", HorzAlignment.Center);
                chart.grdList.AddColumn("ITEM_RV", "리비전", false);
                chart.grdList.AddColumn("LOSS_QTY", "LOSS수량");                

                chart.grdList.EmptyDataTableBinding(true);
                int chasu = 0;
                DevExpress.XtraCharts.Series series1 = new DevExpress.XtraCharts.Series("LOSS수량", ViewType.Line);
                foreach (DataRow row in dtData.Rows)
                {                    
                    double yy = Convert.ToDouble(row["LOSS_QTY"]);
                    series1.Label.TextPattern = "{V:n2}";
                    series1.Points.Add(new SeriesPoint(row["ITEM_NM"].ToString() +" , " + row["ITEM_RV"].ToString(), yy));
                    series1.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                    chasu += 1;
                }

                chart.chtData.Series.Clear();
                chart.chtData.Series.Add(series1);
                
                DataTable dtTempItem = dtData.AsEnumerable().CopyToDataTable();

                chart.grdList.DataSource = dtTempItem;
                

                flwList.Controls.Add(chart);
                flwList_SizeChanged(null, null);
                chart.grdList.BestFitColumns();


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


        //FormWindowState LastWindowState = FormWindowState.Minimized;

        private void flwList_SizeChanged(object sender, EventArgs e)
        {
            //flwList.WrapContents
            flwList.SuspendLayout();
            foreach (Control ctrl in flwList.Controls)
            {
                ctrl.Width = flwList.ClientSize.Width;
                ctrl.Height = flwList.ClientSize.Height;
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
                    sName = (con.grdList.DataSource as DataTable).Rows[0]["ITEM_NM"].GetNullToEmpty() + "_" + i.ToString();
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
                process.StartInfo.FileName = fileName;
                process.Start();

                savefile.Dispose();
            }
        }

        #region 버튼 이벤트

        #endregion

        
    }
}
