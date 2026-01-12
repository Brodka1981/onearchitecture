using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceCreateMatchCriteriaRequest
    {
        public PassiveInvoiceProvider ProviderId { get; set; }
        public PassiveInvoiceEntryType EntryTypeId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        public string OperatorName { get; set; }
    }
}
