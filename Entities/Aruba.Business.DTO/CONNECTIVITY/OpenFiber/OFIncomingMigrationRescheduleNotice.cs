using System;

namespace Aruba.Business.DTO
{
    public class OFIncomingMigrationRescheduleNotice
    {
        public string OperatorCodeRecipient { get; set; }
        public string OrderCodeRecipient { get; set; }
        public string OperatorCodeWholesale { get; set; }
        public string OrderCodeWholesale { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDate { get; set; }
        public DateTime NewActivationAppointmentDay { get; set; }
        public DateTime? NewActivationAppointmentTime { get; set; }
        public string RescheduleReasonCode { get; set; }
        public string RescheduleReasonMessage { get; set; }
        public string Note { get; set; }
        public OFIncomingMigrationRescheduleNoticeFtthService FtthService { get; set; }
        public OFIncomingMigrationRescheduleNoticeOptionalServices OptionalServices { get; set; }
    }

    public class OFIncomingMigrationRescheduleNoticeFtthService
    {
    }

    public class OFIncomingMigrationRescheduleNoticeOptionalServices
    {
    }
}