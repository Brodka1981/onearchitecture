using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPutNotificationQueue
        : OperationBase<DTO.PutNotificationQueue,
                        RM.WFPutNotificationQueueResult,
                        NullWorkflowOperationValidator<DTO.PutNotificationQueue>>
    {
        public OPPutNotificationQueue(DTO.PutNotificationQueue parameter) : base(parameter)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);
            modelInterface.PutNotificationQueue(
                Parameter.NotificationID,
                Parameter.QueueID
                );

            Result = new RM.WFPutNotificationQueueResult()
            {
                Success = true,
            };
        }
    }
}
