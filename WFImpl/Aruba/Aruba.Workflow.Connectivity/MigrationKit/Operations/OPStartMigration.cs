using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPStartMigration : OperationBase<DTO.MigrationKitStartMigrationRequest, ReadModel.MigrationKitStartMigrationResponse, NullWorkflowOperationValidator<DTO.MigrationKitStartMigrationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly MigrationKitUtilities migrationKitUtilities;

        private DateTime processingDateUtc;

        public OPStartMigration(DTO.MigrationKitStartMigrationRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            migrationKitUtilities = new MigrationKitUtilities(deliveryReadModelInterface, deliveryModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitStartMigrationResponse();
            Result.IsMigrationStarted = false;

            processingDateUtc = DateTime.UtcNow;

            try
            {
                var linesOfList = deliveryReadModelInterface.GetMigrationKitLines(Parameter.ListId, null, null, null, null, null, null, null, null, null, null, null, null);

                deliveryModelInterface.BeginTransaction();

                foreach (var line in linesOfList)
                {
                    ProcessLine(line);
                }

                deliveryModelInterface.UpdateMigrationKitListWorkOrdersStatus(Parameter.ListId, (int)ReadModel.Enums.MigrationKitWorkOrdersCreationStatuses.WorkOrdersCreated, UserContext.UserName);
                deliveryModelInterface.CommitTransaction();

                Result.IsMigrationStarted = true;
            }
            catch (WorkflowOperationException ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
            catch (Exception ex)
            {
                deliveryReadModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_START_MIGRATION_FAILURE, ex);
            }
        }

        private void ProcessLine(ReadModel.MigrationKitGetMigrationLineRow line)
        {
            try
            {
                int workOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.MigrationKit,
                    FiberServiceId = line.FiberServiceId,
                    OrderCodeOLO = "",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.MigrationKitNotStarted
                });

                deliveryModelInterface.UpdateMigrationKitLineWorkOrder(line.MigrationKitLineId, workOrderId, Parameter.OperatorName);

                var operationMessageTemplate = $"Lista Migrazione Kit numero {line.MigrationKitListId} avviata da {Parameter.OperatorName}";
                migrationKitUtilities.AddOperation(ParentWorkflow, workOrderId, DTO.Enums.FiberServiceEventType.MigrationKitStartRequested, 
                    operationMessageTemplate, true, processingDateUtc, null);
            }
            catch (WorkflowOperationException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_CREATE_OR_SAVE_WORKORDER_FAILURE.AddPar(line.MigrationKitLineId), ex);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_CREATE_OR_SAVE_WORKORDER_FAILURE.AddPar(line.MigrationKitLineId), ex);
            }
        }

        public override void Reverse()
        {

        }
    }
}
