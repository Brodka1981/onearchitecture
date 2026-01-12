namespace Aruba.Interfaces.Office365.Models
{
    public class PartnerAppAndUserCredentials
    {
        public string PartnerTenantId { get; set; }
        public string ApplicationId { get; set; }
        public string ApplicationSecret { get; set; }
        public string AuthorizationCode { get; set; }
        public string RefreshToken { get; set; }
    }
}
