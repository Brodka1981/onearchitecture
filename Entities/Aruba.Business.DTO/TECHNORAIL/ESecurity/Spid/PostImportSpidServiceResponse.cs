using Aruba.Business.ReadModel;

namespace Aruba.Business.DTO
{
    public class PostImportSpidServiceResponse
    {
        public string ComposedKey { get; set; }

        public int CustomerID { get; set; }

        public string OrderID { get; set; }

        public bool OnImportRetrying { get; set; }

        public CustomerResult CustomerData { get; set; }

        public bool NewCustomerCreated { get; set; }

        public bool UpdateServices { get; set; }

        public bool IsImportOrderRenew { get; set; }
    }
}
