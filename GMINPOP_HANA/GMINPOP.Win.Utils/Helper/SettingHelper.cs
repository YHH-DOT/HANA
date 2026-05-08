using DevExpress.LookAndFeel;
using GMINPOP.Util;
using GMINPOP.Util.Encrypts;
using GMINPOP.Util.Handler;
using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace GMINPOP.Win.Utils.Helper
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


                GlobalVar.Port1Port = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port1Port");
                GlobalVar.Port1Baud = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port1Baud").GetIntNullToZero();
                GlobalVar.Port1DataBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port1DataBit").GetIntNullToZero();
                GlobalVar.Port1StopBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port1StopBit").GetNullToZero();
                GlobalVar.Port1Parity = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port1Parity");

                GlobalVar.Port2Port = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port2Port");
                GlobalVar.Port2Baud = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port2Baud").GetIntNullToZero();
                GlobalVar.Port2DataBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port2DataBit").GetIntNullToZero();
                GlobalVar.Port2StopBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port2StopBit").GetNullToZero();
                GlobalVar.Port2Parity = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port2Parity");

                GlobalVar.Port3Port = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port3Port");
                GlobalVar.Port3Baud = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port3Baud").GetIntNullToZero();
                GlobalVar.Port3DataBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port3DataBit").GetIntNullToZero();
                GlobalVar.Port3StopBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port3StopBit").GetNullToZero();
                GlobalVar.Port3Parity = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port3Parity");

                GlobalVar.Port4Port = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port4Port");
                GlobalVar.Port4Baud = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port4Baud").GetIntNullToZero();
                GlobalVar.Port4DataBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port4DataBit").GetIntNullToZero();
                GlobalVar.Port4StopBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port4StopBit").GetNullToZero();
                GlobalVar.Port4Parity = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port4Parity");

                GlobalVar.Port5Port = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port5Port");
                GlobalVar.Port5Baud = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port5Baud").GetIntNullToZero();
                GlobalVar.Port5DataBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port5DataBit").GetIntNullToZero();
                GlobalVar.Port5StopBit = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port5StopBit").GetNullToZero();
                GlobalVar.Port5Parity = RegistryHandler.GetValue(Consts.EquipConfigPath, "Port5Parity");

                string cid = RegistryHandler.GetValue(Consts.LoginInfoPath, "CID");

                if (cid != "")
                {
                    GlobalVar.CorpCd = AES.AESDecrypt128(cid, null);
                }

                GlobalVar.TouchUIMode = RegistryHandler.GetValueEx<TouchUIMode>(Consts.FormStylePath, "TouchUIMode");
                GlobalVar.AutoScaleMode = RegistryHandler.GetValueEx<AutoScaleMode>(Consts.FormStylePath, "AutoScaleMode");

                GlobalVar.isShowKeypad = RegistryHandler.GetValue(Consts.FormStylePath, "isShowKeypad", "Y");

                GlobalVar.CorpNm = RegistryHandler.GetValue(Consts.LoginInfoPath, "CorpNm", "");
                GlobalVar.WaCd = RegistryHandler.GetValue(Consts.WaCd, "WaCd");
                GlobalVar.WaNm = RegistryHandler.GetValue(Consts.WaNm, "WaNm");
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

                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port1Port", GlobalVar.Port1Port);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port1Baud", GlobalVar.Port1Baud);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port1DataBit", GlobalVar.Port1DataBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port1StopBit", GlobalVar.Port1StopBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port1Parity", GlobalVar.Port1Parity);

                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port2Port", GlobalVar.Port2Port);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port2Baud", GlobalVar.Port2Baud);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port2DataBit", GlobalVar.Port2DataBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port2StopBit", GlobalVar.Port2StopBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port2Parity", GlobalVar.Port2Parity);

                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port3Port", GlobalVar.Port3Port);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port3Baud", GlobalVar.Port3Baud);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port3DataBit", GlobalVar.Port3DataBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port3StopBit", GlobalVar.Port3StopBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port3Parity", GlobalVar.Port3Parity);

                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port4Port", GlobalVar.Port4Port);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port4Baud", GlobalVar.Port4Baud);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port4DataBit", GlobalVar.Port4DataBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port4StopBit", GlobalVar.Port4StopBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port4Parity", GlobalVar.Port4Parity);

                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port5Port", GlobalVar.Port5Port);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port5Baud", GlobalVar.Port5Baud);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port5DataBit", GlobalVar.Port5DataBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port5StopBit", GlobalVar.Port5StopBit);
                RegistryHandler.SetValue(Consts.EquipConfigPath, "Port5Parity", GlobalVar.Port5Parity);

                RegistryHandler.SetValueEx(Consts.FormStylePath, "TouchUIMode", GlobalVar.TouchUIMode);
                RegistryHandler.SetValueEx(Consts.FormStylePath, "AutoScaleMode", GlobalVar.AutoScaleMode);

                RegistryHandler.SetValue(Consts.FormStylePath, "isShowKeypad", GlobalVar.isShowKeypad);

                RegistryHandler.SetValue(Consts.LoginInfoPath, "CorpNm", GlobalVar.CorpNm);
                RegistryHandler.SetValue(Consts.WaCd, "WaCd", GlobalVar.WaCd);
                RegistryHandler.SetValue(Consts.WaNm, "WaNm", GlobalVar.WaNm);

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
