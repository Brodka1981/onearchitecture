using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceAppliedDiscount
    {
        public int AppliedDiscountId { get; set; }
        public string DiscountCode { get; set; }
        public string PromoName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsCurrent { get; set; }
        public bool IsPromo { get; set; }
        public bool IsVoucher { get; set; }
        public int? ApplyDuration { get; set; }
        public int? AppliedDuration { get; set; }
    }
}