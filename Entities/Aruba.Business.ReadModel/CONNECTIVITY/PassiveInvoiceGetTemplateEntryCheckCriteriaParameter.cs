using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetTemplateEntryCheckCriteriaParameter
    {
        public int PassiveInvoiceTemplateEntryId { get; set; }
        public int PassiveInvoiceCheckCriteriaId { get; set; }
        public int PassiveInvoiceCheckCriteriaParameterId { get; set; }
        public PassiveInvoiceProvider PassiveInvoiceProviderId { get; set; }
        public PassiveInvoiceCheckCriteriaParameterType PassiveInvoiceCheckCriteriaParameterType { get; set; }
        public string Name { get; set; }
        public PassiveInvoiceCheckCriteriasParameterKind? Kind { get; set; }
    }
}
