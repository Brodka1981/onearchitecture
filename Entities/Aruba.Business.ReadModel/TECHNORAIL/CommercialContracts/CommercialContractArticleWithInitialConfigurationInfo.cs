using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractArticleWithInitialConfigurationInfo : CommercialContractArticleInfo
    {
        public int ServiceType { get; set; }

        public List<InitialServerConfigurationInfo> InitialServerConfiguration { get; set; }
    }
}