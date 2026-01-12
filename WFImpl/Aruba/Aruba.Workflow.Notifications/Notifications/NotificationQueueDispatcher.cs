using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;

namespace Aruba.Workflow.Notifications.Notifications
{
    static class NotificationQueueDispatcher
    {
        public static void Dispatch(IWorkflowBase workflow,
            DTO.OPSendNotification sendNotificationDTO, Priority priority)
        {
            string workflowClassName;
            switch (priority)
            {
                case Priority.Low:
                    workflowClassName = "Aruba.Workflow.Notifications.Notifications.WFSendNotificationLow";
                    break;

                case Priority.Medium:
                    workflowClassName = "Aruba.Workflow.Notifications.Notifications.WFSendNotificationMedium";
                    break;

                case Priority.High:
                    workflowClassName = "Aruba.Workflow.Notifications.Notifications.WFSendNotificationHigh";
                    break;

                default:
                    throw new WorkflowOperationException(/* MSG */);
            }
            var wf = workflow.ExecuteWorkflowAsync("Aruba.Workflow.Notifications", workflowClassName, sendNotificationDTO);
            if (wf.Success)
            {
                var model = new NOTIFICATIONV2_ModelInterface(workflow.UserContext);
                model.UpdateDeliveryDataQueueInfo(
                    sendNotificationDTO.DeliveryDataID.Value,
                    wf.MessageId.Value);
            }
        }
    }
}
