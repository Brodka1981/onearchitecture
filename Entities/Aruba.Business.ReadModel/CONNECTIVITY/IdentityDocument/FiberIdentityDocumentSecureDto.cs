using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberIdentityDocumentSecureDto
    {
        public FiberServiceIdentityDocumentType DocumentType { get; set; }
        public SecureString DocumentNumber { get; set; }
        public SecureString IssueDate { get; set; }
        public SecureString ExpirationDate { get; set; }
        public SecureString FirstName { get; set; }
        public SecureString LastName { get; set; }
        public DateTime? SelfVerifyOnUtc { get; set; }
        public SecureString SelfVerifyPhoneNumber { get; set; }
    }
}
