using System;

namespace Aruba.Business.DTO
{
    public class UpdateSpidServiceDataRequest
    {
        public int? ServiceId { get; set; }
        public string CredentialId { get; set; }
        public int? LevelType { get; set; }
        public DateTime? NewExpirationDateUtc { get; set; }
        public int? NewStatusId { get; set; }
    }
}
