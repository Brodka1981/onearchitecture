using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetTemplateEntries
    {
        public int PassiveInvoiceTemplateEntryId { get; set; }
        public int PassiveInvoiceTemplateId { get; set; }
        public int PassiveInvoiceEntryId { get; set; }
        public PassiveInvoiceEntryType PassiveInvoiceEntryTypeId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime ValidityStart { get; set; }
        public DateTime ValidityEnd { get; set; }
        public decimal UnitPrice { get; set; }
        public int Priority { get; set; }
        public int CurrencyId { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? LastModificationOnUtc { get; set; }
        public string LastModificationByUser { get; set; }
    }
}
