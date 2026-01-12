using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using OpenFiberChangeSetupService = Aruba.ServiceReferences.OpenFiberChangeSetupService;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPProvisionOpenFiber : OperationBase<DTO.MigrationKitProvisionOpenFiberParameters, ReadModel.MigrationKitProvisionOpenFiberResult, NullWorkflowOperationValidator<DTO.MigrationKitProvisionOpenFiberParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const string SchedulerOperatorName = nameof(OPProvisionOpenFiber);

        private readonly ServiceManager serviceManager = new ServiceManager();
        private readonly SoapPayloadSerializer operationPayloadSerializer = SoapPayloadSerializer.ForOperation(typeof(OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStream), "OLO_ChangeSetup_OpenStream");

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        private readonly MigrationKitUtilities migrationKitUtilities;
        private readonly OpenFiberUtilities openFiberUtilities;
        private readonly FiberProvisioningProfileResolver profileResolver;

        private DateTime processingDateUtc;
        private ReadModel.MigrationKitProvisionOpenFiberLineDetail currentResultDetail;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceOperation previousOperation;

        public OPProvisionOpenFiber(DTO.MigrationKitProvisionOpenFiberParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            migrationKitUtilities = new MigrationKitUtilities(deliveryReadModelInterface, deliveryModelInterface);
            openFiberUtilities = new OpenFiberUtilities(deliveryReadModelInterface, deliveryModelInterface, migrationKitUtilities);
            profileResolver = new FiberProvisioningProfileResolver(deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitProvisionOpenFiberResult();
            Result.Details = new List<ReadModel.MigrationKitProvisionOpenFiberLineDetail>();

            processingDateUtc = DateTime.UtcNow;

            var lines = deliveryReadModelInterface.GetMigrationKitLinesByStatus((int)ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitVlanReserved);
            foreach (var line in lines)
            {
                currentResultDetail = new ReadModel.MigrationKitProvisionOpenFiberLineDetail();
                Result.Details.Add(currentResultDetail);
                Result.Picked++;

                //deliveryReadModelInterface.BeginTransaction();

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

                    deliveryReadModelInterface.CommitTransaction();
                }
                catch (WorkflowOperationException ex)
                {
                    deliveryReadModelInterface.RollbackTransaction();

                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
                catch (Exception ex)
                {
                    deliveryReadModelInterface.RollbackTransaction();

                    Result.Failed++;
                    currentResultDetail.ProcessingFail = ex.ToString();
                }
            }
        }

        private void ProcessLine(ReadModel.MigrationKitLineRow line)
        {
            previousOperation = migrationKitUtilities.GetPreviousOperation(currentResultDetail.WorkOrderId, ReadModel.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeTransientError);
            currentResultDetail.WorkOrderCodeOLO = openFiberUtilities.GenerateOLOCode(currentResultDetail.WorkOrderId);

            var changeOrderResultStatus = SendOpenFiberChangeOrder(line);
            if (changeOrderResultStatus == DTO.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeRequested) // ACK
            {
                migrationKitUtilities.AdvanceWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitModificationStarted, processingDateUtc);
            }
            else if (changeOrderResultStatus == DTO.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeFailed) // NACK
            {
                deliveryReadModelInterface.BeginTransaction();

                migrationKitUtilities.ReleaseVlan(ParentWorkflow, currentResultDetail.WorkOrderId, line.Pop, line.TargetKit, line.TargetSvlan.Value, line.TargetCvlan.Value, processingDateUtc);
                migrationKitUtilities.AdvanceWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitFailed, processingDateUtc);

                deliveryReadModelInterface.CommitTransaction();
            }
            else if (changeOrderResultStatus == DTO.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeTransientError)
            {
                // Nothing, retry on next schedule
            }
        }

        private DTO.Enums.FiberServiceEventType SendOpenFiberChangeOrder(ReadModel.MigrationKitLineRow line)
        {
            var profile = profileResolver.GetProfileById(service.ProfileId.Value);
            var data = new OpenFiberUtilities.CreateRequestData
            {
                Service = service,
                WorkOrderId = currentResultDetail.WorkOrderId,
                WorkOrderCodeOlo = currentResultDetail.WorkOrderCodeOLO,

                MultiCos = profile.MultiCos,
                TargetKit = line.TargetKit,
                TargetSvlan = line.TargetSvlan.Value,
                TargetCvlan = line.TargetCvlan.Value,

                ProcessingDateUtc = processingDateUtc
            };
            var request = openFiberUtilities.CreateProvisioningRequest(data);

            OpenFiberProvisioningOperation response;
            DTO.FiberServiceOperation operation;
            DTO.Enums.FiberServiceEventType operationEventType;

            try
            {
                response = openFiberUtilities.SendProvisioningRequest(request);
                operation = openFiberUtilities.GetOperationFromProvisioning(ParentWorkflow, response, response.IsSuccess, processingDateUtc);

                operationEventType = response.IsSuccess
                    ? DTO.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeRequested
                    : DTO.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeFailed;
            }
            catch (Exception ex)
            {
                var errorCode = (ex as WorkflowOperationException)?.MessageCode ?? MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_OPENFIBERREQUESTFAILURE;

                response = new OpenFiberProvisioningOperation
                {
                    Request = request
                };

                var errorMessage = ProcessingErrorUtility.GetDescription(errorCode, ex);
                operation = openFiberUtilities.GetOperationFromProvisioning(ParentWorkflow, response, false, processingDateUtc, errorMessage);
                operationEventType = DTO.Enums.FiberServiceEventType.MigrationKitOpenFiberChangeTransientError;
            }

            migrationKitUtilities.AddOperation(currentResultDetail.WorkOrderId, operationEventType, operation, previousOperation);
            return operationEventType;
        }

        public override void Reverse()
        { }
    }
}
