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
using DevExpress.XtraSplashScreen;

namespace GMINMES.View.Helper
{
	public partial class ProgressForm : SplashScreen
	{
		public ProgressForm()
		{
			InitializeComponent();
		}

		public string Caption
		{
			get { return lblCaption.Text; }
			set { lblCaption.Text = value; }
		}

		public string Message
		{
			get { return lblMessage.Text; }
			set { lblMessage.Text = value; }
		}

		public int MaxValue
		{
			get { return progBar.Properties.Maximum; }
			set { progBar.Properties.Maximum = value; }
		}

		public int Value
		{
			get { return (progBar.EditValue == null) ? 0 : Convert.ToInt32(progBar.EditValue); }
			set { progBar.EditValue = value; }
		}

		public void SetCaption(string caption)
		{
			Caption = caption;
		}
		public void SetMessage(string message)
		{
			Message = message;
		}
	    public void SetImage(Image image)
	    {
	        pictureEdit1.Visible = true;
            pictureEdit1.Image = image;

	    }
    }
}