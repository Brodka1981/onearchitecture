using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SendMailForConnectivityProvideMigrationCodeRequest
    {
        public int ServiceId { get; set; }
        public string Login { get; set; }
        public string AddressIp { get; set; }

    }
    
}