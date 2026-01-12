using System.Collections.Generic;

namespace Aruba.Business.ReadModel.INVOICE
{
    public class GetRejectedInvoiceDataResponse
    {
        public InvoiceData InvoiceData { get; set; }
        public int[] Orders { get; set; }

        public List<InvoiceService> Services { get; set; }
    }
}