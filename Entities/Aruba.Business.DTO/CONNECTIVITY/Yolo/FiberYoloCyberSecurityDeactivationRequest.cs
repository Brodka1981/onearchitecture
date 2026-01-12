namespace Aruba.Business.DTO
{
    public class FiberYoloCyberSecurityDeactivationRequest
    {
        public int FiberServiceId { get; set; }
        public string Operator { get; set; }
        public bool IsCustomerRequest { get; set; }
    }
}