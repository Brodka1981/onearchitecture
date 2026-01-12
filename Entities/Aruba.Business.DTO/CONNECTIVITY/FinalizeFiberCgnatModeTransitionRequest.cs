namespace Aruba.Business.DTO
{
    public class FinalizeFiberCgnatModeTransitionRequest
    {
        public int ServiceId { get; set; }
        public int? ProvisioningLockId { get; set; }
    }
}