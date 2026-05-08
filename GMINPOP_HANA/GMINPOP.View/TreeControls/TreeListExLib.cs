using GMINPOP.View.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINPOP.View.TreeControls
{
	public static class TreeListExLib
	{
		public static void ToExcel(this TreeListEx control, string fileName=null)
		{
			try
			{
				if (control.AllNodesCount == 0)
					return;

				if (String.IsNullOrEmpty(fileName))
					fileName = control.Parent.Text + "_" + DateTime.Now.ToString("yyyyMMdd");

				string filePath = FileLib.SaveFile(null, fileName);
				if (!String.IsNullOrEmpty(filePath))
				{
					control.ExportToXlsx(filePath);
				}
			}
			catch (Exception ex)
			{
				MsgBox.ErrorShow(ex);
			}
		}
		public static void ToExcelByDataSource(this TreeListEx control, string fileName=null)
		{
			if (control.DataSource == null)
				return;

			if(String.IsNullOrEmpty(fileName))
				fileName = control.Parent.Text + "_" + DateTime.Now.ToString("yyyyMMdd");

			((DataTable)control.DataSource).ToExcel(fileName);
		}
		public static void ToClipboard(this TreeListEx control)
		{
			control.CopyToClipboard();
		}
	}
}
