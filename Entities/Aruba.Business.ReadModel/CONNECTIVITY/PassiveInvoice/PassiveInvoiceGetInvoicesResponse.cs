using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetInvoicesResponse
    {
        public int CurrentPage { get; set; }
        public int TotalRows { get; set; }
        public List<PassiveInvoiceGetInvoiceResponse> Rows { get; set; }
    }
}
