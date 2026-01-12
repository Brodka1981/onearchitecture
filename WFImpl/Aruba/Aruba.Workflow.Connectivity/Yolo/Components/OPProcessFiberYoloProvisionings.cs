using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Yolo;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberYoloProvisionings : OperationBase<DTO.ProcessFiberYoloProvisioningsParameter, ReadModel.ProcessFiberYoloProvisioningsResult, NullWorkflowOperationValidator<DTO.ProcessFiberYoloProvisioningsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberYoloProvisionings(DTO.ProcessFiberYoloProvisioningsParameter parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private CUST_ReadModelInterface custReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;

        private readonly DateTime processingOnUtc = DateTime.UtcNow;
        private readonly DateTime processingDate = DateTime.Now;
        private readonly DateTime processingDay = DateTime.Today;

        private int provisioningJobId;

        private readonly List<Exception> processingErrors = new List<Exception>();
        private readonly List<DTO.FiberYoloEventToCustomerNotification> customerNotifications = new List<DTO.FiberYoloEventToCustomerNotification>();

        public override void Run()
        {
            Result = new ReadModel.ProcessFiberYoloProvisioningsResult();

            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                PrepareProcessing();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_INITIALIZATIONFAILURE, ex);
            }

            try
            {
                ProcessProvisioningRequests();
            }
            catch (Exception ex)
            {
                processingErrors.Add(new Exception(nameof(ProcessProvisioningRequests), ex));
            }

            try
            {
                ProcessProvisioningResults();
            }
            catch (Exception ex)
            {
                processingErrors.Add(new Exception(nameof(ProcessProvisioningResults), ex));
            }

            try
            {
                NotifyProvisioningResults();
            }
            catch (Exception ex)
            {
                processingErrors.Add(new Exception(nameof(NotifyProvisioningResults), ex));
            }

            FinalizeProcessing();
        }

        private void PrepareProcessing()
        {
            string currentBatchId = processingDate.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            bool isDailyBatchAlreadyCreated = false;

            ReadModel.FiberYoloProvisioningJob provisioningJob = deliveryReadModelInterface.GetFiberYoloProvisioningJob(processingDay);
            if (provisioningJob != null)
            {
                provisioningJobId = provisioningJob.JobId;
                isDailyBatchAlreadyCreated = provisioningJob.BatchCreatedOnUtc.HasValue;
                deliveryModelInterface.SetFiberYoloProvisioningJobExecuted(provisioningJobId, executedOnUtc: processingOnUtc);
            }
            else
            {
                provisioningJobId = deliveryModelInterface.AddFiberYoloProvisioningJob(processingDay, lastExecutedOnUtc: processingOnUtc);
            }

            List<ReadModel.FiberYoloPendingProvisioning> provisioningsToRequest = deliveryReadModelInterface.GetFiberYoloPendingProvisionings(processingDay);
            List<ReadModel.FiberYoloPendingProvisioning> provisioningsToAssignServiceNumber = provisioningsToRequest.Where(provisioning => string.IsNullOrWhiteSpace(provisioning.ServiceNumber)).ToList();

            List<ReadModel.FiberYoloProvisioningRequestToSend> requestsToSend = deliveryReadModelInterface.GetFiberYoloProvisioningRequestsToSend(processingDay);
            List<ReadModel.FiberYoloProvisioningRequestToSend> requestsToAssignAnyBatch = requestsToSend.Where(request => string.IsNullOrWhiteSpace(request.BatchId) && request.ProcessingDate.HasValue).ToList();
            List<ReadModel.FiberYoloProvisioningRequestToSend> requestsToAssignDailyBatch = requestsToSend.Where(request => !request.ProcessingDate.HasValue).ToList();

            foreach (ReadModel.FiberYoloPendingProvisioning provisioning in provisioningsToAssignServiceNumber)
            {
                AssignServiceNumber(provisioning);
            }

            try
            {
                deliveryModelInterface.BeginTransaction();

                foreach (ReadModel.FiberYoloPendingProvisioning provisioning in provisioningsToAssignServiceNumber)
                {
                    switch (provisioning.AdditionalServiceType)
                    {
                        case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                            deliveryModelInterface.SetFiberYoloCyberSecurityServiceNumber(provisioning.AdditionalServiceId, provisioning.ServiceNumber, provisioning.ServiceNumber2);
                            break;

                        case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                            deliveryModelInterface.SetFiberYoloHomeAssistanceServiceNumber(provisioning.AdditionalServiceId, provisioning.ServiceNumber);
                            break;
                    }
                }

                foreach (ReadModel.FiberYoloProvisioningRequestToSend request in requestsToAssignAnyBatch)
                {
                    deliveryModelInterface.SetFiberYoloProvisioningRequestProcessingBatch(request.RequestId, processingDate: processingDay, batchId: currentBatchId);
                }

                if (!isDailyBatchAlreadyCreated)
                {
                    foreach (ReadModel.FiberYoloPendingProvisioning provisioning in provisioningsToRequest)
                    {
                        DTO.Enums.FiberYoloProvisioningRequestActionType actionType = MapRequestActionType(provisioning.WorkOrderType);

                        deliveryModelInterface.AddFiberYoloProvisioningRequest(provisioning.AdditionalServiceId, provisioning.WorkOrderId, provisioning.ServiceNumber, actionType, provisioning.ActionDate, processingDate: processingDay, batchId: currentBatchId);

                        if (!string.IsNullOrWhiteSpace(provisioning.ServiceNumber2))
                        {
                            deliveryModelInterface.AddFiberYoloProvisioningRequest(provisioning.AdditionalServiceId, provisioning.WorkOrderId, provisioning.ServiceNumber2, actionType, provisioning.ActionDate, processingDate: processingDay, batchId: currentBatchId);
                        }

                        DTO.Enums.FiberServiceWorkOrderStatus workOrderStartedStatus = MapWorkOrderStartedStatus(provisioning.WorkOrderType);
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(provisioning.WorkOrderId, workOrderStartedStatus, updateDateUtc: processingOnUtc);

                        switch (workOrderStartedStatus)
                        {
                            case DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceActivationStarted:
                                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(provisioning.AdditionalServiceId, serviceStatus: DTO.Enums.ServiceStatus.Activating, activatedOnUtc: null);
                                break;

                            case DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceDeactivationStarted:
                                deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(provisioning.AdditionalServiceId, serviceStatus: DTO.Enums.ServiceStatus.Deactivating, deactivatedOnUtc: null, deactivationScheduledOnUtc: provisioning.ActionDate);
                                break;
                        }
                    }

                    foreach (ReadModel.FiberYoloProvisioningRequestToSend request in requestsToAssignDailyBatch)
                    {
                        deliveryModelInterface.SetFiberYoloProvisioningRequestProcessingBatch(request.RequestId, processingDate: processingDay, batchId: currentBatchId);
                    }

                    deliveryModelInterface.SetFiberYoloProvisioningJobBatchCreated(provisioningJobId, batchCreatedOnUtc: processingOnUtc);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            Result.NewProvisionings = provisioningsToRequest.Select(provisioning => provisioning.WorkOrderCode).ToList();
            Result.NewProvisioningsState = provisioningsToRequest.Count > 0 ? (isDailyBatchAlreadyCreated ? "NEXT_BATCH" : "STARTED") : "NONE";
        }

        private void ProcessProvisioningRequests()
        {
            List<ReadModel.FiberYoloProvisioningRequestToSend> requestsToSend = deliveryReadModelInterface.GetFiberYoloProvisioningRequestsToSend(processingDay)
                .Where(request => request.ProcessingDate.HasValue && !string.IsNullOrWhiteSpace(request.BatchId)).ToList();

            List<YoloRequestFile> requestFiles = YoloRequestFile.BatchRequests(requestsToSend);
            Result.Requests = requestFiles.ToDictionary(file => file.FilePath, file => file.Requests.Select(request => $"[{request.ActionType}] {request.ServiceNumber}").ToList());

            if (requestFiles.Count == 0) return;

            var recordBuilder = new YoloRequestFileRecordBuilder(deliveryReadModelInterface, custReadModelInterface);
            foreach (YoloRequestFile file in requestFiles)
            {
                file.WriteContent(recordBuilder);
            }

            using (var storage = YoloFileStorage.OpenConnection())
            {
                foreach (YoloRequestFile file in requestFiles.OrderBy(f => f.BatchId))
                {
                    storage.UploadRequestFile(file);
                }
            }

            var processedWorkOrders = new List<int>();
            try
            {
                deliveryModelInterface.BeginTransaction();

                foreach (ReadModel.FiberYoloProvisioningRequestToSend request in requestsToSend.OrderBy(r => r.BatchId))
                {
                    YoloRequestFile requestFile = requestFiles.Single(file => file.Requests.Contains(request));

                    // clear result fields to ease possible request retry in the future
                    deliveryModelInterface.SetFiberYoloProvisioningResultReceived(request.RequestId, receivedOnUtc: null, filename: null, isSuccess: null, reason: null);

                    deliveryModelInterface.SetFiberYoloProvisioningRequestSent(request.RequestId, sentOnUtc: processingOnUtc, filename: requestFile.Filename);

                    if (processedWorkOrders.Contains(request.WorkOrderId)) continue;

                    DTO.Enums.FiberServiceWorkOrderStatus workOrderPerformedStatus = MapWorkOrderPerformedStatus(request.WorkOrderType);
                    deliveryModelInterface.UpdateFiberServiceWorkOrder(request.WorkOrderId, workOrderPerformedStatus, updateDateUtc: processingOnUtc);

                    switch (request.ActionType)
                    {
                        case ReadModel.Enums.FiberYoloProvisioningRequestActionType.Activation:
                            AddWorkOrderOperation(request.WorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceActivationRequestSent);
                            break;

                        case ReadModel.Enums.FiberYoloProvisioningRequestActionType.Deactivation:
                            AddWorkOrderOperation(request.WorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceDeactivationRequestSent);
                            break;
                    }

                    processedWorkOrders.Add(request.WorkOrderId);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
        }

        private void ProcessProvisioningResults()
        {
            var resultFiles = new List<YoloResultFile>();
            using (var storage = YoloFileStorage.OpenConnection())
            {
                resultFiles.AddRange(storage.GetUnprocessedResultFiles(YoloFileStorage.CyberSecurity));
                resultFiles.AddRange(storage.GetUnprocessedResultFiles(YoloFileStorage.HomeAssistance));
            }

            var results = new List<YoloResultFile.Result>();
            foreach (YoloResultFile file in resultFiles)
            {
                bool isAlreadyProcessed = deliveryReadModelInterface.GetFiberYoloProvisioningResultFilenames(filename: file.Filename).Count > 0;
                if (isAlreadyProcessed) continue;

                List<YoloResultFile.Result> fileResults = file.ReadContent();
                foreach (YoloResultFile.Result result in fileResults)
                {
                    result.EnsureValid(deliveryReadModelInterface);

                    YoloResultFile.Result duplicateResult = results.SingleOrDefault(result.IsDuplicate);
                    if (duplicateResult != null)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_RESULTDUPLICATED.AddPar(result.Request.ServiceNumber, result.Request.ActionType.ToString(), result.ResultFilename, duplicateResult.ResultFilename));
                    }

                    results.Add(result);
                }
            }

            Result.Results = results.GroupBy(result => result.ResultFilePath).ToDictionary(group => group.Key, group => group.Select(result => result.ToShortDescription()).ToList());

            var processedWorkOrders = new List<int>();
            try
            {
                deliveryModelInterface.BeginTransaction();

                foreach (YoloResultFile.Result result in results.OrderBy(r => r.IsSuccess)) // process failures first, so that in case of two services in different states, linked to a single work order (Cybersecurity with two devices), the work order will be marked as failed
                {
                    ReadModel.FiberYoloProvisioningRequestPendingResult request = result.Request;

                    deliveryModelInterface.SetFiberYoloProvisioningResultReceived(request.RequestId, receivedOnUtc: processingOnUtc, filename: result.ResultFilename, isSuccess: result.IsSuccess, reason: result.ResultReason);

                    if (processedWorkOrders.Contains(request.WorkOrderId)) continue;

                    if (result.IsSuccess)
                    {
                        DTO.Enums.FiberServiceWorkOrderStatus workOrderCompletedStatus = MapWorkOrderCompletedStatus(request.WorkOrderType);
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(request.WorkOrderId, workOrderCompletedStatus, updateDateUtc: processingOnUtc, endDateUtc: processingOnUtc);

                        switch (MapRequestActionType(request.WorkOrderType))
                        {
                            case DTO.Enums.FiberYoloProvisioningRequestActionType.Activation:
                                AddWorkOrderOperation(request.WorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceActivated);
                                if (request.ServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
                                {
                                    deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(request.AdditionalServiceId, DTO.Enums.ServiceStatus.Active, activatedOnUtc: processingDay);

                                    customerNotifications.Add(new DTO.FiberYoloEventToCustomerNotification
                                    {
                                        FiberServiceId = request.FiberServiceId,
                                        YoloServiceId = request.AdditionalServiceId,
                                        EventType = DTO.Enums.FiberServiceEventType.YoloServiceActivationRequestSent,
                                        ServiceType = (DTO.Enums.FiberServiceAdditionalServiceType)request.AdditionalServiceType
                                    });
                                }
                                break;

                            case DTO.Enums.FiberYoloProvisioningRequestActionType.Deactivation:
                                AddWorkOrderOperation(request.WorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceDeactivated);
                                if (request.ServiceStatus != ReadModel.Enums.ServiceStatuses.Deactivated)
                                {
                                    deliveryModelInterface.SetFiberServiceAdditionalServiceDeactivation(request.AdditionalServiceId, DTO.Enums.ServiceStatus.Deactivated, deactivatedOnUtc: processingDay);
                                }
                                break;
                        }
                    }
                    else
                    {
                        DTO.Enums.FiberServiceWorkOrderStatus workOrderFailedStatus = MapWorkOrderFailedStatus(request.WorkOrderType);
                        deliveryModelInterface.UpdateFiberServiceWorkOrder(request.WorkOrderId, workOrderFailedStatus, updateDateUtc: processingOnUtc, endDateUtc: processingOnUtc);

                        switch (MapRequestActionType(request.WorkOrderType))
                        {
                            case DTO.Enums.FiberYoloProvisioningRequestActionType.Activation:
                                AddWorkOrderOperation(request.WorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceActivationFailed);
                                break;

                            case DTO.Enums.FiberYoloProvisioningRequestActionType.Deactivation:
                                AddWorkOrderOperation(request.WorkOrderId, DTO.Enums.FiberServiceEventType.YoloServiceDeactivationFailed);
                                break;
                        }
                    }

                    processedWorkOrders.Add(request.WorkOrderId);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }

            int cyberSecurityRemoteFilesCount;
            int homeAssistanceRemoteFilesCount;
            using (var storage = YoloFileStorage.OpenConnection())
            {
                storage.ArchiveProcessedResultFiles(resultFiles);

                cyberSecurityRemoteFilesCount = storage.GetPendingRequestFilesCount(YoloFileStorage.CyberSecurity);
                homeAssistanceRemoteFilesCount = storage.GetPendingRequestFilesCount(YoloFileStorage.HomeAssistance);
            }

            deliveryModelInterface.SetFiberYoloProvisioningJobStatistics(provisioningJobId, cyberSecurityRemoteFilesCount, homeAssistanceRemoteFilesCount);
        }

        private void NotifyProvisioningResults()
        {
            List<ReadModel.FiberYoloProvisioningRequestPendingNotification> notifications = deliveryReadModelInterface.GetFiberYoloProvisioningRequestsPendingNotification();
            foreach (ReadModel.FiberYoloProvisioningRequestPendingNotification notification in notifications)
            {
                try
                {
                    JiraIssueData issueData = GetFailedProvisioningNotification(notification);
                    jiraHelper.CreateIssue(issueData);

                    deliveryModelInterface.SetFiberYoloProvisioningRequestNotified(notification.RequestId, notifiedOnUtc: processingOnUtc);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_RESULTNOTIFICATIONFAILURE.AddPar(notification.RequestId), ex);
                }
            }

            Result.ResultNotifications = notifications.Select(notification => notification.ServiceNumber).ToList();
        }

        private void FinalizeProcessing()
        {
            try
            {
                foreach (DTO.FiberYoloEventToCustomerNotification notification in customerNotifications)
                {
                    ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberYoloEventToCustomer", notification);
                }
            }
            catch (Exception ex)
            {
                processingErrors.Add(new Exception("SendCustomerNotifications", ex));
            }

            if (processingErrors.Count > 0)
            {
                string failedSteps = string.Join(", ", processingErrors.Select(error => error.Message));
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_PROCESSINGSTEPFAILURE.AddPar(failedSteps), new AggregateException(processingErrors));
            }

            try
            {
                deliveryModelInterface.SetFiberYoloProvisioningJobCompleted(provisioningJobId, completedOnUtc: DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_FINALIZATIONFAILURE, ex);
            }
        }

        private void AssignServiceNumber(ReadModel.FiberYoloPendingProvisioning provisioning)
        {
            string baseId = provisioning.AdditionalServiceId.ToString().PadLeft(10, '0');
            string serviceNumber = null;
            string additionalServiceNumber = null;

            switch (provisioning.AdditionalServiceType)
            {
                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                    ReadModel.FiberYoloCyberSecurityService cyberSecurityService = deliveryReadModelInterface.GetFiberYoloCyberSecurityService(additionalServiceId: provisioning.AdditionalServiceId);

                    serviceNumber = YoloFileStorage.CyberSecurity.CreateServiceNumber($"{baseId}01");
                    additionalServiceNumber = !string.IsNullOrWhiteSpace(cyberSecurityService.SerialNumber2) ? YoloFileStorage.CyberSecurity.CreateServiceNumber($"{baseId}02") : null;
                    break;

                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                    serviceNumber = YoloFileStorage.HomeAssistance.CreateServiceNumber($"{baseId}00");
                    break;
            }

            provisioning.ServiceNumber = serviceNumber;
            provisioning.ServiceNumber2 = additionalServiceNumber;
        }

        private JiraIssueData GetFailedProvisioningNotification(ReadModel.FiberYoloProvisioningRequestPendingNotification notification)
        {
            string operation;
            switch (notification.RequestActionType)
            {
                case ReadModel.Enums.FiberYoloProvisioningRequestActionType.Activation:
                    operation = "ATTIVAZIONE";
                    break;

                case ReadModel.Enums.FiberYoloProvisioningRequestActionType.Deactivation:
                    operation = "DISATTIVAZIONE";
                    break;

                default:
                    operation = "";
                    break;
            }

            string article;
            switch (notification.AdditionalServiceType)
            {
                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                    article = "CYBERSECURITY PLUS";
                    break;

                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                    article = "ASSISTENZA CASA";
                    break;

                default:
                    article = "";
                    break;
            }

            var description = new StringBuilder()
                .AppendLine($"La richiesta di provisioning {notification.ServiceNumber} è stata scartata da Yolo, si prega di procedere con le verifiche necessarie.")
                .AppendLine($"L'identificativo del servizio FIBRA è {notification.OFResourceId}")
                .AppendLine($"Il servizio Yolo è {article}")
                .AppendLine($"Operazione in errore: {operation}")
                .AppendLine();

            return new JiraIssueData
            {
                Summary = $"Scarto provisioning servizio Yolo - {notification.ServiceNumber}",
                Description = description.ToString(),
                Label = "YOLO_PROVISIONING_KO",
                ExternalReferenceId = notification.FiberServiceId.ToString()
            };
        }

        private static DTO.Enums.FiberServiceWorkOrderStatus MapWorkOrderStartedStatus(ReadModel.Enums.FiberServiceWorkOrderType workOrderType)
        {
            switch (workOrderType)
            {
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityActivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceActivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceActivationStarted;

                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityDeactivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceDeactivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceDeactivationStarted;
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"ProcessFiberYoloProvisionings.{nameof(MapWorkOrderStartedStatus)}", workOrderType.ToString()));
        }

        private static DTO.Enums.FiberServiceWorkOrderStatus MapWorkOrderPerformedStatus(ReadModel.Enums.FiberServiceWorkOrderType workOrderType)
        {
            switch (workOrderType)
            {
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityActivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceActivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceActivationPerformed;

                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityDeactivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceDeactivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceDeactivationPerformed;
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"ProcessFiberYoloProvisionings.{nameof(MapWorkOrderPerformedStatus)}", workOrderType.ToString()));
        }

        private static DTO.Enums.FiberServiceWorkOrderStatus MapWorkOrderCompletedStatus(ReadModel.Enums.FiberServiceWorkOrderType workOrderType)
        {
            switch (workOrderType)
            {
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityActivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceActivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceActivationCompleted;

                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityDeactivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceDeactivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceDeactivationCompleted;
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"ProcessFiberYoloProvisionings.{nameof(MapWorkOrderCompletedStatus)}", workOrderType.ToString()));
        }

        private static DTO.Enums.FiberServiceWorkOrderStatus MapWorkOrderFailedStatus(ReadModel.Enums.FiberServiceWorkOrderType workOrderType)
        {
            switch (workOrderType)
            {
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityActivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceActivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceActivationFailed;

                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityDeactivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceDeactivation:
                    return DTO.Enums.FiberServiceWorkOrderStatus.YoloServiceDeactivationFailed;
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"ProcessFiberYoloProvisionings.{nameof(MapWorkOrderFailedStatus)}", workOrderType.ToString()));
        }

        private static DTO.Enums.FiberYoloProvisioningRequestActionType MapRequestActionType(ReadModel.Enums.FiberServiceWorkOrderType workOrderType)
        {
            switch (workOrderType)
            {
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityActivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceActivation:
                    return DTO.Enums.FiberYoloProvisioningRequestActionType.Activation;

                case ReadModel.Enums.FiberServiceWorkOrderType.YoloCyberSecurityDeactivation:
                case ReadModel.Enums.FiberServiceWorkOrderType.YoloHomeAssistanceDeactivation:
                    return DTO.Enums.FiberYoloProvisioningRequestActionType.Deactivation;
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"ProcessFiberYoloProvisionings.{nameof(MapRequestActionType)}", workOrderType.ToString()));
        }

        private void AddWorkOrderOperation(int workOrderId, DTO.Enums.FiberServiceEventType eventType)
        {
            var operation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = processingOnUtc,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = false,
                ProcessingSuccess = true
            };

            deliveryModelInterface.AddFiberServiceOperation(workOrderId, eventType, operation);
        }

        public override void Reverse()
        {
        }
    }
}