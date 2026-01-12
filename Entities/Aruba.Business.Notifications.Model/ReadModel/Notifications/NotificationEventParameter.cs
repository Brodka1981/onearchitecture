using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationEventParameter
    {
        public long NotificationEventID { get; set; }
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }
        public int ParameterTypeID { get; set; }
        public bool ToObfuscate { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
    }
}
