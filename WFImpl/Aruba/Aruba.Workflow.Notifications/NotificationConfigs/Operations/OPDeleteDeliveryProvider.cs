using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.NotificationConfigs.Operations
{
    public class OPDeleteDeliveryProvider : OperationBase<DTO.DeleteDeliveryProviderInternal, RM.WFDeleteDeliveryProviderResult, NullWorkflowOperationValidator<DTO.DeleteDeliveryProviderInternal>>
    {
        public OPDeleteDeliveryProvider(DTO.DeleteDeliveryProviderInternal parameter) : base(parameter)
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

            var deliveryProvider = modelInterface.GetDeliveryProviderDetails(Parameter.ProviderID);

            modelInterface.DeleteDeliveryProvider(Parameter.ProviderID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteDeliveryProvider,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    deliveryProvider = deliveryProvider.Name
                });
           

            Result = new RM.WFDeleteDeliveryProviderResult()
            {
                Success = true,
                DeletedID = Parameter.ProviderID
            };
        }
    }
}
