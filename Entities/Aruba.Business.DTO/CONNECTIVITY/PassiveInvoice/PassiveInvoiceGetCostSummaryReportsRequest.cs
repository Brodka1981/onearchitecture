using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class PassiveInvoiceGetCostSummaryReportsRequest
    {
        public int? YearFrom { get; set; }
        public int? MonthFrom { get; set; }
        public int? YearTo { get; set; }
        public int? MonthTo { get; set; }
        public FiberServiceCostSummaryReportStatuses? CostSummaryReportStatus {get; set;}
        public string SortBy { get; set; }
        public string SortMode { get; set; }
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }
    }
}
