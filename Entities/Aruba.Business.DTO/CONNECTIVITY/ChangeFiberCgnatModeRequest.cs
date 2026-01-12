namespace Aruba.Business.DTO
{
    public class ChangeFiberCgnatModeRequest
    {
        public int ServiceId { get; set; }
        public bool Enable { get; set; }
        public string Operator { get; set; }
        public string Note { get; set; }
    }
}