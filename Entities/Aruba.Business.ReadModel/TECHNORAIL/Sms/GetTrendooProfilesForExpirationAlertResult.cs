using System;

namespace Aruba.Business.ReadModel
{
    public class GetTrendooProfilesForExpirationAlertResult
    {
        public int IDSmsMobyt { get; set; }
        public string ProfileName { get; set; }
        public SecureString Password { get; set; }
        public DateTime? LastUseDate { get; set; }
        public bool? FlagAlertSendingDeadline { get; set; }
        public string Email { get; set; }
        public int IDOrdine { get; set; }
    }
}
