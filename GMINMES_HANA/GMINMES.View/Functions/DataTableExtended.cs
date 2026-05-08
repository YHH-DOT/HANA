
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using System.Diagnostics;

using GMINMES.View.Helper;
using GMINMES.View.Handler;

namespace GMINMES.View
{
	public static class DataTableExtended
	{
		public static void ToExcel(this DataTable dt, string fileName, bool bFilePathSkip=false)
		{
			try
			{
				if (dt == null || dt.Columns.Count == 0)
					throw new Exception("ToExcel: 엑셀 변환할 데이터가 없습니다.\n");

				if (bFilePathSkip == false)
				{
					fileName = FileLib.SaveFile(null, fileName);
					if (String.IsNullOrEmpty(fileName))
					{
						MsgBox.Show("저장할 파일명을 입력해야 합니다.");
						return;
					}

					if (File.Exists(fileName))
						File.Delete(fileName);
				}

				SplashManager.WaitShow("엑셀변환하는 중입니다... 잠시만...");

				// load excel, and create a new workbook
				Excel.Application excelApp = new Excel.Application();
				excelApp.Workbooks.Add();

				// single worksheet
				Excel._Worksheet workSheet = excelApp.ActiveSheet;

				// column headings
				for (int i = 0; i < dt.Columns.Count; i++)
				{
					//workSheet.Cells[1, (i + 1)].Style.Font.Name = "맑은 고딕";
					workSheet.Cells[1, (i + 1)].Style.Font.Size = 10;
					workSheet.Cells[1, (i + 1)].Style.Font.Bold = true;
					workSheet.Cells[1, (i + 1)] = dt.Columns[i].ColumnName;

					//workSheet.Cells[1, (i + 1)].Style.Font.Name = "맑은 고딕";
					workSheet.Cells[1, (i + 1)].Style.Font.Size = 10;
					workSheet.Cells[1, (i + 1)].Style.Font.Bold = true;
					workSheet.Cells[2, (i + 1)] = DomainResourceHandler.GetFieldName(dt.Columns[i].ColumnName);
					
				}

				// rows
				for (int i = 0; i < dt.Rows.Count; i++)
				{
					// to do: format datetime values before printing
					for (int j = 0; j < dt.Columns.Count; j++)
					{
						if (dt.Columns[j].DataType == typeof(decimal) || dt.Columns[j].DataType == typeof(int))
						{
							workSheet.Cells[(i + 3), (j + 1)].NumberFormat = "#,##0";	// "#,##0;[Red]-#,##0";
						}
						else if (dt.Columns[j].DataType == typeof(DateTime))
						{
							workSheet.Cells[(i + 3), (j + 1)].NumberFormat = "yyyy-mm-dd;@";
						}
						else
						{
							workSheet.Cells[(i + 3), (j + 1)].NumberFormat = "@";
						}
						//workSheet.Cells[(i + 3), (j + 1)].Style.Font.Name = "맑은 고딕";
						workSheet.Cells[(i + 3), (j + 1)].Style.Font.Size = 10;
						workSheet.Cells[(i + 3), (j + 1)].Style.Font.Bold = false;
						workSheet.Cells[(i + 3), (j + 1)] = dt.Rows[i][j];
					}
				}

				//Auto fit
				for (int i = 0; i < dt.Columns.Count; i++)
				{					
					//((Range)ws.Cells[1, col]).EntireColumn.AutoFit();
					workSheet.Cells[1, (i + 1)].EntireColumn.AutoFit();
				}
				SplashManager.WaitClose();

				// check fielpath
				if (fileName != null && fileName != "")
				{
					try
					{						
						workSheet.SaveAs(fileName);
						excelApp.Quit();
						if (MsgBox.Show("엑셀파일로 저장하였습니다.\r\n" + "파일명: " + fileName + "\r\n엑셀파일을 열겠습니까?", "확인!!", MessageBoxButtons.YesNo) == DialogResult.Yes)
							StartProcess(fileName);

					}
					catch (Exception ex)
					{
						throw new Exception("ExportToExcel: 엑셀파일로 저장하지 못했습니다. 파일경로를 확인하세요!!!\n"
							+ ex.Message);
					}
				}
				else    // no filepath is given
				{
					excelApp.Visible = true;
				}
			}
			catch (Exception ex)
			{
				throw new Exception("ToExcel: \n" + ex.Message);
			}
		}
		public static void ToExcelChart(this DataTable dt, string fileName)
		{
			try
			{
				//string currentDirectorypath = Environment.CurrentDirectory;
				//string finalFileNameWithPath = string.Empty;

				//fileName = string.Format("{0}_{1}", fileName, DateTime.Now.ToString("dd-MM-yyyy"));
				//finalFileNameWithPath = string.Format("{0}\\{1}.xlsx", currentDirectorypath, fileName);

				////Delete existing file with same file name.
				//if (File.Exists(finalFileNameWithPath))
				//	File.Delete(finalFileNameWithPath);

				//var newFile = new FileInfo(finalFileNameWithPath);

				//using (var package = new ExcelPackage(newFile))
				//{
				//	//Add a new table from the given datatable and start loading table form A1 cell.
				//	ExcelWorksheet worksheet = package.Workbook.Worksheets.Add(excelSheetName);

				//	//Add a new table from the given datatable
				//	worksheet.Cells["A1"].LoadFromDataTable(dataToExcel, true, TableStyles.None);

				//	var tbl = worksheet.Tables[0];
				//	//if you want to show sum of any column then set below variable true
				//	tbl.ShowTotal = true;
				//	//we want show sum of salary and in datatable 3rd column is salary column.
				//	tbl.Columns[2].TotalsRowFunction = RowFunctions.Sum;

				//	//Set the file properties like title, author and subject
				//	package.Workbook.Properties.Title = @"This code is part of tutorials available at http://bytesofcode.hubpages.com";
				//	package.Workbook.Properties.Author = "Bytes Of Code";
				//	package.Workbook.Properties.Subject = @"Register here for more http://hubpages.com/_bytes/user/new/";

				//	var chart = worksheet.Drawings.AddChart("SalaryPie", eChartType.Pie3D);
				//	chart.Title.Text = "Employee Salary Chart"; // sets the charts title
				//	//posistion of chart on excel sheet
				//	chart.SetPosition(Row: 2, RowOffsetPixels: 5, Column: 3, ColumnOffsetPixels: 5);
				//	//Chart height and width
				//	chart.SetSize(PixelWidth: 320, PixelHeight: 300);
				//	//chart data range, first parameter is for legends and second parameter for data.
				//	chart.Series.Add("C2:C5", "B2:B5");
				//	chart.Style = eChartStyle.Style26;

				//	//Save all changes to excel sheet
				//	package.Save();

				//	MessageBox.Show(string.Format("File name '{0}' generated successfully.", fileName)
				//		, "File generated successfully!", MessageBoxButtons.OK, MessageBoxIcon.Information);
				//}

			}
			catch (Exception ex)
			{
				MsgBox.ErrorShow(ex);
			}
		}

		private static void StartProcess(string path)
		{
			Process process = new Process();
			try
			{
				process.StartInfo.FileName = path;
				process.Start();
				process.WaitForInputIdle();
			}
			catch { }
		}
	}
}
