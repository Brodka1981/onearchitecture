using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberMigrationStatusExpired : OperationBase<DTO.ProcessFiberMigrationStatusExpiredParameter, ReadModel.ProcessFiberMigrationStatusExpiredResult, NullWorkflowOperationValidator<DTO.ProcessFiberMigrationStatusExpiredParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly JiraNotificationHelper jiraHelper;

        public OPProcessFiberMigrationStatusExpired(DTO.ProcessFiberMigrationStatusExpiredParameter parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            jiraHelper = new JiraNotificationHelper();
        }

        public override void Run()
        {

            Result = new ReadModel.ProcessFiberMigrationStatusExpiredResult
            {
                ToProcess = 0,
                Processed = 0,
                Failed = 0,
                Details = new List<ProcessFiberMigrationStatusExpiredProcessingResult>()
            };

            try
            {
                //get incoming migration with status "Richiesta inviata"
                var incomingMigrationSent = deliveryReadModelInterface.GetFiberServiceMigrations(migrationType: DTO.Enums.FiberServiceMigrationType.IncomingOlo2oloPhase, status: DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oStarted)
                    .Migrations
                    .Where(w => (System.DateTime.UtcNow - w.RequestedOnUtc.Value).TotalHours >= Parameter.FiberMigrationRequestSentExpirationAfterHours)
                    .ToList();

                //get outgoing migration with status "Mancata verifica"
                var outgoingMigrationFailureToVerify = deliveryReadModelInterface.GetFiberServiceMigrations(migrationType: DTO.Enums.FiberServiceMigrationType.OutgoingOlo2oloPhase, status: DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyRequested)
                    .Migrations
                    .Where(w => (System.DateTime.UtcNow - w.ModifiedOnUtc).TotalHours >= Parameter.FiberMigrationRequestCanceledExpirationAfterHours)
                    .ToList();

                var migrationToBeProcess = new List<FiberServiceMigration>();
                migrationToBeProcess.AddRange(incomingMigrationSent);
                migrationToBeProcess.AddRange(outgoingMigrationFailureToVerify);

                Result.ToProcess = migrationToBeProcess.Count;

                //process
                foreach (var migration in migrationToBeProcess)
                {
                    ProcessMigration(migration);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERMIGRATIONSTATUSEXPIRED_PROCESSINGFAILURE, ex);
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERMIGRATIONSTATUSEXPIRED_PROCESSINGINCOMPLETE);
            }
        }

        private void ProcessMigration(FiberServiceMigration migration)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;
            MigrationProvisioningLock migrationProvisioningLock = null;
            try
            {
                //lock migration
                migrationProvisioningLock = new MigrationProvisioningLock(deliveryModelInterface);
                migrationProvisioningLock.Set(migration.MigrationId);
                migration = deliveryReadModelInterface.GetFiberServiceMigration(migration.MigrationId);

                switch (migration.WorkOrderStatus)
                {
                    case FiberServiceWorkOrderStatus.MigrationInO2oStarted:
                        //update migrations status
                        deliveryModelInterface.UpdateFiberServiceWorkOrder((int)migration.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationInO2oFormalVerifyNotPerformed, DateTime.UtcNow);
                        //open jira ticket
                        JiraIssueData issueData = GetIssueData(migration);
                        jiraHelper
                            .SetContext(migration.OrderCustomerType)
                            .CreateIssue(issueData);
                        break;

                    case FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyRequested:
                        //update migrations status
                        deliveryModelInterface.UpdateFiberServiceWorkOrder((int)migration.WorkOrderId, DTO.Enums.FiberServiceWorkOrderStatus.MigrationOutO2oMgmtVerifyNotPerformed, DateTime.UtcNow);
                        break;

                    default:
                        break;
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBERMIGRATIONSTATUSEXPIRED_PROCESSINGFAILURE;
                processingException = ex;
            }
            finally
            {
                //unlock migration
                migrationProvisioningLock.Release();
            }

            var result = new ProcessFiberMigrationStatusExpiredProcessingResult
            {
                ServiceId = (int)migration.ServiceId,
                State = (processingErrorCode != null ? "ERROR" : "OK"),
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
                OrderId = (int)migration.OrderId,
                WorkOrderId = (int)migration.WorkOrderId
            };

            if (processingErrorCode == null)
            {
                Result.Details.Add(result);
                Result.Processed++;
            }
            else
            {
                Result.Details.Insert(0, result);
                Result.Failed++;
            }
        }

        private JiraIssueData GetIssueData(FiberServiceMigration migration)
        {
            switch (migration.WorkOrderStatus)
            {
                case FiberServiceWorkOrderStatus.MigrationInO2oStarted:

                    var description = new StringBuilder()
                        .AppendLine($"OLO donating non ha risposto per tempo alla richiesta di migrazione")
                        .AppendLine($"* codice ordine: {migration.OrderId}")
                        .AppendLine($"* data della richiesta: {migration.RequestedOnUtc.Value.ToLocalTime().ToString("dd-MM-yyyy HH:mm")}")
                        .AppendLine($"Si prega di effettuare i controlli necessari ");

                    return new JiraIssueData
                    {
                        Summary = $"{migration.OrderId} - OLO2OLO IN Mancata risposta da OLO",
                        Description = description.ToString(),
                        Label = "MIGRAZIONE_IN_INGRESSO_FASE2",
                        ExternalReferenceId = $"{migration.ServiceId}"
                    };

                default:
                    return null;
            }
        }

        public override void Reverse()
        {
        }

    }
}