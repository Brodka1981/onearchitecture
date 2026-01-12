
namespace Aruba.Business.DTO
{
    public class ChangeOffice365MicrosoftData
    {
        public int ServiceID { get; set; }

        //Provisioning data
        public string CustomerAdminPartnerCenterCustomerUserId { get; set; }
        public string PartnerCenterCustomerId { get; set; }
        public string ArubaAdminPartnerCenterCustomerUserId { get; set; }
        public string PartnerCenterCustomerPrimaryDomainName { get; set; }
        public string ArubaAdminUserName { get; set; }
        public string CustomerAdminUserName { get; set; }
        public string SubscriptionId { get; set; }
        public int DomainConfigurationTypeId { get; set; }
        public bool ResetRecordTXT { get; set; }

        //Customer data
        public string PrimaryDomainName { get; set; }
        public string Login { get; set; }

        //Audit data
        public string @Operator { get; set; }
    }
}