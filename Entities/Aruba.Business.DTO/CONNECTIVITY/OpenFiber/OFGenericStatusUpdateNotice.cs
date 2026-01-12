using System;

namespace Aruba.Business.DTO
{
    public class OFGenericStatusUpdateNotice
    {
        public object FullNotice { get; set; }
        public bool IsMigrationNotice { get; set; }

        public string OrderCodeOLO { get; set; }
        public string OrderCodeWHS { get; set; }
        public DateTime NotificationDate { get; set; }
        public string NotificationId { get; set; }
        public OFGenericStatusUpdateNoticeStatus NewStatus { get; set; }
        public string StatusReasonCode { get; set; }
        public string StatusReasonMessage { get; set; }
        public string ServiceId { get; set; }
        public DateTime? NewActivationAppointmentDay { get; set; }
        public DateTime? NewActivationAppointmentTime { get; set; }
        public string PinCode { get; set; }
        public string Note { get; set; }
        public bool UnsuspensionFlag { get; set; }
    }

    public enum OFGenericStatusUpdateNoticeStatus
    {
        Unknown = 0,
        Acquired = 1,
        AcquisitionKO = 2,
        Accepted = 3,
        AcceptationKO = 4,
        Suspended = 5,
        Cancelled = 6,
        Deactivated = 7,
        DeactivationKO = 8,
        Modified = 9,
        ModificationKO = 10
    }
}