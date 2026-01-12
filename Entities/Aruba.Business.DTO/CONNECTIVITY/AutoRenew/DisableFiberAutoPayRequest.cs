namespace Aruba.Business.DTO
{
    public class DisableFiberAutoPayRequest
    {
        public int ServiceId { get; set; }
        public bool IsRevoked { get; set; }
        public string Operator { get; set; }
    }
}
