using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceOperationResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceOperation> Operations { get; set; }
    }

    public class FiberServiceOperation
    {
        public int OperationId { get; set; }
        public string Name { get; set; }
        public string Source { get; set; }
        public bool IsExternalSource { get; set; }
        public int WorkOrderId { get; set; }
        public int? ServiceId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public FiberServiceWorkOrderType WorkOrderType { get; set; }
        public string OrderCodeOLO { get; set; }
        public DateTime RequestDateUtc { get; set; }
        public string RequestNotificationId { get; set; }
        public DateTime? RequestNotificationDateUtc { get; set; }
        public bool RequestSuccess { get; set; }
        public string RequestReasonCode { get; set; }
        public string RequestReasonMessage { get; set; }
        public bool ResponseSuccess { get; set; }
        public string ResponseReasonCode { get; set; }
        public string ResponseReasonMessage { get; set; }
        public bool ProcessingSuccess { get; set; }
        public bool ProcessingManualExecution { get; set; }
        public int ProcessingAttempt { get; set; }
        public string ProcessingSessionId { get; set; }
        public int? ProcessingMessageId { get; set; }
    }

    public static class FiberServiceOperationConsts
    {
        public static string[] CustomerSupportedResponseReasonCode = new string[]
        {
            "B06", "D04", "D05",
            "D02",
            "D07",
            "D03", "D06", "D08", "D09",
            "D10", "D27",
            "D11", "C05", "C09", "C10", "C11", "C12", "C13", "D25", "D26", "C30", "C32"
        };
    }
}