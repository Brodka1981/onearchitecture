using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetEntry
    {
        public int PassiveInvoiceEntryId { get; set; }
        public PassiveInvoiceProvider PassiveInvoiceProviderId { get; set; }
        public PassiveInvoiceEntryType PassiveInvoiceEntryTypeId { get; set; }
        public PassiveInvoiceEntryTemporalType EntryTemporalTypeId { get; set; }
        public PassiveInvoiceEntryMode? EntryModeId { get; set; }
        public int? EntryBoundsStyleId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public System.DateTime ValidityStart { get; set; }
        public System.DateTime ValidityEnd { get; set; }
        public decimal UnitPrice { get; set; }
        public int CurrencyId { get; set; }
        public System.DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
    }
}
