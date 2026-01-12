using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFDeliveryCompletionOrderNotice
    {
        public string OperatorCode { get; set; }
        public string OrderCodeOLO { get; set; }
        public string OrderCodeOF { get; set; }
        public DateTime NotificationDate { get; set; }
        public string NotificationId { get; set; }
        public string CompletionResult { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
        public string ResourceId { get; set; }
        public DateTime CompletionDate { get; set; }
        public string ActivationLineAddressNumberSecondary { get; set; }
        public string TransportDocument { get; set; }
        public string Note { get; set; }
        public string ConnectionFo { get; set; }
        public string ExtraCost { get; set; }
        public string BuildingId { get; set; }
        public string CosCode { get; set; }

        public List<OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery> AdditionalServiceDeliveries { get; set; }
        public List<OFDeliveryCompletionOrderNoticeDeviceDelivery> DeviceDeliveries { get; set; }
    }

    public class OFDeliveryCompletionOrderNoticeAdditionalServiceDelivery
    {
        public string ServiceName { get; set; }
        public string DeliveryResult { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
        public string SocketDistanceSlot { get; set; }
        public string SocketDistanceMeters { get; set; }
    }

    public class OFDeliveryCompletionOrderNoticeDeviceDelivery
    {
        public string DeviceType { get; set; }
        public string DeliveryResult { get; set; }
        public string DeviceId { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
    }

    public static class OFDeliveryCompletionOrderNoticeCompletionResult
    {
        public static readonly string[] ValidOptions = { Success, Failure };

        public const string Success = "0";
        public const string Failure = "1";
    }

    public static class OFDeliveryCompletionOrderNoticeAdditionalServiceName
    {
        public static readonly string[] ValidOptions = { SocketReturn, SocketDistanceExtension, PremiumAssistance, ResidentalGateway };

        public const string SocketReturn = "0";
        public const string SocketDistanceExtension = "1";
        public const string PremiumAssistance = "2";
        public const string ResidentalGateway = "3";
    }

    public static class OFDeliveryCompletionOrderNoticeAdditionalServiceDeliveryResult
    {
        public static readonly string[] ValidOptions = { Success, Failure };

        public const string Success = "0";
        public const string Failure = "1";
    }

    public static class OFDeliveryCompletionOrderNoticeDeviceDeliveryResult
    {
        public static readonly string[] ValidOptions = { NotDelivered, OnlyDelivered, DeliveredAndInstalled, DeliveredNotInstalled, OnlyInstalled, NotInstalled };

        public const string NotDelivered = "0";
        public const string OnlyDelivered = "1";
        public const string DeliveredAndInstalled = "2";
        public const string DeliveredNotInstalled = "3";
        public const string OnlyInstalled = "4";
        public const string NotInstalled = "5";
    }
}