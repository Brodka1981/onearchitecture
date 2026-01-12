namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionDedicatedServerActivationValidationResult
    {
        public int ContractServiceId { get; set; }
        public string ContractServiceName { get; set; }
        public string AssignedServiceName { get; set; }
        public bool IsReady { get; set; }
        public bool IsValid { get; set; }
    }
}