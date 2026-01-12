using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberFirstOrderPaymentRemindersResult
    {
        public int ToProcess { get; set; }
        public int Sent { get; set; }
        public int Skipped { get; set; }
        public int Failed { get; set; }
        public List<ProcessFiberFirstOrderPaymentRemindersResultDetail> Details { get; set; }
    }

    public class ProcessFiberFirstOrderPaymentRemindersResultDetail
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}