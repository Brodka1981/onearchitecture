namespace Aruba.Business.ReadModel
{
    public class FiberProvisioningOperationResult
    {
        public bool IsProvisioningSuccess { get; set; }
        public string ProvisioningResultCode { get; set; }
        public string ProvisioningResultMessage { get; set; }
    }
}