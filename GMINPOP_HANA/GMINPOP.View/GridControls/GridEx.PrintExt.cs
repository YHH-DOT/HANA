using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing.Printing;
using System.Drawing;
using System.ComponentModel;
using DevExpress.XtraPrinting;

namespace GMINPOP.View.GridControls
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
            RectangleF rect = new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 50);
            e.Graph.DrawString(PrintHeader, Color.Black, rect, BorderSide.None);
        }

        void CreateReportFooterArea(object sender, CreateAreaEventArgs e)
        {
            e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Near);
            e.Graph.Font = new Font(SystemFonts.DefaultFont.FontFamily, 10f, FontStyle.Regular);
            RectangleF rect = new RectangleF(0, e.Graph.ClientPageSize.Height - 50, e.Graph.ClientPageSize.Width, 50);
            e.Graph.DrawString(PrintHeader, Color.Black, rect, BorderSide.None);
        }

        #region User defined Method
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
            mPrintableComponentLink.ShowPreview();
        }
        #endregion
    }
}
