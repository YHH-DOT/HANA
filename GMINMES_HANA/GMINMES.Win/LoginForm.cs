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

using GMINMES.Util;
using GMINMES.Win.Utils;
using GMINMES.Models;
using GMINMES.Models.Helper;
using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.View;
using GMINMES.Win.Comm.HttpClients;
using GMINMES.Util.Handler;
using GMINMES.Util.Encrypts;
using System.IO;
using System.Net;

#endregion

namespace GMINMES.Win
{
    public partial class LoginForm : XtraForm
    {
        public LoginForm()
        {
            InitializeComponent();

            btnLogOn.Click += btnLogOn_Click;
            lblSetting.Click += lblSetting_Click;
            lblCancel.Click += lblCancel_Click;

            lblSetting.MouseEnter += lblSetting_MouseEnter;
            lblSetting.MouseLeave += lblSetting_MouseLeave;

            lblCancel.MouseEnter += lblCancel_MouseEnter;
            lblCancel.MouseLeave += lblCancel_MouseLeave;

            txtLoginId.KeyDown += txtLoginId_KeyDown;
            txtPassword.KeyDown += txtPassword_KeyDown;
            chkRemember.KeyDown += chkRemember_KeyDown;

            lupCorpCd.KeyDown += lupCorpCd_KeyDown;

            if (File.Exists(Application.StartupPath + "//login.png"))
            {
                Image image = new Bitmap(Application.StartupPath + "//login.png");
                this.BackgroundImage = image;
            }
        }

        void lupCorpCd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                txtLoginId.Focus();
        }

        void lblCancel_MouseLeave(object sender, EventArgs e)
        {
            lblCancel.ForeColor = Color.Black;
        }

        void lblCancel_MouseEnter(object sender, EventArgs e)
        {
            lblCancel.ForeColor = Color.Red;
        }

        void lblSetting_MouseLeave(object sender, EventArgs e)
        {
            lblSetting.ForeColor = Color.Black;
        }

        void lblSetting_MouseEnter(object sender, EventArgs e)
        {
            lblSetting.ForeColor = Color.Red;
        }

        void lblLogin_Click(object sender, EventArgs e)
        {
            LoginProc();
        }

        void lblCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        void lblSetting_Click(object sender, EventArgs e)
        {
            try
            {
                using (SettingForm form = new SettingForm())
                {
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MsgBox.ErrorShow(ex);
            }
        }

        void chkRemember_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        }

        void txtLoginId_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrEmpty(txtLoginId.Text) && !string.IsNullOrEmpty(txtPassword.Text))
                {
                    LoginProc();
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                LoginProc();
            else if (e.KeyCode == Keys.Escape)
                Close();
        }

        void btnLogOn_Click(object sender, EventArgs e)
        {
            LoginProc();
        }

        protected override void OnResize(EventArgs e)
        {
            this.Width = 600;
            this.Height = 450;
        }

        private void InitCombo()
        {
            lupCorpCd.SetDefault();
            CompanyProc();
            //lupCorpCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCompanies);
            if (lupCorpCd.RowCount > 0) lupCorpCd.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            InitCombo();

            //아이콘 설정
            //this.Icon = Applicat

            txtLoginId.Text = String.Empty;
            txtPassword.Text = String.Empty;

            string cid = RegistryHandler.GetValue(Consts.LoginInfoPath, "CID");
            if (!String.IsNullOrEmpty(cid))
                lupCorpCd.EditValue = AES.AESDecrypt128(cid, null);

            string check = RegistryHandler.GetValue(Consts.LoginInfoPath, "CHECK");

            if (check == "true")
            {
                //Rememer 체크한 경우
                //레지스트리에서 사용자 아이디와 비밀번호를 읽어와서 입력상자에 자동으로 입력한다.
                string uid = RegistryHandler.GetValue(Consts.LoginInfoPath, "UID");
                if (!String.IsNullOrEmpty(uid))
                    txtLoginId.Text = AES.AESDecrypt128(uid, null);

                string pwd = RegistryHandler.GetValue(Consts.LoginInfoPath, "PWD");
                if (!string.IsNullOrEmpty(pwd))
                    txtPassword.Text = AES.AESDecrypt128(pwd, null);

                chkRemember.Checked = true;
            }
            else
            {
                chkRemember.Checked = false;
            }
        }

        //로그인 처리 로직을 추가한다.
        //서버에 로그인을 요청한다.
        private void LoginProc()
        {
            if (lupCorpCd.EditValue == null)
            {
                MsgBox.Show("회사를 선택하세요!!!");
                lupCorpCd.Focus();
                return;
            }

            if (String.IsNullOrEmpty(txtLoginId.Text.Trim()))
            {
                MsgBox.Show("로그인ID를 입력하세요...");
                txtLoginId.Focus();
                return;
            }

            if (String.IsNullOrEmpty(txtPassword.Text.Trim()))
            {
                MsgBox.Show("비밀번호를 입력하세요...");
                txtPassword.Focus();
                return;
            }

            DataRequest req = null;
            DataResult res = null;
            try
            {
                // 최초에 회사코드가 없으므로
                GlobalVar.CorpCd = lupCorpCd.EditValue.ToString();

                req = new DataRequest();
                DataTable dtParams = (new DataParam()
                {
                    {"R_CORP_CD", lupCorpCd.EditValue},
                    {"V_LOGIN_ID", txtLoginId.EditValue},
                    {"V_PWD", AES.AESEncrypt128(txtPassword.Text.Trim(), null)},
                    {"V_IPADDR", FuncLib.GetIp()}
                }).GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000100L10_R10 = dtParams;
                sendValue.Tool_ETCINFO = new DataTable().RowAdd()
                    .DataTableColumnInputData("R_CRUD", "R10")
                    .DataTableColumnInputData("V_CLS1", "MAIL");
                req.ProcParam.sendValue = sendValue;
                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        DataTable dt = res.GetData(0);

                        GlobalVar.CorpCd = dt.Rows[0]["CORP_CD"].ToString();
                        GlobalVar.CorpNm = dt.Rows[0]["CORP_NM"].ToString();
                        GlobalVar.UserId = dt.Rows[0]["USER_ID"].ToString();
                        GlobalVar.UserName = dt.Rows[0]["USER_NM"].ToString();
                        GlobalVar.OrgNo = dt.Rows[0]["ORG_NO"].ToString();
                        GlobalVar.OrgNm = dt.Rows[0]["ORG_NM"].ToString();
                        GlobalVar.EmpNo = dt.Rows[0]["EMP_NO"].ToString();
                        GlobalVar.EmpNm = dt.Rows[0]["EMP_NM"].ToString();
                        GlobalVar.WebServerUrl = dt.Rows[0]["FILE_SERVER_URL"].ToString();
                        GlobalVar.WebServerMaxRequestLength = Convert.ToInt32(dt.Rows[0]["FILE_SERVER_MAXREQUESTLENGTH"].ToString());
                        GlobalVar.IpAddr = FuncLib.GetIp();
                        GlobalVar.LoginId = txtLoginId.Text.Trim();

                        MainForm.LoggingForSmartFactoryIsStreet("$5$API$BMcQuP6abvPhiAckOIBnTWPG.u0wev96OkGR2st0ib8", "접속");

                        try
                        {
                            GlobalVar.KeepAliveDelayTime = dt.Rows[0]["KEEP_ALIVE_DELAY_TIME"].GetIntNullToZero();
                        }
                        catch
                        {
                            GlobalVar.KeepAliveDelayTime = 5;
                        }

                        if (GlobalVar.LoginId.Equals("system") && String.IsNullOrEmpty(GlobalVar.EmpNo))
                            GlobalVar.EmpNo = "SYSTEM";

                        dt.Dispose();
                        dt = null;

                        if (chkRemember.Checked)
                        {
                            RegistryHandler.SetValue(Consts.LoginInfoPath, "CID", AES.AESEncrypt128(lupCorpCd.EditValue.ToString(), null));
                            RegistryHandler.SetValue(Consts.LoginInfoPath, "UID", AES.AESEncrypt128(txtLoginId.Text.Trim(), null));
                            RegistryHandler.SetValue(Consts.LoginInfoPath, "PWD", AES.AESEncrypt128(txtPassword.Text.Trim(), null));
                            RegistryHandler.SetValue(Consts.LoginInfoPath, "CHECK", "true");

                        }
                        else
                        {
                            RegistryHandler.SetValue(Consts.LoginInfoPath, "CHECK", "false");
                        }



                        if (res.GetData(1) != null && res.GetData(1).Rows.Count > 0)
                        {
                            if (res.GetData(1).AsEnumerable().Where(row => row["CLS2"].GetNullToEmpty() == "HOST").Any())
                            {
                                FuncLib.smtpHost = res.GetData(1).AsEnumerable().Where(row => row["CLS2"].GetNullToEmpty() == "HOST").First()["VAR1"].GetNullToEmpty();
                            }

                            if (res.GetData(1).AsEnumerable().Where(row => row["CLS2"].GetNullToEmpty() == "USERNAME").Any())
                            {
                                FuncLib.smtpUserName = res.GetData(1).AsEnumerable().Where(row => row["CLS2"].GetNullToEmpty() == "USERNAME").First()["VAR1"].GetNullToEmpty();
                            }

                            if (res.GetData(1).AsEnumerable().Where(row => row["CLS2"].GetNullToEmpty() == "PASSWORD").Any())
                            {
                                FuncLib.smtpPassword = res.GetData(1).AsEnumerable().Where(row => row["CLS2"].GetNullToEmpty() == "PASSWORD").First()["VAR1"].GetNullToEmpty();
                            }
                        }
                        this.DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        MsgBox.Show(res.GetErrorMessage());
                    }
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

        private void CompanyProc()
        {
            DataRequest req = null;
            DataResult res = null;
            try
            {
                req = new DataRequest();
                DataTable dtParams = new DataParam().GetDictionaryToDataTable();

                dynamic sendValue = new ExpandoObject();
                sendValue.USP_MM000020L10_R10 = dtParams;
                req.ProcParam.sendValue = sendValue;
                res = (new ProcHttpClient()).Execute(req);
                if (!res.IsError)
                {
                    if (res.GetErrorNumber() == 0)
                    {
                        DataTable dt = res.GetData(0);
                        lupCorpCd.DataSource = dt;
                    }
                    else
                    {
                        MsgBox.Show(res.GetErrorMessage());
                    }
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
    }
}