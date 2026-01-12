using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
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
        public int VerificationAttempt { get; set; }
        public DateTime VerificationRequestedOnUtc { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? VerifiedOnUtc { get; set; }
        public string OtpAuthRequestId { get; set; }
    }
}
