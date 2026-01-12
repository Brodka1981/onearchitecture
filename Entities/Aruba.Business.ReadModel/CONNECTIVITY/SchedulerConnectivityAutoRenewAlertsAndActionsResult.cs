using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.ReadModel
{
    public class SchedulerConnectivityAutoRenewAlertsAndActionsResult
    {
        public int NumServicesToAutorenewFound { get; set; }
        public int NumServicesManagedFound {
            get { return Details != null ? Details.Where(d => string.IsNullOrWhiteSpace(d.Errors)).Count() : 0; }
        }
        public int NumErrors
        {
            get { return Details != null ? Details.Where(d => !string.IsNullOrWhiteSpace(d.Errors)).Count() : 0; }
        }
        public List<SchedulerConnectivityAutoRenewAlertsAndActionsDetail> Details { get; set; }
        public bool IsProcessingWindow { get; set; }
    }

    public class SchedulerConnectivityAutoRenewAlertsAndActionsDetail
    {
        public int ServiceId { get; set; }
        public DateTime ExpireDate { get; set; }
        public string NotificationCodeSent { get; set; }
        public string ActionExecuted { get; set; }
        public string Errors { get; set; }
    }
}
