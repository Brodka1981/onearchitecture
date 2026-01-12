using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class SetFiberDeactivationReasonRequest
    {
        public int ServiceId { get; set; }
        public FiberServiceDeactivationReason Reason { get; set; }
    }
}
