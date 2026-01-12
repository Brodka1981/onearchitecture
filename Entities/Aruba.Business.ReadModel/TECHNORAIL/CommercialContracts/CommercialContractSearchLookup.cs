using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractSearchLookup
    {
        public List<CommercialContractStatus> ContractStatuses { get; set; }
        public List<CommercialContractEvasionStatus> ContractEvasionStatuses { get; set; }
        public List<CommContractsOperatorsAddressesInfo> OperatorAddresses { get; set; }
    }
}
