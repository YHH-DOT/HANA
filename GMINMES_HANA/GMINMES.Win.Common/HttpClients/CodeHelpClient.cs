#region Header
//---------------------------------------------------------------------------
//
// Class Name   : CodeHelpClient
// Description  : 코드헬프에 대한 HttpClient
// Create By    : 2013.12.02 강상규
//
//---------------------------------------------------------------------------
#endregion

using GMINMES.Models;
using GMINMES.Util.Handler;
using GMINMES.Win.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;

namespace GMINMES.Win.Comm.HttpClients
{
    public class CodeHelpClient : HttpClientInit
    {
        //웹 접근 URI
        const string webapiUri = @"api/CodeHelp";

        //----------------------------------------------------------------------------
        // HttpClient 생성 및 객체 반환
        //---------------------------------------------------------------------------- 
        #region ServerRequest
        public DataResult GetData(string sqlId, DataParam param, List<object> paramList)
        {
            if (param == null)
                param = new DataParam();
            param.Add("R_CORP_CD", GlobalVar.CorpCd);

            #region OtherValue
            // TODO : 공통 파라미터 추가
            // 2018-02-23 강상규 추가
            Dictionary<string, object> OtherValue = new Dictionary<string, object>();
            OtherValue.Add("R_CORP_CD", GlobalVar.CorpCd);
            OtherValue.Add("R_EMP_NO", GlobalVar.EmpNo);
            #endregion

            try
            {
                //----------------------------------------------------------------------------
                // 서버요청 파라미터 클래스를 생성한다.
                //----------------------------------------------------------------------------                
                DataRequest request = new DataRequest()
                {
                    ServiceId = "CodeHelpBDL",
                    ProcId = "GetCodeHelpList",
                    SqlId = sqlId,
                    IsReal = GlobalVar.IsReal,
                    Param = param,
                    ParamList = paramList,
                    OtherValue = OtherValue
                };

                //----------------------------------------------------------------------------
                // DataRequest 객체를 Json형식으로 변환하여 Post방식으로 서버에 요청한다.
                //----------------------------------------------------------------------------
                MediaTypeFormatter jsonFormatter = new JsonMediaTypeFormatter();
                HttpContent content = new ObjectContent<DataRequest>(request, jsonFormatter);
                var resp = Init().PostAsync(webapiUri, content).Result;
                if (resp.IsSuccessStatusCode)
                {
                    return resp.Content.ReadAsAsync<DataResult>().Result;
                }
                else
                {
                    throw new Exception(resp.StatusCode.ToString() + Environment.NewLine +
                                        resp.RequestMessage.ToString() + Environment.NewLine +
                                        resp.ReasonPhrase.ToArray());
                }
            }
            catch (Exception ex)
            {
                throw new Exception((new ErrorHandler()).GetMessage(ex));
            }
        }
        #endregion
    }
}
