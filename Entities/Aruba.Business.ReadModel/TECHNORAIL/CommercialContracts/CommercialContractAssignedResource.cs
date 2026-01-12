using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractAssignedResource
    {
        public int ServicesTypeID { get; set; }
        public int ServiceID { get; set; }
        public int? DetailID { get; set; }
        public string ServiceName { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string ArticleDescription { get; set; }
        public int? Quantity { get; set; }
    }
}
