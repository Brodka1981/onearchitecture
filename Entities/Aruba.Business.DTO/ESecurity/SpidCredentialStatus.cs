using System;

namespace Aruba.Business.DTO.ESecurity
{
    public class SpidCredentialStatus
    {
        public int? CredentialId { get; set; }
        public string CredentialLevelEnum { get; set; }
        public string CredentialTypeEnum { get; set; }
        public string CredentialTokenTypeEnum { get; set; }
        public string CredentialStatusEnum { get; set; }
        public DateTime? CredentialExpirationDateUtc { get; set; }
    }
}
