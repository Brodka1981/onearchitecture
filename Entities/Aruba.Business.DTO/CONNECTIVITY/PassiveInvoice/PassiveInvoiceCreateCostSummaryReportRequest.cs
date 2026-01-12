using System;

namespace Aruba.Business.DTO
{
    public class PassiveInvoiceCreateCostSummaryReportRequest
    {
        public string OperatorName { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public bool? Force { get; set; }
    }
}
