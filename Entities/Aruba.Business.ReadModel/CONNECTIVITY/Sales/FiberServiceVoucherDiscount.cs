namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoucherDiscount
    {
        public string VoucherCode { get; set; }
        public string DiscountContext { get; set; }
        public bool IsGeneric { get; set; }
        public bool IsReferral { get; set; }
        public bool IsExpired { get; set; }
    }
}