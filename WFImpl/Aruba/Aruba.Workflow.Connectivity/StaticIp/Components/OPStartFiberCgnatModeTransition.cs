using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPStartFiberCgnatModeTransition : OperationBase<DTO.ChangeFiberCgnatModeRequest, ReadModel.StartFiberCgnatModeTransitionResult, NullWorkflowOperationValidator<DTO.ChangeFiberCgnatModeRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceProvisioningLock provisioningLock;

        private int serviceId;
        private DateTime processingDateUtc;
        private TransitionParams transitionParams;
        private int? currentWorkOrderId;

        public OPStartFiberCgnatModeTransition(DTO.ChangeFiberCgnatModeRequest parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            Result = new ReadModel.StartFiberCgnatModeTransitionResult();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;

            try
            {
                provisioningLock.Set(serviceId);

                ProcessTransition();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPERATIONFAILURE, ex);
            }
        }

        private void ProcessTransition()
        {
            transitionParams = Parameter.Enable ? TransitionParams.Activation : TransitionParams.Deactivation;

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceId);
            if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CGNAT_TRANSITION_FIBERNOTACTIVE);
            }

            ReadModel.FiberServiceIpProvisioningState ipProvisioningState = deliveryReadModelInterface.GetFiberServiceIpProvisioningState(serviceId);
            if (ipProvisioningState.StaticIpv4ServiceStatus != ReadModel.Enums.ServiceStatuses.NotActive)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CGNAT_TRANSITION_STATICIPACTIVE);
            }

            bool isRetry = ipProvisioningState.CgnatPendingWorkOrderId.HasValue;
            if (!isRetry && Parameter.Enable && ipProvisioningState.IsCgnatEnabled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CGNAT_TRANSITION_ALREADYACTIVE);
            }
            if (!isRetry && !Parameter.Enable && !ipProvisioningState.IsCgnatEnabled)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CGNAT_TRANSITION_ALREADYINACTIVE);
            }

            ReadModel.FiberServiceWorkOrder pendingWorkOrder = null;
            if (ipProvisioningState.CgnatPendingWorkOrderId.HasValue)
            {
                pendingWorkOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(ipProvisioningState.CgnatPendingWorkOrderId.Value);
            }

            if (pendingWorkOrder?.Type == ReadModel.Enums.FiberServiceWorkOrderType.CgnatBatchActivation)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_CGNAT_TRANSITION_BATCHINPROGRESS);
            }

            if (pendingWorkOrder != null && (int)pendingWorkOrder.Type == (int)transitionParams.WorkOrderType)
            {
                currentWorkOrderId = pendingWorkOrder.WorkOrderId;
            }

            bool isNewTransition = !currentWorkOrderId.HasValue;
            if (isNewTransition && string.IsNullOrWhiteSpace(Parameter.Note))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_GENERIC_NOTENOTSPECIFIED);
            }

            try
            {
                if (isNewTransition)
                {
                    currentWorkOrderId = StartNewTransition(transitionParams, service.OFServiceId, pendingWorkOrder?.WorkOrderId);
                }
                else
                {
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(currentWorkOrderId.Value, transitionParams.ProcessingStatus, processingDateUtc);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_PROVISIONINGSAVEFAILURE, ex);
            }

            Result.WorkOrderId = currentWorkOrderId;
            Result.ProvisioningLockId = provisioningLock.AcquiredLockId;
        }

        private int StartNewTransition(TransitionParams transitionParams, string ofServiceId, int? pendingWorkOrderId)
        {
            int transitionNumber = deliveryReadModelInterface.GetFiberServiceWorkOrders(serviceId, transitionParams.WorkOrderType, null, null).Count + 1;

            int newWorkOrderId;
            try
            {
                deliveryModelInterface.BeginTransaction();

                if (pendingWorkOrderId.HasValue)
                {
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(pendingWorkOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.CgnatTransitionAborted, processingDateUtc, processingDateUtc);
                }

                newWorkOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    OrderCodeOLO = transitionParams.GetWorkOrderOloCode(serviceId, transitionNumber),
                    Type = transitionParams.WorkOrderType,
                    FiberServiceId = serviceId,
                    StartDateUtc = DateTime.UtcNow,
                    Status = transitionParams.ProcessingStatus
                });

                deliveryModelInterface.SetFiberServiceWorkOrderOFServiceId(newWorkOrderId, ofServiceId);
                deliveryModelInterface.SetFiberServiceCgnatPendingWorkOrderId(serviceId, newWorkOrderId);

                deliveryModelInterface.InsertServiceNote(serviceId, transitionParams.FormatNote(Parameter.Note), Parameter.Operator);

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            return newWorkOrderId;
        }

        private void SetFailureState(int workOrderId, TransitionParams transitionParams)
        {
            deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, transitionParams.FailureStatus, DateTime.UtcNow);

            OPProcessFiberRadiusProvisioning processingStep = ParentWorkflow.GetStepOperation<OPProcessFiberRadiusProvisioning>();
            ReadModel.FiberRadiusProvisioningProcessingResult processingResult = processingStep?.Result?.Results?.FirstOrDefault();

            DTO.Enums.FiberServiceEventType failureEventType = transitionParams.FailureEventType;
            var failedOperation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = DateTime.UtcNow,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = true,
                ProcessingSuccess = false
            };

            if (processingResult != null)
            {
                if (processingResult.IsProcessed)
                {
                    // processing completed successfully - error was in our finalization logic, so we don't have to store it
                    failedOperation = null;
                }
                else if (processingResult.ProcessingError != null)
                {
                    // pre or post processing error occurred - this kind of error is not stored by the processing step in the event log, so we want to save it on our own
                    failedOperation.ProcessingDetails = processingStep.GetResultJson();

                    if (processingResult.IsProvisioned)
                    {
                        // radius change was correctly provisioned, so it's a post processing error
                        failureEventType = DTO.Enums.FiberServiceEventType.CgnatProcessingFailed;
                    }
                }
                else if (processingResult.ProvisioningError != null)
                {
                    // provisioning error is stored by the processing step - no need to duplicate it
                    failedOperation = null;
                }
            }

            if (failedOperation != null && failedOperation.ProcessingDetails == null && ParentWorkflow.Error != null)
            {
                failedOperation.ProcessingDetails = ProcessingErrorUtility.GetDescription(ParentWorkflow.Error.MessageCode, ParentWorkflow.Error.SystemException);
            }

            if (failedOperation != null)
            {
                deliveryModelInterface.AddFiberServiceOperation(workOrderId, failureEventType, failedOperation);
            }
        }

        public override void Reverse()
        {
            if (currentWorkOrderId.HasValue)
            {
                SetFailureState(currentWorkOrderId.Value, transitionParams);
            }

            provisioningLock?.Release();
        }

        class TransitionParams
        {
            public DTO.Enums.FiberServiceWorkOrderType WorkOrderType { get; private set; }
            public DTO.Enums.FiberServiceWorkOrderStatus ProcessingStatus { get; private set; }
            public DTO.Enums.FiberServiceWorkOrderStatus FailureStatus { get; private set; }
            public DTO.Enums.FiberServiceEventType FailureEventType { get; private set; }
            public Func<int, int, string> GetWorkOrderOloCode { get; private set; }
            public Func<string, string> FormatNote { get; private set; }

            public static readonly TransitionParams Activation = new TransitionParams
            {
                WorkOrderType = DTO.Enums.FiberServiceWorkOrderType.CgnatActivation,
                ProcessingStatus = DTO.Enums.FiberServiceWorkOrderStatus.CgnatActivationStarted,
                FailureStatus = DTO.Enums.FiberServiceWorkOrderStatus.CgnatActivationFailed,
                FailureEventType = DTO.Enums.FiberServiceEventType.CgnatActivationFailed,
                GetWorkOrderOloCode = (serviceId, transitionNumber) => $"CGNAT_{serviceId}A{(transitionNumber > 1 ? transitionNumber.ToString() : "")}",
                FormatNote = transitionReason => string.Format(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.CGNAT.Activation.NoteContent") ?? "DynIP->CGNAT: {0}", transitionReason)
            };

            public static readonly TransitionParams Deactivation = new TransitionParams
            {
                WorkOrderType = DTO.Enums.FiberServiceWorkOrderType.CgnatDeactivation,
                ProcessingStatus = DTO.Enums.FiberServiceWorkOrderStatus.CgnatDeactivationStarted,
                FailureStatus = DTO.Enums.FiberServiceWorkOrderStatus.CgnatDeactivationFailed,
                FailureEventType = DTO.Enums.FiberServiceEventType.CgnatDeactivationFailed,
                GetWorkOrderOloCode = (serviceId, transitionNumber) => $"CGNAT_{serviceId}D{(transitionNumber > 1 ? transitionNumber.ToString() : "")}",
                FormatNote = transitionReason => string.Format(ConfigurationManager.AppSettings.Get("Fiber.Provisioning.CGNAT.Deactivation.NoteContent") ?? "CGNAT->DynIP: {0}", transitionReason)
            };
        }
    }
}