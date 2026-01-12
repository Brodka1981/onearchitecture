using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPReconciliate : OperationBase<DTO.PassiveInvoiceReconciliateRequest, ReadModel.PassiveInvoiceReconciliateResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceReconciliateRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly ReconciliationManager reconciliationManager;

        public OPReconciliate(DTO.PassiveInvoiceReconciliateRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            reconciliationManager = new ReconciliationManager(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceReconciliateResponse();
            Result.Details = new List<ReadModel.PassiveInvoiceReconciliateLineDetail>();

            try
            {
                var invoicesToReconciliate = deliveryReadModelInterface.PassiveInvoiceGetInvoiceExecutionsScheduled();
                foreach (var invoice in invoicesToReconciliate)
                {
                    var currentResultDetail = new ReadModel.PassiveInvoiceReconciliateLineDetail();
                    Result.Details.Add(currentResultDetail);
                    Result.Picked++;

                    deliveryModelInterface.PassiveInvoiceUpdateInvoiceExecutionStart(invoice.PassiveInvoiceReconciliationExecutionId, DateTime.Now);

                    try
                    {
                        currentResultDetail.InvoiceId = invoice.PassiveInvoiceId;
                        currentResultDetail.ReconciliationExecutionId = invoice.PassiveInvoiceReconciliationExecutionId;

                        var reconciliateResult = reconciliationManager.ReconciliateInvoice(invoice.PassiveInvoiceId);
                        if (reconciliateResult.IsSuccess())
                        {
                            currentResultDetail.IsProcessed = true;
                            Result.Processed++;
                        }
                        else
                        {
                            currentResultDetail.ProcessingError = reconciliateResult.ProcessingError;
                            Result.InError++;
                        }

                        var successResult = ErrorCodes.Success;
                        deliveryModelInterface.PassiveInvoiceUpdateInvoiceExecutionEnd(invoice.PassiveInvoiceReconciliationExecutionId, DateTime.Now,
                            PassiveInvoiceReconciliationExecutionStatus.Completed, successResult.Code, successResult.Description);
                    }
                    catch (Exception ex)
                    {
                        Result.Failed++;
                        currentResultDetail.ProcessingFail = ex.ToString();

                        deliveryModelInterface.PassiveInvoiceUpdateInvoiceExecutionEnd(invoice.PassiveInvoiceReconciliationExecutionId, DateTime.Now,
                            PassiveInvoiceReconciliationExecutionStatus.Failed, 999, ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_RECONCILIATE, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
