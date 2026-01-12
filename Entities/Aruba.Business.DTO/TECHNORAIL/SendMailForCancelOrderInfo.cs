namespace Aruba.Business.DTO
{
    public class SendMailForCancelOrderInfo
    {
        public string OrderId { get; set; }
        public int CustomerId { get; set; }
    }

    public class SendMailForCancelOrderResult
    {
        public bool Result { get; set; }
    }
}
