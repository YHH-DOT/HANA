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

using DevExpress.XtraEditors;

using GMINMES.View.Bases;
using GMINMES.View.Helper;
using GMINMES.Win.Utils;
using GMINMES.View.Interfaces;
using GMINMES.View;
using GMINMES.Util.Handler;
using GMINMES.Util;
using GMINMES.Util.Encrypts;

#endregion

namespace GMINMES.Win
{
	public partial class ChangeCorpForm : BaseForm
	{
		public ChangeCorpForm()
		{
			InitializeComponent();

			btnConfirm.Click += btnConfirm_Click;
			btnCancel.Click += btnCancel_Click;
		}

		protected override void InitCombo()
		{
			lupCorpCd.SetDefault();
            lupCorpCd.DataSource = CodeHelp.FindList(CodeHelpTypeEnum.GetCd1000mv10);
            lupCorpCd.EditValue = GlobalVar.CorpCd;
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		void btnConfirm_Click(object sender, EventArgs e)
		{
			if (MsgBox.Show("회사코드를 변경하겠습니까?", "확인!!", MessageBoxButtons.YesNo) != System.Windows.Forms.DialogResult.Yes)
				return;

			//글로벌 변수 변경
			GlobalVar.CorpCd = lupCorpCd.EditValue.ToString();
			GlobalVar.CorpNm = lupCorpCd.Properties.GetDisplayText(lupCorpCd.EditValue);

			//메인화면 회사표시부분 변경
			if (Application.OpenForms["MainForm"] != null)
			{
				((IMainForm)Application.OpenForms["MainForm"]).SetFormTitle();
			}

			//레지스트리저장
			RegistryHandler.SetValue(Consts.LoginInfoPath, "CID", AES.AESEncrypt128(GlobalVar.CorpCd, null));
			this.ChangedDataCount++;
			Close();
		}
	}
}