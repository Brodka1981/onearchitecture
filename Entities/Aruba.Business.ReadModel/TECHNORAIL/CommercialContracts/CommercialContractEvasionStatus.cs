namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionStatus
    {
        public int ContractEvasionStatusId { get; set; }
        public string Description { get; set; }
        public bool IsToEvade { get; set; }
        public bool IsEvaded { get; set; }
        public bool IsToPay { get; set; }
    }
}