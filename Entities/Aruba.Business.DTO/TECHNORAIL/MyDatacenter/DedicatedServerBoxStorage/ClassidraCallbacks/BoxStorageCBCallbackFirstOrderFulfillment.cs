using System;

namespace Aruba.Business.DTO
{
    public class BoxStorageCBCallbackFirstOrderFulfillment : BoxStorageClassidraCBOrderFulfillmentBase
    {
        public DateTime? ActivationDateUtc { get; set; }
        public DateTime? ExpirationDateUtc { get; set; }
        public string SizeCode { get; set; }
        public string SizeList { get; set; }
        public string IPAddress { get; set; }
        public string MaskSuffix { get; set; }
    }
}
