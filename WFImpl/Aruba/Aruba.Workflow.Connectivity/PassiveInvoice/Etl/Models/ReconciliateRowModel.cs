using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public class ReconciliateRowModel
    {
        public int InvoiceId { get; set; }
        public int InvoiceItemId { get; set; }

        public NormalizedData Normalized { get; set; }
        public Dictionary<string, string> CustomData { get; set; }

        public int MatchedTemplateEntryId { get; set; }
        public int MatchedEntryId { get; set; }
    }
}
