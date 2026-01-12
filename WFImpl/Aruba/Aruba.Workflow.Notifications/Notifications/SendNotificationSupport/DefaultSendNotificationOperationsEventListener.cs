using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;

namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public sealed class DefaultSendNotificationOperationsEventListener
        : ISendNotificationOperationsEventListener
    {
        private NOTIFICATIONV2_ModelInterface Model { get; }

        private DTO.OPSendNotification Parameter { get; }

        private IWorkflowBase ParentWorkflow { get; }

        public DefaultSendNotificationOperationsEventListener(
            NOTIFICATIONV2_ModelInterface model,
            DTO.OPSendNotification wfParameter,
            IWorkflowBase parentWorkflow)
        {
            Model = model;
            Parameter = wfParameter;
            ParentWorkflow = parentWorkflow;
        }

        public void OnBeforeSending(int retries)
        {
            Model.UpdateSendingDeliveryData(Model.UserContext.UserName,
                deliveryDataID: Parameter.DeliveryDataID,
                parentMessageID: ParentWorkflow.Message.MessageId.GetValueOrDefault(-1),
                retries: retries,
                status: DeliveryStatuses.Delivering);
        }

        public void OnAfterSending()
        {
            Model.UpdateSendingDeliveryData(Model.UserContext.UserName,
                deliveryDataID: Parameter.DeliveryDataID,
                status: DeliveryStatuses.Delivered);
        }

        public void OnAfterMessageContentDecoded(string newContent)
        {
            Model.UpdateContentDeliveryData(Model.UserContext.UserName,
                Parameter.DeliveryDataID.Value,                
                content: newContent,
                title: null);
        }

        public void OnAfterMessageTitleDecoded(string newTitle)
        {
            Model.UpdateContentDeliveryData(Model.UserContext.UserName,
                Parameter.DeliveryDataID.Value,
                content: null,
                title: newTitle);
        }

        public void OnErrorSending(DeliveryProviderError deliveryProviderError, string errorMessage,
            bool blockSendRetries)
        {
            int? retries = null;
            if (blockSendRetries)
            {
                retries = Parameter.MaxRetries;
            }

            Model.UpdateSendingDeliveryData(Model.UserContext.UserName,
                deliveryDataID: Parameter.DeliveryDataID,
                status: DeliveryStatuses.Failed,
                retries: retries,
                error: errorMessage);
        }
    }
}
