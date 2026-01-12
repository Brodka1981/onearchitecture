namespace Aruba.Business.DTO
{
    public class ConnectivityOrderAutoPayNotification
    {
        public int OrderId { get; set; }
        public int? DeviceType { get; set; }
        public int? DeviceId { get; set; }
        public decimal? PaymentAmount { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}