using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceWorkOrderFilterParameters
    {
        public int? ServiceId { get; set; }
        public FiberServiceWorkOrderType? WorkOrderType { get; set; }
        public string OrderCodeOLO { get; set; }
        public int? OrderId { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}