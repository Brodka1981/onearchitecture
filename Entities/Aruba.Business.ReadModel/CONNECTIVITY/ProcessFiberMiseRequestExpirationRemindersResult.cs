using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberMiseRequestExpirationRemindersResult
    {
        public int ToProcess { get; set; }
        public int Created { get; set; }
        public int Canceled { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<ProcessFiberMiseRequestExpirationRemindersResultDetail> Details { get; set; }
    }

    public class ProcessFiberMiseRequestExpirationRemindersResultDetail
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public string State { get; set; }
        public string ProcessingError { get; set; }
    }
}