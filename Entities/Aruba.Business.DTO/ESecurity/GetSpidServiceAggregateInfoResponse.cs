using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO.ESecurity
{
   public class GetSpidServiceAggregateInfoResponse
    {
        //public GetSpidServiceDetailResult SpidDetail { get; set; }
        public List<SpidServiceData> SpidServicesData { get; set; }
        public Spid SpidServiceStatus { get; set; }
        public List<SpidPurchaseConditionsResponse> RenewConditions { get; set; }
    
        public List<string> partialExceptionsMessages { get; set; }
        public List<CustomerSubAccount> SubAccounts { get; set; }
        public GetSpidServiceAggregateInfoResponse()
        {
            partialExceptionsMessages = new List<string>();
        }
    }
}
