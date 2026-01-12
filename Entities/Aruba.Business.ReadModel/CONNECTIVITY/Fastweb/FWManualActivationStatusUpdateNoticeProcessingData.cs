using System;

namespace Aruba.Business.ReadModel
{
    public class FWManualActivationStatusUpdateNoticeProcessingData
    {
        public DateTime? ActivationAppointmentDay { get; set; }
        public DateTime? ActivationAppointmentTime { get; set; }
        public bool IsResume { get; set; }
        public int OrderId { get; set; }
        public string ServiceId { get; set; }
        public OFGenericStatusUpdateNoticeStatus Status { get; set; }
        public string StatusReasonCode { get; set; }
        public string StatusReasonMessage { get; set; }
        public string WorkOrderCode { get; set; }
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