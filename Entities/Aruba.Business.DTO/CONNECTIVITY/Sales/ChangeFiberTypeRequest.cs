using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class ChangeFiberTypeRequest
    {
        public int ServiceId { get; set; }
        public bool IsSimulated { get; set; }
        public FiberServiceType DestinationType { get; set; }
        public string Operator { get; set; }
        public string Note { get; set; }
    }
}