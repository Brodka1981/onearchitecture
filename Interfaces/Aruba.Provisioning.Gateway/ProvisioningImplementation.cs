using System;

namespace Aruba.Provisioning.Gateway
{
    abstract class ProvisioningImplementation
    {
        internal int CompanyID { get; set; }
        internal int? BrandID { get; set; }
    }
}