using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberRadiusProvisioningResult
    {
        public List<FiberRadiusProvisioningProcessingResult> Results { get; set; }
    }

    public class FiberRadiusProvisioningProcessingResult
    {
        public int ServiceId { get; set; }
        public string WorkOrderCodeOLO { get; set; }
        public int? OrderId { get; set; }
        public string OFResourceId { get; set; }
        public string OFServiceId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public bool IsProvisioned { get; set; }
        public string ProvisioningError { get; set; }
    }
}