using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetTemplatesParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public PassiveInvoiceProvider? ProviderId { get; set; }
        public bool? HasExclusions { get; set; }
    }
}
