using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetCostSummaryReportResult
    {
        public int CostSummaryReportId { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public FiberServiceCostSummaryReportStatuses CostSummaryReportStatus { get; set; }
        public string CreatedByUser { get; set; }
        public string LastModificationByUser { get; set; }
        public DateTime? ClosedOnUtc { get; set; }
    }
}
