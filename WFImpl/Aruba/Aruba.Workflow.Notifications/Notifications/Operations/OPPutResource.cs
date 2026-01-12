using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPutResource
        : OperationBase<DTO.PutResource,
                        RM.WFPutResourceResult, 
                        NullWorkflowOperationValidator<DTO.PutResource>>
    {
        public OPPutResource(DTO.PutResource parameter) : base(parameter)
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
            var updatedReleases = modelInterface.PutResource(Parameter.ResourceID, Parameter.ResourceName, Parameter.ResourceUrl);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutResource,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    resource = Parameter.ResourceName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFPutResourceResult()
            {
                Success = true
            };
        }
    }
}
