using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;

namespace Aruba.WebApi.Client.Notifications
{
    internal class SendNotification
    {
        public string ServiceTypeCode { get; set; }
        public string NotificationTypeCode { get; set; }
        public string LanguageIsoCode { get; set; }
        public List<Recipient> Recipients { get; set; }
        public List<string> Addresses { get; set; }
        public List<Parameter> Parameters { get; set; }
        public List<Guid> Attachments { get; set; }
        public AdditionalInfo AdditionalInfo { get; set; }
        public JObject CustomInfo { get; set; }
    }
}
