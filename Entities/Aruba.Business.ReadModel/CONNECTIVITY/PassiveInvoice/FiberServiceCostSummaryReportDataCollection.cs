using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceCostSummaryReportDataCollection
    {
        public int FiberServiceCostSummaryReportInvoiceFileId { get; set; }
        public string ResourceId { get; set; }
        public string WorkOrderId { get; set; }
        public string FWe2eId { get; set; }
        public string ItemDescription { get; set; }
        public string OperatorCode { get; set; }
        public DateTime? CompetenceDateFrom { get; set; }
        public DateTime? CompetenceDateTo { get; set; }
        public decimal Amount { get; set; }
        public bool? ServiceIsCgnat { get; set; }
        public FiberServiceOrderCustomerType? CustomerType { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
    }
}
