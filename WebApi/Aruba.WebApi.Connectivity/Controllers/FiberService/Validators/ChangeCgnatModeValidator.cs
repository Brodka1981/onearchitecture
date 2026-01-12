using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class ChangeCgnatModeValidator : ApiControllerValidatorBase<DTO.ChangeFiberCgnatModeRequest>
    {
        private const int NoteMaxLength = 1000;

        public ChangeCgnatModeValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ChangeFiberCgnatModeRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }

            if (request.Note?.Length > NoteMaxLength)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_NOTETOOLONG.AddPar(NoteMaxLength));
            }
        }
    }
}