using Aruba.Business.ReadModel.TECHNORAIL.Services;

namespace Aruba.Business.ReadModel
{
    public class SubConservationServiceAutoRenewItem<T> : BaseServiceRenewItem
    {
        public SubConservationServiceAutoRenewItem()
        {
            
        }

        public T AutomaticServiceCharge { get; set; }
        public bool ExistsUnprovisionedRenewOrder { get; set; }
        public int ExistingRenewalOrderId { get; set; }
        public bool HasOrderRenew { get; set; }
    }
}