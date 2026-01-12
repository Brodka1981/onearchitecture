namespace Aruba.Business.DTO
{
    public class CloudRephraseOrder
    {
        public int OrderID { get; set; }
        public decimal Amount { get; set; }
        public string VatRateCode { get; set; }
        public string Operator { get; set; }
    }
}
