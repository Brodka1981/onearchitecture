using Aruba.Interfaces.DeliveryProvider.Entities;
using System.Collections.Generic;

namespace Aruba.Interfaces.DeliveryProvider.Interfaces
{
    public interface IMessage
    {
        MessageFormats Format { get; set; }
        string Sender { get; set; }
        string Recipient { get; set; }
        string Title { get; set; }
        string Content { get; set; }
        Attachment[] Attachments { get; set; }
        EmbeddedResource[] EmbeddedResources { get; set; }
        List<string> ReplyToList { get; set; }
    }
}
