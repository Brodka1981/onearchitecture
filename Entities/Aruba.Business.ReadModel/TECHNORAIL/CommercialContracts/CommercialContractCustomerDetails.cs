namespace Aruba.Business.ReadModel
{
    public class CommercialContractCustomerDetails
    {
        public decimal VatRate { get; set; }
        public bool HasCloudAccount { get; set; }
        public bool HasOutgoingCloudMigration { get; set; }
        public bool HasIncomingCloudMigration { get; set; }
    }
}