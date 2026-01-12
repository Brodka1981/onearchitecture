using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.Workflow.Notifications.Notifications
{
    public class WFReenqueDeliveryData : WorkflowBase<object,
        RM.WFReenqueDeliveryDataResult, NullWorkflowOperationValidator<object>>
    {
        public WFReenqueDeliveryData(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse
        {
            get { return false; }
        }

        public override bool CanRetry
        {
            get { return false; }
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }

        public override void ExecuteNextWorkflowAsync()
        {
            var model = new NOTIFICATIONV2_ModelInterface(UserContext);
            RM.DeliveryDataToBeQueued deliveryDataToBeQueued = null;

            while ((deliveryDataToBeQueued = model.PeekDeliveryDataToBeQueued()) != null)
            {
                var opSendNotificationInternal = new DTO.OPSendNotification
                {
                    ChannelID = deliveryDataToBeQueued.ChannelID,
                    DeliveryDataID = deliveryDataToBeQueued.DeliveryDataID,
                    NotificationEventID = deliveryDataToBeQueued.NotificationEventID,
                    ServiceTypeID = deliveryDataToBeQueued.ServiceTypeID,
                    CertificationType = deliveryDataToBeQueued.CertificationType
                };

                new SendNotificationBL(model).Dispatch(opSendNotificationInternal, deliveryDataToBeQueued.QueueID,(request)=>
                    {
                        var response = ExecuteWorkflowAsync<DTO.OPSendNotification>(
                                        workflowClassAssembly: request.WorkflowClassAssembly,
                                        workflowClassName: request.WorkflowClassName,
                                        par: request.Value,
                                        isVolatile: request.IsVolatile);

                        return new SendNotificationBL.DispatchExecuteResponse
                        {
                            Success = response.Success,
                            MessageId = response.MessageId
                        };
                    });
            }
        }
    }
}
