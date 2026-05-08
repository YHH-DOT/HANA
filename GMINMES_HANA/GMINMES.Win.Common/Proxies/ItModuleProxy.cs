using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Description;
using GMINMES.Models;
using GMINMES.Util;

namespace GMINMES.Win.Comm.Proxies
{
    public class ItModuleProxy
    {
        //private const string serverUri = @"http://localhost:60084/Service/ItService.svc?wsdl";

        public static DataResult GetList(DataRequest request)
        {           
            try
            {
                ////글로벌 변수로 선언된 값을 변경한다.
                //if (request.IsReal.Equals("AUTO"))
                //    request.IsReal = GlobalVar.IsReal;

                //Uri uri = new Uri(@"http://localhost:60084/Service/ItService.svc?wsdl");
                //ServiceEndpoint ep = new ServiceEndpoint(
                //    ContractDescription.GetContract(typeof(IItService)),
                //    new BasicHttpBinding(),
                //    new EndpointAddress(uri));

                //ChannelFactory<IItService> factory = new ChannelFactory<IItService>(ep);
                //IItService proxy = factory.CreateChannel();

                //DataResult result = proxy.Execute(request);

                //(proxy as IDisposable).Dispose();

                //return result;
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
