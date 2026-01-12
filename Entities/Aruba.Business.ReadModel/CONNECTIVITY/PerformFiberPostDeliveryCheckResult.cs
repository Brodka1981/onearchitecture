namespace Aruba.Business.ReadModel
{
    public class PerformFiberPostDeliveryCheckResult
    {
        public bool IsAcsChecked { get; set; }
        public bool IsAcsOk { get; set; }
        public bool IsRadiusChecked { get; set; }
        public bool IsRadiusOk { get; set; }
    }
}