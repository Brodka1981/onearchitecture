namespace Aruba.Business.DTO
{
    public class FiberServiceVoucherUsageSummaryParameters
    {
        public int? CampaignId { get; set; }
        public string VoucherCode { get; set; }
        public bool IncludeNotActivated { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}