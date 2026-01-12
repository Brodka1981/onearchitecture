using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using System;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.MasterTemplates.Operations
{
    public class OPPostMasterTemplate : OperationBase<DTO.PostMasterTemplate,
        RM.WFPostMasterTemplateResult, NullWorkflowOperationValidator<DTO.PostMasterTemplate>>
    {
        public OPPostMasterTemplate(DTO.PostMasterTemplate parameter) : base(parameter)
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

            var updatedReleases = modelInterface.PostMasterTemplate(Parameter.MasterTemplateName,
                Parameter.Description,
                Parameter.TemplateContent,
                Parameter.Note,
                Parameter.GetTemplateResourcesAsPipedString(),
                UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostMasterTemplate,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    masterTemplate = Parameter.MasterTemplateName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFPostMasterTemplateResult()
            {
                Success = true,
            };
        }
    }
}
