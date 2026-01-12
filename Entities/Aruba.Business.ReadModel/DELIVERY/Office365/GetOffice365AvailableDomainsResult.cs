using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetOffice365AvailableDomainsResult
    {
        public List<Office365AvailableDomain> Domains { get; set; }
    }

    public class Office365AvailableDomain
    {
        public int Office365AvailableDomainsID { get; set; }
        public string DomainName { get; set; }
    }
}
