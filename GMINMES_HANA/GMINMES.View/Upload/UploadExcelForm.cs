#region DocumentInfomation
/*
 * File			: CommonUploadForm
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : 공통업로드폼
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Dynamic;
using System.IO;
using System.Text.RegularExpressions;

using DevExpress.XtraEditors;
using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraTreeList.Nodes;
using DevExpress.XtraTreeList;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraSpreadsheet.Model;

using GMINMES.View.Bases;
using GMINMES.Util.Handler;
using GMINMES.View.TreeControls;
using GMINMES.Models;
using GMINMES.View.Enums;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.Util;


namespace GMINMES.View.Upload
{
    public partial class UploadExcelForm : BaseForm
    {
        private bool mIsCancel = false;

        public UploadExcelForm()
        {
            InitializeComponent();
            txtFilePath.ButtonClick += txtFilePath_ButtonClick;
            txtFilePath.EditValueChanged += txtFilePath_EditValueChanged;
        }

        #region // Events /////////////////////////////////////////////////////
        void txtFilePath_EditValueChanged(object sender, EventArgs e)
        {
            if (txtFilePath.EditValue != null && File.Exists(txtFilePath.EditValue.ToString()))
            {
                spreadSheet.LoadDocument(txtFilePath.EditValue.ToString());
            }
        }

        void txtFilePath_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            txtFilePath.EditValue = FileLib.OpenFile();
        }
        #endregion

        #region // Init ///////////////////////////////////////////////////////
        protected override void InitButtons()
        {
            SetToolbarButtons(isNew: true, isSave: true, isCancel: true, isExport: true, isPreview: true);
        }
        protected override void InitControls()
        {
            SetFieldNames();

            lupUploadDocTp.SetEnable(false);
            txtFilePath.SetEnable(false);
            txtFilePath.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        }
        protected override void InitCombo()
        {
            lupUploadDocTp.SetDefault();
            lupUploadDocTp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCodeMst, "UPLOAD_DOC_TP");
            lupUploadDocTp.EditValue = this.ParamData.ToString();
        }
        protected override void InitGrid()
        {
        }

        protected override void LoadForm(object sender, EventArgs e)
        {
            base.LoadForm(sender, e);

            this.Text = ((UploadClass)this.ParamData).FormTitle;
            txtFilePath.EditValue = ((UploadClass)this.ParamData).FilePath;
            lupUploadDocTp.EditValue = ((UploadClass)this.ParamData).UploadDoc;
        }
        #endregion

        #region // Button Handling ////////////////////////////////////////////
        protected override void ActNew()
        {
            spreadSheet.Document.CreateNewDocument();
            txtFilePath.EditValue = null;
        }
        protected override void ActCancel()
        {
            if (MsgBox.Show("작업을 취소하겠습니까?", "확인!!", MessageBoxButtons.YesNo) != System.Windows.Forms.DialogResult.Yes)
                return;

            this.mIsCancel = true;
        }
        protected override void ActExport()
        {
            string fileName = FileLib.SaveFile();
            if (!String.IsNullOrEmpty(fileName))
                spreadSheet.Document.SaveDocument(fileName);
        }
        protected override void ActPreview()
        {
            spreadSheet.ShowPrintPreview();
        }
        #endregion

        #region // Data Handling //////////////////////////////////////////////
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {
            Application.DoEvents();
            SetMsg("저장하는 중입니다... 잠시만...");

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                //업로드파일정보 저장
                DataTable dtMst = (new DataParam(){
					{"UPLOAD_TP", ((UploadClass)this.ParamData).UploadDoc},
					{"FILE_PATH", txtFilePath.EditValue.ToString()},
					{"REG_DWGP_CD", GlobalVar.CorpCd},
					{"REG_EMP_NO", GlobalVar.EmpNo}
				}).GetDictionaryToDataTable();

                //업로드 상세내역(엑셀내용)
                DataTable dtDtl = GetDataTable()
                    .DataTableColumnInputData("REG_DWGP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("REG_EMP_NO", GlobalVar.EmpNo)
                    .DataTableColumnInputData("ROWSTATE", "INSERT");

                //업로드 데이터에 추가 파라미터가 존재하는 경우
                //그 내용을 넣어준다.
                if (((UploadClass)this.ParamData).Param != null)
                {
                    foreach (KeyValuePair<string, object> pair in ((UploadClass)this.ParamData).Param)
                    {
                        dtDtl.DataTableColumnInputData(pair.Key, pair.Value);
                    }
                }

                //업로드후 처리되는 프로시저 호출
                DataTable dtConfirm = (new DataParam() { { "UPLOAD_NO", "" } }).GetDictionaryToDataTable()
                    .DataTableColumnInputData("REG_DWGP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("REG_EMP_NO", GlobalVar.EmpNo);

                if (dtDtl == null || dtDtl.Rows.Count == 0)
                {
                    CloseWait();
                    ShowMsgBox("저장할 내용이 없습니다... 확인 후 다시 시도하세요!!!");
                    return;
                }

                SetMsg("서버에서 처리하는 중입니다... 잠시만...");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_INSERT_UPLOAD_MST = new object[] { dtMst, "UPLOAD_NO" };

                if (lupUploadDocTp.EditValue.ToString().Equals("FL"))
                {
                    sendValue.USP_INSERT_CRDT_LIMIT_UPLOAD = dtDtl;
                }
                else if (lupUploadDocTp.EditValue.ToString().Equals("FR"))
                {
                    sendValue.USP_INSERT_DC_REAL_DPST = dtDtl;
                    sendValue.USP_CONFIRM_DC_REAL_DPST = dtConfirm;
                }
                else if (lupUploadDocTp.EditValue.ToString().Equals("FO"))
                {
                    sendValue.USP_INSERT_DC_OVERDUE = dtDtl;
                }
                else if (lupUploadDocTp.EditValue.ToString().Equals("EO"))
                {
                    sendValue.USP_INSERT_EBIZ_ORDER = dtDtl;
                }
                else if (lupUploadDocTp.EditValue.ToString().Equals("DO"))
                {
                    sendValue.USP_INSERT_DO_LOGI_INVC = dtDtl;
                }
                else if (lupUploadDocTp.EditValue.ToString().Equals("PP"))
                {
                    sendValue.USP_INSERT_PURC_PRICE = dtDtl;
                }
				else if (lupUploadDocTp.EditValue.ToString().Equals("PN"))
				{
					sendValue.USP_INSERT_INCT_PAY = dtDtl;
                }
                else if (Regex.IsMatch(lupUploadDocTp.EditValue.ToString(), "RQ|RP"))
                {
                    sendValue.USP_INSERT_RENT_BY_UPLOAD = dtDtl;
				}
				else if (Regex.IsMatch(lupUploadDocTp.EditValue.ToString(), "FC"))
				{
					sendValue.USP_CONFIRM_DC_APRV_TO_DPST = dtDtl;
				}
                else if (Regex.IsMatch(lupUploadDocTp.EditValue.ToString(), "AS"))
                {
                    sendValue.USP_AS1010110E10 = dtDtl;
                }

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        this.ChangedDataCount++;
                        if (MsgBox.Show("파일 데이터를 업로드하였습니다.\r\n현재의 업로드 창을 종료하겠습니까?", "확인!!", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                            Close();
                    }
                    else
                    {
                        SetResult(res.GetData(1));
                        ShowMsgBox(res.GetErrorMessage());
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
                CloseWait();
            }
        }
        #endregion

        #region // Extended Methods ///////////////////////////////////////////
        
        //엑셀파일의 내용을 정해진 양식에 따라 데이터테이블로 변환
        private DataTable GetDataTable()
        {
            try
            {
                SetMsg("저장하기 위해 데이터를 변환하는 중입니다...잠시만...");

                string sheetName = spreadSheet.ActiveWorksheet.Name;
                DataTable dt = new DataTable();

                UploadDataInfo data = UploadManager.GetUploadDataFormats(lupUploadDocTp.EditValue.ToString());
                if (data == null)
                {
                    return null;
                }

                //데이터컬럼 생성
                foreach (UploadDataFormat df in data.DataList)
                {
                    dt.Columns.Add(new DataColumn(df.ColName, df.ColType));
                }

                if (data.IsColumnInfo == false)
                {
                    ///////////////////////////////////////////////////////////////////////////////
                    // 사전에 정의된 위치로 매핑하는 경우
                    ///////////////////////////////////////////////////////////////////////////////

                    //DataRow 생성
                    bool isContinued = false;
                    DevExpress.Spreadsheet.RowCollection rows = spreadSheet.ActiveWorksheet.Rows;
                    for (int i = data.StartRowIndex; i <= rows.LastUsedIndex; i++)
                    {
                        SetProgBar(i - 1, rows.LastUsedIndex - 1);

                        //Validate check
                        isContinued = false;
                        foreach (UploadDataFormat df in data.DataList)
                        {
                            if (df.IsValidate)
                            {
                                if (df.ColType == typeof(decimal) ||
                                    df.ColType == typeof(int))
                                {
                                    if (rows[i][df.ColIndex].Value.IsNumeric == false)
                                    {
                                        isContinued = true;
                                        break;
                                    }
                                }
                                else
                                {
                                    if (String.IsNullOrEmpty(rows[i][df.ColIndex].Value.ToString()))
                                    {
                                        isContinued = true;
                                        break;
                                    }
                                }
                            }
                        }
                        if (isContinued)
                            continue;

                        DataRow dr = dt.NewRow();
                        foreach (UploadDataFormat df in data.DataList)
                        {
                            if (df.ColType == typeof(decimal) ||
                                df.ColType == typeof(int))
                                dr[df.ColName] = rows[i][df.ColIndex].Value.NumericValue;
                            else
                                dr[df.ColName] = rows[i][df.ColIndex].Value.ToString();

                        }
                        dt.Rows.Add(dr);
                    }
                }
                else
                {
                    ///////////////////////////////////////////////////////////////////////////////
                    // Row Index 0에서 컬럼명으로 매핑하는 경우
                    ///////////////////////////////////////////////////////////////////////////////
                    int maxColIndex = spreadSheet.ActiveWorksheet.Columns.LastUsedIndex;
                    int maxRowIndex = spreadSheet.ActiveWorksheet.Rows.LastUsedIndex;
                    int maxCount = (maxColIndex + 1) * (maxRowIndex + 1 - data.StartRowIndex);
                    int curIndex = 0;
                    bool isRowValidate = true;

                    for (int row = data.StartRowIndex; row <= maxRowIndex; row++)
                    {
                        isRowValidate = true;
                        DataRow dr = dt.NewRow();
                        for (int col = 0; col <= maxColIndex; col++)
                        {
                            curIndex++;
                            SetProgBar(curIndex, maxCount);

                            List<UploadDataFormat> results = data.DataList.FindAll(x => x.ColName == spreadSheet.ActiveWorksheet.Rows[data.ColumnInfoIndex][col].Value.ToString());
                            if (results != null && results.Count > 0)
                            {
                                if (results[0].IsValidate)
                                {
                                    if (results[0].ColType == typeof(decimal) ||
                                        results[0].ColType == typeof(int))
                                    {
                                        if (spreadSheet.ActiveWorksheet.Rows[row][col].Value.IsNumeric == false)
                                        {
                                            isRowValidate = false;
                                            break;
                                        }
                                        else
                                        {
                                            if (spreadSheet.ActiveWorksheet.Rows[row][col].Value.NumericValue == 0)
                                            {
                                                isRowValidate = false;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (String.IsNullOrEmpty(spreadSheet.ActiveWorksheet.Rows[row][col].Value.ToString()))
                                        {
                                            isRowValidate = false;
                                            break;
                                        }
                                    }
                                }
                                if (results[0].ColType == typeof(decimal) ||
                                    results[0].ColType == typeof(int))
                                    dr[results[0].ColName] = spreadSheet.ActiveWorksheet.Rows[row][col].Value.NumericValue;
                                else
                                {
                                    if (results[0].IsReplace)
                                        dr[results[0].ColName] = spreadSheet.ActiveWorksheet.Rows[row][col].Value.ToString().Replace("-", "").Left(8);
                                    else
                                        dr[results[0].ColName] = spreadSheet.ActiveWorksheet.Rows[row][col].Value.ToString();
                                }
                            }
                        }
                        if (isRowValidate)
                        {
							if (dt.Columns.Contains("ROW_NO"))
								dr["ROW_NO"] = row;
							dt.Rows.Add(dr);
                        }
                        else
                        {
                            spreadSheet.BeginUpdate();
                            spreadSheet.ActiveWorksheet.Rows[row].FillColor = Color.Red;
                            spreadSheet.EndUpdate();
                        }
                    }
                }
                return dt;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return null;
            }
        }

        //결과표시
        private void SetResult(DataTable dtResult)
        {
            try
            {
                SetMsg("오류내용을 가져오는 중입니다.. 잠시만...");

                UploadDataInfo data = UploadManager.GetUploadDataFormats(lupUploadDocTp.EditValue.ToString());
                if (data == null)
                {
                    return;
                }

                if (dtResult.Columns.Contains("ROW_NO") == true &&
                    dtResult.Columns.Contains("ERROR_NUMBER") == true &&
                    dtResult.Columns.Contains("ERROR_MESSAGE") == true)
                {
                    spreadSheet.BeginUpdate();
                    foreach (DataRow row in dtResult.Select("ERROR_NUMBER!=0"))
                    {
                        int rowIndex = Convert.ToInt32(row["ROW_NO"]);
                        spreadSheet.ActiveWorksheet.ScrollToRow(rowIndex);
                        spreadSheet.ActiveWorksheet.Rows[rowIndex].FillColor = Color.Red;
                        spreadSheet.ActiveWorksheet.Rows[rowIndex][data.EndColIndex + 1].SetValue(row["ERROR_MESSAGE"].ToString());

                        if (this.mIsCancel)
                        {
                            SetMessage("작업이 취소되었습니다.");
                            break;
                        }
                    }
                    spreadSheet.EndUpdate();
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }

        //진행바 표시
        private void SetProgBar(int value, int max)
        {
            Application.DoEvents();
            progBar.Properties.Maximum = max;
            progBar.EditValue = value;
        }

        //메시지 표시
        private void SetMsg(string msg)
        {
            if (String.IsNullOrEmpty(msg))
            {
                SetMessage("");
                CloseWait();
            }
            else
            {
                SetMessage(msg);
                ShowWait(msg);
            }
        }
        
        #endregion
    }
}