using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerCommercialContractService
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public CommercialContractServiceType ServiceType { get; set; }
        public Enums.CommercialContractServiceStatus ServiceStatus { get; set; }
        public bool IsOwner { get; set; }
        public bool HasEvadedOrder { get; set; }
        public int? ServiceIdPosizioneSAP { get; set; }
        public decimal? PriceOneTime { get; set; }
        public decimal? PriceMonthly { get; set; }
        public IEnumerable<CustomerCommercialContractServiceDescription> Descriptions { get; set; }
    }

    public class CustomerCommercialContractServiceDescription
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal? PriceOneTime { get; set; }
        public decimal? PriceMonthly { get; set; }
        public int? Quantity { get; set; }
    }
}