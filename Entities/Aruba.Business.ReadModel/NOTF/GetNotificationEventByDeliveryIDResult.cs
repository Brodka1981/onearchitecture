using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetNotificationEventByDeliveryIDResult
    {
        public int NotificationEventID { get; set; }
        public int NotificationID { get; set; }
        public int? CompanyID { get; set; }
        public int CustomerID { get; set; }
        public DateTime NotifiedOnUtc { get; set; }
        public bool IsRead { get; set; }
        public bool IsExpired { get; set; }
        public int? OrderID { get; set; }
        public int? ServiceTypeID { get; set; }
        public string ServiceTypeName { get; set; }
        public int? ServiceID { get; set; }
        public List<SearchNotificationEventParameter> Parameters { get; set; }

        //From Notifications Table
        public string Description { get; set; }
        public int NotificationTypeID { get; set; }
        public int? ProductFamilyID { get; set; }
        public int? ProductID { get; set; }

        public Nullable<bool> IsCopy { get; set; }
        public string Recipient { get; set; }
        public string Sender { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int StatusID { get; set; }
        public System.Guid DeliveryID { get; set; }
        public string OrderCode { get; set; }
    }
}
