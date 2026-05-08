
using System;
using GMINPOP.Win.Utils.Enums;
using System.Drawing;
using GMINPOP.Models;
using GMINPOP.Util.Handler;
using GMINPOP.Util;
using DevExpress.LookAndFeel;
using System.Windows.Forms;
using System.Data;
using System.Collections.Generic;

namespace GMINPOP.Win.Utils
{
    public static class GlobalVar
    {
        //사용자(Users) ID & Name
        public static int UserId { get; set; }
        public static string UserName { get; set; }

        //로그인ID
        public static string LoginId { get; set; }

        public static bool isscan { get; set; }

        //로그인롤
        public static int RoleId { get; set; }

        //사용자그룹
        public static int GroupId { get; set; }

        //회사코드 & 명칭
        public static string CorpCd { get; set; } = "1290";
        public static string CorpNm { get; set; }

        //부서코드 & 명칭
        public static string SectCd { get; set; }
        public static string SectNm { get; set; }
        public static string DivsCd { get; set; }
        public static string DivsNm { get; set; }
        public static string DeptCd { get; set; }
        public static string DeptNm { get; set; }
        public static string TeamCd { get; set; }
        public static string TeamNm { get; set; }

        //주창고코드 & 명칭
        public static string WhCd { get; set; }
        public static string WhNm { get; set; }

        //사원코드
        public static string EmpNo { get { return RegistryHandler.GetValue(Consts.POPWorkInfo, "WorkerEmpNo"); }  }
        public static string EmpNm { get; set; }

        //연락처
        public static string EmpTel { get; set; }
        public static string EmpInTel { get; set; }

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

        public static int KeepAliveDelayTime { get; set; }

        public static string WebServerUrl { get; set; }
        public static int WebServerMaxRequestLength { get; set; }

        //DashBoard Setting 
        public static DataParam DashBoardItem { get; set; }


        /// <summary>
        /// 선택한 지시구분(화면 구성상)
        /// </summary>
        public static string selectedPdirCls = string.Empty;

        /// <summary>
        /// 선택한 버튼 부서
        /// </summary>
        public static string selectedPdirOrgNo = string.Empty; 

        /// <summary>
        /// 샘플여부
        /// </summary>
        //public static string mSampleYn = "N";

        /// <summary>
        /// 샘플여부
        /// </summary>
        //public static string sampleYn
        //{
        //    get
        //    {
        //        return mSampleYn;

        //    }
        //    set
        //    {
        //        mSampleYn = value;
        //    }
        //}

        #region 장비

        #region 스캐너1
        public static string Port1Port { get; set; }
        public static int Port1Baud { get; set; }
        public static string Port1Parity { get; set; }
        public static int Port1DataBit { get; set; }
        public static decimal Port1StopBit { get; set; }
        #endregion

        #region 스캐너2
        public static string Port2Port { get; set; }
        public static int Port2Baud { get; set; }
        public static string Port2Parity { get; set; }
        public static int Port2DataBit { get; set; }
        public static decimal Port2StopBit { get; set; }

        #endregion

        #region 프린터
        public static string Port3Port { get; set; }
        public static int Port3Baud { get; set; }
        public static string Port3Parity { get; set; }
        public static int Port3DataBit { get; set; }
        public static decimal Port3StopBit { get; set; }
        #endregion

        #region 구근류
        public static string Port4Port { get; set; }
        public static int Port4Baud { get; set; }
        public static string Port4Parity { get; set; }
        public static int Port4DataBit { get; set; }
        public static decimal Port4StopBit { get; set; }
        #endregion

        #region 엽채류
        public static string Port5Port { get; set; }
        public static int Port5Baud { get; set; }
        public static string Port5Parity { get; set; }
        public static int Port5DataBit { get; set; }
        public static decimal Port5StopBit { get; set; }
        #endregion

        #endregion


        #region 작업정보
        /// <summary>
        /// 지시번호
        /// </summary>
        public static string PdirNo
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "PdirNo");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PdirNo", value);
            }
        }

        /// <summary>
        /// 지시순번
        /// </summary>

        public static string PdirSq
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "PdirSq");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PdirSq", value);
            }
        }
        /// <summary>
        /// <summary>
        /// 지시구분코드
        /// </summary>
        public static string PdirCls
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "PdirCls");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PdirCls", value);
            }
        }
        /// <summary>
        /// 공정코드
        /// </summary>
        public static string ProcCd
        {
            get
            {
                return RegistryHandler.GetValue(Consts.ProcCode, "ProcCd");

            }
            set
            {
                RegistryHandler.SetValue(Consts.ProcCode, "ProcCd", value);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        public static string EdirDt
        {
            get
            {
                return RegistryHandler.GetValue(Consts.EdirDt, "EdirDt");

            }
            set
            {
                RegistryHandler.SetValue(Consts.EdirDt, "EdirDt", value);
            }
        }

        /// <summary>
        /// <summary>
        /// 설비코드
        /// </summary>
        public static string EQInfo
        {
            get
            {
                return RegistryHandler.GetValue(Consts.EQInfo, "EQInfo");

            }
            set
            {
                RegistryHandler.SetValue(Consts.EQInfo, "EQInfo", value);
            }
        }
        /// <summary>
        /// <summary>
        /// 금형코드
        /// </summary>
        public static string MDCode
        {
            get
            {
                return RegistryHandler.GetValue(Consts.MDCode, "MDCode");

            }
            set
            {
                RegistryHandler.SetValue(Consts.MDCode, "MDCode", value);
            }
        }
        /// <summary>
        /// 지시구분명
        /// </summary>
        public static string PdirClsName
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "PdirClsName");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PdirClsName", value);
            }
        }
        /// <summary>
        /// 지시공정코드
        /// </summary>
        public static string ProcCls
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "ProcCls");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "ProcCls", value);
            }
        }
        /// <summary>
        /// 지시공정명
        /// </summary>
        public static string ProcClsName
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "ProcClsName");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "ProcClsName", value);
            }
        }
        /// <summary>
        /// 설비코드
        /// </summary>
        public static string Equip
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "Equip");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "Equip", value);
            }
        }
        /// <summary>
        /// 설비명
        /// </summary>
        public static string EquipName
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "EquipName");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "EquipName", value);
            }
        }
        /// <summary>
        /// 작업자 구성원번호
        /// </summary>
        public static string WorkerEmpNo
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "WorkerEmpNo");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "WorkerEmpNo", value);
            }
        }
        /// <summary>
        /// 작업자 부서코드
        /// </summary>
        public static string WorkerOrgNo
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "WorkerOrgNo");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "WorkerOrgNo", value);
            }
        }
        /// <summary>
        /// 작업자 구성원명
        /// </summary>
        public static string WorkerEmpName
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "WorkerEmpName");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "WorkerEmpName", value);
            }
        }
        /// <summary>
        /// 작업조코드
        /// </summary>
        public static string ShifCls
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "ShifCls");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "ShifCls", value);
            }
        }
        /// <summary>
        /// 작업자명
        /// </summary>
        public static string ShifClsName
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "ShifClsName");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "ShifClsName", value);
            }
        }
        /// <summary>
        /// 작업중
        /// </summary>
        public static bool IsWorking
        {
            get
            {
                return RegistryHandler.GetValueBool(Consts.POPWorkInfo, "IsWorking");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "IsWorking", value);
            }
        }

        /// <summary>
        /// 전자저울 무게
        /// </summary>
        public static string PdirWeight
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "PdirWeight");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PdirWeight", value);
            }
        }

        #endregion


        public static TouchUIMode TouchUIMode { get; set; }
        public static AutoScaleMode AutoScaleMode { get; set; }

        public static string isShowKeypad { get; set; } = "Y";

        public static int DefautOKValue
        {
            get
            {
                return Convert.ToInt32(RegistryHandler.GetValue(Consts.POPWorkInfo, "DefautOKValue", "1"));

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "DefautOKValue", value);
            }
        }

        public static int PubCount
        {
            get
            {
                return RegistryHandler.GetValueEx<int>(Consts.POPWorkInfo, "PubCount");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PubCount", value);
            }
        }

        public static int PrintDelay
        {
            get
            {
                int re = RegistryHandler.GetValueEx<int>(Consts.POPWorkInfo, "PrintDelay", 300);

                //최소값
                if (re < 200)
                {
                    re = 200;
                }

                //최대값
                if (re > 10000)
                {
                    re = 10000;
                }
                return re;

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PrintDelay", value);
            }
        }
        public static string PrintCls
        {
            get
            {
                return RegistryHandler.GetValueEx<string>(Consts.POPWorkInfo, "PrintCls", "A");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PrintCls", value);
            }
        }

        public static string LabelCommand { get; set; }

        public static DataRow SelectedWork { get; set; }

        public static string WaCd
        {
            get
            {
                return RegistryHandler.GetValueEx<string>(Consts.POPWorkInfo, "WaCd", "");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "WaCd", value);
            }
        }

        public static string WaNm
        {
            get
            {
                return RegistryHandler.GetValueEx<string>(Consts.POPWorkInfo, "WaNm", "");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "WaNm", value);
            }
        }

        public static string ItemCd
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "ItemCd");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "ItemCd", value);
            }
        }

        public static string ItemRv
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "ItemRv");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "ItemRv", value);
            }
        }

        public static string BomCd
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "BomCd");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "BomCd", value);
            }
        }

        public static string BomRv
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "BomRv");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "BomRv", value);
            }
        }

        public static string PbQty
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "PbQty");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PbQty", value);
            }
        }

        public static string PartCd
        {
            get
            {
                return RegistryHandler.GetValue(Consts.POPWorkInfo, "PartCd");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "PartCd", value);
            }
        }

        public static string lastBarcode { get; set; }
        public static string popItemCd { get; set; }
        public static string popItemRv { get; set; }

        //선택된 작업자목록
        public static List<DataRow> EmpNoList { get; set; }

        //납품방법
        public static string EmtCls { get; set; }

        //납품방법상세구분
        public static string EmetsubCls { get; set; }

        //선택된 작업파트
        public static string selectedDepart { get; set; }

        //납품시간
        public static string ReqTmCls { get; set; }
        public static string ProcCdSet { get; set; }
        
        //생산라인
        public static string LineCls
        {
            get
            {
                return RegistryHandler.GetValueEx<string>(Consts.POPWorkInfo, "LineCls", "");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "LineCls", value);
            }
        }

        public static int RefreshTime
        {
            get
            {
                return RegistryHandler.GetValueEx<int>(Consts.POPWorkInfo, "RefreshTime");

            }
            set
            {
                RegistryHandler.SetValue(Consts.POPWorkInfo, "RefreshTime", value);
            }
        }

        //원지 시리얼 넘버
        public static string SerialNo { get; set; }
    }
}