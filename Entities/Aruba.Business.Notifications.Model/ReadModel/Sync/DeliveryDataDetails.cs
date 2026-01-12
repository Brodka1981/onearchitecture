namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class DeliveryDataDetails : DeliveryData
    {
        public object CustomInfo { get; set; }
        public string TemplatedContent { get; set; }
        public string Error { get; set; }
        public string ProviderOrderID { get; set; }
        public string DeliveryTime { get; set; }
        public string ProviderStatus { get; set; }
        public string AdditionalProviderStatus { get; set; }
        public bool? IsRead { get; set; }
        public bool? IsFixed { get; set; }
        public bool? IsSuperNews { get; set; }
        public long? NotificationSourceID { get; set; }
    }
}
