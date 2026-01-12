using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using Acs = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPFinalization : OperationBase<DTO.MigrationKitFinalizationParameters,
        ReadModel.MigrationKitFinalizationResult,
        NullWorkflowOperationValidator<DTO.MigrationKitFinalizationParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;

        private readonly MigrationKitUtilities migrationKitUtilities;

        private DateTime processingDateUtc;
        private ReadModel.MigrationKitFinalizationLineDetail currentResultDetail;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceOperation previousOperation;

        public OPFinalization(DTO.MigrationKitFinalizationParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            migrationKitUtilities = new MigrationKitUtilities(deliveryReadModelInterface, deliveryModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitFinalizationResult
            {
                Details = new List<ReadModel.MigrationKitFinalizationLineDetail>()
            };

            processingDateUtc = DateTime.UtcNow;

            ProcessLines(ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitModificationCompleted, ProcessLineCompleted);
            ProcessLines(ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitModificationFailed, ProcessLineFailed);
            ProcessLines(ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitAcsUpdated, ProcessLineAcsUpdated);
        }

        private void ProcessLines(ReadModel.Enums.FiberServiceWorkOrderStatus status, Action<ReadModel.MigrationKitLineRow> processLine)
        {
            var lines = deliveryReadModelInterface.GetMigrationKitLinesByStatus((int)status);
            foreach (var line in lines)
            {
                currentResultDetail = new ReadModel.MigrationKitFinalizationLineDetail();

                Result.Details.Add(currentResultDetail);

                Result.Picked++;

                currentResultDetail.ListId = line.MigrationKitListId;
                currentResultDetail.LineId = line.MigrationKitLineId;
                currentResultDetail.ServiceId = line.FiberServiceId;
                currentResultDetail.WorkOrderId = line.WorkOrderId;

                try
                {
                    service = deliveryReadModelInterface.GetFiberService(line.FiberServiceId);

                    processLine(line);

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

        private void ProcessLineCompleted(ReadModel.MigrationKitLineRow line)
        {
            var previousOperation = migrationKitUtilities.GetPreviousOperation(line.WorkOrderId,
                ReadModel.Enums.FiberServiceEventType.MigrationKitLineUpdated,
                ReadModel.Enums.FiberServiceEventType.MigrationKitLineUpdateFailed);

            try
            {
                var fiberService = deliveryReadModelInterface.GetFiberService(line.FiberServiceId);
                var migrationKitLine = deliveryReadModelInterface.GetMigrationKitLine(null, line.WorkOrderId);

                deliveryModelInterface.SetFiberServiceProvisioningParameters(fiberService.ServiceID, fiberService.ProfileId, fiberService.Pop,
                    migrationKitLine.TargetKit, fiberService.Uvlan, migrationKitLine.TargetSvlan, migrationKitLine.TargetCvlan);

                migrationKitUtilities.AddOperation(ParentWorkflow, line.WorkOrderId, DTO.Enums.FiberServiceEventType.MigrationKitLineUpdated,
                    "Update line completed", true, processingDateUtc, previousOperation);
                migrationKitUtilities.AdvanceWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitLineInformationUpdated, processingDateUtc);
            }
            catch (Exception ex)
            {
                migrationKitUtilities.AddOperation(ParentWorkflow, line.WorkOrderId, DTO.Enums.FiberServiceEventType.MigrationKitLineUpdateFailed,
                    "Update line failed", false, processingDateUtc, previousOperation, ex);
            }
        }

        private void ProcessLineFailed(ReadModel.MigrationKitLineRow line)
        {
            migrationKitUtilities.ReleaseVlan(ParentWorkflow, line.WorkOrderId, line.Pop,
                line.TargetKit, line.TargetSvlan.Value, line.TargetCvlan.Value, processingDateUtc);

            migrationKitUtilities.AdvanceWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitFailed, processingDateUtc);
        }

        private void ProcessLineAcsUpdated(ReadModel.MigrationKitLineRow line)
        {
            migrationKitUtilities.ReleaseVlan(ParentWorkflow, line.WorkOrderId, line.Pop,
                    line.SourceKit, line.SourceSvlan, line.SourceCvlan, processingDateUtc);

            migrationKitUtilities.AdvanceWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitCompleted, processingDateUtc);
        }

        public override void Reverse()
        {
        }
    }
}
