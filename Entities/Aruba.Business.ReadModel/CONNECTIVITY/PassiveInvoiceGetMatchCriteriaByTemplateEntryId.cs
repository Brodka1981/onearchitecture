namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetMatchCriteriaByTemplateEntryId
    {
        public int PassiveInvoiceTemplateEntryId { get; set; }
        public int PassiveInvoiceMatchCriteriaId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
