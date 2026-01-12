using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class DeleteEntryValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceDeleteEntryRequest>
    {
        public DeleteEntryValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceDeleteEntryRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.Id <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYIDNOTSPECIFIED);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            var entry = deliveryReadModelInterface.PassiveInvoiceGetEntry(request.Id);
            if (entry == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYNOTEXIST);
            }

            if (!deliveryReadModelInterface.PassiveInvoiceEntryCanDelete(request.Id))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}
