using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.DTO
{
    public class PiracyShieldAgentItemsParameter
    {
        public string TicketId { get; set; }
        public string Value { get; set; }
        public PiracyShieldAgentProcessingStatuses? ProcessingStatus { get; set; }
        public string Type { get; set; }
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}
