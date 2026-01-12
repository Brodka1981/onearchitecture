using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFSendFiberActivationEmailValidator : WorkflowOperationValidatorBase<DTO.SendFiberActivationEmailRequest>
    {
        public override void Validate(DTO.SendFiberActivationEmailRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(request.ServiceId);
            if (service == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (!request.ForceNotification)
            {
                var notification = new FiberNotification
                {
                    ServiceType = service.FiberServiceOrderCustomerTypeId.GetNotificationServiceType(),
                    Type = NTF.NotificationTypes.ConfAttivazione,
                    Context = new FiberNotification.ContextData
                    {
                        ServiceId = service.ServiceID,
                        OrderId = service.FirstOrderId
                    }
                };

                if (NotificationHelper.IsNotificationSent(notification)) throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONISALREADYSENT);
            }
        }
    }
}