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
    public class OPCreateTemplateEntry : OperationBase<DTO.PassiveInvoiceCreateTemplateEntryRequest, ReadModel.PassiveInvoiceCreateTemplateEntryResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceCreateTemplateEntryRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public OPCreateTemplateEntry(DTO.PassiveInvoiceCreateTemplateEntryRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceCreateTemplateEntryResponse();

            var invoicesToReset = InvoiceHelpers.GetInvoicesToResetFromTemplateId(deliveryReadModelInterface, Parameter.TemplateId);
            List<PassiveInvoiceDetail> invoicesExecutionToReset = new List<PassiveInvoiceDetail>();
            foreach (var invoice in invoicesToReset)
            {
                invoicesExecutionToReset.Add(InvoiceHelpers.GetInvoiceExecutionToReset(deliveryReadModelInterface, invoice.PassiveInvoiceId));
            }

            deliveryModelInterface.BeginTransaction();

            try
            {
                var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(Parameter.TemplateId);
                var templateEntryId = deliveryModelInterface.PassiveInvoiceInsertTemplateEntry(Parameter.TemplateId, Parameter.EntryId, Parameter.Priority, Parameter.OperatorName);

                // Match criterias
                foreach (var matchCriteriaId in Parameter.MatchCriteriaIds)
                {
                    deliveryModelInterface.PassiveInvoiceInsertTemplateEntryMatchCriteria(templateEntryId, matchCriteriaId);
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
                        deliveryModelInterface.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter(templateEntryId, parameter.PassiveInvoiceCheckCriteriaParameterId);
                    }
                }

                // Check criterias - parameter
                foreach (var checkCriteria in Parameter.CheckCriterias)
                {
                    foreach (var parameter in checkCriteria.Parameters)
                    {
                        deliveryModelInterface.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameter(templateEntryId, parameter.ParameterId);

                        foreach (var value in parameter.Values)
                        {
                            deliveryModelInterface.PassiveInvoiceInsertTemplateEntryCheckCriteriaParameterValue(templateEntryId, parameter.ParameterId, value);
                        }
                    }
                }

                // Exclusions
                foreach (int exclusionId in Parameter.ExclusionIds)
                {
                    deliveryModelInterface.PassiveInvoiceInsertTemplateEntryExclusions(templateEntryId, exclusionId);
                }

                // Reset
                foreach (var invoiceExecutionToReset in invoicesExecutionToReset)
                {
                    InvoiceHelpers.ResetInvoiceExecutions(deliveryModelInterface, invoiceExecutionToReset);
                }

                deliveryModelInterface.CommitTransaction();

                Result.Id = templateEntryId;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_CREATETEMPLATEENTRY, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
