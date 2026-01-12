using Aruba.Interfaces.DeliveryProvider.Entities;

namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public interface ISendNotificationOperationsEventListener
    {
        void OnBeforeSending(int retries);

        void OnAfterSending();

        void OnErrorSending(DeliveryProviderError deliveryProviderError, string errorMessage,
            bool blockSendRetries);

        void OnAfterMessageContentDecoded(string newContent);

        void OnAfterMessageTitleDecoded(string newTitle);
    }
}
