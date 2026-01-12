namespace Aruba.Business.DTO
{
    public class CancelCommercialContractMigrationRequest
    {
        public int ContractId { get; set; }
        public bool CancelCloudAccountMigration { get; set; }
    }
}