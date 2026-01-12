using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoiceProvisioningResponse
    {
        public int Picked { get; set; }
        public int Skipped { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public int InError { get; set; }

        public List<FiberServiceVoiceProvisioningResponseDetail> Details { get; set; }
    }

    public class FiberServiceVoiceProvisioningResponseDetail
    {
        public int ServiceId { get; set; }
        public Enums.FiberServiceVoiceProvisioningType ProvisioningType { get; set; }
        public int VoiceId { get; set; }
        public int WorkOrderId { get; set; }

        public bool IsSuccess { get; set; }
        public bool IsSkipped { get; set; }
        public string ProcessingFail { get; set; }
        public string ProcessingMessage { get; set; }
    }
}
