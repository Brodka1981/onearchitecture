using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberPostDeliveryChecks : OperationBase<DTO.ProcessFiberPostDeliveryChecksParameter, ReadModel.ProcessFiberPostDeliveryChecksResult, NullWorkflowOperationValidator<DTO.ProcessFiberPostDeliveryChecksParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberPostDeliveryChecks(DTO.ProcessFiberPostDeliveryChecksParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            var checkResults = new List<ReadModel.FiberPostDeliveryCheckProcessingResult>();

            Result = new ReadModel.ProcessFiberPostDeliveryChecksResult { Results = checkResults };

            try
            {
                List<ReadModel.FiberServicePendingPostDeliveryCheck> pendingChecks = deliveryReadModelInterface.GetFiberServicePendingPostDeliveryChecks();
                foreach (ReadModel.FiberServicePendingPostDeliveryCheck pendingCheck in pendingChecks)
                {
                    checkResults.Add(ProcessCheck(pendingCheck));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERDELIVERYCHECK_PROCESSINGFAILURE, ex);
            }

            if (checkResults.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERDELIVERYCHECK_PROCESSINGINCOMPLETE);
            }
        }

        private ReadModel.FiberPostDeliveryCheckProcessingResult ProcessCheck(ReadModel.FiberServicePendingPostDeliveryCheck checkInfo)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            var isOperationSuccess = false;
            try
            {
                var request = new DTO.PerformFiberPostDeliveryCheckRequest
                {
                    ServiceId = checkInfo.ServiceId
                };
                MessageBrokerResponse response = ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFPerformFiberPostDeliveryCheck", request, false);
                isOperationSuccess = response.Success;

                if (isOperationSuccess)
                {
                    SetDeliveryChecked(checkInfo.ServiceId);
                }
                else
                {
                    processingErrorCode = response.Error.MessageCode;
                    processingException = response.Error.SystemException;
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERDELIVERYCHECK_CHECKINGPROCESSINGFAILURE;
                processingException = ex;
            }

            return new ReadModel.FiberPostDeliveryCheckProcessingResult
            {
                ServiceId = checkInfo.ServiceId,
                OFResourceId = checkInfo.OFResourceId,

                IsProcessed = processingErrorCode == null && isOperationSuccess,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            };
        }

        private void SetDeliveryChecked(int serviceId)
        {
            try
            {
                deliveryModelInterface.SetFiberServicePostDeliveryCheck(serviceId, true, DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERDELIVERYCHECK_PROCESSINGCHECKEDSETFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}