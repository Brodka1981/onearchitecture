using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ServerBaseInfo
    {
        public int LinkID { get; set; }
        public string Name { get; set; }
        public string CustomName { get; set; }        
        public string Label { get; set; }
        public string IPAddress { get; set; }
        public DateTime? ActivatedOnUTC { get; set; }
        public DateTime? ExpiringOnUTC { get; set; }
        public int StatusTypeID { get; set; }
        public int ServiceTypeID { get; set; }
        public int? GroupID { get; set; }
        public bool HasUnpaidOrder { get; set; }
        public bool HasProcessingSddPaymentOrder { get; set; }
        public int? OwnerIDAnagrafica { get; set; }
        public DateTime? DateFirstOrder { get; set; }
        public string PriceListCode { get; set; }
        public bool RenewAsIs { get; set; }
        public int? CommercialContractID { get; set; }
        public string ContractCode { get; set; }
        public bool IsDummyContract { get; set; }
        public int? IdLogin { get; set; }
        public bool EnableAutoRenew { get; set; }
        public int? AutoRenewFrequencyDuration { get; set; }
        public int? DeviceID { get; set; }
        public int? DeviceType { get; set; }
        public DateTime? NextRenewDate { get; set; }
        public decimal? LastOrderPrice { get; set; }
        public int? LastOrderDuration { get; set; }
        public bool IsActive1MonthOffer { get; set; }
        public int? MaxOrderId { get; set; }
        public DateTime? DateOffLine { get; set; }
        public string ServerPosition { get; set; }
        public decimal? MonthlyUnitPrice { get; set; }
        
    }
}