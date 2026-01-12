using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetTemplateEntryCheckCriteriaParameterValue
    {
        public int PassiveInvoiceTemplateEntryId { get; set; }
        public int PassiveInvoiceCheckCriteriaId { get; set; }
        public int PassiveInvoiceCheckCriteriaParameterId { get; set; }
        public int PassiveInvoiceCheckCriteriaParameterValueId { get; set; }
        public PassiveInvoiceCheckCriteriaValue PassiveInvoiceCheckCriteriaValueId { get; set; }
    }
}
