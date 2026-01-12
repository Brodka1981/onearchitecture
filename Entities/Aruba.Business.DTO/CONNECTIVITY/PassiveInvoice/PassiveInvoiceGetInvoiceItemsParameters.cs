using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetInvoiceItemsParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int InvoiceId { get; set; }
        public int? EntryId { get; set; }
        public PassiveInvoiceEntryType? EntryTypeId { get; set; }
        public PassiveInvoiceReconciliationStatus? ReconciliationStatusId { get; set; }
        public string ResourceId { get; set; }
        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
        public int? ExclusionId { get; set; }
    }
}
