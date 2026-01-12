using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetCostSummaryReportsResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<PassiveInvoiceGetCostSummaryReportResult> CostSummaryReports {get; set; }
    }
}
