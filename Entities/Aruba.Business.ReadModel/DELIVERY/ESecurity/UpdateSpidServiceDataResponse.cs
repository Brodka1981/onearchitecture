using System;

namespace Aruba.Business.ReadModel
{
    public class UpdateSpidServiceDataResponse
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public int? ServiceId { get; set; }
        public string CredentialId { get; set; }
        public int? LevelType { get; set; }
        public DateTime? NewExpirationDateUtc { get; set; }
        public int? NewStatusId { get; set; }
    }
}
