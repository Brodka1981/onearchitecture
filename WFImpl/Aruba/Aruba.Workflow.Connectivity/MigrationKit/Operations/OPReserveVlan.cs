using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPReserveVlan : OperationBase<DTO.MigrationKitReserveVlanParameters, ReadModel.MigrationKitReserveVlanResult, NullWorkflowOperationValidator<DTO.MigrationKitReserveVlanParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private const string SchedulerOperatorName = nameof(OPReserveVlan);

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly MigrationKitUtilities migrationKitUtilities;

        private DateTime processingDateUtc;
        private ReadModel.MigrationKitReserveVlanLineDetail currentResultDetail;

        public OPReserveVlan(DTO.MigrationKitReserveVlanParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            migrationKitUtilities = new MigrationKitUtilities(deliveryReadModelInterface, deliveryModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitReserveVlanResult();
            Result.Details = new List<ReadModel.MigrationKitReserveVlanLineDetail>();

            processingDateUtc = DateTime.UtcNow;

            var lines = deliveryReadModelInterface.GetMigrationKitLinesByStatus((int)DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitNotStarted);
            foreach (var line in lines)
            {
                currentResultDetail = new ReadModel.MigrationKitReserveVlanLineDetail();
                Result.Details.Add(currentResultDetail);
                Result.Picked++;

                deliveryReadModelInterface.BeginTransaction();

                try
                {
                    currentResultDetail.ListId = line.MigrationKitListId;
                    currentResultDetail.LineId = line.MigrationKitLineId;
                    currentResultDetail.ServiceId = line.FiberServiceId;
                    currentResultDetail.WorkOrderId = line.WorkOrderId;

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
            if (!ValidateLine(line))
            {
                migrationKitUtilities.AddOperation(ParentWorkflow, line.WorkOrderId, DTO.Enums.FiberServiceEventType.MigrationKitLineValidationFailed,
                    currentResultDetail.ProcessingError, true, processingDateUtc, null);
                return;
            }

            if (!ReserveVlan(line))
            {
                migrationKitUtilities.AddOperation(ParentWorkflow, line.WorkOrderId, DTO.Enums.FiberServiceEventType.MigrationKitVlanReservationFailed,
                    currentResultDetail.ProcessingError, true, processingDateUtc, null);
                return;
            }

            var operationMessage = $"Vlan reserved.{Environment.NewLine}" +
                $"Kit: {currentResultDetail.ReservedKit}{Environment.NewLine}" +
                $"Svlan: {currentResultDetail.ReservedSvlan}{Environment.NewLine}" +
                $"Cvlan: {currentResultDetail.ReservedCvlan}";

            migrationKitUtilities.AddOperation(ParentWorkflow, line.WorkOrderId, DTO.Enums.FiberServiceEventType.MigrationKitVlanReserved,
                    operationMessage, true, processingDateUtc, null);
            migrationKitUtilities.AdvanceWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitVlanReserved, processingDateUtc);
        }

        private bool ValidateLine(ReadModel.MigrationKitLineRow line)
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(line.FiberServiceId);

            var checkResult = migrationKitUtilities.CheckFiberServiceStatus(fiberService.ServiceID, fiberService.ConnectivityStatus);
            if (checkResult != MigrationKitUtilities.FiberServiceCheckResult.Ok)
            {
                migrationKitUtilities.CloseWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitCancelled, processingDateUtc);
                currentResultDetail.ProcessingError = MigrationKitUtilities.GetFiberServiceCheckResultString(checkResult);
                return false;
            }

            return true;
        }

        private bool ReserveVlan(ReadModel.MigrationKitLineRow line)
        {
            try
            {
                var reservedVlan = deliveryReadModelInterface.GetAndLockFiberServiceCvlan(line.Pop);
                currentResultDetail.ReservedKit = reservedVlan.Kit;
                currentResultDetail.ReservedSvlan = reservedVlan.Svlan;
                currentResultDetail.ReservedCvlan = reservedVlan.Cvlan;

                deliveryReadModelInterface.UpdateMigrationKitListTarget(line.MigrationKitLineId,
                    reservedVlan.Kit, reservedVlan.Svlan, reservedVlan.Cvlan, SchedulerOperatorName);

                return true;

            }
            catch (Exception ex)
            {
                migrationKitUtilities.CloseWorkOrder(line.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitCancelled, processingDateUtc);
                currentResultDetail.ProcessingError = "Unable to reserve Cvlan " + ex.Message;
                return false;
            }
        }

        public override void Reverse()
        { }
    }
}
