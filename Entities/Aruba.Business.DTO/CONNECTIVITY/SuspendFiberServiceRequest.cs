namespace Aruba.Business.DTO
{
    public class SuspendFiberServiceRequest
    {
        public int ServiceId { get; set; }
        public string Operator { get; set; }
        public string Note { get; set; }
        public bool IsAutomaticOperation { get; set; }
    }
}