using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class UpdateFiberRouterDeliveryStatusRequest
    {
        public int ServiceId { get; set; }
        public FiberServiceWorkOrderStatus Status { get; set; }
        public string Operator { get; set; }
    }
}