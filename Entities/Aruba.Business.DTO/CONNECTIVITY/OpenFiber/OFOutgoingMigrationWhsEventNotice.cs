using System;

namespace Aruba.Business.DTO
{
    public class OFOutgoingMigrationWhsEventNotice
    {
        public string OperatorCodeRecipient { get; set; }
        public string OperatorCodeWholesale { get; set; }
        public string OrderCodeWholesale { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDate { get; set; }
        public string CorCode { get; set; }
        public string EventType { get; set; }
        public DateTime? EventDay { get; set; }
        public DateTime? EventTime { get; set; }
        public string Note { get; set; }
    }

    public static class OFOutgoingMigrationWhsEventNoticeEventType
    {
        public static readonly string[] ValidOptions = { Completion, CompletionKO, DacNotification, Cancellation };

        public const string Completion = "0";
        public const string CompletionKO = "1";
        public const string DacNotification = "2";
        public const string Cancellation = "3";
    }
}