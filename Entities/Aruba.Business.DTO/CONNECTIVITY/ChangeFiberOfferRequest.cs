using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ChangeFiberOfferRequest
    {
        public int ServiceId { get; set; }
        public bool IsSimulated { get; set; }
        public string PriceListCode { get; set; }
        public List<string> DiscountCodes { get; set; }
        public string Operator { get; set; }
        public string Note { get; set; }
    }
}