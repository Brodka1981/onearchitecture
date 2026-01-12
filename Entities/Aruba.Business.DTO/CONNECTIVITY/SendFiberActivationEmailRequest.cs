namespace Aruba.Business.DTO
{
    public class SendFiberActivationEmailRequest
    {
        public int ServiceId { get; set; }
        public string Operator { get; set; }
        public bool ForceNotification { get; set; }
    }
}