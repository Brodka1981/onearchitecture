using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceRouterReturnParameters
    {
        public string OfResourceId { get; set; }
        public string PickupCode { get; set; }
        public FiberServiceWorkOrderStatus? RouterReturnStatus { get; set; }
        public int? RouterReturnOrderId { get; set; }
        public int? ServiceId { get; set; }
        public FiberServiceOrderCustomerType? OrderCustomerType { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}