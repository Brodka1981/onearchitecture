using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoice
    {
        public int VoiceAdditionalServiceId { get; set; }
        public int ServiceId { get; set; }
        public string PhoneNumber { get; set; }
        public string MigrationCode { get; set; }
        public string MessageNetUserId { get; set; }
        public string MessageNetUri { get; set; }
        public ServiceStatuses VoiceServiceStatus { get; set; }
        public FiberServiceVoiceActivationType VoiceServiceActivationType { get; set; }
        public TypologyRequestedFrom RequestedFrom { get; set; }
        public int VoiceProfileId { get; set; }
        public FiberServiceVoiceProvisioningStatus? ProvisioningStatus { get; set; }
        public string NumberPortabilityId { get; set; }
        public int? ServiceCustomerDocumentId { get; set; }
        public string AssignedPhoneNumber { get; set; }
    }
}