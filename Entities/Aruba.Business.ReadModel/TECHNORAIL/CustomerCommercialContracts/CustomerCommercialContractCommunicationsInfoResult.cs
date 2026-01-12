using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContractCommunicationsInfoResult
    {
        public int? CurrentPage { get; set; }

        public int TotalRecord { get; set; }

        public List<CustomerCommercialContractCommunicationInfo> CommercialContractCommunications { get; set; }
    }
}
