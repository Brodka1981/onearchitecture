using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentValidityInfo
    {
        public int CustomerDocumentId { get; set; }
        public CustomerDocumentValidationStatus ValidationStatus { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public bool IsValid { get; set; }
        public CustomerDocumentMISEStatus? MiseStatus { get; set; }
    }
}