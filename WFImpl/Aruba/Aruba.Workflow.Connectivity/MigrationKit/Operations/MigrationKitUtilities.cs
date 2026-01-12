using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    internal class MigrationKitUtilities
    {
        public enum FiberServiceCheckResult
        {
            Ok = 0,
            LineNotExisting,
            ProviderMismatch,
            LineStatusNotValid,
            LineMigrationDonating,
            LineAlreadyImported,
            KitSameAsDefault,
        }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly ServiceOperationHelper serviceOperationHelper;

        public MigrationKitUtilities(DELIVERY_ReadModelInterface deliveryReadModelInterface, DELIVERY_ModelInterface deliveryModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.deliveryModelInterface = deliveryModelInterface;
            serviceOperationHelper = new ServiceOperationHelper(deliveryModelInterface);
        }

        #region Checks

        public FiberServiceCheckResult CheckFiberService(int providerId, int serviceId)
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
            if (fiberService == null)
                return FiberServiceCheckResult.LineNotExisting;

            if (fiberService.Provider != (ReadModel.Enums.FiberServiceProvider)providerId)
                return FiberServiceCheckResult.ProviderMismatch;

            var result = CheckFiberServiceStatus(serviceId, fiberService.ConnectivityStatus);
            if (result != FiberServiceCheckResult.Ok)
                return result;

            var serviceInfo = deliveryReadModelInterface.MigrationKitGetEligibleFiberServices(providerId, serviceId,
                null, null, null, 0, null, null, null, null).FirstOrDefault();

            var linesWithService = deliveryReadModelInterface.GetMigrationKitLinesByServiceId(serviceId);
            foreach (var lineWithService in linesWithService)
            {
                if (IsFiberServiceAlreadyInList(lineWithService))
                    return FiberServiceCheckResult.LineAlreadyImported;
            }

            if (serviceInfo.Kit == serviceInfo.DefaultKit)
                return FiberServiceCheckResult.KitSameAsDefault;

            return FiberServiceCheckResult.Ok;
        }

        public FiberServiceCheckResult CheckFiberServiceStatus(int serviceId, ReadModel.Enums.ConnectivityServiceStatus serviceStatus)
        {
            // Linea Attiva o Sospesa
            // Linea NON In deattivazione
            // Linea NON In sospensione

            if (serviceStatus != ReadModel.Enums.ConnectivityServiceStatus.Active
                && serviceStatus != ReadModel.Enums.ConnectivityServiceStatus.Suspended)
                return FiberServiceCheckResult.LineStatusNotValid;

            if (IsFiberServiceDonating(serviceId))
                return FiberServiceCheckResult.LineMigrationDonating;

            return FiberServiceCheckResult.Ok;
        }

        public bool IsFiberServiceDonating(int serviceId)
        {
            var migrations = deliveryReadModelInterface.GetFiberServiceMigrationsEx(serviceId: serviceId);

            if (migrations.Migrations.Any(m => m.MigrationType == ReadModel.Enums.FiberServiceMigrationType.OutgoingOlo2oloPhase
                                            || m.MigrationType == ReadModel.Enums.FiberServiceMigrationType.OutgoingOpenFiberPhase))
            {
                return true;
            }

            return false;
        }

        private bool IsFiberServiceAlreadyInList(ReadModel.MigrationKitLineRow line)
        {
            var finishedListStatuses = new ReadModel.Enums.FiberServiceWorkOrderStatus[]
            {
                ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitCancelled,
                ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitFailed,
                ReadModel.Enums.FiberServiceWorkOrderStatus.MigrationKitCompleted,
            };

            if (line.WorkOrderId == 0)
                return true; // In a list, not started yet

            // If closed, is "not in a list" (can be reimported)
            return !finishedListStatuses.Contains((ReadModel.Enums.FiberServiceWorkOrderStatus)line.FiberServiceWorkOrderStatusId);
        }

        public static string GetFiberServiceCheckResultString(FiberServiceCheckResult checkResult)
        {
            switch (checkResult)
            {
                case FiberServiceCheckResult.Ok: return "Ok";
                case FiberServiceCheckResult.LineNotExisting: return "Linea non esistente";
                case FiberServiceCheckResult.ProviderMismatch: return "Provider non valido";
                case FiberServiceCheckResult.LineStatusNotValid: return "Stato della linea non valido";
                case FiberServiceCheckResult.LineMigrationDonating: return "Linea in migration donating";
                case FiberServiceCheckResult.LineAlreadyImported: return "Linea già importata in una lista di migrazione";
                case FiberServiceCheckResult.KitSameAsDefault: return "Il kit della linea coincide con il kit di default";
                default: return $"Errore non definito: '{checkResult}'";
            }
        }

        #endregion

        #region Operation

        public ReadModel.FiberServiceOperation GetPreviousOperation(int workOrderId, params ReadModel.Enums.FiberServiceEventType[] eventTypes)
        {
            var serviceOperations = deliveryReadModelInterface.GetFiberServiceOperations(null, workOrderId, null, null, "RequestDateUtc", "DESC").Operations;
            return serviceOperations.FirstOrDefault(op => eventTypes.Contains(op.EventType));
        }

        public void AddOperation(IWorkflowBase parentWorkflow, int workOrderId, DTO.Enums.FiberServiceEventType eventType, string details, bool isSuccess, DateTime processingDateUtc, ReadModel.FiberServiceOperation previousOperation, Exception ex = null)
        {
            var operation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingDateUtc,
                RequestNotificationId = $"MigrationKit{workOrderId}",
                RequestNotificationDateUtc = processingDateUtc,

                RequestSuccess = true,
                RequestPayload = details, // RAW
                RequestContent = details, // Dati

                ResponseReasonCode = string.Empty,
                ResponseReasonMessage = string.Empty,

                ResponseSuccess = ex == null ? isSuccess : true,
                ResponsePayload = ex?.ToString(), // RAW
                ResponseContent = string.Empty, // Dati

                ProcessingSessionId = parentWorkflow.Message.SessionID,
                ProcessingMessageId = parentWorkflow.Message.MessageId,
                ProcessingManualExecution = false,
                ProcessingAttempt = 1,
                ProcessingSuccess = isSuccess,
                ProcessingDetails = details
            };

            AddOperation(workOrderId, eventType, operation, previousOperation);
        }

        public void AddOperation(int workOrderId, DTO.Enums.FiberServiceEventType eventType, DTO.FiberServiceOperation operation, ReadModel.FiberServiceOperation previousOperation)
        {
            var eventTypeName = Enum.GetName(typeof(DTO.Enums.FiberServiceEventType), eventType);
            bool isFailedEventType = eventTypeName.EndsWith("Failed");

            if (isFailedEventType && operation.ProcessingSuccess)
            {
                operation.ProcessingSuccess = false;
            }

            serviceOperationHelper.AddOrMergeOperation(workOrderId, eventType, operation, previousOperation);
        }

        public void AdvanceWorkOrder(int workOrderId, DTO.Enums.FiberServiceWorkOrderStatus status, DateTime processingDateUtc)
        {
            deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, status, processingDateUtc);
        }

        public void CloseWorkOrder(int workOrderId, DTO.Enums.FiberServiceWorkOrderStatus status, DateTime processingDateUtc)
        {
            deliveryModelInterface.UpdateFiberServiceWorkOrder(workOrderId, status, processingDateUtc, processingDateUtc, processingDateUtc);
            deliveryModelInterface.SetFiberServiceWorkOrderFinalized(workOrderId, true);
        }

        #endregion

        public void ReleaseVlan(IWorkflowBase parentWorkflow, int workOrderId, string pop, string kit, int svlan, int cvlan, DateTime processingDateUtc)
        {
            var operationMessageTemplate = $"Vlan release {{0}}.{Environment.NewLine}" +
                $"Kit: {kit}{Environment.NewLine}" +
                $"Svlan: {svlan}{Environment.NewLine}" +
                $"Cvlan: {cvlan}{Environment.NewLine}" +
                $"{{1}}";

            string operationMessage;
            DTO.Enums.FiberServiceEventType eventType;

            try
            {
                deliveryModelInterface.SetFiberServiceCvlanFree(pop, kit, svlan, cvlan);

                operationMessage = string.Format(operationMessageTemplate, "success", string.Empty);
                eventType = DTO.Enums.FiberServiceEventType.MigrationKitVlanReleased;
            }
            catch (Exception ex)
            {
                operationMessage = string.Format(operationMessageTemplate, "error", ex.ToString());
                eventType = DTO.Enums.FiberServiceEventType.MigrationKitVlanReleaseFailed;
            }

            AddOperation(parentWorkflow, workOrderId, eventType, operationMessage, true, processingDateUtc, null);
        }

    }
}
