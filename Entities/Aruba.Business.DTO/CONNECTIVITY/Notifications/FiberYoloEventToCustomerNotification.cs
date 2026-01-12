using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberYoloEventToCustomerNotification
    {
        public int FiberServiceId { get; set; }
        public int YoloServiceId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public FiberServiceAdditionalServiceType ServiceType { get; set; }
    }
}