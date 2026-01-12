using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceFiberServiceCostSummaryReportInvoice
    {
        public int CostSummaryReportInvoiceFileId { get; set; }
        public int CostSummaryReportId { get; set; }
        public int FiberServiceCostSummaryReportInvoiceFileTypeId { get; set; }
        public int FiberServiceCostSummaryReportInvoiceFileTemplateId { get; set; }
        public string Code;
        public DateTime ReferenceDate { get; set; }
        public string FileName { get; set; }
        public DateTime UploadedOnUtc { get; set; }
        public FiberServiceCostSummaryReportInvoiceFileStatuses CostSummaryReportInvoiceFileStatus { get; set; }
        public decimal? TotalCost { get; set; }
        public decimal? ArubaCost { get; set; }
        public decimal? SeflowCost { get; set; }
        public decimal? EmployeeCost { get; set; }
        public decimal? UnknownCost { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceCostSummaryReportInvoiceFileTemplate Template { get; set; }
        public List<FiberServiceCostSummaryReportDataCollection> DataCollections { get; set; } 
    }
}
