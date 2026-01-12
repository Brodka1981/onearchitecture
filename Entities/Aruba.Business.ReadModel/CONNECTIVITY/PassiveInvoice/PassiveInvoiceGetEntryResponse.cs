using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetEntryResponse
    {
        public int Id { get; set; }
        public Enums.PassiveInvoiceProvider ProviderId { get; set; }
        public Enums.PassiveInvoiceEntryType EntryTypeId { get; set; }
        public Enums.PassiveInvoiceEntryTemporalType EntryTemporalTypeId { get; set; }
        public Enums.PassiveInvoiceEntryMode? EntryModeId { get; set; }
        public int? BoundsStyleId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime ValidityStart { get; set; }
        public DateTime ValidityEnd { get; set; }
        public decimal UnitPrice { get; set; }
        public int CurrencyId { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
