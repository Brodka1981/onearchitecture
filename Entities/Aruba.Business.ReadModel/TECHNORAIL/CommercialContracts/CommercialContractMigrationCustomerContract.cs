namespace Aruba.Business.ReadModel
{
    public class CommercialContractMigrationCustomerContract
    {
        public int ContractId { get; set; }
        public string ContractCode { get; set; }
        public int LastCommContractsVersionID { get; set; }
        public bool IsFullyEvaded { get; set; }
        public bool HasCloudServiceAnyVersion { get; set; }
        public bool HasCloudServiceLastVersion { get; set; }
        public bool HasPendingMigration { get; set; }
        public bool IsAutoRenew { get; set; }
        public bool InLastBillingCycle { get; set; }
    }
}