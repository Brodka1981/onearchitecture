using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServicePendingMiseFinalization
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public int CustomerDocumentId { get; set; }
        public CustomerDocumentValidationStatus DocumentStatus { get; set; }
        public CustomerDocumentMISEStatus? MiseStatus { get; set; }
        public bool IsDocumentActive { get; set; }
        public DateTime? DocumentUploadReminderLastSentOnUtc { get; set; }
        public string DocumentUploadReminderLastIterationId { get; set; }
        public DateTime? PaymentReminderLastSentOnUtc { get; set; }
        public string PaymentReminderLastIterationId { get; set; }
    }
}