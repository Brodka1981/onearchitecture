using Aruba.Interfaces.DeliveryProvider.Interfaces;
using System.Collections.Generic;

namespace Aruba.Interfaces.DeliveryProvider.Entities
{
    public class Message : IMessage
    {
        public MessageFormats Format { get; set; }
        public string Sender { get; set; }
        public string Recipient { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public Attachment[] Attachments { get; set; }
        public EmbeddedResource[] EmbeddedResources { get; set; }
        public List<string> ReplyToList { get; set; }
    }
}
