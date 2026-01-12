using System;
using System.Collections.Generic;

namespace Aruba.Interfaces.Office365.Models
{
    public class ProvisioningConfig
    {
        public IEnumerable<string> CustomerAdminUserRoles { get; set; }
        public bool AssignLicenseToCustomerAdminUser { get; set; }
        public Uri AzureADAuthory { get; set; }
        public string Office365DomainNameTemplate { get; set; }
        public string Office365PartnerCountry { get; set; }

        public int MaxSafeRetrieveTries { get; set; }
        public int SleepDelay { get; set; }
    }
}