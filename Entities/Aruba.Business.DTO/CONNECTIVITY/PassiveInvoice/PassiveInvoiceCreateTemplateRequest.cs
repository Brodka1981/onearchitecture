using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceCreateTemplateRequest
    {
        public int TemplateTypeId { get; set; }
        public PassiveInvoiceProvider ProviderId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string OperatorName { get; set; }
    }
}
