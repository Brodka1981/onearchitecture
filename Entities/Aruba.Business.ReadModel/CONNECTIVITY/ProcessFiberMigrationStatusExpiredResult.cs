using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberMigrationStatusExpiredResult
    {
        public int ToProcess { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<ProcessFiberMigrationStatusExpiredProcessingResult> Details { get; set; }
    }

    public class ProcessFiberMigrationStatusExpiredProcessingResult
    {
        public int ServiceId { get; set; }
        public string State { get; set; }
        public string ProcessingError { get; set; }
        public int OrderId { get; set; }
        public int WorkOrderId { get; set; }

    }
}

