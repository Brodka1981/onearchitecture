using Aruba.Business.ReadModel.Enums;

namespace Aruba.Interfaces.Connectivity.MessageNet.CallHistory
{
    public class CallHistoryFilters
    {
        public VoicePeriodType PeriodType { get; }
        public int PageNumber { get; }
        public int PageSize { get; }
        public string SortBy { get; set; }
        public bool SortAscending { get; set; }

        public CallHistoryFilters(VoicePeriodType periodType, int pageNumber, int pageSize, string sortBy, bool sortAsc)
        {
            this.PageNumber = pageNumber;
            this.PageSize = pageSize;
            this.PeriodType = periodType;
            this.SortBy = sortBy;
            this.SortAscending = sortAsc;
        }
    }
}
