using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365DnsConfigurationsReminderResult
    {
        public List<GetOffice365DnsConfigurationReminderResult> Services { get; set; }
    }

    public class GetOffice365DnsConfigurationReminderResult
    {
        public int ServiceID { get; set; }
        public int ServiceStatusID { get; set; }
        public int CompanyID { get; set; }
        public string PrimaryDomainName { get; set; }
        public int Quantity { get; set; }
        public System.DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> ProvisionedOnUtc { get; set; }
        public string ProvisionedBy { get; set; }
        public int Duration { get; set; }
        public Nullable<int> LoginID { get; set; }
        public Nullable<int> OrderID { get; set; }
        public Nullable<System.DateTime> ExpiresOnUtc { get; set; }
        public Nullable<System.DateTime> SuspendedOnUtc { get; set; }
        public Nullable<System.DateTime> DeactivatedOnUtc { get; set; }
        public Nullable<int> ClassOfServiceId { get; set; }
        public Nullable<int> TechnorailArticleId { get; set; }
        public string ProductCode { get; set; }
        public string Office365OfferId { get; set; }
        public string UserNameMicrosoft { get; set; }
        public string PartnerCenterCustomerId { get; set; }
        public string ArubaAdminPartnerCenterCustomerUserId { get; set; }
        public string ArubaAdminUserName { get; set; }
        public string CustomerAdminPartnerCenterCustomerUserId { get; set; }
        public string CustomerAdminUserName { get; set; }
        public string SubscriptionId { get; set; }
        public Nullable<int> DomainConfigurationTypeID { get; set; }
        public string RecordTXT { get; set; }
        public bool RecordTXTVerified { get; set; }
    }
}
