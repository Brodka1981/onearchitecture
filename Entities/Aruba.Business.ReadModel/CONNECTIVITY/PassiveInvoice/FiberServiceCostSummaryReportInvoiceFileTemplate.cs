using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceCostSummaryReportInvoiceFileTemplate
    {
        public int FiberServiceCostSummaryReportInvoiceFileTemplateId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string HeaderDescriptor { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public string FixedAmountBillingObject { get; set; }
        public bool IsFixedAmountTemplate { get; set; }
        public IReadOnlyList<int> FiberServiceCostSummaryReportInvoiceFileTypeIds { get; set; } = new List<int>();
        public IReadOnlyList<int> SourceFiberServiceCostSummaryReportInvoiceFileTypeIds { get; set; } = new List<int>();
        public IReadOnlyList<FiberServiceCostSummaryReportInvoiceFileTemplateFixedItem> FixedItems { get; set; } = new List<FiberServiceCostSummaryReportInvoiceFileTemplateFixedItem>();
    }
}
