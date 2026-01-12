namespace Aruba.Business.ReadModel
{
    public class SyncOffice365MicrosoftDataResult
    {
        //Provisioning data
        public int DomainConfigurationTypeId { get; set; }
        public string PrimaryDomainName { get; set; }
        public string CustomerAdminPartnerCenterCustomerUserId { get; set; }
        public string PartnerCenterCustomerId { get; set; }
        public string ArubaAdminPartnerCenterCustomerUserId { get; set; }
        public string PartnerCenterCustomerPrimaryDomainName { get; set; }
        public string ArubaAdminUserName { get; set; }
        public string CustomerAdminUserName { get; set; }
        public string SubscriptionId { get; set; }
    }
}
