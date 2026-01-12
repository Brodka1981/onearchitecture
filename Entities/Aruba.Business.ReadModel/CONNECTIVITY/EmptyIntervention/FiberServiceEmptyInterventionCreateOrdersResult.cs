using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceEmptyInterventionCreateOrdersResult
    {
        public int Picked { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }
        public List<FiberServiceEmptyInterventionCreateOrderDetail> Details { get; set; }
    }

    public class FiberServiceEmptyInterventionCreateOrderDetail
    {
        public int EmptyInterventionId { get; set; }
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
        public string ProcessingFail { get; set; }
    }
}

