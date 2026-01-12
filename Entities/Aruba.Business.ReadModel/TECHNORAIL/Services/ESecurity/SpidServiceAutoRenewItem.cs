using Aruba.Business.ReadModel.TECHNORAIL.Services;

namespace Aruba.Business.ReadModel
{
    public class SpidServiceAutoRenewItem<T>: BaseServiceRenewItem
    {
        public SpidServiceAutoRenewItem()
        { }

        public int ArticleID { get; set; }
        public T AutomaticServiceCharge { get; set; }
        public bool ExistsUnprovisionedRenewOrder { get; set; }
        public int ExistingRenewalOrderId { get; set; }
        public bool HasOrderRenew { get; set; }
        public bool HasPendingOrderToProcess { get; set; }
        public bool CanRenew { get; set; }
        public bool IsIdentity { get; set; }
        public string CanRenewLockingMessage { get; set; }
        public int? ParentServiceId { get; set; }

        public int ServiceStatusId { get; set; }

        public string OTPTypeCode { get; set; }
    }
}
