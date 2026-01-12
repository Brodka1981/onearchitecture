using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceGetType
    {
        public int PassiveInvoiceTypeId { get; set; }
        public PassiveInvoiceProvider PassiveInvoiceProviderId { get; set; }
        public string Name { get; set; }
        public string EtlClassName { get; set; }
    }
}
