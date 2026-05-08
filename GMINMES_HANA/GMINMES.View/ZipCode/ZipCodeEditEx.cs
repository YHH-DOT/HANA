using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using GMINMES.View.Helper;
using GMINMES.Models;

namespace GMINMES.View.ZipCode
{
	[ToolboxItem(true)]
	public partial class ZipCodeEditEx : DevExpress.XtraEditors.XtraUserControl
	{
		public ZipCodeEditEx()
		{
			InitializeComponent();

			txtZipCode.ButtonClick += txtZipCode_ButtonClick;
		}

		void txtZipCode_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
		{
			try
			{
				DataParam data = ZipCodeHelper.Find();
				if (data != null)
				{
					txtZipCode.EditValue = data.GetValue("ZIP_NO");
					txtAddr1.EditValue = data.GetValue("ADDR1");
					txtAddr2.EditValue = data.GetValue("ADDR2");
				}
			}
			catch (Exception ex)
			{
				MsgBox.ErrorShow(ex);
			}
		}

		public object ZipCode
		{
			get { return txtZipCode.EditValue; }
			set { txtZipCode.EditValue = value; }
		}

		public object Addr1
		{
			get { return txtAddr1.EditValue; }
			set { txtAddr1.EditValue = value; }
		}

		public object Addr2
		{
			get { return txtAddr2.EditValue; }
			set { txtAddr2.EditValue = value; }
		}

		public void Clear()
		{
			txtZipCode.EditValue = null;
			txtAddr1.EditValue = null;
			txtAddr2.EditValue = null;
		}
	}
}
