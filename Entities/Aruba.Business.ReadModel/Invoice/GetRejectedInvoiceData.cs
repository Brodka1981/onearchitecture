using Aruba.Business.ReadModel.Invoice;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.INVOICE
{
    public class GetRejectedInvoiceData
    {
        public RejectedInvoiceData InvoiceData { get; set; }
        public List<InvoiceOrder> Orders { get; set; }
        public List<Service> Services { get; set; }
    }
}