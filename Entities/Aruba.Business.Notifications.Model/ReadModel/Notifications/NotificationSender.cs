using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class NotificationSender
    {
        public int NotificationSenderID { get; set; }
        public int NotificationID { get; set; }
        public int ProviderTypeID { get; set; }
        public int LanguageID { get; set; }
        public string Sender { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
    }
}
