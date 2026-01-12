using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceSvlanFilterParameters
    {
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int? Svlan { get; set; }
        public FiberServiceConnectionType? ConnectionType { get; set; }

        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}