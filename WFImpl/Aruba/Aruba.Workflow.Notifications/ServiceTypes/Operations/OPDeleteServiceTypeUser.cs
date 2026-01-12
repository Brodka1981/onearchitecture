using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.ServiceTypes.Operations
{
    public class OPDeleteServiceTypeUser : OperationBase<DTO.DeleteServiceTypeUserInternal, RM.WFDeleteServiceTypeUserResult, NullWorkflowOperationValidator<DTO.DeleteServiceTypeUserInternal>>
    {
        public OPDeleteServiceTypeUser(DTO.DeleteServiceTypeUserInternal parameter) : base(parameter)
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

            var serviceTypeUser = modelInterface.GetServiceTypeUser(Parameter.ServiceTypeUserID);
            
            modelInterface.DeleteServiceTypeUser(Parameter.ServiceTypeUserID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteServiceTypeUser,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    serviceType = serviceTypeUser.ServiceTypeCode,
                    serviceTypeUser = serviceTypeUser.Username
                });

            Result = new RM.WFDeleteServiceTypeUserResult()
            {
                Success = true,
                DeletedID = Parameter.ServiceTypeUserID
            };
        }
    }
}
