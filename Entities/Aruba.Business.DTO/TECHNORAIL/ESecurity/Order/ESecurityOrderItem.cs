using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.DTO
{
    public class ESecurityOrderItem
    {
        public bool IsRoot { get; set; }
        public string ProductCode { get; set; }        
        public int Quantity { get; set; }
        public int Duration { get; set; }
        public PricingType? PricingType { get; set; }
        public int? Renew_ServiceID { get; set; }
        public int? Renew_ExpMonths { get; set; }
    }
}
