using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class FiberServiceSvlanProvisioningToImport
    {
        public List<FiberServiceSvlanProvisioning> Svlans { get; set; }

        public string ImportedFilename { get; set; }
    }

    public class FiberServiceSvlanProvisioning
    {
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int? Svlan { get; set; }
        public int? Uvlan { get; set; }
        public string DeliveryPop { get; set; }
        public string ProvisioningRequestCode { get; set; }
        public string ProvisioningOrderCode { get; set; }
        public string ProvisioningRequestType { get; set; }
        public string ProvisioningStatus { get; set; }
        public DateTime ProvisioningRequestedOn { get; set; }
        public DateTime? ProvisioningCompletedOn { get; set; }
    }
}