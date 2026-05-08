using GMINMES.Models;
using GMINMES.Util.Handler;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml;
using System.Xml.Serialization;

namespace GMINMES.Util
{
    public static class FuncLib
    {
        #region Member
        /// <summary>
        /// 메일서버 Host
        /// </summary>
        public static string smtpHost;
        /// <summary>
        /// 메일서버 인증 아이디(필요시)
        /// </summary>
        public static string smtpUserName;
        /// <summary>
        /// 메일서버 인증 비밀번호(필요시)
        /// </summary>
        public static string smtpPassword;
        #endregion

        static FuncLib()
        {

        }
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
            if(dt.Rows.Count != 1)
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

        public static DataTable AcceptChangesEx(this DataTable dt)
        {
            dt.AcceptChanges();
            return dt;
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
                    DataRow newRow = dtNew.NewRow();

                    foreach (DataColumn col in dtNew.Columns)
                    {
                        if (col.DataType == typeof(DateTime) && row[col.ColumnName].GetNullToEmpty() == "")
                        {
                            newRow[col.ColumnName] = DBNull.Value;
                        }
                        else
                        {
                            newRow[col.ColumnName] = row[col.ColumnName];
                        }
                    }

                    dtNew.Rows.Add(newRow);
                }
                //foreach (DataRow row in dt.Rows)
                //{
                //	dtNew.ImportRow(row);
                //}

                return dtNew;
            }
            catch (Exception ex)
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

        public static DataTable SetEmptyRowAdd(this DataTable dt, string codeField = "ID", string nameField = "NM", string codeEmptyValue = "", string nameEmptyValue = "선택")
        {
            if (dt.Columns.Contains(codeField) && dt.Columns.Contains(nameField))
            {
                DataRow newRow = dt.NewRow();
                newRow[codeField] = codeEmptyValue;
                newRow[nameField] = nameEmptyValue;
                dt.Rows.InsertAt(newRow, 0);

            }

            return dt;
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
                    row.ItemArray.Where(cellValue => cellValue.GetType() == typeof(DateTime)).ToList().ForEach(delegate (object obj) { obj = DateTime.Parse(obj.ToString()).ToShortDateString(); });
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

        public static byte[] GetNullToArray(this object obj)
        {
            if (obj == null || obj == DBNull.Value)
            {
                return null;
            }

            BinaryFormatter bf = new BinaryFormatter();
            using (MemoryStream ms = new MemoryStream())
            {
                bf.Serialize(ms, obj);
                return ms.ToArray();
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
            DataTable dt = new DataTable();
            foreach (KeyValuePair<string, object> kv in input)
            {
                if (kv.Value == null || kv.Value == DBNull.Value)
                {
                    dt.Columns.Add(kv.Key, typeof(object));
                }
                else
                {
                    dt.Columns.Add(kv.Key, kv.Value.GetType());
                }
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

        /// <summary>
        /// 유효성 검사를 합니다.
        /// <para>이메일</para>
        /// </summary>
        /// <param name="emailAddress">이메일 주소</param>
        /// <returns>유효성 여부</returns>
        public static bool IsValidEmail(this string emailAddress)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(emailAddress, @"^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");
        }

        /// <summary>
        /// 메일을 발송합니다. (유효하지 않은 email 주소 입력시 오류 발생함)
        /// </summary>
        /// <param name="smtpServer">메일서버</param>
        /// <param name="from">보내는사람</param>
        /// <param name="to">받는사람</param>
        /// <param name="cc">참조, 없는경우 null</param>
        /// <param name="bcc">숨은참조, 없는경우 null</param>
        /// <param name="subject">제목</param>
        /// <param name="body">본문</param>
        /// <param name="isHTMLBody">BODY 포맷이 HTML 여부</param>
        public static bool SendMail(string smtpServer, string from, string[] to, string[] cc, string[] bcc, string subject, string body, string[] files, bool isHTMLBody = true)
        {
            bool success = true;
            try
            {
                if (smtpServer == null || smtpServer.Length == 0)
                {
                    if (!string.IsNullOrEmpty(smtpHost))
                    {
                        smtpServer = smtpHost;
                    }
                }

                if (!string.IsNullOrEmpty(smtpServer))
                {
                    using (MailMessage oMailMsg = new MailMessage())
                    {
                        oMailMsg.From = new MailAddress(from);

                        for (int i = 0; i < to.Length; i++)
                        {
                            oMailMsg.To.Add(to[i]);
                        }

                        if (cc != null)
                        {
                            for (int i = 0; i < cc.Length; i++)
                            {
                                oMailMsg.CC.Add(cc[i]);
                            }
                        }
                        if (bcc != null)
                        {
                            for (int i = 0; i < bcc.Length; i++)
                            {
                                oMailMsg.Bcc.Add(bcc[i]);
                            }
                        }

                        oMailMsg.Subject = subject;
                        oMailMsg.Body = body;
                        oMailMsg.BodyEncoding = System.Text.Encoding.UTF8;
                        oMailMsg.IsBodyHtml = isHTMLBody;

                        SmtpClient oSmtpClient = new SmtpClient(smtpServer);
                        oSmtpClient.UseDefaultCredentials = true;

                        if (!string.IsNullOrEmpty(smtpUserName) && !string.IsNullOrEmpty(smtpPassword))
                        {
                            oSmtpClient.UseDefaultCredentials = false;
                            oSmtpClient.Credentials = new System.Net.NetworkCredential(smtpUserName, smtpPassword);
                        }

                        foreach (string filePath in files)
                        {
                            System.Net.Mime.ContentType contentType = new System.Net.Mime.ContentType();
                            contentType.MediaType = System.Net.Mime.MediaTypeNames.Application.Octet;
                            contentType.Name = Path.GetFileName(filePath);
                            oMailMsg.Attachments.Add(new Attachment(filePath, contentType));
                        }

                        oSmtpClient.Send(oMailMsg);

                        success &= true;
                    }
                }
            }
            catch (Exception e)
            {
                success &= false;
            }

            return success;

        }

        public static string ChangeStringCash(this int cash, string prefix = "", string splitString = "", bool isRemoveEmpty = true)
        {
            string result = prefix;
            bool minus = false;

            if (cash == 0)
            {
                result = "0원";
            }
            else
            {
                string[] type1 = { "", "일", "이", "삼", "사", "오", "육", "칠", "팔", "구" };
                string[] type2 = { "", "십", "백", "천"};
                string[] type3 = { "원", "만" , "억", "조", "경", "해" };

                //금액을 string으로 변환
                string cashStr = string.Empty;

                if (cash < 0)
                {
                    minus = true;
                    cashStr = cash.ToString().Replace("-", "");
                }
                else
                {
                    minus = false;
                    cashStr = cash.ToString();
                }
                int len;
                while ((len = cashStr.Length) > 0)
                {
                    byte num = byte.Parse(cashStr[0].ToString());

                    if (num != 0)
                        result += type1[num] + type2[(len - 1) % 4] + " ";

                    if (type3[len / 4].GetNullToEmpty() == "원" && cashStr.Length == 1)
                    {
                        break;
                    }

                    if (len % 4 == 1)
                    {//단위가 바뀌는 값들 (21(해), 17(경), 13(조), 9(억), 5(만), 1(원))
                        result = result.Substring(0, result.Length - 1);
                        result += type3[len / 4] + splitString;
                    }



                    cashStr = cashStr.Substring(1);
                }
            }


            if (isRemoveEmpty)
            {
                result = result.Replace(" ", "");
            }

            if (minus)
            {
                result = "- " + result;
            }

            return result;
        }

        /// <summary>
        /// 테이블을 리스트로 변환
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static List<T> ConvertToList<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }

        public static T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach(DataColumn column in dr.Table.Columns)
            {
                foreach(PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, dr[column.ColumnName], null);
                    else
                        continue;
                }
            }
            return obj;
        }
    }

}
