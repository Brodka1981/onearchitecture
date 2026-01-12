namespace Aruba.Business.DTO
{
    public class FiberStaticIpv4DeactivationRequest
    {
        public int ServiceId { get; set; }
        public string Operator { get; set; }
        public bool IsCustomerRequest { get; set; }
    }
}