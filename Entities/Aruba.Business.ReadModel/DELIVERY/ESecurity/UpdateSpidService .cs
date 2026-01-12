using System;

namespace Aruba.Business.ReadModel
{
    public class UpdateSpidService
    {
        public int? ServiceId { get; set; }
        public string CredentialId { get; set; }
        public int? LevelType { get; set; }
        public DateTime? ActivationDateUtc { get; set; }
        public DateTime? ExpirationDateUtc { get; set; }
        public int? Status { get; set; }

    }
}
