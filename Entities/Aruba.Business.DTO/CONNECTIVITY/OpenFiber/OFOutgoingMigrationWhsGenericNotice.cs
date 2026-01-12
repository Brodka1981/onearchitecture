using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFOutgoingMigrationWhsGenericNotice
    {
        public string OperatorCodeRecipient { get; set; }
        public string OperatorCodeWholesale { get; set; }
        public string OrderCodeWholesale { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDate { get; set; }
        public string CorCode { get; set; }
        public string Note { get; set; }

        public string SessionCode { get; set; }
        public List<string> DirectoryNumbers { get; set; }

        public OFOutgoingMigrationWhsGenericNoticeEventType EventType { get; set; }
        public DateTime? EventDay { get; set; }
        public DateTime? EventTime { get; set; }

        public object FullNotice { get; set; }
    }

    public enum OFOutgoingMigrationWhsGenericNoticeEventType
    {
        Unknown,
        SessionCheck,
        Completion,
        CompletionKO,
        DacNotification,
        Cancellation
    }
}