namespace Aruba.Business.ReadModel
{
    public class CommercialContractDedicatedServerValidationCheckResult
    {
        public bool IsServerValid { get; set; }
        public bool IsSystemValid { get; set; }
        public bool IsBandwidthValid { get; set; }
        public bool IsActivationReady { get; set; }
        public int ContractServiceId { get; set; }
        public int AssignedServiceId { get; set; }
    }
}