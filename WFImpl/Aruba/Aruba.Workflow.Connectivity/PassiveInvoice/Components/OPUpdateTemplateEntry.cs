using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPUpdateTemplateEntry : OperationBase<DTO.PassiveInvoiceUpdateTemplateEntryRequest, ReadModel.PassiveInvoiceUpdateTemplateEntryResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceUpdateTemplateEntryRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPUpdateTemplateEntry(DTO.PassiveInvoiceUpdateTemplateEntryRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceUpdateTemplateEntryResponse();

            var templateEntry = deliveryReadModelInterface.PassiveInvoiceGetTemplateEntry(Parameter.Id);
            var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(templateEntry.PassiveInvoiceTemplateId);
            var invoicesToReset = InvoiceHelpers.GetInvoicesToResetFromTemplateId(deliveryReadModelInterface, templateEntry.PassiveInvoiceTemplateId);
            List<PassiveInvoiceDetail> invoicesExecutionToReset = new List<PassiveInvoiceDetail>();
            foreach (var invoice in invoicesToReset)
            {
                invoicesExecutionToReset.Add(InvoiceHelpers.GetInvoiceExecutionToReset(deliveryReadModelInterface, invoice.PassiveInvoiceId));
            }

            deliveryModelInterface.BeginTransaction();
            deliveryReadModelInterface.ReplaceDAL(deliveryModelInterface.GetDAL());

            try
            {
                deliveryModelInterface.PassiveInvoiceUpdateTemplateEntry(Parameter.Id, Parameter.EntryId, Parameter.Priority, Parameter.OperatorName);
                deliveryModelInterface.PassiveInvoiceDeleteTemplateEntryMatchCriterias(Parameter.Id);
                deliveryModelInterface.PassiveInvoiceDeleteTemplateEntryExclusions(Parameter.Id);
                deliveryModelInterface.PassiveInvoiceDeleteTemplateEntryCheckCriteriaParameters(Parameter.Id);

                // Match criterias
                foreach (var matchCriteriaId in Parameter.MatchCriteriaIds)
                {
                    deliveryModelInterface.PassiveInvoiceInsertTemplateEntryMatchCriteria(Parameter.Id, matchCriteriaId);
                }

                // Check criterias - implicit
                var implicitCheckCriterias = deliveryReadModelInterface.PassiveInvoiceGetCheckCriterias()
                    .Where(checkCriteria => checkCriteria.IsImplicit);

                foreach (var implicitCheckCriteria in implicitCheckCriterias)
                {
                    var parameters = deliveryReadModelInterface.PassiveInvoiceGetCheckCriteriaParameters(
                        passiveInvoiceCheckCriteriaId: implicitCheckCriteria.PassiveInvoiceCheckCriteriaId,
                        passiveInvoiceProviderId: template.PassiveInvoiceProviderId);
                    foreach (var parameter in parameters)
                    {
                        deliveryModelInterface.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter(Parameter.Id, parameter.PassiveInvoiceCheckCriteriaParameterId);
                    }
                }

                // Check criterias - parameter
                foreach (var checkCriteria in Parameter.CheckCriterias)
                {
                    foreach (var parameter in checkCriteria.Parameters)
                    {
                        deliveryModelInterface.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter(Parameter.Id, parameter.ParameterId);

                        foreach (var value in parameter.Values)
                        {
                            deliveryModelInterface.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameterValue(Parameter.Id, parameter.ParameterId, value);
                        }
                    }
                }

                // Exclusions
                foreach (int exclusionId in Parameter.ExclusionIds)
                {
                    deliveryModelInterface.PassiveInvoiceInsertTemplateEntryExclusions(Parameter.Id, exclusionId);
                }

                // Reset
                foreach (var invoiceExecutionToReset in invoicesExecutionToReset)
                {
                    InvoiceHelpers.ResetInvoiceExecutions(deliveryModelInterface, invoiceExecutionToReset);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_UPDATETEMPLATEENTRY, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
