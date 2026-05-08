using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.UserSkins;
using DevExpress.Skins;
using DevExpress.LookAndFeel;
using DevExpress.XtraSplashScreen;
using GMINPOP.Util.Handler;
using GMINPOP.Win.Utils;
using GMINPOP.Util;
using GMINPOP.View.Handler;
using GMINPOP.View.Helper;
using GMINPOP.Win.Utils.Helper;
using DevExpress.Utils;
using System.Drawing;
using GMINPOP.View.POP;
using DevExpress.XtraEditors;

namespace GMINPOP.Win
{
    static class Program
    {
        //private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(Program));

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


            WindowsFormsSettings.TouchUIMode = GlobalVar.TouchUIMode;
            WindowsFormsSettings.SetDPIAware();
            WindowsFormsSettings.AllowDpiScale = true;

            WindowsFormsSettings.TouchScaleFactor = 1.4f;
            WindowsFormsSettings.AnimationMode = AnimationMode.EnableAll;

            //WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Touch;
            //SystemInformation.VerticalScrollBarWidth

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
            // 초기 설정
            //------------------------------------------------------------------
            if (GlobalVar.CorpCd == null || GlobalVar.CorpCd == "")
            {
                using (ConfigForm f = new ConfigForm())
                {
                    f.isNotSettingInit = true;
                    f.isSettingInitMessage = "회사코드가 설정되지 않았습니다.";
                    if (f.ShowDialog() != DialogResult.OK)
                    {
                        Application.ExitThread();
                        Environment.Exit(0);
                    }
                }
            }
            //------------------------------------------------------------------
            // Splash Window Open
            //------------------------------------------------------------------
            SplashScreenManager.ShowForm(typeof(SplashForm), true, false);

			//Get and set Field or Message Domain Data
			//DomainResourceHandler.SetData(Application.CurrentCulture.ToString().ToUpper());

			//ReStart 여부 = default false
			GlobalVar.ReStart = false;

            //------------------------------------------------------------------
            // Loading MainForm
            //------------------------------------------------------------------            
            if(GlobalVar.MainFormStyle == Utils.Enums.MainFormStyle.General)
                Application.Run(new MainForm() { AutoScaleMode = GlobalVar.AutoScaleMode});

			if (GlobalVar.ReStart)
				goto StartProcess;
        }
    }
}