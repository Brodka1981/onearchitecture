using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class SetCustomerDocumentStatus
    {
        public int CustomerDocumentId { get; set; }
        public CustomerDocumentValidationStatus ValidationStatus { get; set; }
        public CustomerDocumentMISEStatus? MISEStatus { get; set; }
        public string RejectionReasonDescription { get; set; }
        public string OperatorName { get; set; }
        public DateTime ValidationByDateTime { get; set; }
        public int? ModifiedEventLogId { get; set; }
        public bool SendNotification { get; set; }
        public string BULCode { get; set; }
        public DateTime? MISERequestDate { get; set; }
    }
}
