using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class SchedulerConnectivityAutoRenewResult
    {
        public int ToProcess { get; set; }
        public int Idle { get; set; }
        public int Enqueued { get; set; }
        public int Failed { get; set; }
        public List<SchedulerConnectivityAutoRenewResultDetail> Details { get; set; }
    }

    public class SchedulerConnectivityAutoRenewResultDetail
    {
        public int JobId { get; set; }
        public string State { get; set; }
        public string Details { get; set; }
    }
}
