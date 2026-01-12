using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Workflow.Notifications.NotificationConfigs.Operations
{
    public class OPPostDeliveryProvider : OperationBase<DTO.PostDeliveryProvider, RM.WFPostDeliveryProviderResult, NullWorkflowOperationValidator<DTO.PostDeliveryProvider>>
    {
        public OPPostDeliveryProvider(DTO.PostDeliveryProvider parameter) : base(parameter)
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
            var insertedID = modelInterface.PostDeliveryProvider(Parameter.ProviderTypeID, Parameter.Name, Parameter.Description, 
                Parameter.ProviderConfig, (CertificationTypes)Parameter.CertificationTypeID, UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostDeliveryProvider,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    deliveryProvider = Parameter.Name
                });

            Result = new RM.WFPostDeliveryProviderResult()
            {
                Success = true,
                InsertedID = insertedID
            };
        }
    }
}
