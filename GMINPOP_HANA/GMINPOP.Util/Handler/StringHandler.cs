using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace GMINPOP.Util.Handler
{
	public static class StringHandler
	{
		/// <summary>
		/// 문자열을 좌측으로 부터 특정 길이만큼 자른다.
		/// </summary>
		/// <param name="text">기준 문자열</param>
		/// <param name="textLen">자를 문자열의 길이</param>
		/// <returns>반환 문자열</returns>
		public static string Left(this string text, int textLen)
		{
			string convText;

			if (text.Length < textLen)
				textLen = text.Length;

			convText = text.Substring(0, textLen);
			return convText;
		}

		/// <summary>
		/// 문자열을 우측으로 부터 특정 길이만큼 자른다.
		/// </summary>
		/// <param name="text">기준 문자열</param>
		/// <param name="textLen">자를 문자열의 길이</param>
		/// <returns>반환 문자열</returns>
		public static string Right(this string text, int textLen)
		{
			string convText;
			if (text.Length < textLen)
				textLen = text.Length;

			convText = text.Substring(text.Length - textLen, textLen);
			return convText;
		}

		/// <summary>
		/// 문자열을 지정한 자리만큼 자른다.
		/// </summary>
		/// <param name="text">기준 문자열</param>
		/// <param name="startInt">문자열의 시작자리수</param>
		/// <param name="endInt">문자열의 종료자리수</param>
		/// <returns>반환 문자열</returns>
		public static string Mid(this string text, int startInt, int endInt)
		{
			string convText;
			if (startInt < text.Length || endInt < text.Length)
			{
				convText = text.Substring(startInt, endInt);
				return convText;
			}
			else
				return text;
		}

		/// <summary>
		/// 대소문자로 구성된 문자열에서 (_)를 대문자 앞에 추가하고 대문자로 변환하는 함수
		/// 첫번째 문자열은 제외된다.
		/// </summary>
		/// <param name="str"></param>
		/// <returns></returns>
		public static string UpperToUnderBarBySb(string str)
		{
			int i = 0;
			StringBuilder sb = new StringBuilder();
			foreach (Char c in str)
			{
				if (Char.IsUpper(c) && i > 0)
					sb.Append("_");
				sb.Append(c);
				i++;
			}
			return sb.ToString().ToUpper();
		}

		public static string UpperToUnderBarByLinq(string str)
		{
			var converted = str.Select(x => Char.IsUpper(x) ? String.Concat("_", x) : x.ToString());
			var singleString = converted.Aggregate((a, b) => a + b);
			if (singleString.Left(1).Equals("_"))
				singleString = singleString.Right(singleString.Length - 1);
			return singleString.ToUpper();
		}

		public static string UpperToUnderBarByPattern(string str)
		{
			return Regex.Replace(str, "([a-z|0-9])([A-Z])", "$1_$2").ToUpper();
		}



		public static string NumberCheck(string num)
		{
			string retValue = "";

			Regex regex = new System.Text.RegularExpressions.Regex(@"^[0-9]{1,10}$");

			if ((num.Length > 1) && (num.Substring(0, 1) == "-"))
				retValue = "-";

			for (int i = 0; i < num.Length; i++)
			{
				Boolean ismatch = regex.IsMatch(num[i].ToString());
				if (!ismatch)
					continue;
				else
					retValue += num[i];
			}
			return retValue;
		}


		public enum StringAlignType
		{
			TEL
			, POST
			, BIZ
			, PERSON
			, DATE
			, DATEHAN
		}
		public static string StringAlign(StringAlignType type, string da)
		{
			string data = "";

			da = NumberCheck(da);
			if (da.Length < 5)
				return da;

			switch (type)
			{
				case StringAlignType.TEL:
					if (da.Length > 8)
					{
						if (da.Substring(0, 2) == "02")
						{
							if (da.Length < 10)
								data = da.Substring(0, 2) + "-" + da.Substring(2, 3) + "-" + da.Substring(5);
							else
								data = da.Substring(0, 2) + "-" + da.Substring(2, 4) + "-" + da.Substring(6);
						}
						else
						{
							if (da.Length < 11)
								data = da.Substring(0, 3) + "-" + da.Substring(3, 3) + "-" + da.Substring(6);
							else
								data = da.Substring(0, 3) + "-" + da.Substring(3, 4) + "-" + da.Substring(7);

						}
					}
					else
						data = da.Substring(0, da.Length - 4) + "-" + da.Substring(da.Length - 4);

					break;


				case StringAlignType.POST:
					if (da.Length.Equals(6))
						data = da.Substring(0, 3) + "-" + da.Substring(3);
					else
						data = da;
					break;

				case StringAlignType.BIZ:
					if (da.Length.Equals(10))
						data = da.Substring(0, 3) + "-" + da.Substring(3, 2) + "-" + da.Substring(5);
					else
						data = da;
					break;
				case StringAlignType.PERSON:
					if (da.Length.Equals(13))
						data = da.Substring(0, 6) + "-" + da.Substring(6);
					else
						data = da;
					break;
				case StringAlignType.DATE:
					if (da.Length.Equals(8))
						data = da.Substring(0, 4) + "-" + da.Substring(4, 2) + "-" + da.Substring(6);
					else if (da.Length.Equals(14))
						data = da.Substring(0, 4) + "-" + da.Substring(4, 2) + "-" + da.Substring(6, 2) + " " + da.Substring(8, 2) + ":" + da.Substring(10, 2) + ":" + da.Substring(12);
					else
						data = da;
					break;

				case StringAlignType.DATEHAN:
					if (da.Length.Equals(8))
						data = da.Substring(0, 4) + "년" + da.Substring(4, 2) + "월" + da.Substring(6) + "일";
					else if (da.Length.Equals(14))
						data = da.Substring(0, 4) + "년" + da.Substring(4, 2) + "월" + da.Substring(6, 2) + "일  " + da.Substring(8, 2) + "시" + da.Substring(10, 2) + "분" + da.Substring(12) + "초";
					else
						data = da;
					break;

				default: break;


			}

			return data;

		}
	}
}