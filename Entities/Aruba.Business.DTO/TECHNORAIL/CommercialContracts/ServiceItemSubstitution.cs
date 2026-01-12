using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ServiceItemSubstitutions
    {
        public List<ServiceItemSubstitution> ServiceItemsToSubstitute { get; set; }
    }

    public class ServiceItemSubstitution
    {
        public int CommContractsServicesItemsId { get; set; }
        public int OldArticleId { get; set; }
        public int? NewArticleId { get; set; }
    }
}