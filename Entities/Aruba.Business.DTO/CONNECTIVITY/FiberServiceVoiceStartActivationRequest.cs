using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceVoiceStartActivationRequest
    {
        public int ServiceId { get; set; }
        public FiberServiceVoiceActivationType ActivationType { get; set; }
        public string PhoneNumber { get; set; }
        public string MigrationCode { get; set; }
        public bool ContractAccepted { get; set; }
    }
}
