using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GMINMES.View
{
	public static class FileLib
	{
		public static string OpenFile(string filter = "")
		{
			if (String.IsNullOrEmpty(filter))
			{
				filter = "Excel files|*.xlsx;*.xls|All files|*.*";
			}
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = filter;
			if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				return ofd.FileName;
			}
			else
			{
				return null;
			}
		}
		public static string SaveFile(string filter = "", string fileName="")
		{
			if (String.IsNullOrEmpty(filter))
			{
				filter = "Excel files|*.xlsx;*.xls|All files|*.*";
			}
			SaveFileDialog sfd = new SaveFileDialog();
			sfd.Filter = filter;
			sfd.FileName = fileName;
			if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				return sfd.FileName;
			}
			else
			{
				return null;
			}
		}
		public static void StartProcess(string fileName)
		{
			try
			{
				if (File.Exists(fileName))
					StartProcess(fileName);
			}
			catch { }
		}
	}
}
