namespace Aruba.Business.ReadModel
{ 
    public class SetOrderDetailsResponse
    {
        public decimal BillingReportsTotal { get; set; }
        public decimal? ExpectedAmount { get; set; }
        public decimal? OrderTotalPrice { get; set; }
        public string C004OrderDetails { get; set; }
    }
}
