using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class DeleteTemplateEntryValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceDeleteTemplateEntryRequest>
    {
        public DeleteTemplateEntryValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceDeleteTemplateEntryRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            // Template
            if (request.Id <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEENTRYIDNOTSPECIFIED);
            }

            var templateEntry = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntry(request.Id);
            if (templateEntry == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEENTRYNOTEXIST);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            // CanDelete
            if (!deliveryReadModelInterface.PassiveInvoiceTemplateEntryCanDelete(templateEntry.PassiveInvoiceTemplateId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}
