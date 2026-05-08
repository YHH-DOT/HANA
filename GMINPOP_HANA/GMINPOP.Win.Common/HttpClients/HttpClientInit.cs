#region Header
//---------------------------------------------------------------------------
//
// Class Name   : HttpClientInit
// Description  : HttpClient 생성하여 반환한다.
//                모듈별 HttpClient를 생성할 때 상속하여 사용한다.(중복코딩 방지)
// Create By    : 2013.12.02 Woo Jong Ho
//
//---------------------------------------------------------------------------
#endregion

using GMINPOP.Util;
using GMINPOP.Win.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace GMINPOP.Win.Comm.HttpClients
{
    public class HttpClientInit
    {
        //----------------------------------------------------------------------------
        // HttpClient 생성 및 객체 반환
        //----------------------------------------------------------------------------     
        public HttpClient Init()
        {
            try
            {
				HttpClient client = new HttpClient();
				if (GlobalVar.WebServerMode.Equals("REAL"))
					client.BaseAddress = new Uri(GlobalVar.RealServerURI);
				else if (GlobalVar.WebServerMode.Equals("DEBUG"))
					client.BaseAddress = new Uri(GlobalVar.DebugServerURI);
				else
					client.BaseAddress = new Uri(GlobalVar.TestServerURI);

                client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
                return client;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
