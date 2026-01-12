namespace Aruba.Business.DTO
{
    public class FiberServiceEmptyInterventionCreatePinRequest
    {
        public int ServiceId { get; set; }
        public string OperatorReason { get; set; }
        public string OperatorName { get; set; }
        public bool IsAuthorized { get; set; }
    }
}