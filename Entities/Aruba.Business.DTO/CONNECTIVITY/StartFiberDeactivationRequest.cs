using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class StartFiberDeactivationRequest
    {
        public int ServiceId { get; set; }
        public string Operator { get; set; }
        public bool ForceDeactivation { get; set; }
        public FiberServiceDeactivationReason? Reason { get; set; }
    }
}