namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetExclusionsByTemplateEntryId
    {
        public int PassiveInvoiceTemplateEntryId { get; set; }
        public int PassiveInvoiceReconciliationExclusionId { get; set; }
        public string ShortName { get; set; }
        public string Description { get; set; }
    }
}
