using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetTemplateEntriesParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TemplateId { get; set; }
        public PassiveInvoiceEntryType? EntryTypeId { get; set; }
        public string Code { get; set; }
        public DateTime? ValidityStart { get; set; }
        public DateTime? ValidityEnd { get; set; }
        public decimal? UnitPriceStart { get; set; }
        public decimal? UnitPriceEnd { get; set; }
        public int? ExclusionId { get; set; }
        public int? Priority { get; set; }
    }
}
