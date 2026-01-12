namespace Aruba.Business.ReadModel
{
    public class PassiveInvoiceEntryBoundsStyle
    {
        public int PassiveInvoiceEntryBoundsStyleId { get; set; }
        public string Name { get; set; }
        public bool IsLowerIncluded { get; set; }
        public bool IsUpperIncluded { get; set; }
    }
}
