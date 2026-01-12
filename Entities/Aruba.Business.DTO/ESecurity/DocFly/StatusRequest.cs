using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class StatusRequest
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public ServiceStatus Status{ get; set; }
    }
}
