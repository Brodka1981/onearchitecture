using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SchedulerMyDatacenterAutoRenewResult
    {
        public int MyDCServicesFound { get; set; }
        public int MyDCModuleRenewed { get; set; }
        public int MyDCModulesError { get; set; }
        public List<SchedulerMyDatacenterAutoRenewResultDetail> Details { get; set; }
        public List<SchedulerMyDatacenterNextAutorenewReminderNotified> NextAutorenewReminderNotified { get; set; }
    }

    public class SchedulerMyDatacenterAutoRenewResultDetail
    {
        public bool IsSuccess { get; set; }
        public Enums.MyDatacenterModuleType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public int FrequencyRenew { get; set; }
        public int? RetryOfOrderId { get; set; }
        public int? OrderId { get; set; }
        public string ErrorMessage { get; set; }
        public bool OrderJustPaid { get; set; }
    }

    public class SchedulerMyDatacenterNextAutorenewReminderNotified
    {
        public Enums.MyDatacenterModuleType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public string ErrorMessage { get; set; }
    }
}
