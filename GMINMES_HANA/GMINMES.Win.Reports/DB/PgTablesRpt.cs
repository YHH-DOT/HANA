using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace GMINMES.Win.Reports.DB
{
	public partial class PgTablesRpt : DevExpress.XtraReports.UI.XtraReport
	{
		public PgTablesRpt()
		{
			InitializeComponent();
		}
		public string UserName
		{
			get { return this.lblUserName.Text; }
			set { this.lblUserName.Text = value; }
		}
	}
}
