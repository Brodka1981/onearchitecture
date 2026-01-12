using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetEntriesResponse
    {
        public int CurrentPage { get; set; }
        public int TotalRows { get; set; }
        public List<PassiveInvoiceGetEntryResponse> Rows { get; set; }
    }
}
