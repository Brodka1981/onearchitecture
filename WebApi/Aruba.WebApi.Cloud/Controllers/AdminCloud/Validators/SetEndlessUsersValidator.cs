using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Interfaces.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.AdminCloud.Validators
{
    public class SetEndlessUsersValidator : ApiControllerValidatorBase<DTO.SetEndlessUserRequest>
    {
        public SetEndlessUsersValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.SetEndlessUserRequest request)
        {
            if(request == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ENDLESSUSERS_NULL_REQUEST);
            if (string.IsNullOrWhiteSpace(request.Note))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ENDLESSUSERS_MISSINGNOTE);
            if (string.IsNullOrWhiteSpace(request.OperatorName))
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ENDLESSUSERS_MISSINGOPERATOR);


            TECHNO_CLOUD_ReadModelInterface TechnoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);
            var aruCC = TechnoCloudRMI.GetCloudComputingByUserID(request.UserId);

            if (aruCC == null)
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CUSTOMER_CLOUD_DOES_NOT_EXIST);
        }
    }
}