using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceDeactivate : OperationBase<DTO.OnlyServiceId, ReadModel.FiberServiceVoiceDeactivationResponse, NullWorkflowOperationValidator<DTO.OnlyServiceId>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ServiceProvisioningLock provisioningLock;
        private FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;
        private IMessageNetServiceProvider messageNetService;

        private DateTime processingDateUtc;

        private int serviceId;
        private int? workOrderId;
        private ReadModel.FiberService service;
        private ReadModel.FiberServiceVoice voice;

        public OPFiberServiceVoiceDeactivate(DTO.OnlyServiceId parameter) : base(parameter) { }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceDeactivationResponse();

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            provisioningLock = new ServiceProvisioningLock(deliveryModelInterface);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(UserContext);
            messageNetService = MessageNetServiceProviderFactory.GetProvider();

            processingDateUtc = DateTime.UtcNow;
            serviceId = Parameter.ServiceId;

            ApiResult<MNDeleteUserResult> deleteUserResult = null;

            try
            {
                provisioningLock.Set(serviceId);
                SetContext();

                workOrderId = fiberVoiceProvisioningHelper.GetOrCreateVoiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.VoiceDeactivation,
                    FiberServiceId = Parameter.ServiceId,
                    OrderCodeOLO = $"Voice_{voice.VoiceAdditionalServiceId}D",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationNotStarted
                });

                EnsureRequestAllowed();
                deleteUserResult = DeleteUser(); // Atomic

                var errorDetails = string.Empty;
                if (deleteUserResult == null || !deleteUserResult.IsSucceeded(out errorDetails)) // Needs to be out of transaction
                    throw new Exception($"Delete user failed{Environment.NewLine}{errorDetails}");

                Result.IsSuccess = true;
                FinalizeWorkOrder(Result.IsSuccess, "Voice deactivated", deleteUserResult);
            }
            catch (WorkflowOperationException ex)
            {
                FinalizeWorkOrder(false, "Error while processing the request", deleteUserResult, ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                Result.IsSuccess = false;
                FinalizeWorkOrder(false, "Generic error while processing the request", deleteUserResult, ex, ex.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_DEACTIVATION_REQUESTSAVEFAILURE.AddPar("Fibra Voice"), ex);
            }
            finally
            {
                provisioningLock.Release();
            }
        }

        private void SetContext()
        {
            service = deliveryReadModelInterface.GetFiberService(serviceId);
            voice = deliveryReadModelInterface.GetFiberServiceVoice(serviceId);
        }

        private void EnsureRequestAllowed()
        {
            //if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.Active)
            //{
            //    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_FIBERSERVICE_DEACTIVATION_FIBERNOTACTIVE.AddPar("Fibra Voice"));
            //}

            if (voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.ToBeDeactivated &&
                voice.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_VOICE_STATUS_MISMATCH.AddPar(ReadModel.Enums.ServiceStatuses.ToBeDeactivated, voice.VoiceServiceStatus));

            }

            if (string.IsNullOrEmpty(voice.MessageNetUserId))
                throw new Exception("Invalid Message Net User Id");
        }

        private ApiResult<MNDeleteUserResult> DeleteUser()
        {
            ApiResult<MNDeleteUserResult> deleteUserResult = null;

            deliveryModelInterface.BeginTransaction();

            try
            {
                deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(voice.VoiceAdditionalServiceId, DTO.Enums.ServiceStatus.Deactivated, processingDateUtc);

                deleteUserResult = DeleteUserSafe();

                string errorDetails;
                if (deleteUserResult == null || !deleteUserResult.IsSucceeded(out errorDetails))
                    throw new Exception("Delete user failed");

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
            }

            return deleteUserResult;
        }

        private ApiResult<MNDeleteUserResult> DeleteUserSafe()
        {
            try
            {
                var addCreditResult = messageNetService.DeleteUser(voice.MessageNetUserId);
                return addCreditResult;
            }
            catch //(Exception ex)
            {
                return null;
            }
        }

        private void FinalizeWorkOrder(bool isSuccess, string reason, ApiResult<MNDeleteUserResult> result, Exception exception = null, string details = null)
        {
            if (!workOrderId.HasValue)
                return;

            var operation = AddOperation(isSuccess, reason, result, exception, details);

            var workOrderStatus = isSuccess
                ? DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationCompleted
                : DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationNotStarted;

            if (isSuccess)
            {
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, workOrderStatus, processingDateUtc, processingDateUtc, processingDateUtc);
            }
            else
            {
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, workOrderStatus, processingDateUtc);
            }
        }

        private DTO.FiberServiceOperation AddOperation(bool isSuccess, string reason, ApiResult<MNDeleteUserResult> result, Exception exception = null, string details = null)
        {
            if (!workOrderId.HasValue)
                return null;

            var exceptionString = exception == null ? string.Empty : (exception?.ToString() ?? string.Empty);

            var operation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestNotificationId = $"VoiceDectivation{voice.VoiceAdditionalServiceId}",
                RequestNotificationDateUtc = processingDateUtc,

                RequestSuccess = true,
                RequestPayload = result?.RequestRawMasked,
                RequestContent = result?.RequestContentMasked,

                ResponseSuccess = isSuccess,
                ResponseReasonCode = string.Empty,
                ResponseReasonMessage = reason,

                ResponsePayload = (result?.ResponseRaw ?? string.Empty) + exceptionString,
                ResponseContent = result?.ResponseContentPretty,

                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingManualExecution = false,
                ProcessingAttempt = 1,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };

            var eventType = isSuccess
                ? DTO.Enums.FiberServiceEventType.VoiceDeactivated
                : DTO.Enums.FiberServiceEventType.VoiceDeactivationFailed;

            var operationResult = fiberVoiceProvisioningHelper.AppendWorkOrderOperation(workOrderId.Value, new[] { ReadModel.Enums.FiberServiceEventType.VoiceDeactivationFailed },
                                                                                        eventType, operation);

            if (isSuccess)
            {
                deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId.Value, DTO.Enums.FiberServiceWorkOrderStatus.VoiceDeactivationCompleted,
                                                                    processingDateUtc, processingDateUtc, processingDateUtc);
            }

            return operationResult;
        }

        public override void Reverse()
        {
            provisioningLock?.Release();
        }
    }
}