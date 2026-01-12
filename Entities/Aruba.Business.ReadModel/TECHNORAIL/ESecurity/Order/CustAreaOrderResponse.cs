namespace Aruba.Business.ReadModel
{
    public class CustAreaOrderResponse
    {
        public bool Succeeded { get; set; }
        public string ErrorMessage { get; set; }
        public int? OrderId { get; set; }
    }
}
