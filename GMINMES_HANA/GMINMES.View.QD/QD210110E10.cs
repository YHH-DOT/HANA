#region Header
//---------------------------------------------------------------------------
//
// Class Name   : QD210110E10
// Description  : 문서등록 등록, 수정폼
// Create By    : 2018.08.17 김영회
//
//---------------------------------------------------------------------------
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
using System.Text.RegularExpressions;

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;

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
using GMINMES.Util.Resources;

namespace GMINMES.View.QD
{
    public partial class QD210110E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        int RtOcashNo = 0;
        private bool isSaveAndNew = false;
        string path;
        byte[] array;
        #endregion

        public QD210110E10()
        {
            InitializeComponent();

            controls = lc.GetAllControls().Where(con => con.GetType() != typeof(LayoutControlEx)).ToArray();

            //업로드 버튼 클릭
            btnQdcDat.ButtonClick += delegate (object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
            {
                OpenFileDialog dialog = new OpenFileDialog();
                //dialog.Filter = "Text files | *.txt"; // file types, that will be allowed to upload
                dialog.Filter = "Files|*.doc;*docx;*.xls;*.xlsx;*.ppt;*.pptx;*.pdf;*jpg;*jpeg"; // file types, that will be allowed to upload
                dialog.Multiselect = false; // allow/deny user to upload more than one file at a time
                dialog.RestoreDirectory = true;
                if (dialog.ShowDialog() == DialogResult.OK) // if user clicked OK
                {
                    if (dialog.FileName != "")
                    {
                        path = dialog.FileName; // get name of file
                        btnQdcDat.Text = dialog.SafeFileName;
                        array = File.ReadAllBytes(dialog.FileName);
                        Convert.ToBase64String(array);
                    }
                 }
            };

            //다운로드 버튼 클릭
            btnDown.Click += BtnDown_Click;

            //데이터에 따른 Type 설정
            btnQdcDat.EditValueChanged += BtnQdcDat_EditValueChanged;

            //Type에 따른 Validation 설정
            lupQdcTyp.EditValueChanged += LupQdcTyp_EditValueChanged;

        }

        private void LupQdcTyp_EditValueChanged(object sender, EventArgs e)
        {
            if (lupQdcTyp.EditValue.GetNullToEmpty() == "00")
            {
                //lcItemQdcTyp.Tag = false;
                //lupQdcTyp.EditValue = "";
                //lupQdcTyp.SetEnable(false);

                lcItemQdcCls.Tag = false;
                lupQdcCls.EditValue = "00";
                lupQdcCls.SetEnable(false);

                lcItemQdcDat.Tag = false;
                btnQdcDat.EditValue = "";
                btnQdcDat.SetEnable(false);
                lcItemQdcVer.Tag = false;
                txtQdcVer.EditValue = "";
                txtQdcVer.SetEnable(false);
                SetFieldNames();
            }
            else
            {
                lcItemQdcTyp.Tag = true;
                lupQdcTyp.SetEnable(true);
                lcItemQdcCls.Tag = true;
                lupQdcCls.SetEnable(true);
                lcItemQdcDat.Tag = true;
                btnQdcDat.SetEnable(true);
                txtQdcVer.SetEnable(true);
            }
        }

        private void BtnQdcDat_EditValueChanged(object sender, EventArgs e)
        {
            if (Path.GetExtension(btnQdcDat.EditValue.GetNullToEmpty()) != "")
            {
                var pathExtension = Path.GetExtension(btnQdcDat.EditValue.GetNullToEmpty());
                if (pathExtension == ".pdf")
                {
                    lupQdcTyp.EditValue = "10";
                }
                else if(pathExtension == ".doc" || pathExtension == ".docx")
                {
                    lupQdcTyp.EditValue = "11";
                }
                else  if(pathExtension == ".xls" || pathExtension == ".xlsx")
                {
                    lupQdcTyp.EditValue = "12";
                }
                else if(pathExtension == ".ppt" || pathExtension == ".pptx")
                {
                    lupQdcTyp.EditValue = "13";
                }
                else if(pathExtension == ".jpg" || pathExtension == ".jpeg")
                {
                    lupQdcTyp.EditValue = "50";
                }
            }


        }

        private void BtnDown_Click(object sender, EventArgs e)
        {
            //다운로드 파일이 있는지 확인
            if(btnQdcDat.EditValue.GetNullToEmpty() != "")
            {
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                //필터는 전체
                saveFileDialog1.Filter = "All files (*.*)|*.*";
                saveFileDialog1.FilterIndex = 2;
                //파일할당
                saveFileDialog1.FileName = btnQdcDat.EditValue.ToString();
                //위치복구
                saveFileDialog1.RestoreDirectory = true;

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    var pdfBinaryBuffer = array;
                    //파일로 만들기
                    var file = File.Create(saveFileDialog1.FileName.ToString(), pdfBinaryBuffer.Length);
                    file.Write(pdfBinaryBuffer, 0, pdfBinaryBuffer.Length);
                    file.Close();
                }
            } else
            {
                ShowMsgBox("저장된 파일이 없습니다.");
            }


        }

        #region // 컨트롤셋팅 //
        protected override void InitButtons()
        {
            SetToolbarButtons(new Models.ToolbarButtons()
            {
                New = true,
                Save = true,
                SaveAndClose = true,
                SaveAndNew = true,
                Delete = true,
                Confirm = false,
                Cancel = false,
                Next = false,
                Previous = false,
                Download = false,
                Export = false,
                Copy = false,
                Print = false,
                Refresh = false,
                Preview = false
            });
        }

        protected override void InitControls()
        {
            //disalbe setting
            lcItemQdcNm.Tag = true;
            lcItemQdcCls.Tag = true;
            lcItemWrtDt.Tag = true;
            lcItemWrtEmpNo.Tag = true;
            lcItemCnfDt.Tag = true;
            lcItemCnfEmpNo.Tag = true;
            lcItemQdcTyp.Tag = true;
            lcItemEffEndt.Tag = true;
            lcItemEffStdt.Tag = true;
            lcItemQdcNoUp.Tag = true;

            txtQdcNo.SetEnable(false);

            SetFieldNames();

            //상위문서번호
            txtQdcNoUp.SetInit(CodeHelpTypeEnum.GetQd2000m, "QDC_NO", "QDC_NM", new List<object> { GlobalVar.CorpCd, txtQdcNoUp.CodeName, txtQdcNo.EditValue.GetNullToEmpty() });

            //승인자
            txtCnfEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtCnfEmpNo.CodeName });

            //작성자
            txtWrtEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtWrtEmpNo.CodeName });
        }


        protected override void InitCombo()
        {
            //문서종류
            lupQdcCls.SetDefault();
            lupQdcCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD1000", GlobalVar.CorpCd);

            //문서형식
            lupQdcTyp.SetDefault();
            lupQdcTyp.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "QD1010", GlobalVar.CorpCd);
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            datCnfDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            datWrtDt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");
            datEffEndt.EditValue = DateTime.Now.ToString("9999-12-31");
            datEffStdt.EditValue = DateTime.Now.ToString("yyyy-MM-dd");

            this.EditMode = Enums.EditModeEnum.New;
        }
        #endregion

        #region // 데이터핸들링 //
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
                data.Add("QDC_NO", param);
                data.Add("R_CRUD", "R10");

                DataTable dtParams = (data as DataParam).GetDictionaryToDataTable().SetParaRename();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD210110L10_A11 = dtParams;
                req.ProcParam.sendValue = sendValue;

                res = ServerProcRequest(req);
                if (!res.IsError)
                {
                    if (res.Data != null && res.GetData(0) != null && res.GetData(0).Rows.Count > 0)
                    {
                        DataRow dr = res.GetData(0).Rows[0];
                        dr.lcGroupBind(lc);

                        txtQdcNoUp.CodeId = dr["QDC_NO_UP"];
                        txtQdcNoUp.CodeName = dr["QDC_NO_UP_NM"];
                        btnQdcDat.Text = dr["QDC_DAT_NM"].GetNullToEmpty();

                        //만약 상위문서번호가 * 이면, Tag/Enable 설정
                        if (dr["QDC_TYP"].GetNullToEmpty() == "00")
                        {
                            lcItemQdcCls.Tag = false;
                            lupQdcCls.EditValue = "00";
                            lupQdcCls.SetEnable(false);

                            lcItemQdcDat.Tag = false;
                            btnQdcDat.EditValue = "";
                            btnQdcDat.SetEnable(false);
                            lcItemQdcVer.Tag = false;
                            txtQdcVer.EditValue = "";
                            txtQdcVer.SetEnable(false);
                            SetFieldNames();
                        }

                        //DataLoad시 파일을 전역변수에 담음
                        array = Convert.FromBase64String(dr["QDC_DAT"].GetNullToEmpty());

                        this.EditMode = Enums.EditModeEnum.Modify;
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
                CloseWait();
            }
        }
        
        protected override void DataSave(object arg, BaseForm.SaveCallback callback)
        {

            //Validation을 체크한다.
            if (DataValidate(lc) == false) return;

            ShowWait();

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPS3000M = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", this.EditMode == EditModeEnum.New ? "I10" : "U10")
                    .DataTableColumnInputData("V_DEL_YN", "N")
                    .DataTableColumnInputData("V_QDC_DAT_NM",btnQdcDat.EditValue.GetNullToEmpty());

                if (!dtPS3000M.Columns.Contains("V_QDC_STR"))
                {
                    dtPS3000M.Columns.Add("V_QDC_STR");
                }
                
                foreach (DataRow row in dtPS3000M.Rows)
                {
                    if(array.GetNullToEmpty() != "")
                    {
                        //byte -> Base64String으로 변환
                        row["V_QDC_STR"] = Convert.ToBase64String(array);
                    }
                }

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD210110L10_A11 = dtPS3000M;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    List<string> errorMessages = res.Data.GetDataErrorMessage(null, true);

                    if (errorMessages.Count == 0)
                    {
                        ShowMsgBox(DomainResourceHandler.GetMessageName("DataProcSuccess")); // 처리 되었습니다.
                        callback(arg, res.GetData(0).Rows[0]["RTN_KEY"].ToString());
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
                ShowErrBox(ex);
            }
            finally
            {
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }

        }
        protected override void DataDelete(object arg, BaseForm.DeleteCallback callback)
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();

                DataTable dtPS3000M = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_QD210110L10_A11 = dtPS3000M;

                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        ShowMsgBox("삭제되었습니다");
                        callback(arg, null);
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
                if (req != null) { req.Dispose(); req = null; }
                if (res != null) { res.Dispose(); res = null; }
            }
        }
        #endregion
    }
}