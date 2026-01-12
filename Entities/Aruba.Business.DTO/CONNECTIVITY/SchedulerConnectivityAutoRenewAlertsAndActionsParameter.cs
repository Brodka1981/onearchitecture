using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SchedulerConnectivityAutoRenewAlertsAndActionsParameter
    {
        public List<SchedulerConnectivityAutoRenewAlertsAndActionsDetail> Details { get; set; }
    }

    public class SchedulerConnectivityAutoRenewAlertsAndActionsDetail
    {
        public int DaysFromExpire { get; set; }
        public string CustomerNotificationCode { get; set; }
        public string ActionCode { get; set; }
    }
}