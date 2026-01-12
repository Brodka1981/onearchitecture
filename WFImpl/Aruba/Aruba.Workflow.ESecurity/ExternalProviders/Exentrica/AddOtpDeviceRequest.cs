namespace Aruba.Workflow.ESecurity.ExternalProviders.Exentrica
{
    public class AddOtpDeviceRequest
    {
        public AidpDeviceType   DeviceType { get; internal set; }
        public int              DurationInYears { get; internal set; }
        public string           IdentityId { get; internal set; }
    }
}
