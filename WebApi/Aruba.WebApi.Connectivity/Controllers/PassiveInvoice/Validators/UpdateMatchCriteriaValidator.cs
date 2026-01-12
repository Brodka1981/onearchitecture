using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class UpdateMatchCriteriaValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceUpdateMatchCriteriaRequest>
    {
        public UpdateMatchCriteriaValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceUpdateMatchCriteriaRequest request)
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

            var matchCriteria = deliveryReadModelInterface.PassiveInvoiceGetMatchCriteria(request.Id);
            if (matchCriteria == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIANOTEXIST);
            }

            // Provider
            sharedValidations.ValidateProvider(request.ProviderId);

            // EntryTyper
            sharedValidations.ValidateEntryType(request.EntryTypeId);

            if (string.IsNullOrEmpty(request.Name))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIANAMENOTVALID);
            }

            if (string.IsNullOrEmpty(request.Value))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIAVALUENOTVALID);
            }

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            var matchCriterias = deliveryReadModelInterface.PassiveInvoiceGetMatchCriterias(request.ProviderId, request.EntryTypeId, request.Name, null);
            if (matchCriterias.Any(x => x.Name.Equals(request.Name, StringComparison.CurrentCultureIgnoreCase) && x.Value.Equals(request.Value, StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIAALREADYEXIST);
            }

            if (!deliveryReadModelInterface.PassiveInvoiceMatchCriteriaCanEdit(request.Id))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}
