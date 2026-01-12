using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceApplicableDiscount
    {
        public string DiscountCode { get; set; }
        public int? ApplyDuration { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsPromo { get; set; }
        public string PromoName { get; set; }
    }
}