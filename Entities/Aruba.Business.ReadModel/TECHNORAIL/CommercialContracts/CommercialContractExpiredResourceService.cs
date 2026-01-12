using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractExpiredResourceService
    {
        public int CommContractsServiceId { get; set; }
        public int CloudServiceId { get; set; }
        public int ServiceArticleId { get; set; }
        public bool IsPrivateCloud { get; set; }
        public string Description { get; set; }
        public List<CommercialContractExpiredResourceServiceItem> Items { get; set; }
    }
}