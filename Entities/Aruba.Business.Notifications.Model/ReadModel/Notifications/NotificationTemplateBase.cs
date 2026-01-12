using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationTemplateBase
    {
        public int NotificationID { get; set; }
        public int LanguageID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public bool WrongParameters { get; set; }
        public bool WrongResources { get; set; }
        public bool WrongSnippets { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public int StatusID { get; set; }
        public string Note { get; set; }
    }
}