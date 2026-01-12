using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceEntryTypeDetails
    {
        public int PassiveInvoiceEntryTypeId { get; set; }
        public string Name { get; set; }
        public PassiveInvoiceEntryTemporalType PassiveInvoiceEntryTemporalTypeId { get; set; }
    }
}
