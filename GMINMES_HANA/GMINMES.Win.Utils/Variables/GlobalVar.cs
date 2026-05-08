using GMINMES.Models;
using GMINMES.Util;
using GMINMES.Win.Utils.Enums;


namespace GMINMES.Win.Utils
{
    public static class GlobalVar
    {

        //로그인ID
        public static string LoginId { get; set; }

        //사용자(Users) ID & Name
        public static string UserId { get; set; }
        public static string UserName { get; set; }


        //회사코드 & 명칭
        /// <summary>
        /// 기본값 셋팅 할것 : 최초 회사코드가 셋팅 전 서버상에서 connectionString 를 가져오기 위함.
        /// 2018-02-23 강상규 추가
        /// </summary>
        public static string CorpCd { get; set; } = CorpCdInfo.CorpCd;
        public static string CorpNm { get; set; }


        //조직(CD1200M) ID & Name
        public static string OrgNo { get; set; }
        public static string OrgNm { get; set; }

        //사원코드
        public static string EmpNo { get; set; }
        public static string EmpNm { get; set; }

        //알람유무
        public static string AlarmState { get; set; }

        //문화권(언어)
        public static string Culture { get; set; }

        //로그인 IP주소
        public static string IpAddr { get; set; }

        //DevExpress Skin Name
        public static string SkinName { get; set; }

        //접속서버구분(데이터베이스)
        public static string IsReal { get; set; }

        //WEB 서버구분
        public static string WebServerMode { get; set; }

        //Test Server URI
        public static string TestServerURI { get; set; }

        //Real Server URI
        public static string RealServerURI { get; set; }

        //Debug Server URI
        public static string DebugServerURI { get; set; }

        //서브폼 스타일(도킹, 플로팅)
        public static OpenFormStyle OpenFormStyle { get; set; }

        //메인폼 스타일(기본, 리본)
        public static MainFormStyle MainFormStyle { get; set; }

        //폰트명(Win8 한글사이즈문제)
        public static string FontName { get; set; }

        //폰트명(Win8 한글사이즈 문제 : 10pt 권장)
        public static float FontSize { get; set; }

        //public static Color GridEditBackColor { get { return ColorTranslator.FromHtml("#F1D47F"); } }
        //public static Color GridEditBackColor { get { return Color.LightBlue; } }
        //public static Color GridEditForeColor { get { return ColorTranslator.FromHtml("#000000"); } }
        //public static Color GridEditFocusedBackColor { get { return ColorTranslator.FromHtml("#C97E6C"); } }
        //public static Color GridEditFocusedForeColor { get { return ColorTranslator.FromHtml("#00314D"); } }


        public static bool ReStart { get; set; }

        public static int KeepAliveDelayTime { get; set; }

        public static string WebServerUrl { get; set; }
        public static int WebServerMaxRequestLength { get; set; }

        //DashBoard Setting 
        public static DataParam DashBoardItem { get; set; }


        // 사용금지영역

        //로그인롤
        public static int RoleId { get; set; }

        //사용자그룹
        public static int GroupId { get; set; }

        //부서코드 & 명칭
        public static string SectCd { get; set; }
        public static string SectNm { get; set; }
        public static string DivsCd { get; set; }
        public static string DivsNm { get; set; }
        public static string DeptNo { get; set; }
        public static string DeptNm { get; set; }
        public static string TeamCd { get; set; }
        public static string TeamNm { get; set; }

        //주창고코드 & 명칭
        public static string WhCd { get; set; }
        public static string WhNm { get; set; }


        //연락처
        public static string EmpTel { get; set; }
        public static string EmpInTel { get; set; }


        //직송창고 설정내역
        public static string DirWhCd { get; set; }
        public static string DirWhNm { get; set; }

        //델 거래처코드 설정내역
        public static string DellCustCd { get; set; }

        //물류회사코드(삼자물류형태)
        public static string DelvDwgpCd { get; set; }

        //본사회사코드
        public static string HeadDwgpCd { get; set; }


        //업무구분
        public static bool IsPurc { get; set; }             //구매가능여부
        public static bool IsPurcSupt { get; set; }         //구매지원여부
        public static bool IsSale { get; set; }             //판매가능여부
        public static bool IsSaleSupt { get; set; }         //판매지원여부
        public static bool IsDelv { get; set; }             //물류가능여부
        public static bool IsSystem { get; set; }			//시스템관리여부

        public static bool IsGroupLaw { get; set; }         //법무권한그룹
        public static bool IsGroupAcc { get; set; }         //회계권한그룹
        public static bool IsGroupCap { get; set; }         //자금권한그룹
        public static bool IsGroupIsu { get; set; }         //IS권한그룹
        public static bool IsGroupBmu { get; set; }         //BM권한그룹

        public static bool IsLocation { get; set; }         //로케이션관리여부(사용자의 주창고의 위치관리여부)
        public static bool IsAs { get; set; }               //A/S 처리가능여부(사용자의 주창고의 A/S여부)
        public static bool IsBranch { get; set; }			//지사여부

    }
}