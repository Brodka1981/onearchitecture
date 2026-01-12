namespace Aruba.Business.DTO
{
    public class FiberServicePurchaseContextRequest
    {
        public Enums.FiberServiceProvider Provider { get; set; }
        public string ActivationBuildingId { get; set; }
        public long? ActivationEgonAddressNumberId { get; set; }
    }
}