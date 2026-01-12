using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberUnpaidOrdersThresholdResult
    {
        public List<ProcessFiberUnpaidOrdersThresholdDetail> Results { get; set; }
    }

    public class ProcessFiberUnpaidOrdersThresholdDetail
    {
        public string Login { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}
