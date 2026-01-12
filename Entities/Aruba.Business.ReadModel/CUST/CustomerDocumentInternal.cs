using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocumentInternal
    {
        public int CustomerDocumentId { get; set; }        
        public CustomerDocumentValidationStatus ValidationStatus { get; set; }
        public CustomerDocumentConservationStatus? ConservationStatus { get; set; }
        public CustomerDocumentMISEStatus? MISEStatus { get; set; }
        public CustomerDocumentType DocumentType { get; set; }
        public SecureString Name { get; set; }
        public SecureString Surname { get; set; }
        public SecureString Number { get; set; }
        public string Username { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public DateTime? ValidationDate { get; set; }
        public DateTime UploadDate { get; set; }
        public bool IsValid { get; set; }
        public int? RejectionId { get; set; }
        public string Note { get; set; }
    }
}
