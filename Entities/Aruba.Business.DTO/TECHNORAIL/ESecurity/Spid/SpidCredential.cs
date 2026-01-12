using System;

namespace Aruba.Business.DTO
{
    public class SpidCredential
    {
        public DateTime? ActivatedDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public int DurationYears { get; set; }
        public string CredentialID { get; set; }
    }
}
