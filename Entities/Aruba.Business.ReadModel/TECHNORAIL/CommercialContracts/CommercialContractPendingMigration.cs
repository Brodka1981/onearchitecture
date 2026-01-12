namespace Aruba.Business.ReadModel
{
    public class CommercialContractPendingMigration
    {
        public int ContractId { get; set; }
        public string ContractCode { get; set; }
        public bool HasCloudServiceLastVersion { get; set; }
    }
}