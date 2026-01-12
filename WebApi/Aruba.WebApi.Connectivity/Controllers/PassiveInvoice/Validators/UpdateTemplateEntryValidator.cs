using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class UpdateTemplateEntryValidator : ApiControllerValidatorBase<DTO.PassiveInvoiceUpdateTemplateEntryRequest>
    {
        public UpdateTemplateEntryValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.PassiveInvoiceUpdateTemplateEntryRequest request)
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);
            var sharedValidations = new SharedValidations(deliveryReadModelInterface);

            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            // Template Entry
            if (request.Id < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEENTRYIDNOTSPECIFIED);
            }

            var templateEntry = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntry(request.Id);
            if (templateEntry == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATEENTRYNOTEXIST);
            }

            // EntryTyper
            sharedValidations.ValidateEntryType(request.EntryTypeId);

            // Entry
            if (request.EntryId < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYIDNOTSPECIFIED);
            }

            var entry = deliveryReadModelInterface.PassiveInvoiceGetEntry(request.EntryId);
            if (entry == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYNOTEXIST);
            }

            // Priority
            sharedValidations.ValidatePriority(request.Priority);

            var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(templateEntry.PassiveInvoiceTemplateId);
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

            //ReconciliationExclusions
            sharedValidations.ValidateTemplateEntryReconciliationExclusions(request.ExclusionIds);

            // EntryId duplicated (except myself)
            var templateEntries = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntries(templateEntry.PassiveInvoiceTemplateId)
             .Where(x => x.PassiveInvoiceTemplateEntryId != request.Id);

            if (templateEntries.Any(x => x.PassiveInvoiceEntryId == request.EntryId && x.Priority == request.Priority))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_ENTRYALREADYEXIST);
            }

            foreach (var templateEntryCurrent in templateEntries)
            {
                if (templateEntryCurrent.PassiveInvoiceEntryId == request.EntryId)
                {
                    continue;
                }

                if (templateEntryCurrent.Priority == request.Priority)
                {
                    var matchCriterias = deliveryReadModelInterface.PassiveInvoiceGetMatchCriteriasByTemplateEntryId(templateEntryCurrent.PassiveInvoiceTemplateEntryId);
                    if (matchCriterias.Select(mc => mc.PassiveInvoiceMatchCriteriaId).SequenceEqual(request.MatchCriteriaIds))
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_ENTRY_MATCHCRITERIAMISMATCH);
                    }
                }
            }

            // CheckCriterias
            sharedValidations.ValidateTemplateEntryCheckCriterias(template.PassiveInvoiceProviderId, request.CheckCriterias);

            // CanEdit
            if (!deliveryReadModelInterface.PassiveInvoiceTemplateEntryCanAddOrEdit(templateEntry.PassiveInvoiceTemplateId))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_READONLY);
            }
        }
    }
}
