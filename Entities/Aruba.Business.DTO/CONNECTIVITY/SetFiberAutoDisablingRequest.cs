namespace Aruba.Business.DTO
{
    public class SetFiberAutoDisablingRequest
    {
        public int ServiceId { get; set; }
        public bool? IsAutoSuspensionEnabled { get; set; }
        public bool? IsAutoDeactivationEnabled { get; set; }
    }
}