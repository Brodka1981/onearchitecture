using System;

namespace Aruba.Business.DTO
{
    public class UpdateFlexibleContractStatus
    {
        public int UserID { get; set; }
        public string Action { get; set; }
        public string Reason { get; set; }
        public bool? EffectiveFromNow { get; set; }
        public int? BillingDay { get; set; }
        public int? BillingHour { get; set; }
        public DateTime? BillingDate { get; set; }
    }
}
