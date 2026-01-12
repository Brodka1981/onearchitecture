using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationEvent
    {
        public long NotificationEventID { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public int Priority { get; set; }
        public int? QueueID { get; set; }
        public int MaxRetries { get; set; }
        public int? CompanyID { get; set; }
        public int? CustomerID { get; set; }
        public string OrderID { get; set; }
        public int? ServiceID { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }
        public string CustomInfo { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public string LanguageIsoCode { get; set; }
    }

    public class NotificationEventWithParameters : NotificationEvent
    {
        public List<NotificationEventParameter> Parameters { get; set; }
    }
}
