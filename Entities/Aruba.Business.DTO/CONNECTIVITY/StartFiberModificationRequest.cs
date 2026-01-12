namespace Aruba.Business.DTO
{
    public class StartFiberModificationRequest
    {
        public int ServiceId { get; set; }
        public int? ModificationOrderId { get; set; }
        public string Operator { get; set; }
    }
}