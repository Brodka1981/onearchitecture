using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365DomainsResult
    {
        public List<Office365AvailableDomain> ArubaDomains { get; set; }
        public List<DomainInfo> RegisteredDomains { get; set; }
    }    
}
