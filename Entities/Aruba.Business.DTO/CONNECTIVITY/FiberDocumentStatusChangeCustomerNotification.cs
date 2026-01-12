using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberDocumentStatusChangeCustomerNotification
    {
        public int CustomerDocumentId { get; set; }
        public CustomerDocumentValidationStatus? ValidationStatus { get; set; }
        public CustomerDocumentMISEStatus? MISEStatus { get; set; }
        public string RejectionReasonDescription{ get; set; }
    }
}