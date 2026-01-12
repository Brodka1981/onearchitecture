
namespace Aruba.Business.DTO
{
    public class ChangeOffice365Status
    {
        public int ServiceID { get; set; }
        public int ServiceStatusID { get; set; }
        public string Office365Username { get; set; }
        public SecureString Office365Password { get; set; }
        public string MicrosoftUsername { get; set; }
        public string Operator { get; set; }
    }
}
