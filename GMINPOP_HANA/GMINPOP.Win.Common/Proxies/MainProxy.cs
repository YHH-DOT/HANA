using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Description;
using GMINPOP.Models;

namespace GMINPOP.Win.Comm.Proxies
{
    public class MainProxy
    {
        //private const string serverUri = @"http://localhost:60084/Service/ItService.svc?wsdl";

        public static DataResult GetList(DataRequest request)
        {           
            try
            {
                //Uri uri = new Uri(@"http://localhost:60084/Service/IntegratedService.svc?wsdl");
                //ServiceEndpoint ep = new ServiceEndpoint(
                //    ContractDescription.GetContract(typeof(IIntegratedService)),
                //    new BasicHttpBinding(),
                //    new EndpointAddress(uri));

                //ChannelFactory<IIntegratedService> factory = new ChannelFactory<IIntegratedService>(ep);
                //IIntegratedService proxy = factory.CreateChannel();

                //DataResult result = proxy.Execute("GMINPOP.Data.IT", request);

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
