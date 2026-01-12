using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceIdentityDocument
    {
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
