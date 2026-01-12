using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using ACS = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPProvisionAcs : OperationBase<DTO.MigrationKitProvisionAcsParameters, ReadModel.MigrationKitProvisionAcsResult, NullWorkflowOperationValidator<DTO.MigrationKitProvisionAcsParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        private readonly MigrationKitUtilities migrationKitUtilities;

        private DateTime processingDateUtc;
        private ReadModel.MigrationKitProvisionAcsLineDetail currentResultDetail;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceOperation previousOperation;

        public OPProvisionAcs(DTO.MigrationKitProvisionAcsParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            migrationKitUtilities = new MigrationKitUtilities(deliveryReadModelInterface, deliveryModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitProvisionAcsResult();
            Result.Details = new List<ReadModel.MigrationKitProvisionAcsLineDetail>();

            processingDateUtc = DateTime.UtcNow;

            var lines = deliveryReadModelInterface.GetMigrationKitLinesByStatus((int)ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitLineInformationUpdated);
            foreach (var line in lines)
            {
                currentResultDetail = new ReadModel.MigrationKitProvisionAcsLineDetail();
                Result.Details.Add(currentResultDetail);
                Result.Picked++;

                try
                {
                    currentResultDetail.ListId = line.MigrationKitListId;
                    currentResultDetail.LineId = line.MigrationKitLineId;
                    currentResultDetail.ServiceId = line.FiberServiceId;
                    currentResultDetail.WorkOrderId = line.WorkOrderId;

                    service = deliveryReadModelInterface.GetFiberService(line.FiberServiceId);

                    ProcessLine(line);

                    if (string.IsNullOrEmpty(currentResultDetail.ProcessingError))
                    {
                        Result.Processed++;
                        currentResultDetail.IsProcessed = true;
                    }
                    else
                    {
                        Result.InError++;
                    }
                }
                catch (WorkflowOperationException ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
                catch (Exception ex)
                {
                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
            }
        }

        private void ProcessLine(ReadModel.MigrationKitLineRow line)
        {
            previousOperation = migrationKitUtilities.GetPreviousOperation(currentResultDetail.WorkOrderId,
                ReadModel.Enums.FiberServiceEventType.MigrationKitAcsUpdated,
                ReadModel.Enums.FiberServiceEventType.MigrationKitAcsUpdateFailed);

            var acsResult = SendAcsChange(line);
            if (acsResult)
            {
                migrationKitUtilities.AdvanceWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitAcsUpdated, processingDateUtc);
            }
        }

        private bool SendAcsChange(ReadModel.MigrationKitLineRow line)
        {
            DTO.FiberServiceOperation operation;
            ACS.ApiResult result = null;
            DTO.Enums.FiberServiceEventType operationEventType;

            try
            {
                var acsClient = new ACS.ApiClient();
                result = acsClient.PatchConfiguration(service.OFServiceId, service.RadiusProfile, line.Pop, line.TargetKit, line.TargetSvlan.Value, line.TargetCvlan.Value);
                result.EnsureSuccess();

                operationEventType = result.IsSuccess
                    ? DTO.Enums.FiberServiceEventType.MigrationKitAcsUpdated
                    : DTO.Enums.FiberServiceEventType.MigrationKitAcsUpdateFailed;

                operation = GetOperationFromAcs(result);
            }
            catch (Exception ex)
            {
                var errorCode = (ex as WorkflowOperationException)?.MessageCode ?? MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_FIBERACSPROCESSINGFAILURE;
                var errorMessage = ProcessingErrorUtility.GetDescription(errorCode, ex);

                operation = GetOperationFromAcs(result, errorCode.Code, errorMessage);
                operationEventType = DTO.Enums.FiberServiceEventType.MigrationKitAcsUpdateFailed;
            }

            migrationKitUtilities.AddOperation(currentResultDetail.WorkOrderId, operationEventType, operation, previousOperation);
            return operation.ProcessingSuccess;
        }

        private DTO.FiberServiceOperation GetOperationFromAcs(ACS.ApiResult result, string code = null, string details = null)
        {
            return new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestNotificationId = string.Empty,

                RequestSuccess = true,
                RequestPayload = result?.RequestPayload,
                RequestContent = result?.RequestContent,

                ResponseSuccess = result?.IsSuccess ?? false,
                ResponseReasonCode = code,
                ResponseReasonMessage = details,
                ResponsePayload = result?.ResponsePayload,
                ResponseContent = result?.ResponseContent,

                ProcessingSessionId = string.Empty,
                ProcessingManualExecution = false,

                ProcessingAttempt = 1,
                ProcessingSuccess = result?.IsSuccess ?? false,
                ProcessingDetails = details
            };
        }
        
        public override void Reverse()
        { }
    }
}
