using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceCostSummaryReportInvoiceFileType
    {
        public FiberServiceProvider Provider { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int FiberServiceCostSummaryReportInvoiceFileTypeId { get; set; }
        public int FiberServiceCostSummaryReportInvoiceFileTemplateId { get; set; }
        public int? SortOrder { get; set; }
        public string ExcelSheetName { get; set; }
        public FiberServiceCostSummaryReportInvoiceFileTemplate Template { get; set; }

        public string HeaderDescriptor
        {
            get { return Template != null ? Template.HeaderDescriptor : null; }
        }
    }
}
