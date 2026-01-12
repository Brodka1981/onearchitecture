namespace Aruba.Business.DTO.ESecurity
{
    public class PaymentReminderMailResult
    {
        public bool Success { get; set; }
        public string MultiOrderId { get; set; }
        public int? OrderId { get; set; }
        public int ServiceId { get; set; }
        public int AnagraficId { get; set; }
        public int Interval { get; set; }
        public string ErrorMessage { get; set; }
    }
}
