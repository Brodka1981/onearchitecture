using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetTemplateEntriesResponse
    {
        public int CurrentPage { get; set; }
        public int TotalRows { get; set; }
        public List<PassiveInvoiceGetTemplateEntryResponse> Rows { get; set; }
    }
}
