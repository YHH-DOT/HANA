using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;
using System.IO;

namespace GMINMES.View.Helper
{
	public partial class SplashForm : SplashScreen
	{
		public SplashForm()
		{
			InitializeComponent();

            //if (File.Exists(Application.StartupPath + "//loading.png"))
            //{
            //    Image image = new Bitmap(Application.StartupPath + "//loading.png");
            //    pictureEdit3.Image = image;
            //    pictureEdit3.Visible = true;
            //}
            //else
            //{
            //    pictureEdit3.Visible = false;
            //}
        }

		#region Overrides

		public override void ProcessCommand(Enum cmd, object arg)
		{
			base.ProcessCommand(cmd, arg);
		}

		#endregion

		public enum SplashScreenCommand
		{
		}
	}
}