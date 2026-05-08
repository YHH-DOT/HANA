using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.UserSkins;
using DevExpress.Skins;
using DevExpress.LookAndFeel;
using DevExpress.XtraSplashScreen;
using GMINMES.Util.Handler;
using GMINMES.Win.Utils;
using GMINMES.Util;
using GMINMES.View.Handler;
using GMINMES.View.Helper;
using GMINMES.Win.Utils.Helper;
using DevExpress.Utils;
using System.Drawing;


namespace GMINMES.Win
{
    static class Program
    {

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SplashScreenManager.ShowForm(typeof(SplashForm), true, false);

            //------------------------------------------------------------------
            // Loading Config File
            //------------------------------------------------------------------
			SettingHelper.GetSettings();
			GlobalVar.DashBoardItem = new Models.DataParam();
			SettingHelper.GetDashboardSettings();
			
            //------------------------------------------------------------------
            // Application Visual Setting
            //------------------------------------------------------------------

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            BonusSkins.Register();
            SkinManager.EnableFormSkins();
            //UserLookAndFeel.Default.SetSkinStyle("DevExpress Style");
            UserLookAndFeel.Default.SetSkinStyle(GlobalVar.SkinName);

			//기본폰트 설정
			AppearanceObject.DefaultFont = new Font(GlobalVar.FontName, GlobalVar.FontSize);		

			if (SplashScreenManager.Default != null)
				SplashScreenManager.CloseForm();

		StartProcess:
            //------------------------------------------------------------------
            // Login Form Open
            //------------------------------------------------------------------
            using (LoginForm f = new LoginForm())
            {
                f.Text = Application.ProductName + " Log On!!";
                if (f.ShowDialog() != DialogResult.OK)
                {
                    Application.ExitThread();
                    Environment.Exit(0);
                }
            }

            //------------------------------------------------------------------
            // Splash Window Open
            //------------------------------------------------------------------
            SplashScreenManager.ShowForm(typeof(SplashForm), true, false);

			//Get and set Field or Message Domain Data
			DomainResourceHandler.SetData(Application.CurrentCulture.ToString().ToUpper());

			//ReStart 여부 = default false
			GlobalVar.ReStart = false;

            //------------------------------------------------------------------
            // Loading MainForm
            //------------------------------------------------------------------            
            if(GlobalVar.MainFormStyle == Utils.Enums.MainFormStyle.General)
                Application.Run(new MainForm());

			if (GlobalVar.ReStart)
				goto StartProcess;
        }
    }
}