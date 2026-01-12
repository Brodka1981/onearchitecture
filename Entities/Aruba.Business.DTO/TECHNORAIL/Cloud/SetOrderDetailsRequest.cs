using System;

namespace Aruba.Business.DTO
{
    public class SetOrderDetailsRequest
    {
        public int UserID { get; set; }
        public DateTime BeginPeriod { get; set; }
        public DateTime EndPeriod { get; set; }
        public int OrderID { get; set; }
        public decimal? ExpectedAmount { get; set; }
        public string ContractCode { get; set; }
        public string BillingNotes { get; set; }
    }
}
