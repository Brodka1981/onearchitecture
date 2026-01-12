using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ChangeFiberBillingRateResult
    {
        public bool IsChangeAllowed { get; set; }
        public FiberServiceBillingRate CurrentBillingRate { get; set; }
        public List<FiberServiceBillingRate> ApplicableBillingRates { get; set; }
    }
}