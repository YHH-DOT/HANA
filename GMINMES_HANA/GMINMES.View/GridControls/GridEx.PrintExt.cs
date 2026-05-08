using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing.Printing;
using System.Drawing;
using System.ComponentModel;
using DevExpress.XtraPrinting;
using GMINMES.Models;
using GMINMES.Util;

namespace GMINMES.View.GridControls
{
    partial class GridEx
	{
		#region 변수선언

		PrintingSystem mPrintingSystem;
        PrintableComponentLink mPrintableComponentLink;
        
        string mPrintHeader = String.Empty;
        string mPrintFooter = String.Empty;
        
        string mPageHeaderLeft = String.Empty;
        string mPageHeaderCenter = String.Empty;
        string mPageHeaderRight = String.Empty;

        string mPageFooterLeft = String.Empty;
        string mPageFooterCenter = String.Empty;
        string mPageFooterRight = String.Empty;

        public DataParam ReportParam { get; set; }

        #endregion

        private void InitializePrinting()
        {
            mPrintingSystem = new PrintingSystem();
            mPrintableComponentLink = new PrintableComponentLink(mPrintingSystem)
            {
                Component = grid,
                PaperKind = PaperKind.A4
            };
            mPrintableComponentLink.CreateReportHeaderArea += new CreateAreaEventHandler(CreateReportHeaderArea);
            mPrintableComponentLink.CreateReportFooterArea += new CreateAreaEventHandler(CreateReportFooterArea);
        }

        #region Extended properties
        [Browsable(true)]
        [Description("프린트 출력물의 머리글을 설정하거나 읽어옵니다.")]
        public string PrintHeader
        {
            get { return this.mPrintHeader; }
            set { this.mPrintHeader = value; }
        }
        [Browsable(true)]
		[Description("프린트 출력물의 바닥글을 설정하거나 읽어옵니다.")]
        public string PrintFooter
        {
            get { return this.mPrintFooter; }
            set { this.mPrintFooter = value; }
        }
        [Browsable(false)]
        public string PageHeaderLeft
        {
            get { return this.mPageHeaderLeft; }
            set { this.mPageHeaderLeft = value; }
        }
        [Browsable(false)]
        public string PageHeaderCenter
        {
            get { return this.mPageHeaderCenter; }
            set { this.mPageHeaderCenter = value; }
        }
        [Browsable(false)]
        public string PageHeaderRight
        {
            get { return this.mPageHeaderRight; }
            set { this.mPageHeaderRight = value; }
        }
        [Browsable(false)]
        public string PageFooterLeft
        {
            get { return this.mPageFooterLeft; }
            set { this.mPageFooterLeft = value; }
        }
        [Browsable(false)]
        public string PageFooterCenter
        {
            get { return this.mPageFooterCenter; }
            set { this.mPageFooterCenter = value; }
        }
        [Browsable(false)]
        public string PageFooterRight
        {
            get { return this.mPageFooterRight; }
            set { this.mPageFooterRight = value; }
        }
        [Browsable(true)]
        [Description("프린트 마진을 설정하거나 읽어옵니다.")]
        public Margins PrintMargins
        {
            get { return mPrintableComponentLink.Margins; }
            set { mPrintableComponentLink.Margins = value; }
        }
        [Browsable(true)]
        [Description("용지방향을 설정하거나 읽어옵니다.")]
        public bool Landscape
        {
            get { return mPrintableComponentLink.Landscape; }
            set { mPrintableComponentLink.Landscape = value; }
        }
        #endregion

        void CreateReportHeaderArea(object sender, CreateAreaEventArgs e)
        {
            e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Center);
            e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 14f, FontStyle.Bold);
            //기본박스
            RectangleF rect = new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 20);
            e.Graph.DrawString(PrintHeader, Color.Black, rect, BorderSide.None);

            if (this.ParentForm != null && this.ParentForm.GetType().ToString().Substring(0, 21) == "GMINMES.View.PS.PS110" || this.ParentForm.GetType().ToString().Substring(0, 21) == "GMINMES.View.PS.PS210")
            {
                e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Center);
                e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 11f, FontStyle.Bold);

                //사업자등록번호 만들기
                string bregRsno = "";
                string firstRsno = "";
                string secondRsno = "";
                string lastRsno = "";
                string sumRsno = "";

                if (ReportParam.GetValue("VEND_BREG_RSNO").GetNullToEmpty() != "")
                {
                    bregRsno = ReportParam.GetValue("VEND_BREG_RSNO").GetNullToEmpty();
                    firstRsno = bregRsno.Substring(0, 3);
                    secondRsno = bregRsno.Substring(3, 2);
                    lastRsno = bregRsno.Substring(5);
                    sumRsno = " [" + firstRsno + "-" + secondRsno + "-" + lastRsno + "]";
                }

                if (Landscape == true)
                {

                    //거래처명 박스
                    RectangleF rect2 = new RectangleF(0, 26, e.Graph.ClientPageSize.Width, 25);
                    e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 10f, FontStyle.Regular);
                    e.Graph.DrawString(ReportParam.GetValue("VEND_NM").GetNullToEmpty() + sumRsno, Color.Black, rect2, BorderSide.None);

                    //전화번호, 팩스번호 박스
                    RectangleF rect3 = new RectangleF(550, 43, 150, 15);
                    e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 9f, FontStyle.Regular);
                    e.Graph.DrawString("TEL:" + ReportParam.GetValue("TEL_NO").GetNullToEmpty(), Color.Black, rect3, BorderSide.None);
                    RectangleF rect4 = new RectangleF(380, 43, 150, 15);
                    e.Graph.DrawString("FAX:" + ReportParam.GetValue("FAX_NO").GetNullToEmpty(), Color.Black, rect4, BorderSide.None);

                    //거래처주소 박스
                    RectangleF rect5 = new RectangleF(350, 60, 400, 25);
                    e.Graph.DrawString(ReportParam.GetValue("ADDR_MAIN").GetNullToEmpty(), Color.Black, rect5, BorderSide.None);

                    //회사명, 전기이월금액 박스
                    RectangleF rect6 = new RectangleF(0, 70, 100, 15);
                    e.Graph.DrawString(ReportParam.GetValue("OUR_VEND_NM").GetNullToEmpty(), Color.Black, rect6, BorderSide.None);
                }
                else
                {
                    //거래처명 박스
                    RectangleF rect2 = new RectangleF(0, 26, e.Graph.ClientPageSize.Width, 25);
                    e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 10f, FontStyle.Regular);
                    e.Graph.DrawString(ReportParam.GetValue("VEND_NM").GetNullToEmpty() + sumRsno, Color.Black, rect2, BorderSide.None);

                    //전화번호, 팩스번호 박스
                    RectangleF rect3 = new RectangleF(250, 43, 150, 15);
                    e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 9f, FontStyle.Regular);
                    e.Graph.DrawString("TEL:" + ReportParam.GetValue("TEL_NO").GetNullToEmpty(), Color.Black, rect3, BorderSide.None);
                    RectangleF rect4 = new RectangleF(380, 43, 150, 15);
                    e.Graph.DrawString("FAX:" + ReportParam.GetValue("FAX_NO").GetNullToEmpty(), Color.Black, rect4, BorderSide.None);

                    //거래처주소 박스
                    RectangleF rect5 = new RectangleF(200, 60, 400, 25);
                    e.Graph.DrawString(ReportParam.GetValue("ADDR_MAIN").GetNullToEmpty(), Color.Black, rect5, BorderSide.None);

                    //회사명, 전기이월금액 박스
                    RectangleF rect6 = new RectangleF(0, 70, 100, 15);
                    e.Graph.DrawString(ReportParam.GetValue("OUR_VEND_NM").GetNullToEmpty(), Color.Black, rect6, BorderSide.None);
                }
            }
        }

        void CreateReportFooterArea(object sender, CreateAreaEventArgs e)
        {
            //e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Near);
            //e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 10f, FontStyle.Regular);
            //RectangleF rect = new RectangleF(0, e.Graph.ClientPageSize.Height - 50, e.Graph.ClientPageSize.Width, 50);
            //e.Graph.DrawString(PrintHeader, Color.Black, rect, BorderSide.None);
        }

        #region User defined Method
        //public void PrintPreview()
        //{
        //    PageHeaderFooter pageHeaderFooter = mPrintableComponentLink.PageHeaderFooter as PageHeaderFooter;
        //    pageHeaderFooter.Header.Content.Clear();
        //    pageHeaderFooter.Header.Content.AddRange(new string[] { PageHeaderLeft, PageHeaderCenter, PageHeaderRight });
        //    pageHeaderFooter.Header.LineAlignment = BrickAlignment.Far;

        //    pageHeaderFooter.Footer.Content.AddRange(new string[] { PageFooterLeft, PageFooterCenter, PageFooterRight });
        //    pageHeaderFooter.Footer.LineAlignment = BrickAlignment.Far;

        //    mPrintableComponentLink.Component = grid;
        //    mPrintableComponentLink.CreateDocument(mPrintingSystem);
        //    mPrintableComponentLink.ShowPreview();
        //}

        public void PrintPreview()
        {
            PageHeaderFooter pageHeaderFooter = mPrintableComponentLink.PageHeaderFooter as PageHeaderFooter;
            pageHeaderFooter.Header.Content.Clear();
            pageHeaderFooter.Header.Content.AddRange(new string[] { PageHeaderLeft, PageHeaderCenter, PageHeaderRight });
            pageHeaderFooter.Header.LineAlignment = BrickAlignment.Far;

            pageHeaderFooter.Footer.Content.AddRange(new string[] { PageFooterLeft, PageFooterCenter, PageFooterRight });
            pageHeaderFooter.Footer.LineAlignment = BrickAlignment.Far;

            mPrintableComponentLink.Component = grid;
            mPrintableComponentLink.CreateDocument(mPrintingSystem);
            //mPrintableComponentLink.ShowRibbonPreview(UserLookAndFeel.Default);

            //this.MainView.OptionsPrint.AutoWidth = true;
            //mPrintableComponentLink.PrintingSystem.Document.AutoFitToPagesWidth = 6;
            PrintTool tool = new PrintTool(mPrintingSystem) { PrintingSystem = { PageSettings = { LeftMargin = 1, RightMargin = 1, TopMargin = 1, BottomMargin = 1, Landscape = true } } };
            tool.ShowPreview();
        }
        #endregion
    }
}
