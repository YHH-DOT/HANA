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
using System.Text.RegularExpressions;

#endregion

namespace GMINMES.Win
{
	public partial class ChangePwdForm : BaseForm
	{
		public ChangePwdForm()
		{
			InitializeComponent();

			btnConfirm.Click += btnConfirm_Click;
			btnCancel.Click += btnCancel_Click;
		}

		protected override void InitControls()
		{
			
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		void btnConfirm_Click(object sender, EventArgs e)
		{
            if (txtNewPwd.EditValue != null || !String.IsNullOrEmpty(txtNewPwd.Text.Trim()))
            {
                if (!IsPwdValid(txtNewPwd.EditValue.ToString()))
                {
                    MsgBox.Show("암호는 영문, 숫자, 특수문자를 조합한 최소 8글자 이상이어야 합니다.");
                    return;
                }
            }

            if (txtOldPwd.EditValue == null || String.IsNullOrEmpty(txtOldPwd.Text.Trim()))
			{
				ShowMsgBox("현재 비밀번호를 입력하세요!!!");
				txtOldPwd.Focus();
				return;
			}

			if (txtNewPwd.EditValue == null || String.IsNullOrEmpty(txtNewPwd.Text.Trim()))
			{
				ShowMsgBox("변경할 비밀번호를 입력하세요!!!");
				txtNewPwd.Focus();
				return;
			}

			if (txtCnfPwd.EditValue == null || String.IsNullOrEmpty(txtCnfPwd.Text.Trim()))
			{
				ShowMsgBox("변경할 비밀번호를 다시 한번 입력하세요!!!");
				txtCnfPwd.Focus();
				return;
			}

			if (txtNewPwd.EditValue.ToString() != txtCnfPwd.EditValue.ToString())
			{
				ShowMsgBox("변경할 비밀번호와 비밀번호 확인이 일치하지 않습니다.\r\n정확히 입력하세요!!!");
				txtCnfPwd.Focus();
				return;
			}

			if (txtNewPwd.EditValue.ToString() == txtOldPwd.EditValue.ToString())
			{
				ShowMsgBox("기존 비밀번호와 변경 비밀번호가 같습니다.\r\n다시 한번 정확히 입력하세요!!!");
				txtNewPwd.Focus();
				return;
			}

			if (MsgBox.Show("비밀번호를 변경하겠습니까?", "확인!!", MessageBoxButtons.YesNo) != System.Windows.Forms.DialogResult.Yes)
				return;

			DataRequest req = null;
			DataResult res = null;
			try
			{
				req = new DataRequest();

				DataTable dtParams = (new DataParam()
				{
                    {"R_CORP_CD", GlobalVar.CorpCd},
                    {"V_USER_ID", GlobalVar.UserId},
					{"V_PWD_OLD", AES.AESEncrypt128(txtOldPwd.Text.Trim(), null)},
					{"V_PWD_NEW", AES.AESEncrypt128(txtNewPwd.Text.Trim(), null)}
				}).GetDictionaryToDataTable();

				dynamic sendValue = new ExpandoObject();
				sendValue.USP_MM000400L10_A10 = dtParams;
				req.ProcParam.sendValue = sendValue;

				res = (new ProcHttpClient()).Execute(req);
				if (!res.IsError)
				{
					if (res.GetErrorNumber() == 0)
					{
						ShowMsgBox("변경하였습니다.\r\n다시 로그인해야 합니다.\r\n시스템을 종료합니다.");
						this.ChangedDataCount++;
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

        private bool IsPwdValid(string pwd)
        {
            if (pwd.Length < 8) return false;

            Regex rxPwd = new Regex(@"(?=.*[a-zA-Z])(?=.*[0-9])(?=.*[~!@\#$%^&*\()\=+|\\/:;?""<>'])", RegexOptions.IgnorePatternWhitespace);

            return rxPwd.IsMatch(pwd);
        }
    }
}