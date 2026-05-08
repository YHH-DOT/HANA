using System;
using System.Windows.Forms;
using System.IO;
using DevExpress.XtraEditors;
using GMINPOP.View.Helper;

namespace GMINPOP.View.TreeControls
{
	public partial class TreeListExExportForm : XtraForm
	{
		private bool mIsOk = false;
		private string mExtName = String.Empty;

		public TreeListExExportForm()
		{
			InitializeComponent();

			this.FormClosing += TreeListExExportForm_FormClosing;
			txtFileName.ButtonClick += txtFileName_ButtonClick;
			btnOk.Click += btnOk_Click;
			btnCancel.Click += btnCancel_Click;
		}

		void TreeListExExportForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.mIsOk)
				this.DialogResult = System.Windows.Forms.DialogResult.OK;
			else
				this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}

		void btnOk_Click(object sender, EventArgs e)
		{
			if (String.IsNullOrEmpty(txtFileName.Text.Trim()))
			{
				MsgBox.Show("파일명을 입력해야 합니다.");
			}
			this.mIsOk = true;
			Close();
		}

		void txtFileName_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
		{
			if (e.Button.Kind == DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis)
			{
				using (SaveFileDialog savefile = new SaveFileDialog())
				{
					savefile.InitialDirectory = @"C:\";
					savefile.Title = "Save Grid Excel File";
					savefile.DefaultExt = "xlsx";
					savefile.Filter = "xlsx files (*.xlsx)|*.xlsx|xls files (*.xls)|*.xls|pdf files (*.pdf)|*.pdf|All files (*.*)|*.*";
					if (savefile.ShowDialog() != DialogResult.OK)
						return;
					txtFileName.EditValue = savefile.FileName;
					if(!String.IsNullOrEmpty(txtFileName.Text.Trim()))
						mExtName = Path.GetExtension(txtFileName.Text.Trim()).Replace(".", "");
				}
			}
		}

		public string ExportFileName 
		{
			get { return txtFileName.Text; }
			private set { txtFileName.Text = value; }
		}
		public string ExportExtName
		{
			get { return this.mExtName; }
			private set { this.mExtName = value; }
		}
		public bool IsAutoWidth 
		{
			get { return chkIsAutoWidth.Checked; }
			private set { chkIsAutoWidth.Checked = value; }
		}
		public bool IsExpandAllNodes
		{
			get { return chkIsExpandAllNodes.Checked; }
			private set { chkIsExpandAllNodes.Checked = value; }
		}
		public bool IsShowTreeButtons
		{
			get { return chkIsShowTreeButtons.Checked; }
			private set { chkIsShowTreeButtons.Checked = value; }
		}
	}
}