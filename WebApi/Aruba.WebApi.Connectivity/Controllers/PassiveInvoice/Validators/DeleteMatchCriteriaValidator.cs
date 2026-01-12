using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class DeleteMatchCriteriaValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceDeleteMatchCriteriaRequest>
    {
        public DeleteMatchCriteriaValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceDeleteMatchCriteriaRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.Id <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CRITERIAIDNOTSPECIFIED);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            var matchCriteria = deliveryReadModelInterface.PassiveInvoiceGetMatchCriteria(request.Id);
            if (matchCriteria == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIANOTEXIST);
            }

            if (!deliveryReadModelInterface.PassiveInvoiceMatchCriteriaCanDelete(request.Id))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}
