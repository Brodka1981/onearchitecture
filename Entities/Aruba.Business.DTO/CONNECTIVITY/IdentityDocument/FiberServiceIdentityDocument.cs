using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceIdentityDocument
    {
        public int FiberServiceId { get; set; }
        public int LoginId { get; set; }
        public string Login { get; set; }
        public FiberServiceIdentityDocumentType DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public string IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime SelfVerifyOnUtc { get; set; }
        public string SelfVerifyPhoneNumber { get; set; }
    }
}
