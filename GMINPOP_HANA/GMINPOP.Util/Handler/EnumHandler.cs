#region DocumentInfomation
/*
 * Type			: Class
 * File			: EnumHandler.cs
 * Created		: 2013.12.24
 * Last Updated : 2013.12.24
 * Author		: Woo Jong Ho
 * Description  : Enumerator 지원을 위한 함수 라이브러리
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2012
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.ComponentModel;
using System.Reflection;
using System.Linq;

namespace GMINPOP.Util.Handler
{
	public static class EnumHandler
	{
		/// <summary>
		/// Enum Value로 Description 읽어오기
		/// </summary>
		/// <param name="value">Enum Value</param>
		/// <returns>Description</returns>
		public static string GetDescriptionFromEnumValue(Enum value)
		{
			DescriptionAttribute attribute = value.GetType()
				.GetField(value.ToString())
				.GetCustomAttributes(typeof(DescriptionAttribute), false)
				.SingleOrDefault() as DescriptionAttribute;
			return attribute == null ? value.ToString() : attribute.Description;
		}

		/// <summary>
		/// Enum Description으로 Value읽어오기
		/// </summary>
		/// <typeparam name="T">Enum 형식</typeparam>
		/// <param name="description">Description</param>
		/// <returns>Enum Value</returns>
		public static T GetEnumValueFromDescription<T>(string description)
		{
			var type = typeof(T);
			if (!type.IsEnum)
				throw new ArgumentException();
			FieldInfo[] fields = type.GetFields();
			var field = fields
							.SelectMany(f => f.GetCustomAttributes(
								typeof(DescriptionAttribute), false), (
									f, a) => new { Field = f, Att = a })
							.Where(a => ((DescriptionAttribute)a.Att)
								.Description == description).SingleOrDefault();
			return field == null ? default(T) : (T)field.Field.GetRawConstantValue();
		}

	}
}
