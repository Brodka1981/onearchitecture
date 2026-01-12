using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFIncomingMigrationStatusUpdateNotice
    {
        public string OperatorCodeRecipient { get; set; }
        public string OrderCodeRecipient { get; set; }
        public string OperatorCodeWholesale { get; set; }
        public string OrderCodeWholesale { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDate { get; set; }
        public string NewStatus { get; set; }
        public string StatusReasonCode { get; set; }
        public string StatusReasonMessage { get; set; }
        public DateTime? NewActivationAppointmentDay { get; set; }
        public DateTime? NewActivationAppointmentTime { get; set; }
        public string BuildingId { get; set; }
        public string UnsuspensionFlag { get; set; }
        public string Note { get; set; }

        public OFIncomingMigrationStatusUpdateNoticeFtthService FtthService { get; set; }
        public OFIncomingMigrationStatusUpdateNoticeOptionalServices OptionalServices { get; set; }
    }

    public class OFIncomingMigrationStatusUpdateNoticeFtthService
    {
        public string GponAttestation { get; set; }
        public string ServiceId { get; set; }
        public string PinCode { get; set; }
        public List<OFIncomingMigrationStatusUpdateNoticeVlanInfo> Vlans { get; set; }
    }

    public class OFIncomingMigrationStatusUpdateNoticeVlanInfo
    {
        public string UserVlanId { get; set; }
        public string ServiceVlanId { get; set; }
        public string CustomerVlanId { get; set; }
    }

    public class OFIncomingMigrationStatusUpdateNoticeOptionalServices
    {
    }

    public static class OFIncomingMigrationStatusUpdateNoticeStatus
    {
        public static readonly string[] ValidOptions = { Acquired, AcquisitionKO, Accepted, AcceptationKO, Suspended, Cancelled };

        public const string Acquired = "0";
        public const string AcquisitionKO = "1";
        public const string Accepted = "2";
        public const string AcceptationKO = "3";
        public const string Suspended = "4";
        public const string Cancelled = "5";
    }

    public static class OFIncomingMigrationStatusUpdateNoticeUnsuspensionFlag
    {
        public static readonly string[] ValidOptions = { True, False };

        public const string True = "SI";
        public const string False = "NO";
    }
}