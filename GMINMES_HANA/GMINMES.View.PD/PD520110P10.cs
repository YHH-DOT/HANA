#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD520110P10
// Description  : 인수증 출력물
// Create By    : 2017-11-21 Kang Sang Kyu
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.NativeBricks;
using DevExpress.XtraReports.UI;
using GMINMES.Models;
using GMINMES.View.Bases;
using GMINMES.Util;
using GMINMES.View.Helper;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.View;

namespace GMINMES.View.PD
{
    public partial class PD520110P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public bool OrgDocument { get; set; } = true;
        public PD520110P10()
        {
            InitializeComponent();
        }

        List<SubReportInfo> mSubReportInfos = new List<SubReportInfo>();


        public static void PD210210P10(DataParam parameters, bool isPrint = true, bool isPreView = false)
        {
            try
            {
                List<SendDataV2> list = new List<SendDataV2>();

                list.Add(new SendDataV2("USP_PD520110P10_R10", parameters.GetDictionaryToDataTable().SetParaRename()));
                ReturnData rtn = ProcCall(list);

                if (rtn.success)
                {
                    DataSet ds = new DataSet();
                    ds.Tables.Add(rtn.data.GetData(0));
                    ds.Tables.Add(rtn.data.GetData(1));
                    ds.Tables[1].Columns.Add("EXT_COL1");
                    // Relations 및 PrimaryKey 정의
                    ds.Tables[0].TableName = "MST";
                    ds.Tables[1].TableName = "SUB";
                    ds.Tables[0].PrimaryKey = new DataColumn[] { ds.Tables[0].Columns["EDIR_NO"] };
                    ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["EDIR_NO"], ds.Tables[1].Columns["EDIR_SQ"] };

                    #region 빈 로우 추가(공간확보)

                    // 최소 로우 숫자
                    int detailEmptyRowMaxCount = 13;

                    foreach (DataRow masterRow in ds.Tables[0].Rows)
                    {
                        int subRowCount = ds.Tables[1].AsEnumerable()
                            .Count(row => row["EDIR_NO"].GetNullToEmpty() == masterRow["EDIR_NO"].GetNullToEmpty());
                        if (subRowCount < detailEmptyRowMaxCount)
                        {
                            int addCount = detailEmptyRowMaxCount - subRowCount;

                            for (int i = 0; i < addCount; i++)
                            {
                                DataRow newRow = ds.Tables[1].NewRow();

                                //ds.Tables[1].PrimaryKey = new DataColumn[] { ds.Tables[1].Columns["SCLO_NO"], ds.Tables[1].Columns["EIOB_NO"], ds.Tables[1].Columns["SCLO_DT"], ds.Tables[1].Columns["EIOB_SQ"] };

                                newRow["EDIR_SQ"] = Guid.NewGuid().ToString().ToUpper().GetHashCode();

                                newRow["EDIR_NO"] = masterRow["EDIR_NO"].GetNullToEmpty();
                                //if (i == 0)
                                //{
                                //    newRow["ITEM_SIZE"] = "===== 이하여백 =====";
                                //}

                                ds.Tables[1].Rows.Add(newRow);
                            }
                        }
                    }
                    #endregion

                    ds.Relations.Add("MST_SUB", ds.Tables[0].Columns["EDIR_NO"], ds.Tables[1].Columns["EDIR_NO"]);

                    #region RowSpan을 위해
                    foreach (DataRow masterRow in ds.Tables[0].Rows)
                    {
                        var rows = masterRow.GetChildRows("MST_SUB").Select((r, i) => new { Row = r, Index = i });

                        foreach (DataRow row in rows.Take(6).Select(row => row.Row).ToList())
                        {
                            row["EXT_COL1"] =
                                $"{masterRow["REGN_CLS_NM"].GetNullToEmpty()}{Environment.NewLine}{masterRow["REQ_POSI"].GetNullToEmpty()}";
                        }

                        rows.First(row => row.Index == 6).Row["EXT_COL1"] = "비고";

                        foreach (DataRow row in rows.Skip(7).Select(row => row.Row).ToList())
                        {
                            row["EXT_COL1"] = string.IsNullOrEmpty(masterRow["REMK"].GetNullToEmpty())
                                ? " "
                                : $"{masterRow["REMK"].GetNullToEmpty()}";
                        }

                    }
                    #endregion

                    PD520110P10 rac = new PD520110P10();
                    rac.DataSource = ds;
                    PageSetting(rac);
                    if (isPrint)
                    {
                        rac.Print();
                    }
                    if (isPreView)
                    {
                        rac.ShowPreview();
                    }
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex.Message);
            }
        }
        private static DataResult ServerProcRequest(DataRequest request)
        {
            try
            {
                return (new ProcHttpClient()).Execute(request);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public static ReturnData ProcCall(List<SendDataV2> para)
        {
            using (ReturnData returnData = new ReturnData())
            {
                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();

                    req.ProcParam.sendValueV2 = para;
                    res = ServerProcRequest(req);

                    if (!res.IsError)
                    {
                        if (res.Data == null || res.Data.GetData(0) == null && res.Data.GetData(0).Rows.Count < 1)
                        {
                            returnData.success = false;
                        }
                        else
                        {
                            returnData.errorMessages = res.Data.GetDataErrorMessage(null, true);
                            returnData.data = res.Data;
                            if (returnData.errorMessages.Count == 0)
                            {
                                returnData.success = true;
                            }
                            else
                            {
                                returnData.success = false;
                            }
                        }
                    }
                    else
                    {
                        returnData.success = false;
                    }
                }
                catch (Exception ex)
                {
                    returnData.success = false;
                }
                finally
                {
                    if (req != null) { req.Dispose(); req = null; }
                    if (res != null) { res.Dispose(); res = null; }
                }

                if (!returnData.success && returnData.errorMessages != null && returnData.errorMessages.Count > 0)
                {
                    returnData.errorMessage = string.Join(Environment.NewLine, returnData.errorMessages);
                }

                return returnData;
            }
        }

        public static void PageSetting(DevExpress.XtraReports.UI.XtraReport xRpt)
        {
            xRpt.PaperKind = System.Drawing.Printing.PaperKind.A4;
            xRpt.ReportUnit = DevExpress.XtraReports.UI.ReportUnit.TenthsOfAMillimeter;
            xRpt.Margins.Left = 100;
            xRpt.Margins.Right = 100;
            xRpt.Margins.Top = 150;
            xRpt.Margins.Bottom = 100;
        }

        private void xrPageInfo1_PrintOnPage(object sender, PrintOnPageEventArgs e)
        {
            if (OrgDocument)
            {
                List<string> pages = (sender as XRPageInfo).Text.Split('/').ToList();

                if (pages[0] == pages[1])
                {
                    List<VisualBrick> brisBricks = new List<VisualBrick>();
                    DevExpress.XtraPrinting.Native.NestedBrickIterator iterator = new DevExpress.XtraPrinting.Native.NestedBrickIterator(this.Pages[e.PageIndex].InnerBricks);
                    while (iterator.MoveNext())
                    {
                        VisualBrick visualBrick = iterator.CurrentBrick as VisualBrick;
                        if (visualBrick != null)
                            brisBricks.Add(visualBrick);

                    }

                    brisBricks.OfType<LabelBrick>().Where(item => (item.BrickOwner).Name == "xrLabel2").First().Text =
                        "(공급받는자용)";

                    SubReportInfo info = new SubReportInfo();

                    PD520110P10 racItem = new PD520110P10();
                    racItem.OrgDocument = false;
                    DataSet dsSub = (this.DataSource as DataSet).Copy();

                    racItem.DataSource = dsSub;
                    racItem.CreateDocument();
                    info.Pages = racItem.Pages;
                    info.PageIndex = e.PageIndex;
                    mSubReportInfos.Add(info);
                }
            }
            
        }

        private void PD520110P10_AfterPrint(object sender, EventArgs e)
        {
            int seed = 0;

            foreach (SubReportInfo info in mSubReportInfos)
            {
                int insertPageIndex = info.PageIndex + seed + 1;

                foreach (Page page in info.Pages.Reverse())
                {
                    this.Pages.Insert(insertPageIndex, page);
                }

                seed = info.Pages.Count;
            }
        }
    }

    public class SubReportInfo
    {
        public string No { get; set; }
        public int PageIndex { get; set; }

        public PageList Pages { get; set; }
    }
}
