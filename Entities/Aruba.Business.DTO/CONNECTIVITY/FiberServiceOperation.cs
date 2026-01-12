using System;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceOperation
    {
        public DateTime RequestDateUtc { get; set; }
        public string RequestNotificationId { get; set; }
        public DateTime? RequestNotificationDateUtc { get; set; }
        public bool RequestSuccess { get; set; }
        public string RequestReasonCode { get; set; }
        public string RequestReasonMessage { get; set; }
        public string RequestPayload { get; set; }
        public string RequestContent { get; set; }
        public bool ResponseSuccess { get; set; }
        public string ResponseReasonCode { get; set; }
        public string ResponseReasonMessage { get; set; }
        public string ResponsePayload { get; set; }
        public string ResponseContent { get; set; }
        public string ProcessingSessionId { get; set; }
        public int? ProcessingMessageId { get; set; }
        public string ProcessingDetails { get; set; }
        public bool ProcessingSuccess { get; set; }
        public bool ProcessingManualExecution { get; set; }
        public int ProcessingAttempt { get; set; }
    }
}