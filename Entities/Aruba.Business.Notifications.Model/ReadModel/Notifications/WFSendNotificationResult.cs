namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class WFSendNotificationResult
    {
        public bool Success { get; set; }
        public string Errors { get; set; }
        public string ProviderResponse { get; set; }
    }
}
