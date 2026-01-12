using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CustomerDocument
    {
        public int CustomerDocumentId { get; set; }        
        public int LoginId { get; set; }
        public string Username { get; set; }
        public SecureString Name { get; set; }
        public SecureString Surname { get; set; }
        public CustomerDocumentType DocumentType  { get; set; }
        public CustomerDocumentValidationStatus ValidationStatus { get; set; }
        public SecureString Number { get; set; }
        public SecureString IssuingBody { get; set; }
        public SecureString IssueDate { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public DateTime UploadDateOnUtc { get; set; }
        public DateTime? ValidationDateOnUtc { get; set; }
        public bool IsValid { get; set; }
        public List<CustomerDocumentFile> Files { get; set; }
        public CustomerDocumentEventLog LastAccessed { get; set; }
        public CustomerDocumentEventLog LastModified { get; set; }
        public string PdvId { get; set; }
        public string PdaId { get; set; }
        public CustomerDocumentConservationStatus? ConservationStatus { get; set; }
        public CustomerDocumentMISEStatus? MISEStatus { get; set; }
        public DateTime? ConservationStatusUpdatedDateOnUtc { get; set; }
        public string LastChangeStatusNote { get; set; }
    }
}
