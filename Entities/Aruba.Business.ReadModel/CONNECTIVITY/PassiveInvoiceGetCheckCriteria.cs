namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetCheckCriteria
    {
        public int PassiveInvoiceCheckCriteriaId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsImplicit { get; set; }
        public string CheckerClassName { get; set; }
    }
}
