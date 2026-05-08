using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;
using System.IO;

namespace GMINPOP.View.Helper
{
	public partial class SplashForm : SplashScreen
	{
		public SplashForm()
		{
			InitializeComponent();

            //if (File.Exists(Application.StartupPath + "//loading.png"))
            //{
            //    Image image = new Bitmap(Application.StartupPath + "//loading.png");
            //    pictureEdit1.Image = image;
            //    pictureEdit1.Visible = true;
            //}
            //else
            //{
            //    pictureEdit1.Visible = false;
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