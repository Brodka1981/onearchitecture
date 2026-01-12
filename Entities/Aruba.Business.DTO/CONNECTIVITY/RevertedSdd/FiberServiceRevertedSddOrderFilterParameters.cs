using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceRevertedSddOrderFilterParameters
    {
        public int? OrderId { get; set; }
        public string OFResourceId { get; set; }
        public string Login { get; set; }
        public ConnectivityServiceStatus? LineStatus { get; set; }
        public bool? IsProcessed { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}