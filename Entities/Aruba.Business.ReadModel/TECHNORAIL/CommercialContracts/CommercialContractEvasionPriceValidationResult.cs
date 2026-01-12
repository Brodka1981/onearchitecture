namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionPriceValidationResult
    {
        public int ContractServiceId { get; set; }
        public string ContractServiceName { get; set; }
        public bool IsNegativeAmountDelivered { get; set; }
        public bool IsNegativeAmountLeft { get; set; }
        public bool IsOneTimeAmount { get; set; }
    }
}