using System;

namespace Aruba.Business.DTO
{
    public class OFIncomingMigrationWhsEventNotice
    {
        public string OperatorCodeRecipient { get; set; }
        public string OrderCodeRecipient { get; set; }
        public string OperatorCodeWholesale { get; set; }
        public string OrderCodeWholesale { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDate { get; set; }
        public DateTime FirstContactDate { get; set; }
        public string EventType { get; set; }
        public string Note { get; set; }
    }

    public static class OFIncomingMigrationWhsEventNoticeEventType
    {
        public static readonly string[] ValidOptions = { ContactInitiation };

        public const string ContactInitiation = "0";
    }
}