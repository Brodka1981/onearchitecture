using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365
{
    public static class MapUtility
    {
        public static GetOffice365ServiceByServiceIDResult ToService(this GetOffice365DnsConfigurationReminderResult val)
        {
            return new GetOffice365ServiceByServiceIDResult()
            {
                ArubaAdminPartnerCenterCustomerUserId = val.ArubaAdminPartnerCenterCustomerUserId,
                ArubaAdminUserName = val.ArubaAdminUserName,
                ClassOfServiceId = val.ClassOfServiceId,
                CompanyID = val.CompanyID,
                CreatedBy = val.CreatedBy,
                CreatedOnUtc = val.CreatedOnUtc,
                CustomerAdminPartnerCenterCustomerUserId = val.CustomerAdminPartnerCenterCustomerUserId,
                CustomerAdminUserName = val.CustomerAdminUserName,
                DeactivatedOnUtc = val.DeactivatedOnUtc,
                DomainConfigurationTypeID = val.DomainConfigurationTypeID,
                Duration = val.Duration,
                ExpiresOnUtc = val.ExpiresOnUtc,
                LoginID = val.LoginID,
                Office365OfferId = val.Office365OfferId,
                OrderID = val.OrderID,
                PartnerCenterCustomerId = val.PartnerCenterCustomerId,
                PrimaryDomainName = val.PrimaryDomainName,
                ProductCode = val.ProductCode,
                ProvisionedBy = val.ProvisionedBy,
                ProvisionedOnUtc = val.ProvisionedOnUtc,
                RecordTXT = val.RecordTXT,
                RecordTXTVerified = val.RecordTXTVerified,
                ServiceID = val.ServiceID,
                ServiceStatusID = val.ServiceStatusID,
                SubscriptionId = val.SubscriptionId,
                SuspendedOnUtc = val.SuspendedOnUtc,
                TechnorailArticleId = val.TechnorailArticleId,
                UserNameMicrosoft = val.UserNameMicrosoft

            };
        }
    }
}
