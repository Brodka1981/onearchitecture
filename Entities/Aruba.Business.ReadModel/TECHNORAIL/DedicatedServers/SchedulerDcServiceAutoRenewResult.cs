using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class SchedulerDcServiceAutoRenewResult
    {
        public int DcServicesFound { get; set; }
        public int DcServicesRenewed { get; set; }
        public int DcServicesError { get; set; }
        public List<SchedulerDcServiceAutoRenewResultDetail> Details { get; set; }
        public List<SchedulerDcServiceNextAutorenewReminderNotified> NextAutorenewReminderNotified { get; set; }
    }


    public class SchedulerDcServiceAutoRenewResultDetail
    {
        public bool IsSuccess { get; set; }
        public DcServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public int FrequencyRenew { get; set; }
        public int? RetryOfOrderId { get; set; }
        public int? OrderId { get; set; }
        public string ErrorMessage { get; set; }
        public bool OrderJustPaid { get; set; }
    }

    public class SchedulerDcServiceNextAutorenewReminderNotified
    {        
        public DcServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }        
        public string ErrorMessage { get; set; }        
    }
}
