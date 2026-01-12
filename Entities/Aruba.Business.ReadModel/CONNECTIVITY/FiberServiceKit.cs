namespace Aruba.Business.ReadModel
{
    public class FiberServiceKit
    {
        public string Kit { get; set; }
        public string PrimaryNasIdentifier { get; set; }
        public string SecondaryNasIdentifier { get; set; }
        public string UserPort { get; set; }
        public string ProvisioningPort { get; set; }
        public bool IsPacPalEnabled { get; set; }
    }
}
