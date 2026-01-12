using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetMatchCriteriaResponse
    {
        public int Id { get; set; }
        public PassiveInvoiceProvider ProviderId { get; set; }
        public PassiveInvoiceEntryType EntryTypeId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
