namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class GetSendNotificationParameter
    {
        public string ParameterName { get; set; }
        public bool IsMandatory { get; set; }
        public bool ToObfuscate { get; set; }
        public int ParameterTypeID { get; set; }
        public int ServiceTypeID { get; set; }
        public int NotificationID { get; set; }
        public int ChannelID { get; set; }
    }
}
