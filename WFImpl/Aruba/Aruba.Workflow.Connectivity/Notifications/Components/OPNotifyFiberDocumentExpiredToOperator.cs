using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberDocumentExpiredToOperator : OperationBase<DTO.FiberDocumentExpiredParameter, ReadModel.ProcessFiberDocumentExpiredToOperatorResult, NullWorkflowOperationValidator<DTO.FiberDocumentExpiredParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPNotifyFiberDocumentExpiredToOperator(DTO.FiberDocumentExpiredParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private JiraNotificationHelper jiraIssueHelper;

        public override void Run()
        {
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            jiraIssueHelper = new JiraNotificationHelper();
            Result = new ReadModel.ProcessFiberDocumentExpiredToOperatorResult() { Results = new List<ReadModel.ProcessFiberDocumentExpiredToOperatorDetail>() };

            try
            {

                //get expired document
                var documentsExiperdList = deliveryReadModelInterface.GetFiberDocumentExpired(Parameter.ReminderCode);

                var serviceIds = string.Join(",", documentsExiperdList.Select(s => s.ServiceID));

                ReadModel.FiberOrderBasicInfoResult ordersSearchResult = technoServReadModelInterface.GetFiberOrders(serviceIds: serviceIds);
                var orders = ordersSearchResult.Orders;

                foreach (var order in orders)
                {
                    Result.Results.Add(Process(order));
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERDOCUMENTEXPIREDTOOPERATOR_PROCESSINGFAILURE, ex);
            }

            if (Result.Results.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERDOCUMENTEXPIREDTOOPERATOR_PROCESSINGINCOMPLETE);
            }
        }

        private ReadModel.ProcessFiberDocumentExpiredToOperatorDetail Process(ReadModel.FiberOrderBasicInfo order)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                if (!order.Paid)
                {
                    //delete order
                    technoCommModelInterface.CancelOrder(order.OrderId);
                }
                else
                {
                    //open jira task
                    var orderAmount = technoServReadModelInterface.GetCostOrderByOrderId((int)order.OrderId);
                    if (orderAmount != null)
                    {
                        CreateJiraIssue((int)order.OrderId, (decimal)orderAmount, order.ServiceId, order.OrderDate);
                        deliveryModelInterface.SetFiberServiceReminderProcessed(order.ServiceId, Parameter.ReminderCode, DateTime.UtcNow);
                    }
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERDOCUMENTEXPIREDTOOPERATOR;
                processingException = ex;
            }

            return new ReadModel.ProcessFiberDocumentExpiredToOperatorDetail
            {
                ServiceId = order.ServiceId,
                IsProcessed = processingErrorCode == null,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            };
        }

        private void CreateJiraIssue(int orderId, decimal orderAmount, int serviceId, DateTime orderDate)
        {

            var body = new JiraIssueData
            {
                Description = $"Sono trascorsi 3 mesi senza il caricamento di un documento di identità, si richiede di annullare l'ordine ed effettuare  il riaccredito dell'importo pagato. \n * Codice ordine: {orderId} \n * Importo ordine: {Math.Round(orderAmount, 2)} € IVA esclusa \n* Data ordine: {orderDate.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)}",
                Label = "ANNULLAMENTO_ORDINE_ATTIVAZIONE",
                ExternalReferenceId = serviceId.ToString(),
                Summary = $"{orderId} - Annullamento ordine fibra per assenza di documento"
            };

            jiraIssueHelper.CreateIssue(body);
        }

        public override void Reverse()
        {
        }
    }
}