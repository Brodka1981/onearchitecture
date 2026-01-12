using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ProcessFiberParentalControlSettingsResult
    {
        public int ToProcess { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<ProcessFiberParentalControlSettingProcessingResult> Details { get; set; }
    }

    public class ProcessFiberParentalControlSettingProcessingResult
    {
        public int SettingId { get; set; }
        public int ServiceId { get; set; }
        public string Details { get; set; }
    }
}