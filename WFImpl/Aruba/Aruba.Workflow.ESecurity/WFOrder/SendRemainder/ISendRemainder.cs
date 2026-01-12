using Aruba.WebApi.Client.Notifications;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.WFOrder
{
    public interface ISendRemainder
    {
        NotificationTypes GetNotificationType();
        List<Parameter> GetParameters();
        List<Recipient> GetRecipient();
        AdditionalInfo GetAdditionalInfo();
    }
}
