namespace Aruba.Business.ReadModel
{
    public class CommercialContractExpiredResourceServiceItem
    {
        public int ServiceItemId { get; set; }
        public string Description { get; set; }
        public int? Quantity { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public bool IsResourceExpired { get; set; }
    }
}