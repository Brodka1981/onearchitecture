using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberIdentityDocumentSelfVerificationRequest
    {
        public string SessionId { get; set; }
        public FiberServiceIdentityDocumentType DocumentType { get; set; }
        public SecureString DocumentNumber { get; set; }
        public SecureString IssueDate { get; set; }
        public SecureString ExpirationDate { get; set; }
        public SecureString FirstName { get; set; }
        public SecureString LastName { get; set; }
        public SecureString PhoneNumber { get; set; }
    }
}
