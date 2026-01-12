using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceOperationFilterParameters
    {
        public int? ServiceId { get; set; }
        public int? WorkOrderId { get; set; }
        public FiberServiceEventType? EventType { get; set; }
        public string OrderCodeOLO { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}