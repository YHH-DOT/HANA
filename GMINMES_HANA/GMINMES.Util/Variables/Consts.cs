using System;
using System.Collections.Generic;
using System.Linq;

namespace GMINMES.Util
{
    public static class Consts
    {
        //HKEY_CURRENT_USER
        public const string MainPath = CorpCdInfo.MainPath;
        public const string FormSizePath = @"Layouts\MainLayout\FormSize";
        public const string LookAndFeelPath = @"Layouts\LookAndFeel";
        public const string LoginInfoPath = @"LoginInfo";
        public const string FormStylePath = @"Layouts\FormStyle";
        public const string ServerConfigPath = @"ServerConfig";
        public const string CulturePath = @"Culture";
        public const string DashboardPath = @"Dashboard";
        public const string GridLayoutPath = @"Layouts\GridLayout";
        public const string AlarmStylePath = @"Alarm"; //알람 on/off

        public const string DefaultFontName = "맑은 고딕";
        public const float DefaultFontSize = 9f;
        public const string DefaultSkinName = @"DevExpress Style";
        public const string DefaultServerMode = @"REAL";
        public const string DefaultWebServerMode = @"REAL";
        public const string RealServerUri = @"http://112.161.30.203:2110/";
        public const string TestServerUri = @"http://mes.gmin.co.kr:2110/";
        public const string DebugServerUri = @"http://localhost:2110/";
        public const string CRYPT_KEY = "FACTERPV2016";
        public const string AdminPassword = "!QAZ@WSX";

        public const string CRunPath = @"C:\GMINMES\";
        public const string FileRoot = @"C:\GMINMES\Files\";
        public const string CRunPathLog = @"C:\GMINMES\log\";   // log
        public const string CRunPathCap = @"C:\GMINMES\cap\";   // 캡쳐
    }
}
