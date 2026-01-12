using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class SendingDeliveryData
    {
        public long DeliveryDataID { get; set; }
        public long NotificationEventID { get; set; }
        public int StatusID { get; set; }
        public int ChannelID { get; set; }
        public int FormatID { get; set; }
        public int LanguageID { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public string NotRenderedTemplatedTitle { get; set; }
        public string NotRenderedTemplatedContent { get; set; }
        public string Attachments { get; set; }
        public int Retries { get; set; }
        public int MaxRetries { get; set; }
        public int ParentMessageID { get; set; }
        public CertificationTypes CertificationType { get; set; }
        public string LanguageIsoCode { get; set; }
        public string Error { get; set; }
        public string BaseTemplatedContent { get; set; }
        public string ReplyTo { get; set; }
    }
}
