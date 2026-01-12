using System.Collections.Generic;

namespace Aruba.Business.DTO.Connectivity.Invoices
{
    public class PassiveInvoiceEntryType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<PassiveInvoiceEntryType> Entries { get; set; }
        public List<PassiveInvoiceTemplateType> MatchCriterias { get; set; }
    }
}
