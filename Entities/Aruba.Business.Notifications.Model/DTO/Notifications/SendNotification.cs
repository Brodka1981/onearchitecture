using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class SendNotification
    {
        public string SenderCustom { get; set; }
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string LanguageIsoCode { get; set; }
        public string ReplyTo { get; set; } = null;
        public List<string> Addresses { get; set; }
        public List<Recipient> Recipients { get; set; }
        public SendNotificationParametersCollection Parameters { get; set; }
        public List<Guid> Attachments { get; set; }
        public AdditionalInfo AdditionalInfo { get; set; }
        public JObject CustomInfo { get; set; }
    }
}
