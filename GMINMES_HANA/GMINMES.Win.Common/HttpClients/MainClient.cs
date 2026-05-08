#region DocumentInfomation
/*
 * File			: MainClient
 * Created		: 2018.12.24
 * Last Updated : 2018.12.24
 * Author		: Yoo byoungnam
 * Description  : Main정보에 대한 HttpClient
 * Version		: 1.1.0.1
 
 * Environment  : MS Visual Studio 2017
 * Revisions    :
 * ----------------------------------------------------------------------
 * Updated by     Date     Release     Description
 * ----------------------------------------------------------------------
 */
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading.Tasks;
using System.Net;
using GMINMES.Models;
using GMINMES.Util.Handler;
using GMINMES.Win.Utils;

namespace GMINMES.Win.Comm.HttpClients
{
    public class MainClient : HttpClientInit
    {
        //웹 접근 URI
        const string webapiUri = @"api/IT";

        public DataResult GetNavMenus(DataRequest request)
        {
            try
            {
                //----------------------------------------------------------------------------
                // 글로벌 변수로 선언된 값을 변경한다.
                //----------------------------------------------------------------------------                
                if (request.IsReal.Equals("AUTO"))
                    request.IsReal = GlobalVar.IsReal;

                MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
                HttpContent content = new ObjectContent<DataRequest>(request, jsonFormatter);
                var resp = Init().PostAsync("api/Main", content).Result;
                if (resp.IsSuccessStatusCode)
                {
                    var data = resp.Content.ReadAsAsync<DataResult>().Result;
                    return data;
                }
                else
                {
                    throw new Exception(resp.StatusCode.ToString() + Environment.NewLine +
                                        resp.RequestMessage.ToString() + Environment.NewLine +
                                        resp.ReasonPhrase.ToArray());
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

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
                HttpContent content = new ObjectContent<DataRequest>(request, jsonFormatter);
                //var resp = Init().PostAsync(webapiUri, content).Result;
                var resp = Init().PostAsJsonAsync<DataRequest>(webapiUri, request).Result;
                if (resp.IsSuccessStatusCode)
                {

                    var result = resp.Content.ReadAsAsync<DataResult>().Result;
                    //오류내역: Unexpected end when deserializing array --> 반환되는 데이터테이블이 널인 경우 오류 발생
                    //var output = JsonConvert.DeserializeObject<List<DataTable>>(result.Data);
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
