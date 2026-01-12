namespace Aruba.Business.ReadModel
{
    public class CommercialContractBasicInfo
    {
        public int ContractId { get; set; }
        public string ContractCode { get; set; }
        public int CustomerId { get; set; }
        public int LoginId { get; set; }
        public bool IsDisabled { get; set; }
        public bool HasPendingMigration { get; set; }
        public string ContractStamp { get; set; }
    }
}