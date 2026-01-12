using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractUpdateResult
    {
        public int LastVersionId { get; set; }

        public List<CommercialContractUpdateMapping> ContractMappings { get; set; }
    }
}