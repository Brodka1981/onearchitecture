using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsServerDetails : CloudDcsServer
    {
        public string CustomName { get; set; }
        public decimal? MonthlyUnitPrice { get; set; }
        public bool AutoRenewEnabled { get; set; } // Have AutoRenew enabled
        public bool AutoRenewAllowed { get; set; } // Is possible to autorenew the service
        public bool? RenewAllowed { get; set; }  // Is possible to renew the service
        public bool? UpgradeAllowed { get; set; }
        public bool? RenewUpgradeAllowed { get; set; }
        public string BundleProjectName { get; set; }
        public string BundleCode { get; set; }

        public List<CloudDcsServerComponent> Components { get; set; }
        public List<CloudDcsPleskLicenseInfo> PleskLicensesInfo { get; set; }
        public CloudDcsAutoRenewInfo AutoRenewInfo { get; set; }
    }

    public class CloudDcsServerComponent
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
    }

    public class CloudDcsPleskLicenseInfo 
    {
        public string LicenseCode { get; set; }
        public string Description { get; set; }
        public string ActivationCode { get; set; }
        public DateTime ActivationDate { get; set; }
        public bool IsAddon { get; set; }
    }
}
