#region Header
//---------------------------------------------------------------------------
//
// Class Name   : ProcHttpClient
// Description  : HttpClient를 통한 웹접속 모듈
// Create By    : 2014.02.12 Kang Sang Kyk
//
//---------------------------------------------------------------------------
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net;
using System.Data;

using GMINPOP.Models;
using GMINPOP.Util.Handler;
using GMINPOP.Win.Utils;
using GMINPOP.Util;
using System.Collections;

namespace GMINPOP.Win.Comm.HttpClients
{
	public class ProcHttpClient : HttpClientInit
	{
		//웹 접근 URI
		const string webapiUri = @"api/Proc";

		//---------------------------------------------------------------------
		// 일반적인 실행 메소드
		//---------------------------------------------------------------------
		#region Execute
		public DataResult Execute(DataRequest request)
		{
			try
			{
				//-------------------------------------------------------------
				// 글로벌 변수로 선언된 값을 변경한다.
				//-------------------------------------------------------------
				if (request.IsReal.Equals("AUTO"))
					request.IsReal = GlobalVar.IsReal;

				//-------------------------------------------------------------
				// DataRequest 객체를 Json형식으로 변환하여 
				// Post방식으로 서버에 요청한다.
				//-------------------------------------------------------------
				MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();


				#region OtherValue
                // TODO : 공통 파라미터 추가

				Dictionary<string, object> OtherValue = new Dictionary<string, object>();
				OtherValue.Add("REG_DWGP_CD", GlobalVar.CorpCd);
                OtherValue.Add("REG_EMP_NO", GlobalVar.EmpNo);
                OtherValue.Add("R_CORP_CD", GlobalVar.CorpCd);
                OtherValue.Add("R_EMP_NO", GlobalVar.EmpNo);

                request.OtherValue = OtherValue;
				#endregion
				
				HttpContent content = new ObjectContent<DataRequest>(request, jsonFormatter);
				//var resp = Init().PostAsync(webapiUri, content).Result;
				var resp = Init().PostAsJsonAsync<DataRequest>(webapiUri, request).Result;
				if (resp.IsSuccessStatusCode)
				{
					var result = resp.Content.ReadAsAsync<DataResult>().Result;
					//오류내역: Unexpected end when deserializing array --> 반환되는 데이터테이블이 널인 경우 오류 발생
					//var output = JsonConvert.DeserializeObject<List<DataTable>>(result.Data);

					//서버에서 오류가 발생하여 Catch되어 반환된 경우에는 result.Data가 NULL이기 때문에 
					//Null이 아닌 경우에만 아래의 내용을 처리하도록 if문 추가함 By Woo Jong Ho 2014.03.07
					if (result.Data != null)
					{
						for (int i = 0; i < result.Data.Count; i++)
						{
							if (result.GetData(i).Columns.Count == 0 && result.GetData(i).Rows.Count == 0)
							{
								foreach (var item in result.Schema[i])
								{
									result.GetData(i).Columns.Add(item.Key, item.Value);
								}
							}

							#region DataType 보정
							Dictionary<string ,Type> schema = null;
							if (result.Schema.Count > 0 && result.Schema[i] is Dictionary<string, Type>)
							{
								schema = result.Schema[i] as Dictionary<string ,Type>;
							}

							if (schema != null)
							{
								var columns = result.GetData(i).Columns.Cast<DataColumn>().Where(col => schema.ContainsKey(col.ColumnName) && col.DataType != schema[col.ColumnName]).ToList();

								List<KeyValuePair<string, Type>> dataColumnConvertColumn = new List<KeyValuePair<string, Type>>();

								foreach (DataColumn column in columns)
								{
									dataColumnConvertColumn.Add(new KeyValuePair<string, Type>(column.ColumnName, schema[column.ColumnName]));
								}
								result.SetData(i, result.GetData(i).GetDataTableColumnConvert(dataColumnConvertColumn));
							} 
							#endregion

						}

						string[] dateColumn = { "_DTM", "_DT", "_DATE" };
						for (int i = 0; i < result.Data.Count; i++)
						{
							// Column 잡아 돌림
							// 조건1 타입이 String
							// 조건2 컬럼명의 끝문자열이 dateColumn List에 포함되는지
							var columnNames = result.GetData(i).Columns.OfType<DataColumn>()
								.Where(col => col.DataType == typeof(String))
								.Select(col => new { columnName = col.ColumnName, endName = "_" + (col.ColumnName.Split('_').Length > 1 ? col.ColumnName.Split('_')[col.ColumnName.Split('_').Length - 1] : col.ColumnName) })
								.Where(column => dateColumn.Contains(column.endName));


							foreach (var column in columnNames)
							{
								// Row 잡아 돌림
								// 조건3 모든 데이터가 공백 또는 DBNull 인지
								if (result.GetData(i).AsEnumerable().Where(row => row[column.columnName] == DBNull.Value || string.IsNullOrEmpty(row[column.columnName].ToString())).Count() == result.GetData(i).Rows.Count)
								{
									// 그렇다라면 타입 바꿈
									List<KeyValuePair<string, Type>> dataColumnConvertColumn = new List<KeyValuePair<string, Type>>();
									dataColumnConvertColumn.Add(new KeyValuePair<string, Type>(column.columnName, typeof(DateTime)));
									result.SetData(i, result.GetData(i).GetDataTableColumnConvert(dataColumnConvertColumn));
								}
							}

						}
					}
					return result;
				}
				else
				{
					throw new Exception(resp.StatusCode.ToString() + Environment.NewLine +
										resp.RequestMessage.ToString() + Environment.NewLine +
										resp.ReasonPhrase.ToArray());
				}
			}
			catch (TaskCanceledException)
			{
				throw new Exception("RequestTimeOut");
			}
			catch (WebException we)
			{
				throw new Exception(we.Message);
			}
			catch (Exception ex)
			{
				throw new Exception((new ErrorHandler()).GetMessage(ex));
			}
		}
		#endregion
	}
}
