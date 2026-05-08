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
using DevExpress.XtraEditors.Controls;
using System.IO;
using DevExpress.XtraBars;

namespace GMINMES.View.QD
{
    public partial class QD410110E10 : BaseForm
    {
        private byte[] array;
        private byte[] array2;

        #region Member
        Control[] controls = null;
        Dictionary<string, byte[]> dicFileInfo = new Dictionary<string, byte[]>();
        #endregion

        public QD410110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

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
            //필수코드
            lcItemClaCls.Tag = true;
            lcItemClaDt.Tag = true;
            lcItemClaEmpNo.Tag = true;
            lcItemClaOrgNo.Tag = true;
            lcItemClaInfo1.Tag = true;
            layoutControlItem2.Tag = true;

            SetFieldNames();

            txtClaNo.SetEnable();
            txtClaImgNm.SetEnable();
            txtClaUpgImgNm.SetEnable();


            //작성자
            txtClaEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400mAndCd1200m, "EMP_NO", "EMP_NAME", "RORD_EMP_NO", "RORD_EMP_NO_NM", new List<object> { GlobalVar.CorpCd, txtClaEmpNo.CodeName });
            txtClaEmpNo.EditValueChanged += (object value) =>
            {
                DataParam param = value as DataParam;
                if (param != null)
                {
                    txtClaEmpNo.CodeId = param["EMP_NO"].ToString();
                    txtClaEmpNo.CodeName = param["EMP_NAME"].ToString();
                    txtClaOrgNo.CodeId = param["ORG_NO"].ToString();
                    txtClaOrgNo.CodeName = param["ORG_NM"].ToString();
                }
            };
            
            txtClaEmpNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtClaEmpNo.CodeId = "";
                txtClaEmpNo.CodeName = "";
                txtClaOrgNo.CodeId = "";
                txtClaOrgNo.CodeName = "";
            };
            txtClaOrgNo.txtCodeNm.Properties.Buttons.Clear();
            txtClaOrgNo.txtCodeNm.SetEnable(false);

            //품목
            txtItemCd.SetInit(CodeHelpTypeEnum.GetPd1000mv3, "ITEM_CD", "ITEM_NM", new List<object> { GlobalVar.CorpCd, txtItemCd.CodeName });
            txtItemCd.EditValueChanged += (object value) =>

            txtItemCd.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtItemCd.CodeId = "";
                txtItemCd.CodeName = "";
            };

            //클레임거래처
            txtClaVendNo.SetInit(CodeHelpTypeEnum.GetCd1600mv5, "VEND_NO", "VEND_NM", "RORD_VEND_NO", "RORD_VEND_NO_NM", new List<object> { GlobalVar.CorpCd, txtClaVendNo.CodeName });

            txtClaVendNo.DeleteButtonClicked += (object sender, ButtonPressedEventArgs e) =>
            {
                txtClaVendNo.CodeId = "";
                txtClaVendNo.CodeName = "";
            };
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

            editListView.MainGrid.SetRepositoryItemButtonEdit("FILE_BTN", true, "파일선택");
            editListView.MainGrid.SetEditable("FILE_BTN");

            editListView.MainGrid.SetRepositoryItemLookUpEdit("DTL_CLS", "CD", "CD_NM", CodeHelpTypeEnum.GetCd4000m_Qd1000,
                new List<object> { GlobalVar.CorpCd, "60" });

            editListView.MainGrid.SetRepositoryItemButtonEdit("BUTTON_DOWNLOAD", true, "파일 다운로드");
            editListView.MainGrid.SetEditable("BUTTON_DOWNLOAD");

            editListView.MainGrid.SetEditable(true, "FILE_BTN", "REMK", "EFF_STDT", "EFF_ENDT", "DTL_CLS");

            editListView.ActAddClicked += (object sender, ItemClickEventArgs e) =>
            {
                if (this.EditMode == EditModeEnum.New)
                {
                    ShowMsgBox("일지 저장 후 파일을 등록할 수 있습니다.");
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

        protected override void InitCombo()
        {
            //클레임구분
            lupClaCls.SetDefault();
            lupClaCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD2000", GlobalVar.CorpCd);
        }
       
        protected override void DataInit()
        {
            controls.CallMethod("Clear");
            ClaImg.Image = null;
            ClaUpgImg.Image = null;
            this.EditMode = Enums.EditModeEnum.New;

            txtClaNo.EditValue = null;
            txtItemCd.CodeId = null;
            txtItemCd.CodeName = null;

            txtItemCd.SetEnable(true);

            //클레임구분 기본값 '공용'
            lupClaCls.EditValue = "00";

            //회수계획량, 회수량
            spnRePlanQty.EditValue = 0;
            spnReQty.EditValue = 0;

            dteClaDt.DateTime = DateTime.Now;
            dteClaUpgDt.DateTime = DateTime.Now;

            txtClaEmpNo.CodeId = GlobalVar.EmpNo;
            txtClaEmpNo.CodeName = GlobalVar.EmpNm;

            txtClaOrgNo.CodeId = GlobalVar.OrgNo;
            txtClaOrgNo.CodeName = GlobalVar.OrgNm;

            this.EditMode = Enums.EditModeEnum.New;
        }

        protected override void DataLoad(object param)
        {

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

                DataParam data = new DataParam();
                data.Add("CLA_NO",  param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD410110E10_A10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    
                    DataTable dtImage = res.GetData(0);
                    DataRow dr = dtImage.Rows[0];

                    array = Convert.FromBase64String(dr["CLA_BIN"].GetNullToEmpty());
                    array2 = Convert.FromBase64String(dr["CLA_UPG_BIN"].GetNullToEmpty());

                    //변수에 값이 있다면 StringToImage
                    //1. 발생사진
                    if(array.Count() > 0)
                    {
                        dtImage.Columns.Add("CLA_IMG", typeof(Image));

                        foreach (DataRow row in dtImage.Rows)
                        {
                            row["CLA_IMG"] = FuncEx.StringToImage(row["CLA_BIN"].GetNullToEmpty());
                        }
                        ClaImg.Image = dr["CLA_IMG"] as Image;
                    }

                    //2. 개선사진
                    if (array2.Count() > 0)
                    {
                        dtImage.Columns.Add("CLA_UPG_IMG", typeof(Image));

                        foreach (DataRow row in dtImage.Rows)
                        {
                            row["CLA_UPG_IMG"] = FuncEx.StringToImage(row["CLA_UPG_BIN"].GetNullToEmpty());
                        }
                        ClaUpgImg.Image = dr["CLA_UPG_IMG"] as Image;
                    }

                    dr.lcGroupBind(lc);
                    txtClaNo.SetEnable(false);
                    this.EditMode = Enums.EditModeEnum.Modify;

                    //발생날짜로 키(클레임번호)가 채번되기 때문에 한번 등록하면 수정 못하도록
                    dteClaDt.SetEnable(false);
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
        #region // 파일여부검사 //
        private bool EmpFileDataLoad()
        {
            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataParam data = new DataParam();
                data.Add("EMP_NO", txtClaNo.EditValue.GetNullToEmpty());
                data.Add("FILE_CLS", "60");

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

        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {

            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.UpdateCurrentRow();

            {
                if (DataValidate(lc) == false) return;
                if (DataValidate(editListView.MainGrid) == false) return;

                DataRequest req = null;
                DataResult res = null;
                try
                {
                    req = new DataRequest();
                    dynamic sendValue = new ExpandoObject();


                    DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                        .DataTableColumnInputData("V_CLA_NO", txtClaNo.Text)
                        .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10");
                    if (txtClaImgNm.EditValue != null || txtClaUpgImgNm.EditValue != null)
                    {
                        //Img데이터를 String으로 변환하기 위한 컬럼 추가
                        if (!dtParams.Columns.Contains("V_CLA_STR") && !dtParams.Columns.Contains("V_CLA_UPG_STR"))
                        {
                            dtParams.Columns.Add("V_CLA_STR");
                            dtParams.Columns.Add("V_CLA_UPG_STR");
                        }

                        foreach (DataRow row in dtParams.Rows)
                        { // 추가한 컬럼에 ImageToString
                           //1. 발생사진
                            if (row["V_CLA_IMG_NM"].GetNullToEmpty().Count() > 0)
                            {
                                row["V_CLA_STR"] = FuncEx.ImageToString(ClaImg.Image as Image).GetNullToEmpty();
                            }
                            //2. 개선사진
                            if (row["V_CLA_UPG_IMG_NM"].GetNullToEmpty().Count() > 0)
                            {
                                row["V_CLA_UPG_STR"] = FuncEx.ImageToString(ClaUpgImg.Image as Image).GetNullToEmpty();
                            }
                        }
                    }
                    DataTable dtEmpFile = editListView.MainGrid.DataTable.GetStateAddToDataTable().SetParaRename()
                                    .DataTableColumnInputData("V_EMP_NO", txtClaNo.Text.GetNullToEmpty())
                                    .DataTableColumnInputData("V_APP_YN", "N").Copy();

                    dtEmpFile.Columns.Add("V_FILE_STR");

                    foreach (DataRow row in dtEmpFile.Rows)
                    {
                        if (row["V_FILE_DAT"] != null)
                        {
                            row["V_FILE_STR"] = row["V_FILE_DAT"];
                        }
                    }

                    sendValue.USP_QD410110E10_A10 = dtParams;
                    sendValue.USP_QD310110L10_A10 = dtEmpFile;
                    req.ProcParam.sendValue = sendValue;

                    res = ServerProcRequest(req);
                    if (!res.IsError)
                    {
                        if (res.GetErrorNumber() == 0)
                        {
                            ShowMsgBox(DomainResourceHandler.GetMessageName("처리되었습니다."));
                            callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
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
        }

        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            if (txtClaNo.EditValue == null)
                return;

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_QD410110E10_A10 = dtParams;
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

        //PictureEdit에 발생사진 불러오기
        private void btnClaImg_Click(object sender, EventArgs e)
        {
            callImg(ClaImg, txtClaImgNm);
        }

        //PictureEdit에 개선사진 불러오기
        private void btnClaUpgImg_Click(object sender, EventArgs e)
        {
            callImg(ClaUpgImg, txtClaUpgImgNm);
        }

        private void callImg(PictureEdit imgct, TextEditEx txtct)
        {
            try
            {
                string filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = filter;
                if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Image image = Image.FromFile(ofd.FileName);
                    imgct.Image = image;
                    txtct.Text = Path.GetFileName(ofd.FileName);
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        #region //이벤트 처리//
        private void AddNewRow()
        {
            editListView.MainGrid.DataTable.Columns["FILE_DAT"].DataType = typeof(string);

            editListView.MainGrid.MainView.PostEditor();
            editListView.MainGrid.MainView.AddNewRow();
            editListView.MainGrid.MainView.Focus();
            editListView.MainGrid.MainView.UpdateCurrentRow();
            editListView.MainGrid.MainView.FocusedRowHandle = editListView.MainGrid.MainView.RowCount - 1;

            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "FILE_CLS", "60");
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_DT", DateTime.Now.ToString("yyyy-MM-dd"));
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NO", GlobalVar.EmpNo);
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "WRT_EMP_NM", GlobalVar.EmpNm);
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EFF_STDT", DateTime.Now.ToString("yyyy-MM-dd"));
            editListView.MainGrid.SetValue(editListView.MainGrid.MainView.FocusedRowHandle, "EFF_ENDT", "9999-12-31");
        }

        //private void ChkAutoGen_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (this.EditMode != EditModeEnum.New)
        //        return;

        //    lcFieldEmpNo.Enabled = !chkAutoGen.Checked;

        //    if (chkAutoGen.Checked)
        //    {
        //        txtEmpNo.Text = string.Empty;
        //        lcFieldEmpNo.Tag = false;
        //    }
        //    else
        //    {
        //        lcFieldEmpNo.Tag = true;
        //    }

        //    SetFieldNames();
        //}
        #endregion
    }
}