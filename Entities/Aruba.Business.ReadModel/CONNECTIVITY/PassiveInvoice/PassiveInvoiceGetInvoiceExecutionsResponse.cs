using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetInvoiceExecutionsResponse
    {
        public int CurrentPage { get; set; }
        public int TotalRows { get; set; }
        public List<PassiveInvoiceGetInvoiceExecutionResponse> Rows { get; set; }
    }
}
