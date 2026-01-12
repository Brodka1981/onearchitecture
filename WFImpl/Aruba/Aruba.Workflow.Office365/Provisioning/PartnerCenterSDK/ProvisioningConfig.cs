using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Clients.ActiveDirectory;

namespace PartnerCenterSDK
{
    public class ProvisioningConfig
    {
        public IEnumerable<string>  CustomerAdminUserRoles { get; set; }
        public bool                 AssignLicenseToCustomerAdminUser { get; set; }
        public Uri                  AzureADAuthory { get; set; }
        public string               Office365DomainNameTemplate { get; set; }
        public string               Office365PartnerCountry { get; set; }
        public ClientCredential     ClientAppCredential { get; set; }
        public string               ResourcesRefreshToken { get; set; }
        public Uri                  GraphResourceEndpoint { get; set; }
        public Uri                  PartnercenterResourceEndpoint { get; set; }
        public int                  MaxSafeRetrieveTries { get; set; }
        public int                  SleepDelay { get; set; }

        

    }
}