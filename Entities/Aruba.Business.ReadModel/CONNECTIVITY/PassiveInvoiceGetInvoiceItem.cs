using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetInvoiceItem
    {
        public int PassiveInvoiceItemId { get; set; }
        public int PassiveInvoiceId { get; set; }
        public PassiveInvoiceReconciliationStatus ReconciliationStatusId { get; set; }
        public int? ReconciliationErrorCode { get; set; }
        public string ReconciliationErrorDescription { get; set; }
        public int? PassiveInvoiceTemplateEntryId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ResourceId { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string FileNamePdf { get; set; }
        public string EntryCode { get; set; }
        public PassiveInvoiceEntryType? EntryTypeId { get; set; }
        public decimal? EntryUnitPrice { get; set; }
        public decimal? ExpectedUnitPrice { get; set; }
        public decimal? ExpectedTotalPrice { get; set; }
        public List<int> ExclusionIds { get; set; }
    }
}
