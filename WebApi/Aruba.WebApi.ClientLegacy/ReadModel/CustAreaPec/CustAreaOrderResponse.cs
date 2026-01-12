namespace Aruba.WebApi.ClientLegacy.ReadModel
{
    public class CustAreaOrderResponse
    {
        public bool Succeeded { get; set; }
        public string ErrorMessage { get; set; }
        public int? ErrorCode { get; set; }
        public int OrderId { get; set; }
        public int? ServiceId { get; set; }
    }
}
