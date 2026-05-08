#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : CD110210E10
// Description  : 구성원등록
// Create By    : 2016.10.27  안경은
// Modified By  : 2020.05.11  김범식
//
//-----------------------------------------------------------------------------
#endregion

#region // Using //////////////////////////////////////////////////////////////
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

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.View.Handler;
using GMINMES.CL;
using DevExpress.XtraBars;
using System.IO;
#endregion

namespace GMINMES.View.CD
{
    public partial class CD110210E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        Dictionary<string, byte[]> dicFileInfo = new Dictionary<string, byte[]>();
        #endregion

        #region Constructor
        public CD110210E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            chkAutoGen.CheckedChanged += ChkAutoGen_CheckedChanged;
        }

        #endregion

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                Cancel = false,
                Confirm = false,
                Refresh = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Preview = false,
                Print = false
            });
        }
        protected override void InitControls()
        {
            lcFieldEmpNo.Tag = false;
            lcFieldEmpName.Tag = true;
            lcFieldHpNo.Tag = false;
            lcFieldEmail.Tag = false;
            lcItemOrgNo.Tag = true;
            lcItemEffStdt.Tag = true;
            lcItemEffEndt.Tag = true;
            lcItemWorkerCls.Tag = true;
            lcItemPosition.Tag = true;

            SetFieldNames();

            txtEmpNo.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            txtOrgNo.SetInit(CodeHelpTypeEnum.GetCd1200mv2, "ORG_NO", "ORG_NM", new List<object> { GlobalVar.CorpCd, txtOrgNo.CodeName });

            lupWorkerCls.SetDefault();
            lupWorkerCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1300", GlobalVar.CorpCd);

            //사번 등록 방법 업체별 디폴트 설정
            chkAutoGen.Checked = true;

            lcFieldEmpNo.Enabled = chkAutoGen.Checked;
            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

        }

        protected override void InitGrid()
        {
            editListView.MainGrid.Init();
            editListView.ButtonLinkVisible = false;
            editListView.ButtonUnlinkVisible = false;
            editListView.ButtonExportVisible = false;

            editListView.MainGrid.AddColumn("EMP_NO", "사원코드", false);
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

            editListView.MainGrid.Columns["EFF_ENDT"].Tag = ValiType.Require;

            editListView.MainGrid.SetRepositoryItemDateEdit("EFF_STDT", "d");
            editListView.MainGrid.SetRepositoryItemDateEdit("EFF_ENDT", "d");

            editListView.MainGrid.SetRepositoryItemButtonEdit("FILE_BTN", true, "파일선택", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/open_16x16.png"));
            editListView.MainGrid.SetEditable("FILE_BTN");

            editListView.MainGrid.SetRepositoryItemLookUpEdit("DTL_CLS", "CD", "CD_NM", CodeHelpTypeEnum.GetCd4000m_Qd1000,
                new List<object> { GlobalVar.CorpCd, "40" });

            editListView.MainGrid.SetRepositoryItemButtonEdit("BUTTON_DOWNLOAD", true, "파일 다운로드", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/download_16x16.png"));
            editListView.MainGrid.SetEditable("BUTTON_DOWNLOAD");

            editListView.MainGrid.SetEditable(true, "FILE_BTN", "REMK", "EFF_STDT", "EFF_ENDT", "DTL_CLS");

            editListView.ActAddClicked += (object sender, ItemClickEventArgs e) =>
            {
                if (this.EditMode == EditModeEnum.New)
                {
                    ShowMsgBox("사원 정보 저장 후 파일을 등록할 수 있습니다.");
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
            editListView.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(string);
            editListView.MainGrid.BestFitColumns();
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            this.EditMode = Enums.EditModeEnum.New;
            dteEffEndt.EditValue = "9999-12-31";
            dteEffStdt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            txtOrgNo.CodeId = GlobalVar.OrgNo;
            txtOrgNo.CodeName = GlobalVar.OrgNm;

            txtEmpNo.Focus();
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {
            DataParam para = new DataParam();
            para.Add("EMP_NO", param);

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
                sendValue.USP_CD110210L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    dr.lcGroupBind(lc);
                    txtOrgNo.CodeId = dr["ORG_NO"];
                    txtOrgNo.CodeName = dr["ORG_NO_NM"];

                    //dteEffEndt.SetEnable(false);
                    txtEmpNo.SetEnable(false);

                    this.EditMode = Enums.EditModeEnum.Modify;
                    chkAutoGen.Enabled = false;

                    if (EmpFileDataLoad() == false) return;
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

        /// <summary>
        /// 하단 파일 업로드 그리드 데이터 로드
        /// </summary>
        /// <returns></returns>
        private bool EmpFileDataLoad()
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("EMP_NO", txtEmpNo.EditValue.GetNullToEmpty());
                data.Add("FILE_CLS", "40");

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

        protected override void DataSave(object arg, SaveCallback callback)
        {
            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();

            if (DataValidate(lc) == false) return;
            if (DataValidate(editListView.MainGrid) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("V_EMP_NO", txtEmpNo.Text)
                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10");

                DataTable dtEmpFile = editListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                                    .DataTableColumnInputData("V_EMP_NO", txtEmpNo.Text.GetNullToEmpty())
                                    .DataTableColumnInputData("V_APP_YN", "N").Copy();

                dtEmpFile.Columns.Add("V_FILE_STR");

                foreach (DataRow row in dtEmpFile.Rows)
                {
                    if (row["V_FILE_DAT"] != null)
                    {
                        row["V_FILE_STR"] = row["V_FILE_DAT"];
                    }
                }

                sendValue.USP_CD110210E10_A10 = dtParams;
                sendValue.USP_QD310110L10_A10 = dtEmpFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        //TODO: 보건증 등록 시 일정관리 자동 입력
                        //dtEmpFile Table 의 Row가 1건 이상이고 DTL_CLS (문서종류)가 40(보건증)이면
                        if (dtEmpFile.Rows.Count > 0 && dtEmpFile.AsEnumerable().Where(row => row["V_DTL_CLS"].GetNullToEmpty() == "40").Any())
                        {
                            for (int i = 0; i < dtEmpFile.Rows.Count; i++)
                            {
                                dtEmpFile.Rows[i]["V_FILE_NO"] = res.GetData(1).Rows[i]["RTN_KEY"].GetNullToEmpty();
                            }

                            //일정관리 자동입력 메서드 실행
                            if (PlanDataSave(dtEmpFile) == true && NoticeDataSave(dtEmpFile) == true)
                            {
                                ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                                callback(arg, res.GetData(0).Rows[0]["RTN_KEY"]);
                            }
                            else
                            {
                                ShowMsgBox(res.GetErrorMessage());
                                callback(arg, res.GetData(0).Rows[0]["RTN_KEY"]);
                            }
                        }
                        else
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                            callback(arg, res.GetData(0).Rows[0]["RTN_KEY"]);
                        }

                    }
                    else
                    {
                        ShowMsgBox(res.GetErrorMessage());
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"]);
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
            }
        }

        private bool NoticeDataSave(DataTable dtEmpFile)
        {
            try
            {
                DataTable dtParam = new DataTable();

                dtParam.Columns.Add("R_CRUD");
                dtParam.Columns.Add("NOTI_TITLE");
                dtParam.Columns.Add("NOTI_CONTS");
                dtParam.Columns.Add("NOTI_DT_ST");
                dtParam.Columns.Add("NOTI_DT_ED");
                dtParam.Columns.Add("FILE_NO");

                int i = 0;
                foreach (DataRow row in dtEmpFile.Rows)
                {
                    if (row["V_DTL_CLS"].GetNullToEmpty() == "40")
                    {
                        dtParam.RowAdd();
                        dtParam.Rows[i]["R_CRUD"] = row["R_CRUD"].GetNullToEmpty();
                        dtParam.Rows[i]["NOTI_TITLE"] = string.Format("보건증 갱신기간 - {0}", txtEmpName.Text);
                        dtParam.Rows[i]["NOTI_CONTS"] = string.Format("파일번호:{0}", row["V_FILE_NO"].GetNullToEmpty());
                        dtParam.Rows[i]["NOTI_DT_ST"] = (Convert.ToDateTime(row["V_EFF_ENDT"]).AddDays(-7)).GetDateTimeConvert("yyyy-MM-dd");
                        dtParam.Rows[i]["NOTI_DT_ED"] = row["V_EFF_ENDT"].GetDateTimeConvert("yyyy-MM-dd");
                        dtParam.Rows[i]["FILE_NO"] = string.Format("파일번호:{0}", row["V_FILE_NO"].GetNullToEmpty());

                        i++;
                    }
                }

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD310210E10_A20", dtParam.SetParaRename()));

                ReturnData rtn = ProcCall(list);

                if (rtn.success) return true;
                else return false;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }

        private bool PlanDataSave(DataTable dtPlan)
        {
            try
            {
                DataTable dtParam = new DataTable();

                dtParam.Columns.Add("R_CRUD");
                dtParam.Columns.Add("PLAN_ST_DT", typeof(DateTime));
                dtParam.Columns.Add("PLAN_ED_DT", typeof(DateTime));
                dtParam.Columns.Add("TITLE");
                dtParam.Columns.Add("REMK");
                dtParam.Columns.Add("LABEL");
                dtParam.Columns.Add("ALL_DAY_YN");
                dtParam.Columns.Add("ReminderInfo");
                dtParam.Columns.Add("FILE_NO");

                int i = 0;
                foreach (DataRow row in dtPlan.Rows)
                {
                    if (row["V_DTL_CLS"].GetNullToEmpty() == "40")
                    {
                        dtParam.RowAdd();
                        dtParam.Rows[i]["R_CRUD"] = row["R_CRUD"].GetNullToEmpty();
                        dtParam.Rows[i]["PLAN_ST_DT"] = Convert.ToDateTime(row["V_EFF_ENDT"]).AddDays(-7);
                        dtParam.Rows[i]["PLAN_ED_DT"] = Convert.ToDateTime(row["V_EFF_ENDT"]);
                        dtParam.Rows[i]["TITLE"] = string.Format("보건증 - {0}", txtEmpName.Text);
                        dtParam.Rows[i]["REMK"] = row["V_FILE_NO"].GetNullToEmpty();
                        dtParam.Rows[i]["LABEL"] = 8;
                        dtParam.Rows[i]["ALL_DAY_YN"] = true;
                        dtParam.Rows[i]["ReminderInfo"] = "1.00:00:00";
                        dtParam.Rows[i]["FILE_NO"] = row["V_FILE_NO"].GetNullToEmpty();

                        i++;
                    }
                }

                List<SendDataV2> list = new List<SendDataV2>();
                list.Add(new SendDataV2("USP_CD310410L10_A20", dtParam.SetParaRename()));

                ReturnData rtn = ProcCall(list);

                if (rtn.success) return true;
                else return false;
            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
                return false;
            }
        }

        protected override void DataDelete(object arg, DeleteCallback callback)
        {

            if (DataValidate(lc) == false) return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtParams = FuncEx.lcGroupToDataTable("V_", lcGroupEdit)
                    .DataTableColumnInputData("R_CORP_CD", GlobalVar.CorpCd)
                    .DataTableColumnInputData("V_EMP_NO", txtEmpNo.Text)
                    .DataTableColumnInputData("R_EMP_NO", GlobalVar.EmpNo)
                    .DataTableColumnInputData("R_CRUD", "D10")
                    .DataTableColumnInputData("R_DUMMY", "");
                DataTable dtEmpFile = editListView.MainGrid.DataTable.SetParaRename()
                                      .DataTableColumnInputData("R_CRUD", "D10");


                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD110210E10_A10 = dtParams;
                sendValue.USP_QD310110L10_A10 = dtEmpFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox("삭제되었습니다.");
                        callback(arg, res.GetReturnValue());
                    }
                    else
                    {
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
            }
        }
        #endregion

        #region //이벤트 처리//
        private void AddNewRow()
        {
            editListView.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(string);

            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.AddNewRow();
            editListView.MainGrid.MainView.Focus();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;

            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "FILE_CLS", "40");
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NO", GlobalVar.EmpNo);
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NM", GlobalVar.EmpNm);
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", DateTime.Now.AddYears(1).ToString("yyyy-MM-dd"));
        }

        private void ChkAutoGen_CheckedChanged(object sender, EventArgs e)
        {
            if (this.EditMode != EditModeEnum.New)
                return;

            lcFieldEmpNo.Enabled = !chkAutoGen.Checked;

            if (chkAutoGen.Checked)
            {
                txtEmpNo.Text = string.Empty;
                lcFieldEmpNo.Tag = false;
            }
            else
            {
                lcFieldEmpNo.Tag = true;
            }

            SetFieldNames();
        }
        #endregion
    }
}