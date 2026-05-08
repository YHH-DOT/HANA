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
using GMINMES.Models;
using GMINMES.View.Controls;

namespace GMINMES.View.ZipCode
{
	[ToolboxItem(true)]
	public partial class ZipCodeFindEx : DevExpress.XtraEditors.XtraUserControl
	{
		#region Delegate Event
		public delegate void ZipCodeChangedHandler(object obj);
		public event ZipCodeChangedHandler ZipCodeChanged = null;
		private TextEditEx addr = null;
		private TextEditEx addrDtl = null;
		#endregion

		public ZipCodeFindEx()
		{
			InitializeComponent();
			Init();

			this.Resize += ZipCodeFindEx_Resize;
			txtZipCode.Resize += txtZipCode_Resize;
			txtZipCode.ButtonClick += ZipFindEx_ButtonClick;
			txtZipCode.KeyDown += delegate(object sender, KeyEventArgs e)
			{
				if (e.KeyCode == Keys.Enter)
				{
					DataParam returnData = ZipCodeHelper.Find();
					if (returnData != null)
					{
						txtZipCode.EditValue = returnData.GetValue("ZIP_NO");
						if (addr != null && returnData.ContainsKey("ADDR1"))
						{
							addr.Text = returnData["ADDR1"].ToString();
						}

						if (addrDtl != null && returnData.ContainsKey("ADDR2"))
						{
							addrDtl.Text = returnData["ADDR2"].ToString();
							addrDtl.Focus();
							addrDtl.SelectionStart = addrDtl.Text.Length;
							addrDtl.SelectionLength = 0;
						}

						if (ZipCodeChanged != null)
						{
							ZipCodeChanged(returnData);
						}
					}
				}
			};
		}

		void txtZipCode_Resize(object sender, EventArgs e)
		{
			this.Height = txtZipCode.Height;
		}

		void ZipCodeFindEx_Resize(object sender, EventArgs e)
		{
			txtZipCode.Width = this.Width;
		}

		void ZipFindEx_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
		{
			DataParam returnData = ZipCodeHelper.Find();
			if (returnData != null)
			{
				txtZipCode.EditValue = returnData.GetValue("ZIP_NO");
				if (addr != null && returnData.ContainsKey("ADDR1"))
				{
					addr.Text = returnData["ADDR1"].ToString();
				}

				if (addrDtl != null && returnData.ContainsKey("ADDR2"))
				{
					addrDtl.Text = returnData["ADDR2"].ToString();
					addrDtl.Focus();
					addrDtl.SelectionStart = addrDtl.Text.Length;
					addrDtl.SelectionLength = 0;
				}

				if (ZipCodeChanged != null)
				{
					ZipCodeChanged(returnData);
				}
			}
		}

		public void SetControl(TextEditEx addr, TextEditEx addrDtl)
		{
			addr.SetEnable();
			this.addr = addr;
			this.addrDtl = addrDtl;
		}
		public object EditValue
		{
			get { return txtZipCode.EditValue; }
			set { txtZipCode.EditValue = value; }
		}

		public ButtonEditEx Edit
		{
			get { return this.txtZipCode; }
			set { this.txtZipCode = value; }
		}

		public void Init()
		{
			//txtZipCode.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			//txtZipCode.Properties.DisplayFormat.FormatString = "ddd-ddd";
			//txtZipCode.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom;
			//txtZipCode.Properties.EditFormat.FormatString = "ddd-ddd";
			
		}

		public void Clear()
		{
			txtZipCode.EditValue = null;
		}

		public void SetEnable(bool bEnable = false, Color? backColor = null)
		{
			txtZipCode.SetEnable(bEnable, backColor);

		}
	}
}
