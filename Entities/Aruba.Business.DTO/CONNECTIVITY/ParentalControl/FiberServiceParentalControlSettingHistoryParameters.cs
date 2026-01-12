namespace Aruba.Business.DTO
{
    public class FiberServiceParentalControlSettingHistoryParameters
    {
        public int ServiceId { get; set; }
        public int? SettingIdLowerThan { get; set; }
        public int ResultsLimit { get; set; }
    }
}