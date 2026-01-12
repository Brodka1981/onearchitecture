using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SetCustomerAreaGDPRContractsConsensusRequest
    {
        public string IPAddress { get; set; }
        public List<SetCustomerAreaGDPRContractsConsensusRequestDetail> Details { get; set; }        
    }

    public class SetCustomerAreaGDPRContractsConsensusRequestDetail
    {
        public Business.DTO.Enums.GdprContractsConsensusChannelType ChannelType { get; set; }
        public string ServiceCode { get; set; }
        public int ContractId { get; set; }
        public bool Consensus { get; set; }
    }
}
