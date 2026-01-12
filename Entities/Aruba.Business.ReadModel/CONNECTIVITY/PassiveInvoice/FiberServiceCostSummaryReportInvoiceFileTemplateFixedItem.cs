using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceCostSummaryReportInvoiceFileTemplateFixedItem
    {
        public int FiberServiceCostSummaryReportInvoiceFileTemplateFixedItemId { get; set; }
        public int FiberServiceCostSummaryReportInvoiceFileTemplateId { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public decimal UnitAmount { get; set; }
        public bool? RequiresCgnat { get; set; }
        public int? MaxMonthsFromActivation { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
    }
}
