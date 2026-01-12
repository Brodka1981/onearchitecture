namespace Aruba.Business.DTO
{
    public class UpdateFiberServiceVoiceProvisioningRequest
    {
        public int ServiceID { get; set; }
        public bool IsNumberPortability { get; set; }
        public string MigrationCode { get; set; }
        public Enums.ServiceStatus? Status { get; set; }
        public Enums.FiberServiceVoiceProvisioningStatus? ProvisioningStatus { get; set; }
        public string ClientID { get; set; }
        public string PhoneNumber { get; set; }
        public string Uri { get; set; }
        public string OperatorName { get; set; }
    }
}
