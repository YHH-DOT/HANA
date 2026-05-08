using System;
using DevExpress.XtraEditors;
using GMINPOP.Util;

namespace GMINPOP.View.Helper
{
	public partial class CertPwdForm : XtraForm
	{
		public CertPwdForm()
		{
			InitializeComponent();

			btnOk.Click += btnOk_Click;
			btnCancel.Click += btnCancel_Click;

			txtPassword.KeyDown += txtPassword_KeyDown;
		}

		void txtPassword_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
		{
			if (e.KeyCode == System.Windows.Forms.Keys.Enter)
			{
				Proc();
			}
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		void btnOk_Click(object sender, EventArgs e)
		{
			Proc();
		}

		void Proc()
		{
			if (String.IsNullOrEmpty(txtPassword.Text.Trim()))
			{
				MsgBox.Show("비밀번호를 입력하세요!!!");
				txtPassword.Focus();
				return;
			}

			if (txtPassword.Text.Equals(Consts.AdminPassword))
			{
				this.DialogResult = System.Windows.Forms.DialogResult.OK;
				Close();
			}
			else
			{
				MsgBox.Show(String.Format("비밀번호가 정확하지 않습니다.{0}확인 후 다시 시도하세요!!!", Environment.NewLine));
				return;
			}
		}
	}
}