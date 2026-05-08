#region Header
//-----------------------------------------------------------------------------
//
// Class Name   : MM110150E10
// Description  : 사용자등록, 수정, 삭제
// Create By    : 2016.12.21  안경은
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
using GMINMES.Util.Encrypts;
using System.Text.RegularExpressions;
#endregion

namespace GMINMES.View.MM
{
    public partial class MM110150E10 : BaseForm
    {
        #region Member
        Control[] controls = null;
        #endregion

        #region Constructor
        public MM110150E10()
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
                Print = false
            });
        }

        protected override void InitControls()
        {
            lcItemUserNm.Tag = true;
            lcItemRoleCls.Tag = true;
            lcItemPwd.Tag = true;
            lcItemLoginId.Tag = true;
            lcItemUseYn.Tag = true;
            lcItemEmpNo.Tag = true;
            lcItemPwdChkYn.Tag = true;

            //구성원번호
            txtEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEmpNo.CodeName });

            SetFieldNames();

            txtDataRegdt.Enabled = false;
            txtDataRegnt.Enabled = false;

            //if (GlobalVar.LoginId != "system")
            //{
            //    txtPwd.Properties.UseSystemPasswordChar = true;
            //}

            txtPwd.Properties.UseSystemPasswordChar = true;

        }

        protected override void InitCombo()
        {
            try
            {
                //사용자구분(롤)
                lupRoleCls.SetDefault();
                lupRoleCls.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd4000m, "MM1010", GlobalVar.CorpCd);

            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        protected override void DataInit()
        {
            controls.CallMethod("Clear");

            //구성원번호
            txtEmpNo.SetInit(CodeHelpTypeEnum.GetCd1400m, "ID", "NM", new List<object> { GlobalVar.CorpCd, txtEmpNo.CodeName });

            this.EditMode = Enums.EditModeEnum.New;
            txtEmpNo.CodeId = GlobalVar.EmpNo;
            txtEmpNo.CodeName = GlobalVar.EmpNm;
            chkUseYn.EditValue = "Y";
            chkPwdChkYn.EditValue = "Y";
            txtUserId.SetEnable(false);
            txtLoginId.Focus();
        }
        #endregion

        #region // 데이터핸들링 //
        protected override void DataLoad(object param)
        {

            DataParam para = new DataParam();
            para.Add("USER_ID", param);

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
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM110150L10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (!res.IsError && res.Data != null)
                {
                    DataRow dr = res.GetData(0).Rows[0];

                    dr["PWD"] = AES.AESDecrypt128(dr["PWD"].ToString(), null);
                    dr.lcGroupBind(lc);
                    txtEmpNo.CodeId = dr["EMP_NO"];
                    txtEmpNo.CodeName = dr["EMP_NAME"];

                    txtUserId.SetEnable(false);

                    this.EditMode = Enums.EditModeEnum.Modify;
                    txtLoginId.Focus();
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
                CloseWait();
            }

        }

        protected override void DataSave(object arg, SaveCallback callback)
        {

            if (DataValidate(lc) == false) return;

            if(chkPwdChkYn.Checked && !IsPwdValid(txtPwd.Text))
            {
                MsgBox.Show("암호는 영문, 숫자, 특수문자를 조합한 최소 8글자 이상이어야 합니다.");
                return;
            }

            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                dynamic sendValue = new ExpandoObject();
                
                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("V_PWD", AES.AESEncrypt128(txtPwd.EditValue.ToString(), null))
                    .DataTableColumnInputData("R_CRUD", EditMode == EditModeEnum.Modify ? "U10" : "I10");
                
                sendValue.USP_MM110150E10 = dtParams;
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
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
                dynamic sendValue = new ExpandoObject();

                DataTable dtParams = FuncEx.lcGroupToDataTable(lcGroupEdit)
                    .DataTableColumnInputData("R_CRUD", "D10");

                sendValue.USP_MM110150E10 = dtParams;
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
                if (res != null) { res.Dispose(); res = null; }
                if (req != null) { req.Dispose(); req = null; }
            }
        }
        #endregion

        #region // USERID 중복체크 - 안씀//

        private bool UserIDValidate()
        {
            DataParam para = new DataParam();
            para.Add("USER_ID", txtUserId.EditValue);

            DataRequest req = null;
            DataResult res = null;

            try
            {
                req = new DataRequest();

                DataTable dtParams = (para as DataParam).GetDictionaryToDataTable().SetParaRename()
                    .DataTableColumnInputData("R_CRUD", "R10");

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM110150L10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = ServerProcRequest(req);

                if (res.GetData(0).Rows.Count > 0)
                {
                    ShowMsgBox("사용자ID가 이미 존재합니다.");
                    return false;
                }
                else
                {
                    return true;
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
                CloseWait();
            }
            return true;

        }
        #endregion

        #region // 패스워드 검사 //
        private bool IsPwdValid(string pwd)
        {
            if (pwd.Length < 8) return false;

            Regex rxPwd = new Regex(@"(?=.*[a-zA-Z])(?=.*[0-9])(?=.*[~!@\#$%^&*\()\=+|\\/:;?""<>'])", RegexOptions.IgnorePatternWhitespace);            

            return rxPwd.IsMatch(pwd);
        }
        #endregion
    }
}