using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetMatchCriteriasParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public PassiveInvoiceProvider? ProviderId { get; set; }
        public PassiveInvoiceEntryType? EntryTypeId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
