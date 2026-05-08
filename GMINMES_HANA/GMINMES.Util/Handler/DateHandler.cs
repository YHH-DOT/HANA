using System;
using System.Collections.Generic;
using System.Linq;

namespace GMINMES.Util.Handler
{
    public class DateHandler
    {
        /// <summary>
        /// 문자열 8자리 Date를 문자열 10자리로 변경하여 반환한다.
        /// </summary>
        /// <param name="str">날짜문자열(yyyyMMdd)</param>
        /// <param name="separator">null, (.), (/)</param>
        /// <returns></returns>
        public static string String8To10(string str, string separator)
        {
            if (String.IsNullOrEmpty(separator))
                separator = ".";
            
            return String.Format("{0}{3}{1}{3}{2}", str.Substring(0, 4), str.Substring(4, 2), str.Substring(6, 2), separator);
        }

        /// <summary>
        /// 문자열 10자리 Date를 문자열 10자리로 변경하여 반환한다.
        /// 형식이 일치하지 않는 경우 맞추기 위한 것임(/ -> .)
        /// separator로 등록된 구분자로 변경한다.
        /// </summary>
        /// <param name="str">날짜문자열(yyyy/MM/dd)</param>
        /// <param name="separator">(.)</param>
        /// <returns></returns>
        public static string String10To10(string str, string separator)
        {
            if (String.IsNullOrEmpty(separator))
                separator = ".";

            return String.Format("{0}{3}{1}{3}{2}", str.Substring(0, 4), str.Substring(5, 2), str.Substring(8, 2), separator);
        }

        public static string DateTimeToString8(DateTime dt)
        {
            return String.Format("{0:yyyyMMdd}", dt);
        }

        /// <summary>
        /// DateTime형식을 문자열 10자리 값으로 변경하여 반환한다.
        /// </summary>
        /// <param name="dt">DateTime</param>
        /// <param name="separator">날짜구분문자</param>
        /// <returns></returns>
        public static string DateTimeToString10(DateTime dt, string separator)
        {
            if (String.IsNullOrEmpty(separator))
                separator = ".";

            return dt.ToString(String.Format("yyyy{0}MM{0}dd", separator));
        }

        /// <summary>
        /// DateTime형식을 문자열 19자리로 변경하여 반환한다.
        /// (yyyy.MM.dd HH:mm:ss)
        /// </summary>
        /// <param name="dt">DateTime</param>
        /// <param name="separator">날짜구분문자</param>
        /// <returns></returns>
        public static string DateTimeToString19(DateTime dt, string separator)
        {
            if (String.IsNullOrEmpty(separator))
                separator = ".";

            return dt.ToString(String.Format("yyyy{0}MM{0}dd HH:mm:ss", separator));
        }

        /// <summary>
        /// 10자리 문자열을 DateTime형식으로 변환하여 반환한다.
        /// </summary>
        /// <param name="str">날짜문자값(yyyy.MM.dd)</param>
        /// <param name="separator">날짜구분문자</param>
        /// <returns></returns>
        public static DateTime String10ToDateTime(string str, string separator)
        {
            if (String.IsNullOrEmpty(separator))
                separator = ".";
            return Convert.ToDateTime(str.Replace(".", "/"));
        }

        /// <summary>
        /// 8자리 문자열을 DateTime형식으로 변환하여 반환한다.
        /// </summary>
        /// <param name="str">날짜문자값</param>
        /// <returns></returns>
        public static DateTime String8ToDateTime(string str)
        {
            str = String.Format("{0}/{1}/{2}", str.Substring(0, 4), str.Substring(4, 2), str.Substring(6, 2));
            return Convert.ToDateTime(str);
        }

        /// <summary>
        /// 19자리 문자열을 DateTime형식으로 변환하여 반환한다.
        /// </summary>
        /// <param name="str">날짜문자값(yyyy.MM.dd HH:mm:ss)</param>
        /// <param name="separator">날짜구분문자</param>
        /// <returns></returns>
        public static DateTime String19ToDateTime(string str, string separator)
        {
            if (String.IsNullOrEmpty(separator))
                separator = ".";
            return DateTime.ParseExact(str, String.Format("yyyy{0}MM{0}dd HH:mm:ss", separator), null);
        }

        /// <summary>
        /// 16자리 문자열을 DateTime형식으로 변환하여 반환한다.
        /// </summary>
        /// <param name="str">날짜문자값(yyyy.MM.dd HH:mm)</param>
        /// <param name="separator">날짜구분문자</param>
        /// <returns></returns>
        public static DateTime String16ToDateTime(string str, string separator)
        {
            if (String.IsNullOrEmpty(separator))
                separator = ".";
            return DateTime.ParseExact(str, String.Format("yyyy{0}MM{0}dd HH:mm", separator), null);
        }

        /// <summary>
        /// 지정된 월과 연도의 날짜수를 구한다.
        /// </summary>
        /// <param name="dateStr">문자열로 표현된 일자(년월, 년월일)</param>
        /// <returns>일수</returns>
        public static int DaysInMonth(string dateStr)
        {
            int intYear;
            int intMonth;

            if (dateStr.Length == 6)
            {
                intYear = Convert.ToInt32(StringHandler.Left(dateStr, 4));
                intMonth = Convert.ToInt32(StringHandler.Right(dateStr, 2));
            }
            else if (dateStr.Length == 8)
            {
                intYear = Convert.ToInt32(StringHandler.Left(dateStr, 4));
                intMonth = Convert.ToInt32(StringHandler.Right(StringHandler.Left(dateStr, 6), 2));
            }
            else
                return 0;

            return DateTime.DaysInMonth(intYear, intMonth);
        }

        /// <summary>
        /// 지정한 문자열을 지정한 수만큼 반복한다.
        /// </summary>
        /// <param name="str">반복한 문자 혹은 문자열</param>
        /// <param name="len">반복할 횟수</param>
        /// <returns>반복한 후 반환하는 문자열</returns>
        public static string StrReplace(string str, int len)
        {
            string ret = "";
            for (int i = 0; i < len; i++)
            {
                ret += str;
            }
            return ret;
        }
    }
}
