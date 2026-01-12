using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberProvisioningFinalizationsResult
    {
        public int ToProcess { get; set; }
        public int Completed { get; set; }
        public int Waiting { get; set; }
        public int Failed { get; set; }
        public List<FiberProvisioningFinalizationProcessingResult> Details { get; set; }
    }

    public class FiberProvisioningFinalizationProcessingResult
    {
        public int ServiceId { get; set; }
        public string WorkOrderCodeOLO { get; set; }
        public int? OrderId { get; set; }
        public string OFResourceId { get; set; }
        public string State { get; set; }
        public string Details { get; set; }
    }
}