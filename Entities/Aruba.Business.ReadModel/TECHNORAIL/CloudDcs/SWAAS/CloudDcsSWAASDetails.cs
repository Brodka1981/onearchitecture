namespace Aruba.Business.ReadModel
{
    public class CloudDcsSWAASDetails : CloudDcsSwitchDetails
    {
        public bool UpgradeAllowed { get; set; }
        public bool RenewUpgradeAllowed { get; set; }
        public int? MaxAvailability { get; set; }
    }

}
