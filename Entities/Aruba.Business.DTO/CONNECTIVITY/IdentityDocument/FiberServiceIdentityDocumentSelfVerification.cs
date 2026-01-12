using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceIdentityDocumentSelfVerification
    {
        public string SessionId { get; set; }
        public int LoginId { get; set; }
        public string Login { get; set; }
        public FiberServiceIdentityDocumentType DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public string IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string VerificationId { get; set; }
        public DateTime VerificationRequestedOnUtc { get; set; }
    }
}
