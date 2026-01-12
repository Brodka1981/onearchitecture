using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetEntriesParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public PassiveInvoiceProvider? ProviderId { get; set; }
        public PassiveInvoiceEntryType? EntryTypeId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime? ValidityStart { get; set; }
        public DateTime? ValidityEnd { get; set; }
        public decimal? UnitPriceStart { get; set; }
        public decimal? UnitPriceEnd { get; set; }
        public int? CurrencyId { get; set; }
    }
}
