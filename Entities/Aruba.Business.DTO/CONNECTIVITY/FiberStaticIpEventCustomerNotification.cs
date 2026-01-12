using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberStaticIpEventCustomerNotification
    {
        public int ServiceId { get; set; }
        public int StaticIpAdditionalServiceId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public bool IsOnDemandRequest { get; set; }
        public bool ForceNotification { get; set; }
    }
}