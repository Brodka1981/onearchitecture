using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionLookup
    {
        public List<CommercialContractStatus> ContractStatuses { get; set; }

        public List<CommercialContractServiceTypeInfo> ContractServiceTypes { get; set; }

        public List<CommercialContractServiceMetadataDefinition> ContractServiceMetadataDefinitions { get; set; }
    }
}