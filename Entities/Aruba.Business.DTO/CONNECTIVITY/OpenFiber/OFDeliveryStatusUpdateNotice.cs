using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFDeliveryStatusUpdateNotice
    {
        public string OperatorCode { get; set; }
        public string OrderCodeOLO { get; set; }
        public string OrderCodeOF { get; set; }
        public DateTime NotificationDate { get; set; }
        public string NotificationId { get; set; }
        public string NewStatus { get; set; }
        public string StatusReasonCode { get; set; }
        public string StatusReasonMessage { get; set; }
        public string GponAttestation { get; set; }
        public string ServiceId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerSurname { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public DateTime? NewActivationAppointmentDay { get; set; }
        public DateTime? NewActivationAppointmentTime { get; set; }
        public string PinCode { get; set; }
        public string Note { get; set; }
        public string UnsuspensionFlag { get; set; }
        public string ConnectionFo { get; set; }
        public string ExtraCost { get; set; }

        public List<OFDeliveryStatusUpdateNoticeDeviceReturn> DeviceReturns { get; set; }
        public List<OFDeliveryStatusUpdateNoticeVlanInfo> Vlans { get; set; }
    }

    public class OFDeliveryStatusUpdateNoticeDeviceReturn
    {
        public string DeviceType { get; set; }
        public string ReturnResult { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
        public string DeviceId { get; set; }
    }

    public class OFDeliveryStatusUpdateNoticeVlanInfo
    {
        public string UserVlanId { get; set; }
        public string ServiceVlanId { get; set; }
        public string CustomerVlanId { get; set; }
    }

    public static class OFDeliveryStatusUpdateNoticeStatus
    {
        public static readonly string[] ValidOptions = { Acquired, AcquisitionKO, Accepted, AcceptationKO, Suspended, Cancelled, Deactivated, DeactivationKO, Modified, ModificationKO };

        public const string Acquired = "0";
        public const string AcquisitionKO = "1";
        public const string Accepted = "2";
        public const string AcceptationKO = "3";
        public const string Suspended = "4";
        public const string Cancelled = "5";
        public const string Deactivated = "6";
        public const string DeactivationKO = "7";
        public const string Modified = "8";
        public const string ModificationKO = "9";
    }

    public static class OFDeliveryStatusUpdateNoticeUnsuspensionFlag
    {
        public const string True = "SI";
    }

    public static class OFDeliveryStatusUpdateNoticeDeviceReturnResult
    {
        public static readonly string[] ValidOptions = { Returned, NotReturned };

        public const string Returned = "0";
        public const string NotReturned = "1";
    }
}