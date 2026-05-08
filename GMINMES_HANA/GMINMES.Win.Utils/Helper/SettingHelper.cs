using GMINMES.Util;
using GMINMES.Util.Handler;
using System;
using System.Globalization;
using System.Threading;

namespace GMINMES.Win.Utils.Helper
{
	public static class SettingHelper
	{
		public static void GetSettings()
		{
			try
			{
				//언어구분
				string culture = RegistryHandler.GetValue(Consts.CulturePath, "Culture");
				if (String.IsNullOrEmpty(culture))
					culture = CultureInfo.CurrentCulture.Name;
				GlobalVar.Culture = culture;

				//서버모드
				string serverMode = RegistryHandler.GetValue(Consts.ServerConfigPath, "ServerMode");
				if (String.IsNullOrEmpty(serverMode))
					serverMode = Consts.DefaultServerMode;
				GlobalVar.IsReal = serverMode.ToUpper();

				//웹서버모드
				string webServerMode = RegistryHandler.GetValue(Consts.ServerConfigPath, "WebServerMode");
				if (String.IsNullOrEmpty(webServerMode))
					webServerMode = Consts.DefaultWebServerMode;
				GlobalVar.WebServerMode = webServerMode.ToUpper();

				//테스트서버 URL
				string testServerURI = RegistryHandler.GetValue(Consts.ServerConfigPath, "TestServerUri");
				if (String.IsNullOrEmpty(testServerURI))
					testServerURI = Consts.TestServerUri;
				GlobalVar.TestServerURI = testServerURI;

				//운영서버 URL
				string realServerURI = RegistryHandler.GetValue(Consts.ServerConfigPath, "RealServerUri");
				if (String.IsNullOrEmpty(realServerURI))
					realServerURI = Consts.RealServerUri;
				GlobalVar.RealServerURI = realServerURI;

				//디버그서버 URL
				string debugServerURI = RegistryHandler.GetValue(Consts.ServerConfigPath, "DebugServerUri");
				if (String.IsNullOrEmpty(debugServerURI))
					debugServerURI = Consts.DebugServerUri;
				GlobalVar.DebugServerURI = debugServerURI;

				//룩앤필 스킨명
				string skinName = RegistryHandler.GetValue(Consts.LookAndFeelPath, "UserLookAndFeel");
				if (String.IsNullOrEmpty(skinName))
					skinName = Consts.DefaultSkinName;
				GlobalVar.SkinName = skinName;

				//메인화면 스타일
				string mainFormStyle = RegistryHandler.GetValue(Consts.FormStylePath, "MainFormStyle");
				if (String.IsNullOrEmpty(mainFormStyle))
					mainFormStyle = "General";

				if (mainFormStyle.Equals("Ribbon"))
					GlobalVar.MainFormStyle = Utils.Enums.MainFormStyle.Ribbon;
				else
					GlobalVar.MainFormStyle = Utils.Enums.MainFormStyle.General;

				//오픈화면 스타일
				string openFormStyle = RegistryHandler.GetValue(Consts.FormStylePath, "OpenFormStyle");
				if (String.IsNullOrEmpty(openFormStyle))
					openFormStyle = "Floating";
				if (openFormStyle.Equals("Floating"))
					GlobalVar.OpenFormStyle = Utils.Enums.OpenFormStyle.Floating;
				else
					GlobalVar.OpenFormStyle = Utils.Enums.OpenFormStyle.Docking;

				//폰트
				string fontName = RegistryHandler.GetValue(Consts.CulturePath, "FontName");
				if (String.IsNullOrEmpty(fontName))
					fontName = Consts.DefaultFontName;
				GlobalVar.FontName = fontName;

				string fontSize = RegistryHandler.GetValue(Consts.CulturePath, "FontSize");
				if (String.IsNullOrEmpty(fontSize))
					fontSize = Convert.ToString(Consts.DefaultFontSize);
				GlobalVar.FontSize = Convert.ToSingle(fontSize);

                //알람
                string alarmStyle = RegistryHandler.GetValue(Consts.AlarmStylePath, "AlarmStyle");
                if (String.IsNullOrEmpty(alarmStyle))
                    alarmStyle = "ON";
                GlobalVar.AlarmState = alarmStyle;
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		public static void SetSettings()
		{
			try
			{
				//언어구분
				string culture = GlobalVar.Culture;
				if (String.IsNullOrEmpty(culture))
					culture = CultureInfo.CurrentCulture.Name;
				RegistryHandler.SetValue(Consts.CulturePath, "Culture", culture);

				Thread.CurrentThread.CurrentCulture = new CultureInfo(culture);
				Thread.CurrentThread.CurrentUICulture = new CultureInfo(culture);

				//서버모드
				string serverMode = GlobalVar.IsReal;
				if (String.IsNullOrEmpty(serverMode))
					serverMode = Consts.DefaultServerMode;
				RegistryHandler.SetValue(Consts.ServerConfigPath, "ServerMode", serverMode);

				//웹서버모드
				string webServerMode = GlobalVar.WebServerMode;
				if (String.IsNullOrEmpty(webServerMode))
					webServerMode = Consts.DefaultWebServerMode;
				RegistryHandler.SetValue(Consts.ServerConfigPath, "WebServerMode", webServerMode);

				//테스트서버 URL
				string testServerURI = GlobalVar.TestServerURI;
				if (String.IsNullOrEmpty(testServerURI))
					testServerURI = Consts.TestServerUri;
				RegistryHandler.SetValue(Consts.ServerConfigPath, "TestServerUri", testServerURI);

				//운영서버 URL
				string realServerURI = GlobalVar.RealServerURI;
				if (String.IsNullOrEmpty(realServerURI))
					realServerURI = Consts.RealServerUri;
				RegistryHandler.SetValue(Consts.ServerConfigPath, "RealServerUri", realServerURI);

				string debugServerURI = GlobalVar.DebugServerURI;
				if (String.IsNullOrEmpty(debugServerURI))
					debugServerURI = Consts.DebugServerUri;
				RegistryHandler.SetValue(Consts.ServerConfigPath, "DebugServerUri", debugServerURI);

				//룩앤필 스킨명
				string skinName = GlobalVar.SkinName;
				if (String.IsNullOrEmpty(skinName))
					skinName = Consts.DefaultSkinName;
				RegistryHandler.SetValue(Consts.LookAndFeelPath, "UserLookAndFeel", skinName);

				//메인화면 스타일
				string mainFormStyle = GlobalVar.MainFormStyle.ToString();
				if (String.IsNullOrEmpty(mainFormStyle))
					mainFormStyle = "General";
				RegistryHandler.SetValue(Consts.FormStylePath, "MainFormStyle", mainFormStyle);

				//오픈화면 스타일
				string openFormStyle = GlobalVar.OpenFormStyle.ToString();
				if (String.IsNullOrEmpty(openFormStyle))
					openFormStyle = "Docking";
				RegistryHandler.SetValue(Consts.FormStylePath, "OpenFormStyle", openFormStyle);

				//폰트
				string fontName = GlobalVar.FontName;
				if (String.IsNullOrEmpty(fontName))
					fontName = Consts.DefaultFontName;
				RegistryHandler.SetValue(Consts.CulturePath, "FontName", fontName);

				string fontSize = GlobalVar.FontSize.ToString();
				if (String.IsNullOrEmpty(fontSize))
					fontSize = Convert.ToString(Consts.DefaultFontSize);
				RegistryHandler.SetValue(Consts.CulturePath, "FontSize", fontSize);

                //알람
                string alarmStyle = GlobalVar.AlarmState.ToString();
                if (String.IsNullOrEmpty(alarmStyle))
                    alarmStyle = "ON";
                RegistryHandler.SetValue(Consts.AlarmStylePath, "AlarmStyle", alarmStyle);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		public static void GetDashboardSettings()
		{
			try
			{
				for (int i = 1; i < 12; i++)
				{
					string temp = RegistryHandler.GetValue(Consts.DashboardPath, "Item" + i.ToString("00"));
					if (String.IsNullOrEmpty(temp)) temp = "Y";
					GlobalVar.DashBoardItem.SetValue("Item" + i.ToString("00"), temp);
				}
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		public static void SetDashboardSettings()
		{
			try
			{
				for (int i = 1; i < 12; i++)
				{
					string temp = GlobalVar.DashBoardItem.GetValue("Item" + i.ToString("00")).GetNullToEmpty();
					if (String.IsNullOrEmpty(temp)) temp = "Y";
					RegistryHandler.SetValue(Consts.DashboardPath, "Item" + i.ToString("00"), temp);
				}
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}
}
