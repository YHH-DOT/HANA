#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : CD310310E10
// Description  : 회사코드관리 Edit
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Dynamic;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.View.Handler;
using GMINMES.Win.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraEditors.Repository;
using System.IO;
using DevExpress.Utils;
#endregion

namespace GMINMES.View.CD
{
    public partial class CD310310E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        Dictionary<string, byte[]> dicFileInfo = new Dictionary<string, byte[]>();
        #endregion

        #region Constructor
        public CD310310E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();
        }
        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Confirm = false,
                Refresh = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Preview = false,
                Print = false,
                Cancel = false
            });
        }

        protected override void InitControls()
        {
            lcFieldCorpCd.Tag = true;
            lcFieldCorpNm.Tag = true;

            txtBregRsno.SetFormat("###-##-#####");

            SetFieldNames();
        }

        protected override void InitGrid()
        {
            editListView.MainGrid.Init();
            editListView.ButtonLinkVisible = false;
            editListView.ButtonUnlinkVisible = false;
            editListView.ButtonExportVisible = false;

            editListView.MainGrid.AddColumn("CORP_CD", "회사코드", false);
            editListView.MainGrid.AddColumn("FILE_NO", "파일번호");
            editListView.MainGrid.AddColumn("FILE_CLS", "파일구분", false);
            editListView.MainGrid.AddColumn("DTL_CLS", "파일구분");
            editListView.MainGrid.AddColumn("FILE_NM", "파일명");
            editListView.MainGrid.AddColumn("FILE_DAT", "파일데이터", false);
            editListView.MainGrid.AddColumn("FILE_BTN", "파일선택");
            editListView.MainGrid.AddColumn("APP_YN", "승인여부", false);
            editListView.MainGrid.AddColumn("REMK", "비고");
            editListView.MainGrid.AddColumn("WRT_DT", "작성일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            editListView.MainGrid.AddColumn("WRT_EMP_NO", "작성자", false);
            editListView.MainGrid.AddColumn("WRT_EMP_NM", "작성자명");
            editListView.MainGrid.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            editListView.MainGrid.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
            editListView.MainGrid.AddColumn("BUTTON_DOWNLOAD", "다운로드", HorzAlignment.Center);

            editListView.MainGrid.SetRepositoryItemDateEdit("EFF_STDT", "d");
            editListView.MainGrid.SetRepositoryItemDateEdit("EFF_ENDT", "d");

            editListView.MainGrid.SetRepositoryItemButtonEdit("FILE_BTN", true, "파일선택", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/open_16x16.png"));
            editListView.MainGrid.SetEditable("FILE_BTN");

            editListView.MainGrid.SetRepositoryItemLookUpEdit("DTL_CLS", "CD", "CD_NM", CodeHelpTypeEnum.GetCd4000m_Qd1000,
                                        new List<object> { GlobalVar.CorpCd, "10" });

            editListView.MainGrid.SetRepositoryItemButtonEdit("BUTTON_DOWNLOAD", true, "파일 다운로드", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/download_16x16.png"));
            editListView.MainGrid.SetEditable("BUTTON_DOWNLOAD");

            editListView.ActAddClicked += (object sender, ItemClickEventArgs e) =>
            {
                if (this.EditMode == EditModeEnum.New)
                {
                    ShowMsgBox("저장 후 파일을 등록할 수 있습니다.");
                    return;
                }

                else
                {
                    AddNewRow();
                    editListView.MainGrid.BestFitColumns();
                }
            };

            editListView.ActDeleteClicked += (object sender, ItemClickEventArgs e) =>
            {
                if (editListView.MainGrid.FocusedRowHandle < 0)
                    return;

                editListView.MainGrid.MainView.DeleteRow(editListView.MainGrid.FocusedRowHandle);
                editListView.MainGrid.PostEditor();
            };

            editListView.MainGrid.SetEditable(true, "FILE_BTN", "REMK", "EFF_STDT", "EFF_ENDT", "DTL_CLS");

            #region 파일 업로드 버튼 클릭 이벤트
            ((RepositoryItemButtonEdit)editListView.MainGrid.MainView.Columns["FILE_BTN"].ColumnEdit).ButtonClick += (sender, e) =>
            {

                try
                {
                    string filter = "All files (*.*)|*.*";
                    OpenFileDialog ofd = new OpenFileDialog();
                    ofd.Multiselect = false;
                    ofd.Filter = filter;
                    if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        var file_dat = File.ReadAllBytes(ofd.FileName);
                        string file_str = Convert.ToBase64String(file_dat);

                        editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                        editListView.MainGrid.SetValue(editListView.MainGrid.FocusedRowHandle, "FILE_DAT", file_str);
                        editListView.BestFitColumns();
                    }

                }
                catch (Exception ex)
                {
                    MsgBox.ErrorShow("파일 업로드 중 오류발생", ex);
                }
            };
            #endregion

            #region 파일 다운로드 버튼 클릭 이벤트
            ((RepositoryItemButtonEdit)editListView.MainGrid.MainView.Columns["BUTTON_DOWNLOAD"].ColumnEdit).ButtonClick += (sender, args) =>
            {
                var file_no = editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "FILE_NO").GetNullToEmpty();
                if (file_no != string.Empty)
                {
                    SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                    //필터는 전체
                    saveFileDialog1.Filter = "All files (*.*)|*.*";
                    saveFileDialog1.FilterIndex = 2;
                    //파일할당
                    saveFileDialog1.FileName = editListView.MainGrid.GetValue(editListView.MainGrid.FocusedRowHandle, "FILE_NM").GetNullToEmpty();
                    //위치복구
                    saveFileDialog1.RestoreDirectory = true;

                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        var binaryBuffer = dicFileInfo[file_no];
                        var file = File.Create(saveFileDialog1.FileName.ToString(), binaryBuffer.Length);
                        file.Write(binaryBuffer, 0, binaryBuffer.Length);
                        file.Close();

                        ShowMsgBox("다운로드가 완료되었습니다.");
                    }

                }
                else
                {
                    ShowErrBox("저장 후 다운로드 받으실 수 있습니다.");
                }


            };
            #endregion

            editListView.MainGrid.EmptyDataTableBinding(true);
            //editListView.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(byte[]);
            editListView.MainGrid.BestFitColumns();
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            this.EditMode = Enums.EditModeEnum.New;

            txtCorpCd.SetEnable(true);
            txtCorpCd.Focus();
        }
        #endregion


        private void AddNewRow()
        {
            editListView.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(string);

            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.AddNewRow();
            editListView.MainGrid.MainView.Focus();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;

            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "FILE_CLS", "10");
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NO", GlobalVar.EmpNo);
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NM", GlobalVar.EmpNm);
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", "9999-12-31");
        }

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            DataParam para = new DataParam();
            para.Add("CORP_CD", param);

            if (param == null)
            {
                DataInit();
                return;
            }

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = (para as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R20");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD310310L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    dr.lcGroupBind(lc);
                    txtCorpCd.ReadOnly = true;
                    txtCorpCd.Text = dr["CORP_CD"].ToString();
                    txtCorpNm.Text = dr["CORP_NM"].ToString();
                    txtBregRsno.Text = dr["BREG_RSNO"].ToString();
                    txtExcutNm.Text = dr["EXCUT_NM"].ToString();
                    txtAddrMain.Text = dr["ADDR_MAIN"].ToString();
                    txtEmail.Text = dr["EMAIL"].ToString();
                    txtTelno.Text = dr["TELNO"].ToString();

                    //하단 회사정보 파일 그리드 DataLoad
                    if (CorpFileDataLoad() == false) return;

                    this.EditMode = Enums.EditModeEnum.Modify;
                }
                else
                {
                    MsgBox.ErrorShow(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }

        #region 하단 그리드 데이터 로드
        private bool CorpFileDataLoad()
        {
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("FILE_CLS", "10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD310110L10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataTable dtFile = res.GetData(0).GetDataTableColumnConvert("EFF_STDT", typeof(DateTime))
                                                     .GetDataTableColumnConvert("EFF_ENDT", typeof(DateTime));

                    editListView.DataSource = dtFile;
                    editListView.BestFitColumns();

                    if (dtFile.Rows.Count > 0)
                    {
                        this.dicFileInfo.Clear();

                        foreach (DataRow row in dtFile.Rows)
                        {
                            this.dicFileInfo.Add(row["FILE_NO"].GetNullToEmpty(), Convert.FromBase64String(row["FILE_DAT"].GetNullToEmpty()));
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                ShowErrBox(ex.ToString());
                return false;
            }
            return true;
        }
        #endregion


        protected override void DataSave(object arg, SaveCallback callback)
        {
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidateEditDtlGrid() == false) return;
            if (DataValidate(editListView.MainGrid) == false) return;
            if (EditMode == EditModeEnum.New && DataOverLapCheck() == false) return;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupNo)
                                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10")
                                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd);
                DataTable dtCorpFile = editListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                                      .DataTableColumnInputData("V_APP_YN", "N").Copy();

                dtCorpFile.Columns.Add("V_FILE_STR");

                foreach (DataRow row in dtCorpFile.Rows)
                {
                    if (row["R_CRUD"].GetNullToEmpty() == "I10" || row["R_CRUD"].GetNullToEmpty() == "U10")
                    {
                        if (row["V_FILE_DAT"] != null)
                        {
                            row["V_FILE_STR"] = row["V_FILE_DAT"];
                        }
                    }
                }

                dynamic sendValue = new ExpandoObject();

                sendValue.USP_CD310310L10_R10 = dtParams;
                sendValue.USP_QD310110L10_A10 = dtCorpFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, dtParams.Rows[0]["V_CORP_CD"].ToString());
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                        callback(arg, dtParams.Rows[0]["V_CORP_CD"].ToString());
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

        protected override void DataDelete(object arg, DeleteCallback callback)
        {
            if (DataValidate(lc) == false) return;
            if (txtCorpCd.Text.Equals(GlobalVar.CorpCd))
            {
                MsgBox.Show("현재 회사코드를 삭제할 수 없습니다.");
                return;
            }

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtCorp = FuncEx.lcGroupToDataTable(lc)
                                        .DataTableColumnInputData("R_CRUD", "D10");
                DataTable dtCorpFile = editListView.MainGrid.DataTable.SetParaRename()
                                       .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD310310L10_R10 = dtCorp;
                sendValue.USP_QD310110L10_A10 = dtCorpFile;


                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        DataLoad(null);
                    }
                    else
                    {
                        ShowErrBox(string.Join(Environment.NewLine, errorMessages));
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
            finally
            {
                CloseWait();
            }
        }

        #endregion

        #region // 그리드 필수 체크와 중복 체크 //
        private bool DataValidateEditDtlGrid()
        {
            try
            {
                if (txtCorpCd.EditValue == null)
                {
                    ShowMsgBox("회사코드를 입력해주세요");
                    return false;
                }

                if (txtCorpNm.EditValue == null)
                {
                    ShowMsgBox("회사명칭을 입력해주세요");
                    return false;
                }
            }
            catch
            {
                return false;
            }

            return true;
        }


        private bool DataOverLapCheck()
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();
                dynamic sendValue2 = new ExpandoObject();

                DataTable dtParams2 = FuncEx.lcGroupToDataTable(lcGroupNo)
                    .DataTableColumnInputData("R_CRUD", "R10");

                sendValue2.USP_CD310310L10_R10 = dtParams2;
                req.ProcParam.sendValue = sendValue2;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    DataRow[] dataRows = res.GetData(0).Select();
                    foreach (var row in dataRows)
                    {
                        if (row.ItemArray.Contains(txtCorpCd.EditValue))
                        {
                            ShowMsgBox("이미 등록된 회사코드 입니다");
                            return false;
                        }
                    }
                }
                else
                {
                    ShowErrBox(res.Message, res.ErrorObject);
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }

            return true;
        }
        #endregion

    }
}