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
    public class OPProcessFiberServiceDismissions : OperationBase<DTO.ProcessFiberServiceDismissionsParameter, ReadModel.ProcessFiberServiceDismissionsResult, NullWorkflowOperationValidator<DTO.ProcessFiberServiceDismissionsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberServiceDismissions(DTO.ProcessFiberServiceDismissionsParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            var processingResults = new List<ReadModel.FiberServiceDismissionProcessingResult>();

            Result = new ReadModel.ProcessFiberServiceDismissionsResult { Results = processingResults };

            try
            {
                List<ReadModel.FiberServicePendingDismission> pendingDismissions = deliveryReadModelInterface.GetFiberServicePendingDismissions();
                foreach (ReadModel.FiberServicePendingDismission pendingDismission in pendingDismissions)
                {
                    processingResults.Add(ProcessDismission(pendingDismission));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERSERVICEDISMISSIONS_PROCESSINGFAILURE, ex);
            }

            if (processingResults.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERSERVICEDISMISSIONS_PROCESSINGINCOMPLETE);
            }
        }

        private ReadModel.FiberServiceDismissionProcessingResult ProcessDismission(ReadModel.FiberServicePendingDismission pendingDismission)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            MessageBrokerResponse operationResponse = null;
            try
            {
                if (pendingDismission.IsAutoDeactivationRequested || pendingDismission.IsDeactivationPending)
                {
                    operationResponse = ProcessDeactivation(pendingDismission);
                }
                else if (pendingDismission.IsAutoSuspensionRequested)
                {
                    operationResponse = ProcessSuspension(pendingDismission);
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERSERVICEDISMISSIONS_DISMISSIONPROCESSINGFAILURE;
                processingException = ex;
            }

            return new ReadModel.FiberServiceDismissionProcessingResult
            {
                ServiceId = pendingDismission.ServiceId,
                OFResourceId = pendingDismission.OFResourceId,

                IsDeactivationRequest = pendingDismission.IsAutoDeactivationRequested || pendingDismission.IsDeactivationPending,
                IsSuspensionRequest = pendingDismission.IsAutoSuspensionRequested,

                IsProcessed = processingErrorCode == null && operationResponse != null && operationResponse.Success,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),

                IsProvisioned = operationResponse?.Success ?? false,
                ProvisioningError = ProcessingErrorUtility.GetDescription(operationResponse?.Error?.MessageCode, operationResponse?.Error?.SystemException)
            };
        }

        private MessageBrokerResponse ProcessDeactivation(ReadModel.FiberServicePendingDismission pendingDismission)
        {
            var request = new DTO.StartFiberDeactivationRequest
            {
                ServiceId = pendingDismission.ServiceId
            };
            return ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFStartFiberDeactivation", request, false);
        }

        private MessageBrokerResponse ProcessSuspension(ReadModel.FiberServicePendingDismission pendingDismission)
        {
            var request = new DTO.SuspendFiberServiceRequest
            {
                ServiceId = pendingDismission.ServiceId,
                IsAutomaticOperation = true
            };
            return ExecuteWorkflow("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFSuspendFiberService", request, false);
        }

        public override void Reverse()
        {
        }
    }
}