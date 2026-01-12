using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class CreateTemplateEntryValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceCreateTemplateEntryRequest>
    {
        public CreateTemplateEntryValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceCreateTemplateEntryRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            // Template
            if (request.TemplateId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEIDNOTSPECIFIED);
            }

            var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(request.TemplateId);
            if (template == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATENOTEXIST);
            }

            // EntryType
            sharedValidations.ValidateEntryType(request.EntryTypeId);

            // Entry
            if (request.EntryId <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYIDNOTSPECIFIED);
            }

            // Priority
            sharedValidations.ValidatePriority(request.Priority);

            // Entry
            var entry = deliveryReadModelInterface.PassiveInvoiceGetEntry(request.EntryId);
            if (entry == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYNOTEXIST);
            }

            if (entry.PassiveInvoiceProviderId != template.PassiveInvoiceProviderId)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_ENTRY_PROVIDERIDMISMATCH);
            }

            if ((PassiveInvoiceEntryType)entry.PassiveInvoiceEntryTypeId != request.EntryTypeId)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_ENTRY_ENTRYTYPEIDMISMATCH);
            }

            // MatchCriteria
            sharedValidations.ValidateTemplateEntryMatchCriterias(template.PassiveInvoiceProviderId, request.EntryTypeId, request.MatchCriteriaIds);

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            // EntryId duplicated
            var templateEntries = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntries(request.TemplateId);

            if (templateEntries.Any(x => x.PassiveInvoiceEntryId == request.EntryId && x.Priority == request.Priority))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_ENTRYALREADYEXIST);
            }

            foreach (var templateEntry in templateEntries)
            {
                if (templateEntry.Priority == request.Priority)
                {
                    var matchCriterias = deliveryReadModelInterface.PassiveInvoiceGetMatchCriteriasByTemplateEntryId(templateEntry.PassiveInvoiceTemplateEntryId);
                    if (matchCriterias.Select(mc => mc.PassiveInvoiceMatchCriteriaId).SequenceEqual(request.MatchCriteriaIds))
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_ENTRY_MATCHCRITERIAMISMATCH);
                    }
                }
            }

            // ReconciliationExclusions
            sharedValidations.ValidateTemplateEntryReconciliationExclusions(request.ExclusionIds);

            // CheckCriterias
            sharedValidations.ValidateTemplateEntryCheckCriterias(template.PassiveInvoiceProviderId, request.CheckCriterias);

            // OperatorName
            sharedValidations.ValidateOperatorName(request.OperatorName);

            // CanEdit
            if (!deliveryReadModelInterface.PassiveInvoiceTemplateEntryCanAddOrEdit(request.TemplateId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}
