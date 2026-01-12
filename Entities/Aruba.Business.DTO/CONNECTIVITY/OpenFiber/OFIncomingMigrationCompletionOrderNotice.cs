using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFIncomingMigrationCompletionOrderNotice
    {
        public string OperatorCodeRecipient { get; set; }
        public string OrderCodeRecipient { get; set; }
        public string OperatorCodeWholesale { get; set; }
        public string OrderCodeWholesale { get; set; }
        public string NotificationId { get; set; }
        public DateTime NotificationDate { get; set; }
        public string CompletionResult { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
        public string CorCode { get; set; }
        public string CosCode { get; set; }
        public DateTime CompletionDay { get; set; }
        public DateTime? CompletionTime { get; set; }
        public string Note { get; set; }

        public OFIncomingMigrationCompletionOrderNoticeFtthService FtthService { get; set; }
        public OFIncomingMigrationCompletionOrderNoticeOptionalServices OptionalServices { get; set; }
    }

    public class OFIncomingMigrationCompletionOrderNoticeFtthService
    {
        public string TransportDocument { get; set; }
        public string OpticalParameters { get; set; }
        public string SecondarySplitterId { get; set; }
        public string SecondarySplitterPosition { get; set; }
    }

    public class OFIncomingMigrationCompletionOrderNoticeOptionalServices
    {
        public List<OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDelivery> AdditionalServiceDeliveries { get; set; }
        public List<OFIncomingMigrationCompletionOrderNoticeDeviceDelivery> DeviceDeliveries { get; set; }
    }

    public class OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDelivery
    {
        public string ServiceName { get; set; }
        public string DeliveryResult { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
        public string SocketDistanceSlot { get; set; }
        public string SocketDistanceMeters { get; set; }
    }

    public class OFIncomingMigrationCompletionOrderNoticeDeviceDelivery
    {
        public string DeviceType { get; set; }
        public string DeliveryResult { get; set; }
        public string DeviceId { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
    }

    public static class OFIncomingMigrationCompletionOrderNoticeAdditionalServiceName
    {
        public static readonly string[] ValidOptions = { SocketReturn, SocketDistanceExtension, PremiumAssistance, ResidentalGateway, SlaPlus, StaticIp };

        public const string SocketReturn = "0";
        public const string SocketDistanceExtension = "1";
        public const string PremiumAssistance = "2";
        public const string ResidentalGateway = "3";
        public const string SlaPlus = "4";
        public const string StaticIp = "5";
    }

    public static class OFIncomingMigrationCompletionOrderNoticeAdditionalServiceDeliveryResult
    {
        public static readonly string[] ValidOptions = { Success, Failure };

        public const string Success = "0";
        public const string Failure = "1";
    }

    public static class OFIncomingMigrationCompletionOrderNoticeDeviceDeliveryResult
    {
        public static readonly string[] ValidOptions = { NotDelivered, OnlyDelivered, DeliveredAndInstalled, DeliveredNotInstalled, OnlyInstalled, NotInstalled };

        public const string NotDelivered = "0";
        public const string OnlyDelivered = "1";
        public const string DeliveredAndInstalled = "2";
        public const string DeliveredNotInstalled = "3";
        public const string OnlyInstalled = "4";
        public const string NotInstalled = "5";
    }

    public static class OFIncomingMigrationCompletionOrderNoticeCompletionResult
    {
        public static readonly string[] ValidOptions = { Success, Failure };

        public const string Success = "0";
        public const string Failure = "1";
    }
}