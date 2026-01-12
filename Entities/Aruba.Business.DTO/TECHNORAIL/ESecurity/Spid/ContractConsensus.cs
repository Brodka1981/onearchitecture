namespace Aruba.Business.DTO
{
    public class ContractConsensus
    {
        public int ContractId { get; set; }
        /// <summary>
        /// M, T, E, P
        /// </summary>
        public string ContractTypeCode { get; set; }
        public Enums.GdprContractsConsensusChannelType ChannelType { get; set; }
        public bool Consensus { get; set; }
    }
}
