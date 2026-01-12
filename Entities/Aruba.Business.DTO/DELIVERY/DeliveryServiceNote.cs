namespace Aruba.Business.DTO
{
    public class DeliveryServiceNote
    {
        public int ServiceId { get; set; }
        public string Content { get; set; }
        public int Priority { get; set; }
        public string CreatedBy { get; set; }
    }
}