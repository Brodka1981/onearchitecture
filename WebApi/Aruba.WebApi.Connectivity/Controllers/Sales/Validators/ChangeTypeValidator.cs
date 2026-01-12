using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.Sales.Validators
{
    public class ChangeTypeValidator : ApiControllerValidatorBase<DTO.ChangeFiberTypeRequest>
    {
        private const int NoteMaxLength = 1000;

        public ChangeTypeValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ChangeFiberTypeRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }

            if (!request.IsSimulated && request.Note != null && request.Note.Length > NoteMaxLength)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGESERVICETYPE_NOTETOOLONG.AddPar(NoteMaxLength));
            }
        }
    }
}