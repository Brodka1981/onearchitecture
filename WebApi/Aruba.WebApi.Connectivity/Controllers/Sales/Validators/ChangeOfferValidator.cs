using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Connectivity.Controllers.Sales.Validators
{
    public class ChangeOfferValidator : ApiControllerValidatorBase<DTO.ChangeFiberOfferRequest>
    {
        private const int NoteMaxLength = 1000;

        public ChangeOfferValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.ChangeFiberOfferRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_SERVICENOTSPECIFIED);
            }

            if (request.Note != null && request.Note.Length > NoteMaxLength)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CHANGEOFFER_NOTETOOLONG.AddPar(NoteMaxLength));
            }
        }
    }
}