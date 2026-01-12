namespace Aruba.Business.ReadModel
{
    public class SmsOrderResult
    {
        public int OrderID { get; set; }
        public int SmsQuantity { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal? TotalAmount { get; set; }
        public int ServiceID { get; set; }
    }
}