namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceTryGetItemMatch
    {
        public int PassiveInvoiceItemId { get; set; }
        public int? MatchedTemplateEntryId { get; set; }
        public int? MatchedEntryId { get; set; }
    }
}
