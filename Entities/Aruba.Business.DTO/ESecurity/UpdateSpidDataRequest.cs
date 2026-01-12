using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO.ESecurity
{
    public class UpdateSpidDataRequest
    {
        public string IdentityId { get; set; }
        public string IdentityTypeEnum { get; set; }
        public string ExternalId { get; set; }
        public string StatusEnum { get; set; }
        public DateTime? ExpirationDateUtc { get; set; }
        public IEnumerable<SpidCredentialStatus> Credentials { get; set; }
    }
}
