using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContractServiceForEmail
    {
        public int ServiceId { get; set; }

        public string ServiceName { get; set; }

        
        public IEnumerable<CustomerCommercialContractServiceForEmailDescription> Descriptions { get; set; }
    }
}
