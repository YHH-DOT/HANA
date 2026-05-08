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
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

using GMINMES.View.Bases;
using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models.Helper;
using GMINMES.View.Helper;
using GMINMES.View.Enums;
using GMINMES.View.Controls;
using GMINMES.Util.Handler;
using GMINMES.View;
using GMINMES.View.Handler;
using System.IO;

namespace GMINMES.View.CD
{
    public partial class CD130110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        Dictionary<string, byte[]> dicFileInfo = new Dictionary<string, byte[]>();
        #endregion

        public CD130110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            txtPostNo.ZipCodeChanged += (object obj) =>
            {
                if (obj != null)
                {
                    txtAddrMain.EditValue = ((DataParam)obj).GetValue("ADDR1");
                    txtAddrGita.EditValue = ((DataParam)obj).GetValue("ADDR2");
                }
                else
                {
                    txtAddrMain.Clear();
                    txtAddrGita.Clear();
                }
            };

            editPrdtGrid.ActAddClicked += editPrdtGrid_ActAddClicked;
            editPrdtGrid.ActDeleteClicked += editPrdtGrid_ActDeleteClicked;
            fileListView.ActAddClicked += FileListView_ActAddClicked;
            fileListView.ActDeleteClicked += FileListView_ActDeleteClicked;
        }

        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = true,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = true,
                Cancel = false,
                Delete = true,
                Confirm = false,
                Next = false,
                Previous = false,
                Download = false,
                Copy = false,
                Refresh = false,
                Export = true,
                Print = true,
                Preview = true

            });
        }
        protected override void InitControls()
        {
            lcItemEmetCls.Tag = true;
            lcItemVendCls.Tag = true;
            lcItemVendNm.Tag = true;
            lupEmetCls.SetEnable(false);
            if (GlobalVar.CorpCd == "1050")
            {
                lcItemVendCd.Tag = true;
            }
            else
            {
                txtVendNo.SetEnable(false);
               
            }
            SetFieldNames();

            txtBregRsno.SetFormat("###-##-#####");
            txtCorpNo.SetFormat("######-#######");

            //spinEdit 최대값 최소값 지정
            spnClosDt.Properties.MinValue = 0;
            spnClosDt.Properties.MaxValue = 31;

            txtVendNm.EditValueChanged += txtVendNm_EditValueChanged;

        }

        protected override void InitCombo()
        {

            lupVendCls.SetDefault();
            lupVendCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1010", GlobalVar.CorpCd);
            if (lupVendCls.RowCount > 0) lupVendCls.SelectedIndex = 0;

            lupPsagWacd.SetDefault();
            lupPsagWacd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1200", GlobalVar.CorpCd);
            if (lupPsagWacd.RowCount > 0) lupPsagWacd.SelectedIndex = 0;


            //확장 거래처분류(기존) -> 과세형태
            lupVendTpy.SetDefault();
            lupVendTpy.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1145", GlobalVar.CorpCd);
            //확장 거래처등급
            lupVendGrd.SetDefault();
            lupVendGrd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1150", GlobalVar.CorpCd);
            //확장 거래처상태
            lupVendSta.SetDefault();
            lupVendSta.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1160", GlobalVar.CorpCd);
            //확장 지역구분
            lupRegnCls.SetDefault();
            lupRegnCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "SM1050", GlobalVar.CorpCd);
            //확장 영업담당자
            lupDsaleCls.SetDefault();
            lupDsaleCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1130", GlobalVar.CorpCd);
            //확장 은행코드
            lupBankCls.SetDefault();
            lupBankCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "CD1180", GlobalVar.CorpCd);
            //확장 납품상세코드
            lupEmetsubCls.SetDefault();
            lupEmetsubCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1370", GlobalVar.CorpCd);
            //확장 납품코드
            lupEmetCls.SetDefault();
            lupEmetCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "PD1360", GlobalVar.CorpCd);
            

        }
        protected override void InitGrid()
        {
            try
            {
                #region 거래처별 담당자 등록 그리드
                editPrdtGrid.MainGrid.Init();
                editPrdtGrid.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                editPrdtGrid.MainGrid.AddColumn("VEND_NO", "거래처번호", false);
                editPrdtGrid.MainGrid.AddColumn("VEND_SQ", "순번", false);
                editPrdtGrid.MainGrid.AddColumn("EMP_NM", "담당자");
                editPrdtGrid.MainGrid.AddColumn("ORG_NM", "부서명");
                editPrdtGrid.MainGrid.AddColumn("TEL_NO", "전화번호");
                editPrdtGrid.MainGrid.AddColumn("FAX_NO", "팩스번호");
                editPrdtGrid.MainGrid.AddColumn("CEL_NO", "휴대폰번호");
                editPrdtGrid.MainGrid.AddColumn("E_MAIL", "E-Mail");
                editPrdtGrid.MainGrid.AddColumn("REMK", "기록사항");
                editPrdtGrid.MainGrid.AddColumn("DATA_REGDT", "등록수정일", false);
                editPrdtGrid.MainGrid.AddColumn("DATA_REGNT", "등록수정자", false);

                editPrdtGrid.MainGrid.Editable = true;
                editPrdtGrid.ButtonLinkVisible = false;
                editPrdtGrid.ButtonUnlinkVisible = false;
                editPrdtGrid.ButtonExportVisible = false;

                editPrdtGrid.MainGrid.SetEditable(new List<string>
                {
                    "EMP_NM", "ORG_NM", "TEL_NO", "FAX_NO", "CEL_NO", "E_MAIL", "REMK"
                });
                #endregion

                #region 거래처 정보 문서 업로드 그리드
                fileListView.MainGrid.Init();
                fileListView.ButtonLinkVisible = false;
                fileListView.ButtonUnlinkVisible = false;
                fileListView.ButtonExportVisible = false;

                fileListView.MainGrid.AddColumn("CORP_CD", "회사코드", false);
                fileListView.MainGrid.AddColumn("FILE_NO", "파일번호");
                fileListView.MainGrid.AddColumn("FILE_CLS", "파일구분", false);
                fileListView.MainGrid.AddColumn("DTL_CLS", "파일구분");
                fileListView.MainGrid.AddColumn("FILE_NM", "파일명");
                fileListView.MainGrid.AddColumn("FILE_DAT", "파일데이터", false);
                fileListView.MainGrid.AddColumn("FILE_BTN", "파일선택");
                fileListView.MainGrid.AddColumn("APP_YN", "승인여부", false);
                fileListView.MainGrid.AddColumn("REMK", "비고");
                fileListView.MainGrid.AddColumn("WRT_DT", "작성일자", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                fileListView.MainGrid.AddColumn("WRT_EMP_NO", "작성자", false);
                fileListView.MainGrid.AddColumn("WRT_EMP_NM", "작성자명");
                fileListView.MainGrid.AddColumn("EFF_STDT", "유효시작일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                fileListView.MainGrid.AddColumn("EFF_ENDT", "유효종료일", HorzAlignment.Center, FormatType.DateTime, "yyyy-MM-dd");
                fileListView.MainGrid.AddColumn("BUTTON_DOWNLOAD", "다운로드", HorzAlignment.Center);

                fileListView.MainGrid.SetRepositoryItemButtonEdit("FILE_BTN", true, "파일선택", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/open_16x16.png"));
                fileListView.MainGrid.SetEditable("FILE_BTN");

                fileListView.MainGrid.SetRepositoryItemDateEdit("EFF_STDT", "d");
                fileListView.MainGrid.SetRepositoryItemDateEdit("EFF_ENDT", "d");

                fileListView.MainGrid.SetRepositoryItemButtonEdit("BUTTON_DOWNLOAD", true, "파일 다운로드", DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/download_16x16.png"));
                fileListView.MainGrid.SetEditable("BUTTON_DOWNLOAD");

                fileListView.MainGrid.SetRepositoryItemLookUpEdit("DTL_CLS", "CD", "CD_NM", CodeHelpTypeEnum.GetCd4000m_Qd1000,
                                        new List<object> { GlobalVar.CorpCd, "30" });

                fileListView.MainGrid.SetEditable(true, "FILE_BTN", "REMK", "EFF_STDT", "EFF_ENDT", "DTL_CLS");

                #region 파일 업로드 버튼 클릭 이벤트
                ((RepositoryItemButtonEdit)fileListView.MainGrid.MainView.Columns["FILE_BTN"].ColumnEdit).ButtonClick += (sender, e) =>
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

                            fileListView.MainGrid.SetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_NM", Path.GetFileName(ofd.FileName));
                            fileListView.MainGrid.SetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_DAT", Convert.ToBase64String(file_dat));
                            fileListView.BestFitColumns();
                        }

                    }
                    catch (Exception ex)
                    {
                        MsgBox.ErrorShow("파일 업로드 중 오류발생", ex);
                    }
                };
                #endregion

                #region 파일 다운로드 버튼 클릭 이벤트
                ((RepositoryItemButtonEdit)fileListView.MainGrid.MainView.Columns["BUTTON_DOWNLOAD"].ColumnEdit).ButtonClick += (sender, args) =>
                {
                    var file_no = fileListView.MainGrid.GetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_NO").GetNullToEmpty();
                    if (file_no != string.Empty)
                    {
                        SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                        saveFileDialog1.Filter = "All files (*.*)|*.*";
                        saveFileDialog1.FilterIndex = 2;
                        saveFileDialog1.FileName = fileListView.MainGrid.GetValue(fileListView.MainGrid.FocusedRowHandle, "FILE_NM").GetNullToEmpty();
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
                #endregion 파일 다운로드 끝
                #endregion INIT GRID 끝

            }
            catch (Exception ex)
            {
                ShowErrBox(ex);
            }
        }
        protected override void DataInit()
        {
            txtVendNo.EditValue = null;
            txtVendNm.EditValue = null;
            txtVendSm.EditValue = null;
            chkUseYn.EditValue = "Y";

            editPrdtGrid.MainGrid.DataSource = null;
            editPrdtGrid.MainGrid.EmptyDataTableBinding();

            editPrdtGrid.SetToolbarVisible(true);
            editPrdtGrid.ButtonAddVisible = true;
            editPrdtGrid.ButtonAddEnabled = true;
            editPrdtGrid.ButtonDeleteVisible = true;
            editPrdtGrid.ButtonDeleteEnabled = true;
            editPrdtGrid.SetEnable(true);

            txtBregRsno.SetFormat("###-##-#####");
            txtCorpNo.SetFormat("######-#######");

            lupRegnCls.EditValue = "00";
            spnClosDt.EditValue = 0;
            txtVendNo.EditValue = null;
            lupVendCls.EditValue = "10";
            lupVendTpy.EditValue = "10";
            lupVendGrd.EditValue = "10";
            lupVendSta.EditValue = "10";
            txtVendNm.EditValue = null;
            txtVendSm.EditValue = null;
            txtExcutNm.EditValue = null;
            txtBregRsno.EditValue = null;
            txtCorpNo.EditValue = null;
            txtBsln.EditValue = null;
            txtBscl.EditValue = null;
            txtVatEmail.EditValue = null;
            txtVatEmailsub.EditValue = null;
            txtAddrMain.EditValue = null;
            txtPostNo.EditValue = null;
            txtAddrGita.EditValue = null;
            txtTelno.EditValue = null;
            txtFaxno.EditValue = null;
            txtOldCd.EditValue = null;
            memRemk.EditValue = null;
            lupDsaleCls.EditValue = "9999";
            lupEmetCls.EditValue = "10";
            lupEmetsubCls.EditValue = "1010";
            lupBankCls.EditValue = "9999";
            txtCntItem.EditValue = null;
            txtAcctNo.EditValue = null;
            txtEmail1.EditValue = null;
            txtDefRegnp.EditValue = null;
            txtRelVend.EditValue = null;


            this.EditMode = Enums.EditModeEnum.New;
            lupVendCls.Focus();
        }
        protected override void DataLoad(object param)
        {
            if (param == null)
            {
                DataInit();
                return;
            }
            ShowWait();

            DataRequest req = null;
            DataResult res = null;

            try
            {

                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("CORP_CD", GlobalVar.CorpCd);
                data.Add("VEND_NO", param);

                //Edit 프로시저는 R11 (WHERE절 마감일 제거)
                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R11");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD130110L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        this.EditMode = EditModeEnum.Modify;

                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);


                        chkUseYn.Checked = false;
                        if (dr["use_yn"].ToString() == "Y")
                        {
                            chkUseYn.Checked = true;
                        }

                        this.EditMode = Enums.EditModeEnum.Modify;
                        txtVendNo.SetEnable(false);
                        txtVendNm.Focus();

                        DataRequest req2 = new DataRequest();

                        //담당자 Grid 호출 프로시저 변경으로 R20추가)
                        DataTable dtParams2 = (data as DataParam).GetDictionaryToDataTable().SetParaRename().DataTableColumnInputData("R_CRUD", "R20");

                        dynamic sendValue2 = new ExpandoObject();
                        sendValue2.USP_CD130110L10_R10 = dtParams2;
                        req2.ProcParam.sendValue = sendValue2;

                        DataResult res2 = ServerProcRequest(req2);
                        if (!res2.IsError)
                        {
                            DataTable DT = res2.GetData(0);

                            editPrdtGrid.DataSource = res2.GetData(0);
                            editPrdtGrid.BestFitColumns();
                        }
                        else
                        {
                            ShowErrBox(res2.Message, res2.ErrorObject);
                        }

                        DataRequest req3 = new DataRequest();

                        DataTable dtVendFile = (data as DataParam).GetDictionaryToDataTable()
                                            .DataTableColumnInputData("R_CRUD", "R10")
                                            .DataTableColumnInputData("FILE_CLS", "30").SetParaRename();


                        dynamic sendValue3 = new ExpandoObject();
                        sendValue3.USP_QD310110L10_A10 = dtVendFile;

                        req3.ProcParam.sendValue = sendValue3;
                        DataResult res3 = ServerProcRequest(req3);
                        if (!res3.IsError)
                        {
                            DataTable dtFile = res3.GetData(0).GetDataTableColumnConvert("EFF_STDT", typeof(DateTime))
                                                              .GetDataTableColumnConvert("EFF_ENDT", typeof(DateTime));

                            fileListView.DataSource = dtFile;
                            fileListView.BestFitColumns();

                            if (dtFile.Rows.Count > 0)
                            {
                                this.dicFileInfo.Clear();

                                foreach (DataRow row in dtFile.Rows)
                                {
                                    this.dicFileInfo.Add(row["FILE_NO"].GetNullToEmpty(), Convert.FromBase64String(row["FILE_DAT"].GetNullToEmpty()));
                                }
                            }
                        }
                    }
                    tabbedControlGroup1.SelectedTabPageIndex = 0;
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
                CloseWait();
            }
        }
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {

            string VendNo = null;
       
            VendNo = lupEmetCls.EditValue.GetNullToEmpty();
            if (VendNo == "")
            {
                MsgBox.Show("출고방법을 선택해주세요!");
                lupEmetsubCls.Focus();
                return;
            }

            //그리드 상태 업데이트
            editPrdtGrid.MainGrid.MainView.PostEditor();
            editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
            fileListView.MainGrid.MainView.PostEditor();
            fileListView.MainGrid.MainView.UpdateCurrentRow();

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;
            if (DataValidateEditPrdtGrid() == false) return;

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtVendMst = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", (this.EditMode == Enums.EditModeEnum.New) ? "I10" : "U10")
                    .DataTableColumnInputData("V_POST_NO", txtPostNo.EditValue)
                    .DataTableColumnInputData("V_ROWSTATE", "INSERT");
                DataTable dtVendDet = editPrdtGrid.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename();
                DataTable dtVendFile = fileListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                                        .DataTableColumnInputData("V_VEND_NO", txtVendNo.EditValue.GetNullToEmpty())
                                        .DataTableColumnInputData("V_APP_YN", "N");

                dtVendMst.Columns.Add();

                dtVendFile.Columns.Add("V_FILE_STR");

                foreach (DataRow row in dtVendFile.Rows)
                {
                    if (row["R_CRUD"].GetNullToEmpty() == "I10" || row["R_CRUD"].GetNullToEmpty() == "U10")
                    {
                        if (row["V_FILE_DAT"] != null)
                        {
                            row["V_FILE_STR"] = row["V_FILE_DAT"];
                        }
                    }
                }

                //구버전의 Mst-Sub 구조 저장 1:N구조밖에 할 수 없다.
                //마스터 프로시저에서 { dtVendMst, "V_VEND_NO" } 배열로 List와 String값을 넘기면
                //다음에 오는 프로시저는 RTN_KEY값이 V_VEND_NO로 가져올 수 있다.
                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD130110E10_A10 = new object[] { dtVendMst, "V_VEND_NO" };
                sendValue.USP_CD130110E10_A20 = dtVendDet;
                sendValue.USP_QD310110L10_A10 = dtVendFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        txtVendNo.EditValue = res.GetReturnValue();
                        callback(arg, res.GetReturnValue());
                        this.EditMode = EditModeEnum.Modify;
                    }
                    else
                    {
                        ShowErrBox(res.GetErrorMessage());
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
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            if (txtVendNo.EditValue == null)
                return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                DataTable dtVendMst = FuncEx.lcGroupToDataTable(lcGroupEdit).DataTableColumnInputData("V_ROWSTATE", "DELETE")
                                                                            .DataTableColumnInputData("R_CRUD", "D10");
                DataTable dtVendFile = fileListView.MainGrid.DataTable.SetParaRename()
                                        .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_CD130110E10_A10 = new object[] { dtVendMst, "VEND_NO" };
                sendValue.USP_QD310110L10_A10 = dtVendFile;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                    callback(arg, null);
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

        #region 이벤트
        void editPrdtGrid_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            AddNewRow();

        }
        void editPrdtGrid_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (editPrdtGrid.MainGrid.FocusedRowHandle < 0)
                return;

            editPrdtGrid.MainGrid.MainView.DeleteRow(editPrdtGrid.MainGrid.FocusedRowHandle);

        }

        private void AddNewRow()
        {
            if (this.EditMode == EditModeEnum.Modify)
            {
                editPrdtGrid.MainGrid.MainView.PostEditor();
                editPrdtGrid.MainGrid.MainView.AddNewRow();
                editPrdtGrid.MainGrid.MainView.Focus();
                editPrdtGrid.MainGrid.MainView.UpdateCurrentRow();
                editPrdtGrid.MainGrid.MainView.FocusedRowHandle = editPrdtGrid.MainGrid.MainView.RowCount - 1;
            }
            else
            {
                MsgBox.Show("상단의 거래처 정보를 저장해주세요.");
                return;
            }

        }
        private void FileListView_ActDeleteClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (fileListView.MainGrid.FocusedRowHandle < 0)
                return;

            fileListView.MainGrid.MainView.DeleteRow(fileListView.MainGrid.FocusedRowHandle);
            fileListView.MainGrid.PostEditor();
        }

        private void FileListView_ActAddClicked(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (this.EditMode == EditModeEnum.New)
            {
                ShowMsgBox("거래처 정보 저장 후 파일을 등록할 수 있습니다.");
                return;
            }

            AddNewRow2();
            fileListView.MainGrid.BestFitColumns();
        }

        private void AddNewRow2()
        {
            fileListView.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(string);

            fileListView.MainGrid.MainView.PostEditor();
            fileListView.MainGrid.MainView.AddNewRow();
            fileListView.MainGrid.MainView.Focus();
            fileListView.MainGrid.MainView.UpdateCurrentRow();
            fileListView.MainGrid.MainView.FocusedRowHandle = fileListView.MainGrid.MainView.RowCount - 1;

            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "FILE_CLS", "30");
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "WRT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NO", GlobalVar.EmpNo);
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NM", GlobalVar.EmpNm);
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            fileListView.MainGrid.SetValue(fileListView.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", "9999-12-31");
        }
        #endregion


        #region // DataValidate ///////////////////////////////////////////////
        private bool DataValidateEditPrdtGrid()
        {
            try
            {
                string strBregRsno = txtBregRsno.EditValue.GetNullToEmpty();
                string strCorpNo = txtCorpNo.EditValue.GetNullToEmpty();


                if (strBregRsno.Length > 0 && strBregRsno.Length < 10)

                {
                    MsgBox.Show("사업자 등록번호를 바르게 입력하세요");
                    return false;
                }

                if (strCorpNo.Length > 0 && strCorpNo.Length < 13)
                {
                    MsgBox.Show("법인 등록번호를 바르게 입력하세요");
                    return false;
                }


                if (editPrdtGrid.MainGrid.RecordCount > 0)
                {
                    for (int i = 0; i < editPrdtGrid.MainGrid.MainView.DataRowCount; i++)
                    {
                        string EMP_NM = editPrdtGrid.MainGrid.GetValue(i, "EMP_NM").ToString();
                        string ORG_NM = editPrdtGrid.MainGrid.GetValue(i, "ORG_NM").ToString();

                        if (EMP_NM == "")
                        {
                            MsgBox.Show(string.Format("{0}행의 사원명을 입력하세요: ", i + 1));
                            return false;
                        }

                    }
                }

                return true;
            }
            catch
            {

                return false;
            }
        }

        #endregion

        void txtVendNm_EditValueChanged(object sender, EventArgs e)
        {

            txtVendSm.EditValue = txtVendNm.EditValue;


        }

        private void lupEmetsubCls_EditValueChanged(object sender, EventArgs e)
        {
            lupEmetCls.EditValue = lupEmetsubCls.GetColumnValue("CD_V1");
        }
    }
}