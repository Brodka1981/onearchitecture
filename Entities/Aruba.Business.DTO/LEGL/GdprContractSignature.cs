using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class GdprContractSignature
    {
        public GdprContractsConsensusChannelType ChannelType { get; set; }
        public string ContractTypeCode { get; set; }
        public int ContractId { get; set; }
        public bool IsSigned { get; set; }
    }
}
