using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class UpdateCustomerDocumentRequest
    {
        public int CustomerDocumentId { get; set; }
        public int ServiceId { get; set; }
        public SecureString Number { get; set; }
        public CustomerDocumentType DocumentType { get; set; }
        public SecureString Name { get; set; }
        public SecureString Surname { get; set; }
        public SecureString IssuingBody { get; set; }
        public SecureString IssueDate { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public ServiceType ServiceType { get; set; }
    }

    public class UpdateCustomerDocumentRequestInternal : UpdateCustomerDocumentRequest
    {
        public UpdateCustomerDocumentRequestInternal()
        {
        }

        public UpdateCustomerDocumentRequestInternal(UpdateCustomerDocumentRequest createCustomerDocumentRequest)
        {
            Number = createCustomerDocumentRequest.Number;
            DocumentType = createCustomerDocumentRequest.DocumentType;
            IssuingBody = createCustomerDocumentRequest.IssuingBody;
            IssueDate = createCustomerDocumentRequest.IssueDate;
            ExpiringDate = createCustomerDocumentRequest.ExpiringDate;
            ServiceType = createCustomerDocumentRequest.ServiceType;
            Name = createCustomerDocumentRequest.Name;
            Surname = createCustomerDocumentRequest.Surname;
            ServiceId = createCustomerDocumentRequest.ServiceId;
            ServiceType = createCustomerDocumentRequest.ServiceType;
            CustomerDocumentId = createCustomerDocumentRequest.CustomerDocumentId;
        }

        public int LoginId { get; set; }
        public string Login { get; set; }
        public CustomerDocumentValidationStatus ValidationStatus { get; set; }
        public SecureString UploadIPAddress { get; set; }
        
    }
}
