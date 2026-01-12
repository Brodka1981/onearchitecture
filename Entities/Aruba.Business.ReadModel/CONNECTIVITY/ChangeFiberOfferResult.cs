using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ChangeFiberOfferResult
    {
        public bool IsApplicable { get; set; }
        public bool IsDiscontinued { get; set; }
        public bool IsServiceActive { get; set; }
        public bool IsStandardBillingRate { get; set; }
        public string PriceListCode { get; set; }
        public List<FiberServiceApplicableDiscount> Discounts { get; set; }
    }
}