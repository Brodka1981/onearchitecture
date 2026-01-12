using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberOrderProcessingEventCustomerNotification
    {
        public FiberServiceEventType EventType { get; set; }
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
    }
}