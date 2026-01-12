using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetMatchCriteriasResponse
    {
        public int CurrentPage { get; set; }
        public int TotalRows { get; set; }
        public List<PassiveInvoiceGetMatchCriteriaResponse> Rows { get; set; }
    }
}
