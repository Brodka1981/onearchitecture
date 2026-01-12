using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.DTO
{
    public class PiracyShieldAgentProcessItemsRequest
    {
        public string Values { get; set; }
        public PiracyShieldAgentProcessingStatuses ProcessingStatus { get; set; }
    }
}
