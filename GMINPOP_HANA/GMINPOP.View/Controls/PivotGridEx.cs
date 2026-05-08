using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Forms;
using System.IO;
using DevExpress.XtraPivotGrid;
using DevExpress.Utils;
using GMINPOP.View.Helper;

namespace GMINPOP.View.Controls
{
	[ToolboxItem(true)]
	public partial class PivotGridEx : PivotGridControl
	{
		#region Constructor
		public PivotGridEx()
		{
			InitializeComponent();
		}

		//public PivotGridEx(IContainer container)
		//{
		//	container.Add(this);

		//	InitializeComponent();			
		//}
		#endregion

		#region Add Field
		public PivotGridField AddField(string fieldName, string caption, PivotArea pivotArea)
		{
			PivotGridField pivotGridField = new PivotGridField(fieldName, pivotArea) { Caption = caption };
			this.Fields.Add(pivotGridField);			
			return pivotGridField;
		}
		#endregion

		#region Set Field Area Index
		public void SetAreaIndex(int colIndex, int index)
		{
			this.Fields[colIndex].AreaIndex = index;
		}
		public void SetAreaIndex(string fieldName, int index)
		{
			this.Fields[fieldName].AreaIndex = index;
		}
		#endregion

		#region Set Format Type & String
		public void SetFormat(int colIndex, FormatType formatType, string formatString)
		{
			this.Fields[colIndex].CellFormat.FormatType = formatType;
			this.Fields[colIndex].CellFormat.FormatString = formatString;
		}
		public void SetFormat(string fieldName, FormatType formatType, string formatString)
		{
			this.Fields[fieldName].CellFormat.FormatType = formatType;
			this.Fields[fieldName].CellFormat.FormatString = formatString;
		}
		#endregion

		#region Set Group Interval
		public void SetGroupInterval(int colIndex, PivotGroupInterval pivotGroupInterval)
		{
			this.Fields[colIndex].GroupInterval = pivotGroupInterval;
		}
		public void SetGroupInterval(string fieldName, PivotGroupInterval pivotGroupInterval)
		{
			this.Fields[fieldName].GroupInterval = pivotGroupInterval;
		}
		#endregion

		public void Export()
		{
			try
			{
				string fileName = String.Empty;
				string extName = String.Empty;

				using (SaveFileDialog savefile = new SaveFileDialog())
				{
					savefile.InitialDirectory = @"C:\";
					savefile.Title = "Save Grid Excel File";
					savefile.DefaultExt = "xlsx";
					savefile.Filter = "xlsx files (*.xlsx)|*.xlsx|" +
						"xls files (*.xls)|*.xls|" +
						"pdf files (*.pdf)|*.pdf|" +
						"html files (*.html)|*.html|" +
						"All files (*.*)|*.*";
					if (savefile.ShowDialog() != DialogResult.OK)
						return;
					fileName = savefile.FileName;
					extName = Path.GetExtension(fileName).Replace(".", "");
				}

				if (extName.Equals("xlsx"))
					ExportToXlsx(fileName);
				else if (extName.Equals("xls"))
					ExportToXls(fileName);
				else if (extName.Equals("pdf"))
					ExportToPdf(fileName);
				else if (extName.Equals("html"))
					ExportToHtml(fileName);
				else
				{
					MsgBox.Show("지원하지 않는 파일형식입니다.");
					return;
				}

				if (File.Exists(fileName))
					StartProcess(fileName);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		public void StartProcess(string path)
		{
			Process process = new Process();
			try
			{
				process.StartInfo.FileName = path;
				process.Start();
				process.WaitForInputIdle();
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}
}
