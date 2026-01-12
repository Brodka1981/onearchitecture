namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class MasterTemplateReference
    {        
        public int? NotificationTemplateDraftID { get; set; }
        public int NotificationID { get; set; }
        public MasterTemplateReferenceType Type { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public int StatusID { get; set; }
        public string Description { get; set; }
    }
}
