using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceSvlanProvisioningResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceSvlanProvisioning> Svlans { get; set; }

        public string LastImportedFilename { get; set; }
        public DateTime? LastUpdateDateOnUtc { get; set; }
    }

    public class FiberServiceSvlanProvisioning
    {
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int? Svlan { get; set; }
        public string DeliveryPop { get; set; }
        public string ProvisioningRequestCode { get; set; }
        public string ProvisioningOrderCode { get; set; }
        public string ProvisioningRequestType { get; set; }
        public string ProvisioningStatus { get; set; }
        public DateTime ProvisioningRequestedOn { get; set; }
        public DateTime? ProvisioningCompletedOn { get; set; }
    }
}