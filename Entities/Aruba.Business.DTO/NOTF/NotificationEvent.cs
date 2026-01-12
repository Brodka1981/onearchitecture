using System;

namespace Aruba.Business.DTO
{
    public class NotificationEvent
    {
        public int NotificationEventID { get; set; }
        public int NotificationID { get; set; }
        public int? CompanyID { get; set; }
        public int UserID { get; set; }
        public DateTime NotifiedOnUtc { get; set; }
        public bool IsRead { get; set; }
        public bool IsExpired { get; set; }
        public int? OrderID { get; set; }
        public int? ServiceTypeID { get; set; }
        public int? ServiceID { get; set; }
        public string ContractCode { get; set; }
        public string UniqueContextCode { get; set; }
    }
}
