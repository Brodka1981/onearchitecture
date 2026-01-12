using System;

namespace Aruba.Business.DTO
{
    public class BoxStorageClassidraCBRenewOrderFulfillment : BoxStorageClassidraCBOrderFulfillmentBase
    {
        public DateTime? ExpirationDateUtc { get; set; }
        public DateTime? OldExpirationDateUtc { get; set; }
        public string ServiceStatus { get; set; }
    }
}
