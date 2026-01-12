using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceUpdateEntryRequest
    {
        public int Id { get; set; }
        public PassiveInvoiceProvider ProviderId { get; set; }
        public PassiveInvoiceEntryType EntryTypeId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime ValidityStart { get; set; }
        public DateTime ValidityEnd { get; set; }
        public decimal UnitPrice { get; set; }
        public int CurrencyId { get; set; }
        public PassiveInvoiceEntryMode? EntryModeId { get; set; }
        public int? BoundsStyleId { get; set; }
        public string OperatorName { get; set; }
    }
}
