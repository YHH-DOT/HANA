#region // Header /////////////////////////////////////////////////////////////
///////////////////////////////////////////////////////////////////////////////
//
// Class Name   : PM410510L10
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
using DevExpress.XtraEditors.Controls;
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
    public partial class PM410510L10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        int rowCount = 0;
        int rowProcCount = 1;
        #endregion

        DataTable dtData = new DataTable();

        List<string> checkeds = new List<string>();
        int curIndex = 0;

        public PM410510L10()
        {
            InitializeComponent();

            controls = lc.GetAllControlsv2(isRecursive: true).Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            this.Shown += PM410510L10_Shown;

            lc.AllowCustomization = true;


        }
        private void PM410510L10_Shown(object sender, EventArgs e)
        {
            SetData();
        }

        #region // 공정불량현황 //
        private void MONTYPE1dATA()
        {

            string strYm = cboChkYm.Text + "-" + cboMm.Text;

            DataRequest req = null;
            DataResult res = null;

            DataParam data = new DataParam();
            data.Add("R_CRUD", "R10");

            DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                .DataTableColumnInputData("V_CHK_YM", strYm);

            req = new DataRequest();
            dynamic sendValue = new ExpandoObject();
            sendValue.USP_PM410510L10_R10 = dtParams;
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
            lcItemProYm.Tag = true;
            lcItemMm.Tag = true;
        }

        private void SetData()
        {
            ShowWait();
            MONTYPE1dATA();

            if (dtData.Rows.Count == 0)
            {
                MsgBox.Show(cboMm.Text + "월 데이터가 존재하지 않습니다.");
                return;
            }
            DataTable dtItem = dtData.DefaultView.ToTable(true, "EQUI_CD").AsEnumerable().Where(row => row["EQUI_CD"].ToString() != "").CopyToDataTable();

            if (dtItem.Rows.Count != 0)
            {
                rowCount = dtItem.Rows.Count;
                rowProcCount = 1;
                foreach (DataRow rowMaster in dtItem.Rows)
                {
                    SbGrid chart = new SbGrid();
                    chart.AutoSize = false;

                    chart.grdList.Init();
                    chart.grdList.Editable = true;
                    chart.grdList.AddColumn("EQUI_NM", "설비명");
                    chart.grdList.AddColumn("ITEM_NM", "제품명");
                    chart.grdList.AddColumn("ITEM_CD", "제품코드", HorzAlignment.Center);
                    chart.grdList.AddColumn("BAD_CD", "불량코드", false);
                    chart.grdList.AddColumn("PBAD_CLS", "공정불량코드", false);
                    //chart.grdList.AddColumn("SHIF_CLS", "주야구분", false); 
                    chart.grdList.AddColumn("BAD_NM", " ", HorzAlignment.Center);
                    chart.grdList.AddColumn("PRO_QTY", "총계", HorzAlignment.Far, FormatType.Numeric, "N2");
                    chart.grdList.AddColumn("01일", "01일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_01", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("02일", "02일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_02", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("03일", "03일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_03", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("04일", "04일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_04", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("05일", "05일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_05", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("06일", "06일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_06", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("07일", "07일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_07", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("08일", "08일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_08", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("09일", "09일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_09", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("10일", "10일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_10", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("11일", "11일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_11", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("12일", "12일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_12", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("13일", "13일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_13", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("14일", "14일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_14", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("15일", "15일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_15", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("16일", "16일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_16", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("17일", "17일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_17", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("18일", "18일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_18", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("19일", "19일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_19", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("20일", "20일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_20", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("21일", "21일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_21", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("22일", "22일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_22", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("23일", "23일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_23", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("24일", "24일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_24", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("25일", "25일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_25", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("26일", "26일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_26", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("27일", "27일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_27", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("28일", "28일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_28", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("29일", "29일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_29", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("30일", "30일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_30", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");
                    chart.grdList.AddColumn("31일", "31일", HorzAlignment.Far, FormatType.Numeric, "N2"); chart.grdList.AddColumn("U_31", " ", HorzAlignment.Far, FormatType.Numeric, "#,####0");

                    for (int i = 1; i < 32; i++)
                    {
                        string cnt = null;
                        cnt = Convert.ToString(i).PadLeft(2, '0');
                        chart.grdList.SetRepositoryItemSpinEdit("U_" + cnt + "", "#,####0", null, true);
                    }

                    chart.grdList.SetEditable(new List<string>
                    {
                        "U_01", "U_02", "U_03", "U_04", "U_05", "U_06", "U_07", "U_08", "U_09", "U_10"
                       ,"U_11", "U_12", "U_13", "U_14", "U_15", "U_16", "U_17", "U_18", "U_19", "U_20"
                       ,"U_21", "U_22", "U_23", "U_24", "U_25", "U_26", "U_27", "U_28", "U_29", "U_30"
                       ,"U_31"
                    });

                    chart.grdList.SetMerge(new List<string>
                    {
                        "EQUI_NM", "ITEM_NM", "ITEM_CD"
                    });

                    chart.grdList.SetWidth("EQUI_NM", 180);
                    chart.grdList.SetWidth("ITEM_CD", 100);
                    chart.grdList.SetWidth("ITEM_NM", 220);
                    chart.grdList.EmptyDataTableBinding(true);
                    chart.grdList.BestFitColumns();

                    chart.grdList.Columns["EQUI_NM"].Fixed = FixedStyle.Left;
                    chart.grdList.Columns["ITEM_NM"].Fixed = FixedStyle.Left;
                    chart.grdList.Columns["ITEM_CD"].Fixed = FixedStyle.Left;
                    chart.grdList.Columns["BAD_NM"].Fixed = FixedStyle.Left;
                    chart.grdList.Columns["PRO_QTY"].Fixed = FixedStyle.Left;

                    chart.grdList.MainView.ShowingEditor += delegate (object sender, CancelEventArgs e)
                    {
                        int ProRow = chart.grdList.MainView.FocusedRowHandle;
                        int RatRow = chart.grdList.MainView.RowCount - 1;
                        if (ProRow == 0 || ProRow == RatRow)
                        {
                            e.Cancel = true;
                        }

                    };

                    DataTable dtTempItem = dtData.AsEnumerable().Where(row => row["EQUI_CD"].ToString() == rowMaster["EQUI_CD"].ToString()).CopyToDataTable();

                    chart.grdList.DataSource = dtTempItem;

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

        private void btnMenuSave_Click(object sender, EventArgs e)
        {
            int totalcnt = 0;

            foreach (SbGrid chart in flwList.Controls.OfType<SbGrid>().ToList())
            {
                Debug.WriteLine("########################" + DateTime.Now.ToString());


                chart.grdList.PostEditor();
                chart.grdList.MainView.UpdateCurrentRow();

                totalcnt = totalcnt + chart.grdList.DataTable.GetStateAddToDataTable().Rows.Count.GetIntNullToZero();

                if ((chart.grdList.DataTable.GetStateAddToDataTable().Rows.Count) == 0)
                    continue;

                DataRequest req = null;
                DataResult res = null;

                try
                {
                    req = new DataRequest();

                    string strYm = cboChkYm.Text + "-" + cboMm.Text;

                    DataTable dtMenus = chart.grdList.DataTable.GetStateAddToDataTable().SetParaRename()
                        .DataTableColumnInputData("R_CRUD", "I10")
                        .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo)
                        .DataTableColumnInputData("V_ORG_NO", GlobalVar.OrgNo)
                        .DataTableColumnInputData("V_STOCK_DATE", strYm);

                    DataTable dtMenusClone = dtMenus.Clone();
                    dtMenusClone.Columns.Add("V_DAY", typeof(string));
                    dtMenusClone.Columns.Add("V_QTY", typeof(Decimal));
                    dtMenusClone.Columns.Add("V_BAD_QTY", typeof(Decimal));


                    foreach (DataRow row in dtMenus.Rows)
                    {
                        foreach (DataColumn col in dtMenus.Columns)
                        {
                            if (col.ColumnName.Contains("_U_"))
                            {
                                if (row[col.ColumnName].GetDecimalNullToZero() != 0)
                                {
                                    DataRow newRow = dtMenusClone.Rows.Add(row.ItemArray);
                                    newRow["V_DAY"] = col.ColumnName.Split('_')[2];
                                    newRow["V_QTY"] = row[col.ColumnName];
                                    newRow["V_BAD_QTY"] = row["V_" + col.ColumnName.Split('_')[2] + "일"];

                                }
                            }

                        }
                    }


                    var removeColumns = dtMenusClone.Columns.OfType<DataColumn>().Where(col => col.ColumnName.Contains("_U_") || col.ColumnName.Contains("일")).ToList();

                    foreach (var col in removeColumns)
                    {
                        dtMenusClone.Columns.Remove(col);
                    }

                    dynamic sendValue = new ExpandoObject();
                    sendValue.USP_PM410510L10_I10 = dtMenusClone;
                    req.ProcParam.sendValue = sendValue;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.GetErrorNumber() == 0)
                        {
                            continue;
                        }

                    }
                    else
                    {
                        ShowErrBox(res.Message, res.ErrorObject);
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

                }

                //if (rowCount == rowProcCount)
                //{
                //    flwList.Controls.Clear();
                //    SetData();
                //}

            }

            if(totalcnt == 0)
            {
                ShowMsgBox("수정된 데이터가 존재하지않습니다.");
            }
            else
            {
                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess"));

                flwList.Controls.Clear();
                SetData();
            }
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
            SbGrid[] controls = flwList.Controls.OfType<SbGrid>().ToArray();
            PrintingSystem ps = new PrintingSystem();
            ps.XlSheetCreated += Ps_XlSheetCreated;

            DevExpress.XtraPrintingLinks.CompositeLink compositeLink = new DevExpress.XtraPrintingLinks.CompositeLink();
            compositeLink.PaperKind = System.Drawing.Printing.PaperKind.Custom;
            if (isExcel)
            {
                compositeLink.CustomPaperSize = new Size(10000, 6000);
            }
            compositeLink.Landscape = true;
            compositeLink.Margins.Bottom = 6;
            compositeLink.Margins.Top = 6;
            compositeLink.Margins.Left = 6;
            compositeLink.Margins.Right = 6;
            //compositeLink.BreakSpace = 600;

            compositeLink.PrintingSystem = ps;

            int i = 0;
            foreach (SbGrid con in controls)
            {
                PrintableComponentLink link1 = new PrintableComponentLink();
               
                link1.Component = con.grdList.MainGrid;
                Link pageBreak = new Link(compositeLink.PrintingSystem);
                pageBreak.CreateDetailArea += (OnCreateAreaEvent);

                
                compositeLink.Links.AddRange(new object[] { link1 });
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

        private void Ps_XlSheetCreated(object sender, XlSheetCreatedEventArgs e)
        {
            e.SheetName = sheetName[e.Index];
        }

       

        private void OnCreateAreaEvent(object sender2, CreateAreaEventArgs e2) {
            e2.Graph.PrintingSystem.InsertPageBreak(0);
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
