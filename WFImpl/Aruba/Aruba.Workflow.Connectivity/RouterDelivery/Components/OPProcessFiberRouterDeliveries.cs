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
    public class OPProcessFiberRouterDeliveries : OperationBase<DTO.ProcessFiberRouterDeliveriesParameter, ReadModel.ProcessFiberRouterDeliveriesResult, NullWorkflowOperationValidator<DTO.ProcessFiberRouterDeliveriesParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberRouterDeliveries(DTO.ProcessFiberRouterDeliveriesParameter parameter) : base(parameter) { }

        private readonly JiraNotificationHelper jiraHelper = new JiraNotificationHelper();

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            Result = new ReadModel.ProcessFiberRouterDeliveriesResult
            {
                Details = new List<ReadModel.FiberRouterDeliveryProcessingResult>()
            };

            var processingResults = new List<ProcessingResult>();
            try
            {
                List<ReadModel.FiberServicePendingRouterDelivery> pendingDeliveries = deliveryReadModelInterface.GetFiberServicePendingRouterDeliveries();
                Result.ToProcess = pendingDeliveries.Count;

                foreach (ReadModel.FiberServicePendingRouterDelivery pendingDelivery in pendingDeliveries)
                {
                    ProcessingResult processingResult = ProcessDelivery(pendingDelivery);
                    processingResults.Add(processingResult);

                    if (processingResult.IsSuccess)
                    {
                        Result.Details.Add(processingResult.ToWorkflowResult(pendingDelivery));
                    }
                    else
                    {
                        Result.Details.Insert(0, processingResult.ToWorkflowResult(pendingDelivery));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_PROCESSINGFAILURE, ex);
            }
            finally
            {
                Result.Processed = processingResults.Count(result => result.IsSuccess);
                Result.Failed = processingResults.Count(result => !result.IsSuccess);
                Result.NotApplicable = processingResults.Count(result => result.IsNotApplicable);
            }

            if (processingResults.Any(result => !result.IsSuccess))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_PROCESSINGINCOMPLETE);
            }
        }

        private ProcessingResult ProcessDelivery(ReadModel.FiberServicePendingRouterDelivery pendingDelivery)
        {
            int workOrderId = pendingDelivery.WorkOrderId;

            DTO.FiberServiceOperation operation = new DTO.FiberServiceOperation
            {
                RequestDateUtc = DateTime.UtcNow,
                ProcessingSessionId = ParentWorkflow.Message.SessionID,
                ProcessingMessageId = ParentWorkflow.Message.MessageId,
                ProcessingAttempt = 1,
                ProcessingManualExecution = false
            };

            ProcessingInfo processingInfo = null;
            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(pendingDelivery.ServiceId);
                processingInfo = GetProcessingInfo(pendingDelivery, service);

                if (processingInfo.CanProcess)
                {
                    SetProcessingInit(workOrderId, processingInfo, operation);

                    if (string.IsNullOrWhiteSpace(operation.RequestNotificationId) && processingInfo.CanOpenJiraTask)
                    {
                        JiraIssueData issueData = GetJiraIssueData(processingInfo.ProcessingType, service);
                        JiraIssueId issueId = jiraHelper
                            .SetContext(service.FiberServiceOrderCustomerTypeId)
                            .CreateIssue(issueData);

                        operation.RequestNotificationId = issueId?.Key;
                        operation.RequestReasonMessage = issueId?.Key;
                    }

                    operation.ProcessingSuccess = true;

                    SetProcessingSuccess(workOrderId, processingInfo, operation);
                }
                else
                {
                    operation.ProcessingSuccess = true;
                }
            }
            catch (WorkflowOperationException ex)
            {
                operation.ProcessingSuccess = false;
                operation.ProcessingDetails = ProcessingErrorUtility.GetDescription(ex.MessageCode, ex.SystemException);
            }
            catch (Exception ex)
            {
                operation.ProcessingSuccess = false;
                operation.ProcessingDetails = ProcessingErrorUtility.GetDescription(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_DELIVERYPROCESSINGFAILURE, ex);
            }

            if (processingInfo?.CanProcess == true && !operation.ProcessingSuccess)
            {
                SetProcessingFailure(workOrderId, processingInfo, operation);
            }

            return new ProcessingResult
            {
                ProcessingInfo = processingInfo,
                ProcessingOperation = operation
            };
        }

        private void SetProcessingInit(int workOrderId, ProcessingInfo processingInfo, DTO.FiberServiceOperation operation)
        {
            operation.RequestNotificationId = processingInfo.SdoNotifyIssueKey;
            operation.RequestReasonMessage = processingInfo.SdoNotifyIssueKey;

            if (processingInfo.OperationId.HasValue) return;

            try
            {
                processingInfo.OperationId = deliveryModelInterface.AddFiberServiceOperation(workOrderId, processingInfo.SdoNotifyEventType, operation);
            }
            catch (Exception ex)
            {
                processingInfo.OperationId = null;

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_PROCESSINGSTATESAVEFAILURE.AddPar("INITIAL"), ex);
            }
        }

        private void SetProcessingFailure(int workOrderId, ProcessingInfo processingInfo, DTO.FiberServiceOperation operation)
        {
            operation.ProcessingAttempt = processingInfo.Attempt + 1;

            try
            {
                if (processingInfo.OperationId.HasValue)
                {
                    deliveryModelInterface.UpdateFiberServiceOperation(processingInfo.OperationId.Value, operation);
                }
                else
                {
                    deliveryModelInterface.AddFiberServiceOperation(workOrderId, processingInfo.SdoNotifyEventType, operation);
                }
            }
            catch
            {
                // ok, problem details will be stored in scheduler results
            }
        }

        private void SetProcessingSuccess(int workOrderId, ProcessingInfo processingInfo, DTO.FiberServiceOperation operation)
        {
            try
            {
                DateTime processingDateUtc = DateTime.UtcNow;

                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.UpdateFiberServiceOperation(processingInfo.OperationId.Value, operation);

                if (processingInfo.ProcessingType == ProcessingType.LineActivationCanceledReturn)
                {
                    int routerReturnWorkOrderId = deliveryModelInterface.CreateFiberServiceWorkOrder(new DTO.FiberServiceWorkOrder
                    {
                        OrderCodeOLO = $"Router_{processingInfo.ServiceId}D",
                        Type = DTO.Enums.FiberServiceWorkOrderType.RouterReturn,
                        FiberServiceId = processingInfo.ServiceId,
                        StartDateUtc = processingDateUtc,
                        Status = DTO.Enums.FiberServiceWorkOrderStatus.RouterReturnPending
                    });

                    deliveryModelInterface.AddFiberServiceOperation(routerReturnWorkOrderId, DTO.Enums.FiberServiceEventType.RouterReturnNeeded, new DTO.FiberServiceOperation
                    {
                        RequestDateUtc = processingDateUtc,
                        ProcessingSessionId = ParentWorkflow.Message.SessionID,
                        ProcessingMessageId = ParentWorkflow.Message.MessageId,
                        ProcessingAttempt = 1,
                        ProcessingManualExecution = false,
                        ProcessingSuccess = true
                    });

                    int routerReturnId = deliveryModelInterface.CreateFiberServiceRouterReturn(processingInfo.ServiceId, routerReturnWorkOrderId, processingDateUtc);

                    deliveryModelInterface.SetFiberServiceRouterReturnId(processingInfo.ServiceId, routerReturnId);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_PROCESSINGSTATESAVEFAILURE.AddPar("SUCCESS"), ex);
            }
        }

        private ProcessingInfo GetProcessingInfo(ReadModel.FiberServicePendingRouterDelivery pendingDelivery, ReadModel.FiberService service)
        {
            switch (pendingDelivery.WorkOrderStatus)
            {
                case ReadModel.Enums.FiberServiceWorkOrderStatus.RouterDeliveryAllowed:
                    if (service.ConnectivityStatus == ReadModel.Enums.ConnectivityServiceStatus.ActivationCancelled) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_DELIVERYSTATUSNOTSUPPORTED.AddPar($"{pendingDelivery.WorkOrderStatus} (activation is canceled)"));

                    return new ProcessingInfo
                    {
                        CanProcess = true,
                        ProcessingType = ProcessingType.LineActivationDelivery,
                        CanOpenJiraTask = true,
                        SdoNotifyEventType = DTO.Enums.FiberServiceEventType.RouterDeliverySdoNotify,
                        SdoNotifyIssueKey = pendingDelivery.DeliverySdoNotifyIssueKey,
                        ServiceId = service.ServiceID,
                        OperationId = pendingDelivery.DeliverySdoNotifyOperationId,
                        Attempt = pendingDelivery.DeliverySdoNotifyProcessingAttempt ?? 0
                    };

                case ReadModel.Enums.FiberServiceWorkOrderStatus.RouterDeliveryRequestSent:
                case ReadModel.Enums.FiberServiceWorkOrderStatus.RouterDeliveryCompleted:
                    if (service.ConnectivityStatus != ReadModel.Enums.ConnectivityServiceStatus.ActivationCancelled) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_DELIVERYSTATUSNOTSUPPORTED.AddPar($"{pendingDelivery.WorkOrderStatus} (activation is not canceled)"));

                    ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(service.FirstOrderId.Value);
                    return new ProcessingInfo
                    {
                        CanProcess = orderInfo.IsCanceled,
                        ProcessingType = orderInfo.IsCanceled ? ProcessingType.LineActivationCanceledReturn : ProcessingType.LineActivationCanceledWaiting,
                        CanOpenJiraTask = false,
                        SdoNotifyEventType = DTO.Enums.FiberServiceEventType.RouterDeliveryReverseNeeded,
                        SdoNotifyIssueKey = pendingDelivery.ReturnSdoNotifyIssueKey,
                        ServiceId = service.ServiceID,
                        OperationId = pendingDelivery.ReturnSdoNotifyOperationId,
                        Attempt = pendingDelivery.ReturnSdoNotifyProcessingAttempt ?? 0
                    };
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_DELIVERYSTATUSNOTSUPPORTED.AddPar(pendingDelivery.WorkOrderStatus.ToString()));
        }

        private JiraIssueData GetJiraIssueData(ProcessingType processingType, ReadModel.FiberService service)
        {
            var description = new StringBuilder();

            switch (processingType)
            {
                case ProcessingType.LineActivationDelivery:
                    description = description
                        .AppendLine("Si richiede di eseguire la spedizione del router 10 G per il seguente ordine")
                        .Append("* Codice ordine: ")
                        .AppendLine(service.FirstOrderId.ToString());

                    return new JiraIssueData
                    {
                        Summary = $"{service.FirstOrderId} - Invio router 10G",
                        Description = description.ToString(),
                        Label = "FIBRA_SPEDIZIONE_ROUTER_10G",
                        ExternalReferenceId = service.ServiceID.ToString()
                    };

                case ProcessingType.LineActivationCanceledReturn:
                    ReadModel.FiberServiceWorkOrder activationWorkOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(service.ActivationWorkOrderId.Value);
                    string lineIdentifier = activationWorkOrder.OrderCodeOLO;

                    description = description
                        .AppendLine("Si richiede di procedere al ritiro del router 10 G per la seguente linea")
                        .Append("* Workorder: ")
                        .AppendLine(lineIdentifier)
                        .AppendLine()
                        .AppendLine("Aprire un task su MAGLOG con le seguenti informazioni:")
                        .AppendLine("* Nome e cognome del cliente")
                        .AppendLine("* Indirizzo completo di CAP del cliente")
                        .AppendLine("* Email del cliente")
                        .AppendLine("* Numero di telefono")
                        .AppendLine("* Giorno e ora in cui prenotare la presa → Da concordare con il cliente")
                        .AppendLine("* Dimensioni e peso formali del pacco → Inserendo sempre 27x22x9,5cm per 1,2 kg")
                        .AppendLine("* Si richiede la spedizione più economica (circa 10€)");

                    return new JiraIssueData
                    {
                        Summary = $"{lineIdentifier} - Ritiro router 10G",
                        Description = description.ToString(),
                        Label = "FIBRA_RITIRO_ROUTER_10G",
                        ExternalReferenceId = service.ServiceID.ToString()
                    };
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERDELIVERY_DELIVERIESPROCESSING_PROCESSINGTYPENOTSUPPORTED.AddPar(processingType.ToString()));
        }

        public override void Reverse()
        {
        }

        enum ProcessingType
        {
            LineActivationDelivery,
            LineActivationCanceledReturn,
            LineActivationCanceledWaiting
        }

        class ProcessingInfo
        {
            public bool CanProcess { get; set; }
            public ProcessingType ProcessingType { get; set; }
            public bool CanOpenJiraTask { get; set; }
            public DTO.Enums.FiberServiceEventType SdoNotifyEventType { get; set; }
            public string SdoNotifyIssueKey { get; set; }
            public int ServiceId { get; set; }
            public int? OperationId { get; set; }
            public int Attempt { get; set; }
        }

        private class ProcessingResult
        {
            public ProcessingInfo ProcessingInfo { get; set; }
            public DTO.FiberServiceOperation ProcessingOperation { get; set; }

            public bool IsSuccess => ProcessingOperation?.ProcessingSuccess ?? false;
            public bool IsNotApplicable => IsSuccess && ProcessingInfo?.CanProcess == false;

            public ReadModel.FiberRouterDeliveryProcessingResult ToWorkflowResult(ReadModel.FiberServicePendingRouterDelivery pendingDelivery) => new ReadModel.FiberRouterDeliveryProcessingResult
            {
                ServiceId = pendingDelivery.ServiceId,
                WorkOrderCode = pendingDelivery.WorkOrderCode,
                Type = ProcessingInfo?.ProcessingType.ToString() ?? "UNKNOWN",
                Details = !IsSuccess ? $"ERROR: {ProcessingOperation?.ProcessingDetails}" : null
            };
        }
    }
}