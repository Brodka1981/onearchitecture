using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceDetail
    {
        public int InvoiceId { get; set; }
        public List<PassiveInvoiceGetInvoiceExecution> Executions { get; set; }
        public List<PassiveInvoiceGetInvoiceItem> Items { get; set; }
    }
}
