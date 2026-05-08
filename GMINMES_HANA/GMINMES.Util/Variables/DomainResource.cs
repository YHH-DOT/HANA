

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GMINMES.Util.Variables
{
	public static class DomainResource
	{
		public static Dictionary<string, string> Fields = new Dictionary<string, string>();
		public static Dictionary<string, string> Messages = new Dictionary<string, string>();

		public static string GetFieldName(string key)
		{
			string value;
			if (Fields.TryGetValue(key, out value))
				return value;
			else
				return null;
		}

		public static void SetFieldName(string key, string value)
		{
			if (Fields.ContainsKey(key))
			{
				Fields[key] = value;
			}
			else
			{
				Fields.Add(key, value);
			}
		}

		public static string GetMessageName(string key)
		{
			string value;
			if (Messages.TryGetValue(key, out value))
				return value;
			else
				return null;
		}

		public static void SetMessageName(string key, string value)
		{
			if (Messages.ContainsKey(key))
			{
				Messages[key] = value;
			}
			else
			{
				Messages.Add(key, value);
			}
		}
	}
}
