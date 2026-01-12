
namespace Aruba.Business.ReadModel
{
    public class GetOffice365ServiceByServiceIDResult : Office365ServiceDetailsItem
    {
        // microsoft office 365 provisioning
        public int? CorrelationServiceID { get; set; }
        public string Office365OfferId { get; set; }
        public string PartnerCenterCustomerId { get; set; }
        public string CustomerAdminPartnerCenterCustomerUserId { get; set; }
        public string CustomerAdminUserName { get; set; }
        public string ArubaAdminPartnerCenterCustomerUserId { get; set; }
        public string ArubaAdminUserName { get; set; }
        public string SubscriptionId { get; set; }
        public int? DomainConfigurationTypeID { get; set; }
        public string RecordTXT { get; set; }
        public bool RecordTXTVerified { get; set; }
    }

    public class GetOffice365ServicesByUsernameMicrosoftResult
    {
        public int ServiceID { get; set; }
        public int ServiceStatusID { get; set; }
        public string PartnerCenterCustomerPrimaryDomainName { get; set; }
        public string PartnerCenterCustomerId { get; set; }
        public string ArubaAdminPartnerCenterCustomerUserId { get; set; }
        public string ArubaAdminUserName { get; set; }
    }
}
