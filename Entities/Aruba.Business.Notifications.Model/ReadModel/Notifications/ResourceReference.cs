using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class ResourceReference
    {
        public ResourceReferenceType Type { get; set; }
        public int? MasterTemplateID { get; set; }
        public int? NotificationID { get; set; }
        public int? LanguageID { get; set; }
        public int? ChannelID { get; set; }
        public string MasterTemplateName { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public int StatusID { get; set; }
        public string Description { get; set; }
    }
}
