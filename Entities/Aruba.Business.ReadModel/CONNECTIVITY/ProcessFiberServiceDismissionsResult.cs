using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberServiceDismissionsResult
    {
        public List<FiberServiceDismissionProcessingResult> Results { get; set; }
    }

    public class FiberServiceDismissionProcessingResult
    {
        public int ServiceId { get; set; }
        public string OFResourceId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public bool IsProvisioned { get; set; }
        public string ProvisioningError { get; set; }
        public bool IsDeactivationRequest { get; set; }
        public bool IsSuspensionRequest { get; set; }
    }
}