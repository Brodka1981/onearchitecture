using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class UpdateFiberRouterReturnRequest
    {
        public int RouterReturnId { get; set; }
        public FiberServiceEventType RouterReturnEventType { get; set; }
        public string PickupCode { get; set; }
        public int ChangeNumber { get; set; }
    }
}