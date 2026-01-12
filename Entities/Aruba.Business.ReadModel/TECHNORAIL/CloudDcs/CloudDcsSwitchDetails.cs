namespace Aruba.Business.ReadModel
{
    public class CloudDcsSwitchDetails : CloudDcsSwitch
    {
        public string CustomName { get; set; }
        public decimal MonthlyUnitPrice { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public bool AutoRenewAllowed { get; set; } // Is possible to autorenew the service
        public bool RenewAllowed { get; set; }
        public CloudDcsAutoRenewInfo AutoRenewInfo { get; set; }
    }

}
