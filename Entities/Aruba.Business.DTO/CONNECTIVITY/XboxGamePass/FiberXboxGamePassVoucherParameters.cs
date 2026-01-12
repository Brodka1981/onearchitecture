using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberXboxGamePassVoucherParameters
    {
        public int? ServiceId { get; set; }
        public string OfResourceId { get; set; }
        public string SerialNumber { get; set; }
        public FiberXboxGamePassVoucherStatus? VoucherStatus { get; set; }
        public bool IncludeNotActiveFibers { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}