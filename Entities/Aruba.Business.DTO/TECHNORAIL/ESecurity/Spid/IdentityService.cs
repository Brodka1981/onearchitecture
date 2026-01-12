using System;
using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class IdentityService
    {
        public SpidIdentityType IdentityTypeCode { get; set; }
        public string IdentityID { get; set; }
        public DateTime? ActivatedDate { get; set; }
        public DateTime ExpiresDate { get; set; }
        public int DurationYears { get; set; }
        public string EncryptedIdentityID { get; set; }
    }
}
