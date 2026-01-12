namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class RejectedDraftInfo
    {
        public NotificationTemplateDraft Draft { get; set; }
        public string ErrorMessage { get; set; }
    }
}
