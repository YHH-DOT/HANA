using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Data.Helpers;
using Popbill.Fax;

namespace GMINMES.Util
{
    public static class APIPopbill
    {
        #region Member
        /// <summary>
        /// 링크아이디
        /// </summary>
        private static string LinkID = "";
        /// <summary>
        /// 비밀키, 유출에 주의
        /// </summary>
        private static string SecretKey = "";
        /// <summary>
        /// 사업자번호(API 서비스 가입자)
        /// </summary>
        private static string BizNum = "";
        /// <summary>
        /// 팝빌회원 아이디
        /// </summary>
        private static string UserId = ""; 
        #endregion


        private static FaxService faxService;

        static APIPopbill()
        {
            // 팩스 서비스 모듈 초기화
            faxService = new FaxService(LinkID, SecretKey);

            // 연동환경 설정값 true(개발용), false(상업용)
            faxService.IsTest = false;
        }

        /// <summary>
        /// 팩스전송
        /// </summary>
        /// <param name="fileFullPath">파일경로(물리경로)</param>
        /// <param name="title">제목</param>
        /// <param name="senderNum">발신자번호</param>
        /// <param name="receiverNum">수신자번호</param>
        /// <param name="receiverName">수신자명</param>
        /// <param name="adsYN">광고여부(기본 false)</param>
        /// <returns></returns>
        public static string SendFAX(string fileFullPath, string title, string senderNum, string receiverNum, string receiverName, bool adsYN = false)
        {
            string receiptNum = string.Empty;

            
            try
            {
                receiptNum = faxService.SendFAX(BizNum, senderNum.Replace("-", ""), receiverNum.Replace("-", ""), receiverName,
                    fileFullPath, getReserveDT(), UserId, adsYN, title);
            }
            catch (Exception e)
            {
                throw e;
            }

            return receiptNum;
        }

        public static List<FaxResult> GetFaxResult(string receiptNum)
        {
            List<FaxResult> faxResults = new List<FaxResult>();

            try
            {
                faxResults = faxService.GetFaxResult(BizNum, receiptNum);
            }
            catch (Exception e)
            {
                throw e;
            }

            return faxResults;
        }

        /// <summary>
        /// 예약시간
        /// </summary>
        /// <param name="reserveDTString">즉시전송시 null(format yyyyMMddHHmmss)</param>
        /// <returns></returns>
        private static DateTime? getReserveDT(string reserveDTString = null)
        {
            DateTime? reserveDT = null;
            if (reserveDTString != null)
            {

                reserveDT = DateTime.ParseExact(reserveDTString, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
            }
            return reserveDT;
        }
    }


}
