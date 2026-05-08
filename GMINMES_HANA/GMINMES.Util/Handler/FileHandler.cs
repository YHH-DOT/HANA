using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Excel;

namespace GMINMES.Util.Handler
{
	public class FileHandler
	{
		private const string mExportFilePath = @"C:\GMINMES\ExportXls";

		public static string GetExportFilePath()
		{
			return mExportFilePath;
		}

		public static string GetUniqueFileName(string fileName)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			return MakeUniqueFileName(fileInfo.DirectoryName, fileInfo.Name.Replace(fileInfo.Extension, ""), fileInfo.Extension);
		}

		public static string GetUniqueFileName(string path, string fileName)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			return MakeUniqueFileName(path, fileInfo.Name.Replace(fileInfo.Extension, ""), fileInfo.Extension);
		}

		private static string MakeUniqueFileName(string path, string name, string ext)
		{
			StringBuilder sb = new StringBuilder();
			string time = DateTime.Now.ToString("yyyyMMdd-HHmm_");
			int cnt = 0;
			while (true)
			{
				if (!File.Exists(sb.AppendFormat("{0}\\{1}{2}{3}{4}", path, time, name, cnt == 0 ? "" : String.Format("({0})", cnt.ToString()), ext).ToString()))
					return sb.ToString();
				cnt++;
				sb.Clear();
			}
		}

		public static void CheckDirectory(string path)
		{
			if (!Directory.Exists(path))
				Directory.CreateDirectory(path);
		}

		public static DataTable ReadFile(string path)
		{
			int lineNo = 0;
			var list = new DataTable();
			list.Columns.Add(new DataColumn("NO"));
			list.Columns.Add(new DataColumn("DESCRIPTION"));

			using (StreamReader sr = new StreamReader(path))
			{
				while (sr.Peek() >= 0)
				{
					String line = sr.ReadLine();
					lineNo++;
					list.Rows.Add(new object[] { lineNo, line });
				}
			}
			return list;
		}

		public static List<DataTable> ExcelToDataTable(string filePath)
		{
			try
			{
				List<DataTable> list = new List<DataTable>();
				bool hasHeaders = false;
				string HDR = hasHeaders ? "Yes" : "No";
				string strConn;
				if (filePath.Substring(filePath.LastIndexOf(".")).ToLower().Equals(".xlsx"))
					strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath + ";Extended Properties=\"Excel 12.0;HDR=" + HDR + ";IMEX=0\"";
				else
					strConn = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePath + ";Extended Properties=\"Excel 8.0;HDR=" + HDR + ";IMEX=0\"";

				OleDbConnection conn = new OleDbConnection(strConn);
				conn.Open();
				DataTable schemaTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });
				foreach (DataRow schemaRow in schemaTable.Rows)
				{
					string sheet = schemaRow["TABLE_NAME"].ToString();
					if (!sheet.EndsWith("_"))
					{
						DataTable dtTemp = new DataTable();
						string query = "SELECT * FROM [" + sheet + "]";
						OleDbDataAdapter daExcel = new OleDbDataAdapter(query, conn);
						daExcel.Fill(dtTemp);
						list.Add(dtTemp);
					}
				}
				conn.Close();
				return list;
			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}

		public static DataSet ExcelToDataSetleDialog(bool isFirstRowDelete = false)
		{
			try
			{
				string filter = "Excel files|*.xlsx;*.xls";
				OpenFileDialog ofd = new OpenFileDialog();
				ofd.Filter = filter;
				if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
				{
					return ExcelToDataSet(ofd.FileName, isFirstRowDelete);
				}
				else
				{
					return null;
				}
			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}

		public static DataTable ExcelToDataTableDialog(bool isFirstRowDelete = false, int tableIndex = 0)
		{
			try
			{
				string filter = "Excel files|*.xlsx;*.xls";
				OpenFileDialog ofd = new OpenFileDialog();
				ofd.Filter = filter;
				if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
				{
					return ExcelToDataSet(ofd.FileName, isFirstRowDelete).Tables[tableIndex];
				}
				else
				{
					return null;
				}
			}
			catch (Exception ex)
			{
				throw (ex);
			}
		}


		public static DataSet ExcelToDataSet(string fileName, bool isFirstRowDelete = false)
		{
			DataSet result = new DataSet();

			FileStream stream = File.Open(fileName, FileMode.Open, FileAccess.Read);

			IExcelDataReader excelReader = null;

			if (Path.GetExtension(fileName).ToUpper() == ".XLSX")
			{
				excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
			}
			else if (Path.GetExtension(fileName).ToUpper() == ".XLS")
			{
				excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
			}
			if (isFirstRowDelete)
			{
				excelReader.IsFirstRowAsColumnNames = true;
			}
			
			result = excelReader.AsDataSet();

			//while (excelReader.Read())
			//{
			//	//excelReader.GetInt32(0);
			//}

			excelReader.Close();

			return result;
		}
	}
}
