using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ConversionSpidServiceResponse
    {
        public string ComposedKey { get; set; }

        public string CustomerID { get; set; }

        public string OrderID { get; set; }

        public bool IsRetry { get; set; }

        public bool NewCustomerCreated { get; set; }

        public bool UpdateServices { get; set; }

        public List<ReadModel.DeleteSpidService> ServiceDeleted { get; set; }
    }
}
