using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.ServiceTypes.Operations
{
    public class OPPostServiceTypeUser : OperationBase<DTO.PostServiceTypeUser, RM.WFPostServiceTypeUserResult, NullWorkflowOperationValidator<DTO.PostServiceTypeUser>>
    {
        public OPPostServiceTypeUser(DTO.PostServiceTypeUser parameter) : base(parameter)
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
            var insertedID = modelInterface.PostServiceTypeUser(Parameter.ServiceTypeID, Parameter.Username, UserContext.UserName);

            var serviceType = modelInterface.GetServiceTypeDetails(Parameter.ServiceTypeID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostServiceTypeUser,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    serviceType = serviceType.ServiceTypeCode,
                    serviceTypeUser = Parameter.Username
                });

            Result = new RM.WFPostServiceTypeUserResult()
            {
                Success = true,
                InsertedID = insertedID
            };
        }
    }
}
