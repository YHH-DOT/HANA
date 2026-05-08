using System;
using System.Data.OleDb;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using FactMES.View.Bases;
using FactMES.View.Enums;
using FactMES.View.Helper;
using System.Data;

namespace FactMES.View.CD
{
    public partial class ExcelImport : BaseForm
    {
        #region Constructor
        public ExcelImport()
        {
            InitializeComponent();
        }
        #endregion

        #region // 컨트롤 셋팅 //
        protected override void InitControls()
        {
            lcItemSetRow.Tag = true;
            lcItemSetData.Tag = true;

            SetFieldNames();
        }
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = false,
                Confirm = false,
                Refresh = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = true,
                Print = true,
                Preview = true,
                Delete = false,
                Cancel = false
            });
        }
        #endregion

        #region // 폼로딩핸들링 //
        protected override void ShowEdit(object data)
        {
            try
            {
                ExcelImport form = new ExcelImport();
                form.SetOpenFormSub(this, false, EditModeEnum.New, data);
                form.Show();
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }
        #endregion

        #region // 데이터핸들링 //
        private DataTable getExcelData(string fileName)
        {
            Excel.Application oApp;
            Excel.Workbook oWB;
            Excel.Worksheet oWsheet;
            Excel.Range range;

            string str;
            int rCnt = 0;
            int cCnt = 0;

            int startData = Int32.Parse(spnStartData.Text);
            int startRow = Int32.Parse(spnSetRow.Text);

            oApp = new Excel.Application();

            ShowWait();

            try
            {
                oWB = oApp.Workbooks.Open(fileName, 0, true, 5, "", "", true, Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
                oWsheet = (Excel.Worksheet)oWB.Worksheets.get_Item(1);

                oWsheet.Columns.ClearFormats();
                oWsheet.Rows.ClearFormats();

                range = oWsheet.UsedRange;

                DataTable dt = new DataTable();

                for (cCnt = 1; cCnt <= range.Columns.Count; cCnt++)
                {
                    str = (string)(range.Cells[startRow, cCnt] as Excel.Range).Text;
                    dt.Columns.Add(str, typeof(string));
                }

                for (rCnt = startData; rCnt <= range.Rows.Count; rCnt++)
                {
                    string sData = "";
                    for (cCnt = 1; cCnt <= range.Columns.Count; cCnt++)
                    {
                        var cellData = range.Cells[rCnt, cCnt].Value2;

                        if (cellData != null)
                        {
                            sData += cellData.ToString() + "|";
                        }
                        else
                        {
                            sData += "|";
                        }
                    }
                    sData = sData.Remove(sData.Length - 1, 1);
                    dt.Rows.Add(sData.Split('|'));
                }
                oWB.Close(false, null, null);

                releaseObject(oWB);
                releaseObject(oWsheet);
                releaseObject(range);

                gridXls.Columns.Clear();
                gridXls.DataTable.Clear();

                return dt;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return null;
            }
            finally
            {
                oApp.Quit();
                releaseObject(oApp);
                CloseWait();
            }
        }
        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                ShowErrBox("프로세스 해제 실패 : " + ex);
            }
            finally
            {
                GC.Collect();
            }
        }
        #endregion

        #region // 버튼핸들링 //
        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Excel (*.xlsx)|*.xlsx|Excel 97-2003 (*.xls)|*.xls";

            if (openFileDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            else
            {
                if (DataValidate(lc) == false) return;
                gridXls.DataSource = getExcelData(openFileDialog.FileName).DefaultView;

                gridXls.BestFitColumns();
                spnStartData.Clear();
                spnSetRow.Clear();
            }
        }
        #endregion
    }
}