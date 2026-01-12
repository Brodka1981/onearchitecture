using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class OFGenericCompletionOrderNotice
    {
        public object FullNotice { get; set; }
        public bool IsMigrationNotice { get; set; }

        public string OrderCodeOLO { get; set; }
        public DateTime NotificationDate { get; set; }
        public string NotificationId { get; set; }
        public bool CompletionResult { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
        public string ResourceId { get; set; }
        public DateTime CompletionDay { get; set; }
        public DateTime? CompletionTime { get; set; }
        public string Note { get; set; }
        public string CosCode { get; set; }

        public string FWe2eId { get; set; }

        public List<OFGenericCompletionOrderNoticeAdditionalServiceDelivery> AdditionalServiceDeliveries { get; set; }
        public List<OFGenericCompletionOrderNoticeDeviceDelivery> DeviceDeliveries { get; set; }
    }

    public class OFGenericCompletionOrderNoticeAdditionalServiceDelivery
    {
        public string ServiceName { get; set; }
        public Enums.FiberServiceAdditionalDeliveryStatus DeliveryStatus { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
    }

    public class OFGenericCompletionOrderNoticeDeviceDelivery
    {
        public string DeviceType { get; set; }
        public Enums.FiberServiceAdditionalDeliveryStatus DeliveryStatus { get; set; }
        public string DeviceId { get; set; }
        public string ResultReasonCode { get; set; }
        public string ResultReasonMessage { get; set; }
    }
}