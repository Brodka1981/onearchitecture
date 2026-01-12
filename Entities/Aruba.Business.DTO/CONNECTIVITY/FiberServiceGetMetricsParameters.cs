using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceGetMetricsParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int? ProviderId { get; set; }
        public int? ServiceId { get; set; }
        public string ResourceId { get; set; }
        public string OrderCodeOlo { get; set; }
        public DateTime? ProviderActivationCompleteStartDate { get; set; }
        public DateTime? ProviderActivationCompleteEndDate { get; set; }
        public bool? IsProviderActivationWithinSla { get; set; }
        public bool? IsArubaActivationWithinSla { get; set; }
        public string AreaCode { get; set; }
    }
}
