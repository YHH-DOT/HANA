using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;
using GMINPOP.Models;
using System.Reflection;
using GMINPOP.Util.Handler;

namespace GMINPOP.Util
{
    public static class FuncLib
    {
        public static string GetIp()
        {
            IPHostEntry ipHost = Dns.GetHostEntry(Dns.GetHostName());
            string ip = String.Empty;
            for (int i = 0; i < ipHost.AddressList.Length; i++)
            {
                if (ipHost.AddressList[i].AddressFamily == AddressFamily.InterNetwork)
                    ip = ipHost.AddressList[i].ToString();
            }
            return ip;
        }

		public static bool YnToBool(this object input)
		{
			return input.ToString() == "Y" ? true : false;
		}

		public static bool YnToBool(this string input)
		{
			return input == "Y" ? true : false;
		}

		public static DataTable DataTableColumnInputData(this DataTable dt, string columnName, object data)
		{
			if (!dt.Columns.Contains(columnName))
			{
				dt.Columns.Add(columnName);
			}
			foreach (DataRow row in dt.Rows)
			{
				row[columnName] = data;
			}

			return dt;
		}

        public static DataTable DataTableColumnInputData2(this DataTable dt, string columnName, object data)
        {

            if (!dt.Columns.Contains(columnName))
            {
                dt.Columns.Add(columnName);
            }
            if (dt.Rows.Count != 1)
            {
                DataRow dr = dt.NewRow();
                dt.Rows.Add(dr);
            }
            foreach (DataRow row in dt.Rows)
            {
                row[columnName] = data;
            }

            return dt;
        }

        public static DataTable GetColumnFilter(this DataTable dt, params string[] viewColumns)
        {
            foreach (var col in dt.Columns.Cast<DataColumn>().ToList())
            {
                if (!viewColumns.Contains(col.ColumnName))
                {
                    dt.Columns.Remove(col.ColumnName);
                }
            }

            return dt;
        }



        public static DataTable ConvertTypeDateToString(this DataTable dt)
        {
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName != "DATA_REGDT")
                {
                    if (col.DataType == typeof(DateTime))
                    {
                        dt = dt.GetDataTableColumnConvert(col.ColumnName, typeof(string));
                    }
                }
            }

            return dt;
        }

        public static DataTable RowAdd(this DataTable dt)
		{
			dt.Rows.Add(dt.NewRow());
			return dt;
		}

		public static DataParam DataTableToDataParam(this DataTable dt)
		{
			DataParam param = new DataParam();

			if (dt.Rows.Count > 0)
			{
				foreach (DataColumn column in dt.Columns)
				{
					param.Add(column.ColumnName, dt.Rows[0][column]);
				}
			}

			return param;
		}

		public static DataTable DataTableColumnNameChange(this DataTable dt, string fromColumnName, string toColumnName)
		{
			if (!dt.Columns.Contains(toColumnName))
			{
				dt.Columns.Add(toColumnName, dt.Columns[fromColumnName].DataType);
			}

			foreach (DataRow row in dt.Rows)
			{
				row[toColumnName] = row[fromColumnName];
			}

			return dt;
		}

		public static DataTable DataTableColumnInputData(this DataTable dt, Dictionary<string, object> inputData)
		{
			foreach (var item in inputData)
			{
				DataTableColumnInputData(dt, item.Key, item.Value);
			}
			return dt;
		}

		public static DataTable GetStateToDataTable(this DataTable dt, DataRowState state)
		{

			if (state == DataRowState.Deleted)
			{
				DataTable dtDelete = dt.Clone();

				foreach (DataRow row in dt.AsEnumerable().Where(row => row.RowState == state).ToList())
				{
					DataRow newRow = dtDelete.NewRow();

					foreach (DataColumn column in dt.Columns)
					{
						newRow[column.ColumnName] = row[column.ColumnName, DataRowVersion.Original];
					}

					dtDelete.Rows.Add(newRow);
				}

				return dtDelete;
			}
			else
			{
				var list = dt.AsEnumerable().Where(row => row.RowState == state).ToList();

				if (list.Count > 0)
				{
					return list.CopyToDataTable();
				}
				else
				{
					return dt;
				}
			}
		}

        
		public static DataTable GetStateAddToDataTable(this DataTable dt)
		{
			DataTable dtNew = dt.Clone();
			dtNew.Columns.Add("ROWSTATE");

		    if (!dtNew.Columns.Contains("R_CRUD"))
		    {
                dtNew.Columns.Add("R_CRUD");
            }

            foreach (DataRow row in dt.AsEnumerable().Where(row => row.RowState == DataRowState.Added 
				|| row.RowState == DataRowState.Modified
				|| row.RowState == DataRowState.Deleted).ToList())
			{
				if (row.RowState == DataRowState.Deleted)
				{
					DataRow newRow = dtNew.NewRow();
					foreach (DataColumn column in dt.Columns)
					{
						newRow[column.ColumnName] = row[column.ColumnName, DataRowVersion.Original];
					}
					newRow["ROWSTATE"] = "DELETE";
                    newRow["R_CRUD"] = "D10";
                    dtNew.Rows.Add(newRow);
				}
				else
				{
					DataRow newRow = dtNew.NewRow();
					newRow.ItemArray = row.ItemArray;
					newRow["ROWSTATE"] = (row.RowState == DataRowState.Modified) ? "UPDATE" : "INSERT";
                    newRow["R_CRUD"] = (row.RowState == DataRowState.Modified) ? "U10" : "I10";
                    dtNew.Rows.Add(newRow);
					
				}
			}


            dtNew = dtNew.ConvertTypeDateToString();

            return dtNew;
			
		}

		public static DataTable GetDataTableByFields(this DataTable dt, List<string> fields)
		{
			//선택한 컬럼이 아닌 경우 삭제
			List<DataColumn> cols = dt.Columns.OfType<DataColumn>().Where(x => !fields.Contains(x.ColumnName)).ToList();
			foreach (DataColumn col in cols)
			{
				dt.Columns.Remove(col);
			}

			return dt;

		}

		public static DataTable GetDataTableByChecked(this DataTable dt, string fieldName)
		{
			DataTable dtNew = dt.Clone();

			foreach (DataRow row in dt.AsEnumerable().Where(row => row.Field<string>(fieldName).Equals("Y")).ToList())
			{
				DataRow newRow = dtNew.NewRow();
				newRow.ItemArray = row.ItemArray;
				dtNew.Rows.Add(newRow);
			}
			return dtNew;
		}


		/// <summary>
		/// DataTable의 Column DataType 을 변경합니다.
		/// </summary>
		/// <param name="dt">변경할 DataTable</param>
		/// <param name="columns">변경할 Column List</param>
		/// <returns>DataTable</returns>
		public static DataTable GetDataTableColumnConvert(this DataTable dt, List<KeyValuePair<string, Type>> columns)
		{
			try
			{
				DataTable dtNew = dt.Clone();

				foreach (var item in columns)
				{
					dtNew.Columns[item.Key].DataType = item.Value;
				}

				foreach (DataRow row in dt.Rows)
				{
					dtNew.ImportRow(row);
				}

				return dtNew;
			}
			catch
			{
				return dt;
			}
		}

        public static DataTable GetDataTableColumnConvert(this DataTable dt, string columnName, Type type)
        {
            try
            {
                DataTable dtNew = dt.Clone();

                dtNew.Columns[columnName].DataType = type;

                foreach (DataRow row in dt.Rows)
                {
                    dtNew.ImportRow(row);
                }

                return dtNew;
            }
            catch
            {
                return dt;
            }
        }


        public static DataTable GetDataTableDateToStringConvert(this DataTable dt, string dateFormat = "yyyyMMdd")
		{
			try
			{
				DataTable dtNew = new DataTable();

				List<KeyValuePair<string, Type>> listConvert = new List<KeyValuePair<string, Type>>();
				foreach (DataColumn col in dt.Columns)
				{
					if (col.DataType == typeof(DateTime))
					{
						listConvert.Add(new KeyValuePair<string, Type>(col.ColumnName, typeof(String)));
					}
				}

				dtNew = dt.GetDataTableColumnConvert(listConvert);

				foreach (var item in listConvert)
				{
					foreach (DataRow row in dtNew.Rows)
					{
						if (row[item.Key] != DBNull.Value && row[item.Key] != null)
						{
							row[item.Key] = Convert.ToDateTime(row[item.Key]).ToString(dateFormat);	
						}
						
					}
				}
				return dtNew;
			}
			catch
			{
				return dt;
			}
		}

		public static string GetDateTimeConvert(this string input, string format = "yyyyMMdd")
		{
			return input.Length == 8 ? DateTime.ParseExact(input, "yyyyMMdd", null).ToString(format) : DateTime.Parse(input).ToString(format);
		}

		public static string GetDateTimeConvert(this object input, string format = "yyyyMMdd")
		{
            if (input != null && input.GetType() == typeof(DateTime))
            {
                return ((DateTime)input).ToString(format);
            }
			else if (input == null || !(input is string))
			{
				return "";
			}
			else
			{
				return input.ToString().Length == 8 ? DateTime.ParseExact(input.ToString(), "yyyyMMdd", null).ToString(format) : DateTime.Parse(input.ToString()).ToString(format);
			}
			
		}

        public static DateTime GetStringToDateTime(this object input, string format = "yyyyMMdd")
        {
            if (input == null || !(input is string))
            {
                return DateTime.Now;
            }
            else
            {
                return DateTime.ParseExact(input.ToString(), format, null);
            }

        }

        public static string ToStringToLowerUpper(this string input, bool? upperYN)
		{
			if (upperYN != null)
			{
				if ((bool)upperYN)
				{
					input = input.ToUpper();
				}
				else if ((bool)upperYN == false)
				{
					input = input.ToLower();
				}

			}

			return input;
		}

		/// <summary>
		/// XML 포맷으로 직렬화 합니다.
		/// </summary>
		/// <param name="obj">직렬화할 Object</param>
		/// <returns>직렬화된 XML 문자열</returns>
		public static string Serialize(this Object obj)
		{

			XmlSerializer ser = new XmlSerializer(obj.GetType());
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			System.IO.StringWriter writer = new System.IO.StringWriter(sb);

			if (obj.GetType() == typeof(DataTable))
			{
				DataTable dtTemp = (DataTable)obj;
				if (String.IsNullOrEmpty(dtTemp.TableName))
				{
					dtTemp.TableName = "NONAME";
				}
			}

			ser.Serialize(writer, obj);

			XmlDocument doc = new XmlDocument();
			doc.LoadXml(sb.ToString());
			string xml = doc.InnerXml;
			return xml;
		}

		/// <summary>
		/// 직렬화된 XML 문자열을 Object 역직렬화 합니다.
		/// </summary>
		/// <param name="xml">직렬화된 XML 문자열</param>
		/// <param name="objType">직렬화한 Object 의 타입</param>
		/// <example>DataTable dataTable = (DataTable)stringValue.DeSerialize(typeof(DataTable));</example>
		/// <returns>역직렬화된 Object</returns>
		public static object DeSerialize(this string xml, Type objType)
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(xml);
			XmlNodeReader reader = new XmlNodeReader(doc.DocumentElement);
			XmlSerializer ser = new XmlSerializer(objType);
			object obj = ser.Deserialize(reader);
			return obj;
		}

		public static DataTable GetDataTableValueChange(this DataTable dt, bool isDateToString8 = false)
		{
			foreach (DataRow row in dt.Rows)
			{
				if (isDateToString8)
				{
					row.ItemArray.Where(cellValue => cellValue.GetType() == typeof(DateTime)).ToList().ForEach(delegate(object obj) { obj = DateTime.Parse(obj.ToString()).ToShortDateString(); });
				}
			}
			return dt;
		}

		public static Decimal GetNullToZero(this object obj)
		{
			if (obj == null || obj == DBNull.Value || obj.ToString() == "")
			{
				return 0;
			}
			else
			{
				return Convert.ToDecimal(obj);
			}
		}

		public static int GetIntNullToZero(this object obj)
		{
			if (obj == null || obj == DBNull.Value || obj.ToString() == "")
			{
				return 0;
			}
			else
			{
				return Convert.ToInt32(obj);
			}
		}

        public static int? GetIntNullToZeroCheck(this object obj)
        {
            if (obj == null || obj == DBNull.Value || obj.ToString() == "")
            {
                return null;
            }
            else
            {
                int n;
                bool isNumeric = int.TryParse(obj.ToString(), out n);
                if (isNumeric)
                {
                    return Convert.ToInt32(obj);
                }
                else
                {
                    return null;
                }
            }
        }

        public static int GetDeciamlToInt(this decimal input)
		{
			return Convert.ToInt32(input);
		}

		public static int GetDoubleToInt(this double input)
		{
			return Convert.ToInt32(input);
		}

		public static double GetDoubleNullToZero(this object obj)
		{
			if (obj == null || obj == DBNull.Value || obj.ToString() == "")
			{
				return 0;
			}
			else
			{
				return Convert.ToDouble(obj);
			}
		}

        public static decimal GetDecimalNullToZero(this object obj)
        {
            if (obj == null || obj == DBNull.Value || obj.ToString() == "")
            {
                return 0;
            }
            else
            {
                return Convert.ToDecimal(obj);
            }
        }

        public static bool GetBoolNullToFalse(this object obj)
		{
			if (obj is bool)
			{
				if (obj == null || obj == DBNull.Value || obj.ToString() == "")
				{
					return false;
				}
				else
				{
					return (bool)obj;
				}
			}
			else if (obj is string)
			{
				if (obj == null || obj == DBNull.Value || obj.ToString() == "")
				{
					return false;
				}
				else
				{
					return obj.ToString() == "Y" ? true : false;
				}
			}
			else
			{
				return false;
			}
			
		}

        public static T Min<T>(this T[] values)
        {
            return values.Min();
        }

        public static T Max<T>(this T[] values)
        {
            return values.Max();
        }

        public static string GetNullToEmpty(this object obj)
		{
			if (obj == null || obj == DBNull.Value)
			{
				return string.Empty;
			}
			else
			{
				return obj.ToString();
			}
		}

        public static string GetNullToNull(this object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return null;
            }
            else
            {
                return obj.ToString();
            }
        }


        public static DataTable GetEmptyDataTable(Dictionary<string, Type> columns)
		{
			DataTable dt = new DataTable();
			foreach (KeyValuePair<string, Type> columnName in columns)
			{
				dt.Columns.Add(columnName.Key, columnName.Value);
			}

			return dt;
		}

		public static DataTable GetAllDataTableInput(this DataTable dt, DataTable inputDataTable, Dictionary<string, string> columnMapping = null, Dictionary<string, string> expresstion = null)
		{
			foreach (DataRow row in inputDataTable.Rows)
			{
				DataRow newRow = dt.NewRow();

				foreach (DataColumn col in inputDataTable.Columns)
				{
					if (dt.Columns.Contains(col.ColumnName))
					{
						newRow[col.ColumnName] = row[col];
					}
				}

				if (columnMapping != null)
				{
					foreach (KeyValuePair<string, string> kv in columnMapping)
					{
						if (dt.Columns.Contains(kv.Value) && inputDataTable.Columns.Contains(kv.Key))
						{
							newRow[kv.Value] = row[kv.Key];
						}
					}
				}

				dt.Rows.Add(newRow);
			}

			if (expresstion != null)
			{
				foreach (KeyValuePair<string, string> kv in expresstion)
				{
					if (dt.Columns.Contains(kv.Key))
					{
						dt.Columns.Remove(kv.Key);
					}

					dt.Columns.Add(kv.Key, typeof(object), kv.Value);
				}
			}

			return dt;

		}

		public static long GetObjectMerorySize(object obj)
		{
			long size = 0;
			object o = new object();
			using (Stream s = new MemoryStream())
			{
				BinaryFormatter formatter = new BinaryFormatter();
				formatter.Serialize(s, obj);
				size = s.Length;
			}
			return size;
		}

		public static DataTable GetDictionaryToDataTable(this Dictionary<string, object> input)
		{
			DataTable dt = new DataTable("DATA");
			foreach (KeyValuePair<string, object> kv in input)
			{
				dt.Columns.Add(kv.Key, kv.Value.GetType());
			}
			DataRow newRow = dt.NewRow();
			foreach (KeyValuePair<string, object> kv in input)
			{
				newRow[kv.Key] = kv.Value;
			}
			dt.Rows.Add(newRow);
			return dt;

		}
        public static DataTable SetParaRename(this DataTable dt, string prefix = "V_")
        {
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName != "R_CRUD")
                {
                    col.ColumnName = prefix + col.ColumnName;
                }
            }

            return dt;
        }

        public static bool isTablesTheSame(DataTable tbl1, DataTable tbl2)
		{
			if (tbl1.Rows.Count != tbl2.Rows.Count || tbl1.Columns.Count != tbl2.Columns.Count)
				return false;


			for (int i = 0; i < tbl1.Rows.Count; i++)
			{
				for (int c = 0; c < tbl1.Columns.Count; c++)
				{
					if (!Equals(tbl1.Rows[i][c], tbl2.Rows[i][c]))
						return false;
				}
			}
			return true;
		}

		/// <summary>
		/// DataTable Row1에 ColumnName, Row2에 컬럼명(한글) 일 경우 정리
		/// </summary>
		/// <param name="dt"></param>
		/// <returns></returns>
		public static DataTable GetExcelHeaderArrange(this DataTable dt)
		{
			if (dt.Rows.Count > 1)
			{
				foreach (DataColumn col in dt.Columns)
				{
					col.ColumnName = dt.Rows[0][col].ToString();
				}

				dt.Rows[0].Delete();
				dt.AcceptChanges();
				dt.Rows[0].Delete();
				dt.AcceptChanges();
			}
			return dt;
		}

        public static DataTable ToDataTable(this IEnumerable ien)
        {
            DataTable dt = new DataTable();

            try
            {
                foreach (object obj in ien)
                {
                    Type t = obj.GetType();
                    PropertyInfo[] pis = t.GetProperties();
                    if (dt.Columns.Count == 0)
                    {
                        foreach (PropertyInfo pi in pis)
                        {
                            dt.Columns.Add(pi.Name, pi.PropertyType);
                        }
                    }
                    DataRow dr = dt.NewRow();
                    foreach (PropertyInfo pi in pis)
                    {
                        object value = pi.GetValue(obj, null);
                        dr[pi.Name] = value;
                    }
                    dt.Rows.Add(dr);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return dt;
        }

        public static string ToDate10FromDate4(this string date)
        {

            try
            {
                if (date.Length != 4)
                {
                    throw new Exception("4자리 날짜가 아닙니다.");
                }
                else
                {
                    string ret = string.Empty;

                    string year = "201" + date.Left(1);
                    string month = string.Empty;
                    string day = date.Right(2);

                    switch (date.Substring(1, 1))
                    {
                        case "A":
                            month = "10";
                            break;
                        case "B":
                            month = "11";
                            break;
                        case "C":
                            month = "12";
                            break;
                        default:
                            month = date.Substring(1, 1);
                            break;
                    }

                    month = month.PadLeft(2, '0');

                    bool isDate = false;
                    DateTime returnDate;
                    isDate = DateTime.TryParse($"{year}-{month}-{day}", out returnDate);
                    if (isDate == false)
                    {
                        throw new Exception($"날짜 형식이 아닙니다.");
                    }
                    else
                    {
                        return returnDate.ToString("yyyy-MM-dd");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
    }

}
