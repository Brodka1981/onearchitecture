using System.Collections.Generic;

namespace Aruba.Business.DTO.Connectivity.Invoices
{
    public class PassiveInvoiceProvider
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<PassiveInvoiceEntryType> EntryTypes { get; set; }
        public List<PassiveInvoiceTemplateType> TemplateTypes { get; set; }
    }
}
