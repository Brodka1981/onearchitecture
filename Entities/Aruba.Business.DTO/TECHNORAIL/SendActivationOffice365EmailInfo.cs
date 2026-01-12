
namespace Aruba.Business.DTO.TECHNORAIL
{
    public class SendActivationOffice365EmailInfo
    {
        public string Username { get; set; }
        public SecureString Password { get; set; }

        public int ServiceID { get; set; }
    }

    public class SendUpgradedOffice365EmailInfo
    {
        public int ServiceID { get; set; }
        public int OrderID { get; set; }
    }

    public class SendSuspendedOffice365EmailInfo
    {
        public int ServiceID { get; set; }
    }

    public class SendReactivatedOffice365EmailInfo
    {
        public int ServiceID { get; set; }
        public int OrderID { get; set; }
    }

    public class SendDnsConfigurationOffice365Email
    {
        public int ServiceID { get; set; }
    }

    public class SendActivatingErrorOffice365Email
    {
        public int ServiceID { get; set; }
    }
}
