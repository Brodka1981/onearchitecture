namespace Aruba.Business.DTO.ESecurity
{
    public class UpdateSubConservationServiceStatusRequest
    {
        public int ServiceID { get; set; }
        public Enums.ServiceStatus Status { get; set; }
    }
}
