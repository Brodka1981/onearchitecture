using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Snippets.Operations
{
    public class OPPutSnippet : OperationBase<DTO.PutSnippet, 
        RM.WFPutSnippetResult, NullWorkflowOperationValidator<DTO.PutSnippet>>
    {
        public OPPutSnippet(DTO.PutSnippet parameter) : base(parameter)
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
            var updatedReleases = modelInterface.PutSnippet(Parameter.SnippetID,
                Parameter.SnippetName,
                Parameter.Description,
                Parameter.Snippet,
                Parameter.Note,
                UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutSnippet,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    snippet = Parameter.SnippetName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFPutSnippetResult()
            {
                Success = true,
            };
        }
    }
}
