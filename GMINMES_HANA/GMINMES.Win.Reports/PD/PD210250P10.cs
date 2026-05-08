using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Dynamic;
using System.Data;

using DevExpress.XtraReports.UI;

using GMINMES.Models;
using GMINMES.Models.Helper;
using GMINMES.Util;
using GMINMES.View;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Win.Comm.HttpClients;

namespace GMINMES.Win.Reports.PD
{
	public partial class PD210250P10 : DevExpress.XtraReports.UI.XtraReport
	{
		public PD210250P10()
		{
			InitializeComponent();
			Init();

			this.PrintingSystem.EndPrint += PrintingSystem_EndPrint;
		}

		//출력후에 출력여부 처리하기
		void PrintingSystem_EndPrint(object sender, EventArgs e)
		{
			
		}

		private void Init()
		{
			
		}
	}
}
