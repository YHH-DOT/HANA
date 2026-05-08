#region Header
//---------------------------------------------------------------------------
//
// Class Name   : PD210210P10
// Description  : 구매발주서 출력물
// Create By    : 2017-11-13 Kang Sang Kyu
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using DevExpress.XtraReports.UI;
using DevExpress.XtraPrinting;
using GMINMES.Util;

namespace GMINMES.Win.Reports.PD
{
    public partial class PD210210P10 : DevExpress.XtraReports.UI.XtraReport
    {
        public PD210210P10()
        {
            InitializeComponent();

        }


        List<SubReportInfo> mSubReportInfos = new    List<SubReportInfo>();
        private void xrPageInfo1_PrintOnPage(object sender, PrintOnPageEventArgs e)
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

                string no = brisBricks.OfType<LabelBrick>().Where(item => (item.BrickOwner).Name == "xrTableCell6")
                    .First().Text;

                string ttt = string.Empty;

                SubReportInfo info = new SubReportInfo();

                PD.PD210210P20 racItem = new PD.PD210210P20();

                DataSet dsSub = (this.DataSource as DataSet).Copy();

                foreach (DataRow row in dsSub.Tables["SUB"].AsEnumerable().Where(row => row["PORD_NO"].GetNullToEmpty() != no).ToList())
                {
                    row.Delete();
                }

                foreach (DataRow row in dsSub.Tables["MST"].AsEnumerable().Where(row => row["PORD_NO"].GetNullToEmpty() != no).ToList())
                {
                    row.Delete();
                }

                racItem.DataSource = dsSub;
                racItem.CreateDocument();
                info.Pages = racItem.Pages;
                info.No = no;
                info.PageIndex = e.PageIndex;
                mSubReportInfos.Add(info);
            }
        }

        private void PD210210P10_AfterPrint(object sender, EventArgs e)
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
