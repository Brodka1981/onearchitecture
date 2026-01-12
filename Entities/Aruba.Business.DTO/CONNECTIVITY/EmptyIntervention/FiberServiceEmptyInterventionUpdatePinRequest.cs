using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class FiberServiceEmptyInterventionUpdatePinRequest
    {
        public int Id { get; set; }
        public FiberServiceEmptyInterventionPinStatuses Status { get; set; }
        public string OperatorReason { get; set; }
        public string OperatorName { get; set; }
    }
}