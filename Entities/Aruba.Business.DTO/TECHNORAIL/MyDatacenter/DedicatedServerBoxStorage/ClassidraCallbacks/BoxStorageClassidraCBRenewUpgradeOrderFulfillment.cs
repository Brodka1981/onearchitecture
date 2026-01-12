using System;

namespace Aruba.Business.DTO
{
    public class BoxStorageClassidraCBRenewUpgradeOrderFulfillment : BoxStorageClassidraCBOrderFulfillmentBase
    {
        public DateTime? ExpirationDateUtc { get; set; }
        public string ServiceStatus { get; set; }
        public string SizeCode { get; set; }
        public string SizeList { get; set; }
    }
}
