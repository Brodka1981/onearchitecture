using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.ServiceTypes.Operations
{
    public class OPPostServiceType : OperationBase<DTO.PostServiceType, RM.WFPostServiceTypeResult, NullWorkflowOperationValidator<DTO.PostServiceType>>
    {
        public OPPostServiceType(DTO.PostServiceType parameter) : base(parameter)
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
            var insertedID = modelInterface.PostServiceType(Parameter.ServiceTypeCode, 
                Parameter.Description, Parameter.DeliveryProviders, UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostServiceType,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    serviceType = Parameter.ServiceTypeCode
                });

            Result = new RM.WFPostServiceTypeResult()
            {
                Success = true,
                InsertedID = insertedID
            };
        }
    }
}
