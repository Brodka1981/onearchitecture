using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY
{
    public class CallHistoryParsedResult
    {
        public int TotalItems { get; set; }
        public int PagesCount { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public IList<CallHistoryRow> RowsFiltered { get; set; }
    }

    public class CallHistoryRow
    {
        public DateTimeOffset Timestamp { get; set; }
        public string DestinationNumberMasked { get; set; }
        public TimeSpan Duration { get; set; }
        public decimal Cost { get; set; }
    }

}
