using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessConnectivityOrdersProvisioningResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int ProcessedWithErrors { get; set; }
        public int Skipped { get; set; }
        public int Failed { get; set; }
        public List<ConnectivityOrderProvisioningProcessingResult> Details { get; set; }
    }

    public class ConnectivityOrderProvisioningProcessingResult
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public string ProvisioningType { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public bool IsProvisioned { get; set; }
        public string ProvisioningError { get; set; }
    }
}