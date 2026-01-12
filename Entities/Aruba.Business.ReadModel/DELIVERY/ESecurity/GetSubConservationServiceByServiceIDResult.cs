
namespace Aruba.Business.ReadModel
{
    public class GetSubConservationServiceByServiceIDResult : SubConservationServiceDetailsItem
    {
        public int? CorrelationServiceID { get; set; }
        public string SubConservationOfferId { get; set; }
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
}
