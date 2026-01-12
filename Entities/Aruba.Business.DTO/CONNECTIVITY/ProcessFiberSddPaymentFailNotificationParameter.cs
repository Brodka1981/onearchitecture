namespace Aruba.Business.DTO
{
    public class ProcessFiberSddPaymentFailNotificationParameter
    {
        public int MinDaysAfterPaymentEnqueue { get; set; }
        public int? MaxDaysAfterPaymentEnqueue { get; set; }
    }
}