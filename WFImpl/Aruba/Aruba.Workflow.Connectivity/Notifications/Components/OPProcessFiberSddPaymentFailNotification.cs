using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPProcessFiberSddPaymentFailNotification : OperationBase<DTO.ProcessFiberSddPaymentFailNotificationParameter, ReadModel.ProcessFiberSddPaymentFailNotificationResult, NullWorkflowOperationValidator<DTO.ProcessFiberSddPaymentFailNotificationParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPProcessFiberSddPaymentFailNotification(DTO.ProcessFiberSddPaymentFailNotificationParameter parameter) : base(parameter) { }

        private CUST_ReadModelInterface custReadModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        private NotificationHelper notificationHelper;

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(new CUST_ReadModelInterface(UserContext));

            Result = new ReadModel.ProcessFiberSddPaymentFailNotificationResult
            {
                Found = 0,
                Processed = 0,
                Failed = 0,
                Details = new List<ReadModel.ProcessFiberSddPaymentFailNotificationResultDetail>()
            };

            try
            {
                DateTime paymentEnqueuedBefore = DateTime.Today.AddDays(-Parameter.MinDaysAfterPaymentEnqueue + 1);
                DateTime? paymentEnqueuedAfter = Parameter.MaxDaysAfterPaymentEnqueue.HasValue ? (DateTime?)DateTime.Today.Date.AddDays(-Parameter.MaxDaysAfterPaymentEnqueue.Value) : null;

                List<ReadModel.FiberServiceSddPaymentFailNotificationToProcess> notificationData = technoServReadModelInterface.GetFiberSddPaymentFailNotificationsToProcess(paymentEnqueuedBefore, paymentEnqueuedAfter);
                Result.Found = notificationData.Count;

                foreach (ReadModel.FiberServiceSddPaymentFailNotificationToProcess serviceNotificationData in notificationData)
                {
                    ProcessNotification(serviceNotificationData);
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_BATCHPROCESSINGFAILURE, ex);
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_PROCESSINGINCOMPLETE);
            }
        }

        private void ProcessNotification(ReadModel.FiberServiceSddPaymentFailNotificationToProcess serviceNotificationData)
        {
            ProcessingResult customerProcessingResult = ProcessCustomerNotification(serviceNotificationData);
            ProcessingResult operatorProcessingResult = ProcessOperatorNotification(serviceNotificationData);

            bool isProcessed = customerProcessingResult.IsProcessed || operatorProcessingResult.IsProcessed;
            bool isFailed = customerProcessingResult.ErrorCode != null || operatorProcessingResult.ErrorCode != null;

            if (isProcessed)
            {
                Result.Processed++;
            }
            else if (!isFailed)
            {
                Result.AlreadyProcessed++;
            }

            if (isFailed)
            {
                Result.Failed++;
            }

            if (isProcessed || isFailed)
            {
                Result.Details.Add(new ReadModel.ProcessFiberSddPaymentFailNotificationResultDetail
                {
                    ServiceId = serviceNotificationData.ServiceId,
                    OrderId = serviceNotificationData.OrderId,
                    IsProcessed = isProcessed,
                    CustomerProcessingError = ProcessingErrorUtility.GetDescription(customerProcessingResult.ErrorCode, customerProcessingResult.Exception),
                    OperatorProcessingError = ProcessingErrorUtility.GetDescription(operatorProcessingResult.ErrorCode, operatorProcessingResult.Exception)
                });
            }
        }

        private ProcessingResult ProcessCustomerNotification(ReadModel.FiberServiceSddPaymentFailNotificationToProcess serviceNotificationData)
        {
            ProcessingResult processingResult = new ProcessingResult();

            try
            {
                processingResult.IsProcessed = NotifyCustomer(serviceNotificationData);
            }
            catch (WorkflowOperationException ex)
            {
                processingResult.ErrorCode = ex.MessageCode;
                processingResult.Exception = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingResult.ErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_PROCESSINGFAILURE;
                processingResult.Exception = ex;
            }

            return processingResult;
        }

        private ProcessingResult ProcessOperatorNotification(ReadModel.FiberServiceSddPaymentFailNotificationToProcess serviceNotificationData)
        {
            ProcessingResult processingResult = new ProcessingResult();

            List<ReadModel.FiberServiceReminder> reminders = deliveryReadModelInterface.GetFiberServiceReminders(serviceNotificationData.ServiceId, "NotifyOperatorFirstOrderSddPaymentFail_Enqueue+5");
            if (!reminders.Any(reminder => reminder.ReminderContext == serviceNotificationData.SddPaymentId.ToString() && reminder.ProcessedOnUtc.HasValue))
            {
                try
                {
                    ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberSddPaymentFailToOperator", new DTO.FiberSddPaymentFailOperatorNotification
                    {
                        ServiceId = serviceNotificationData.ServiceId,
                        OrderId = serviceNotificationData.OrderId,
                        SddPaymentId = serviceNotificationData.SddPaymentId
                    });

                    processingResult.IsProcessed = true;
                }
                catch (Exception ex)
                {
                    processingResult.ErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_PROCESSINGFAILURE;
                    processingResult.Exception = ex;
                }
            }

            return processingResult;
        }

        private bool NotifyCustomer(ReadModel.FiberServiceSddPaymentFailNotificationToProcess serviceNotificationData)
        {
            var notification = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.Aut_Pag_SDD_KO,
                Context = new FiberNotification.ContextData
                {
                    ServiceId = serviceNotificationData.ServiceId,
                    OrderId = serviceNotificationData.OrderId
                },
                ContextCode = serviceNotificationData.SddPaymentId.ToString(),
                SendEmailToCustomer = true,
                SendSmsToCustomer = true,
                SendOnce = false // explicit check is performed below
            };

            if (notificationHelper.IsCustomerNotificationSent(notification)) return false;

            ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(serviceNotificationData.ServiceId);
            ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(serviceNotificationData.OrderId.ToString());
            ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(serviceNotificationData.OrderId);
            ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

            notification.Parameters = new List<NTF.Parameter>
            {
                new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                new NTF.Parameter("COGNOME", customer.CognomeRs),
                new NTF.Parameter("DATA_SCADENZA_ORDINE", orderInfo.OrderDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                new NTF.Parameter("IDORDINE", serviceNotificationData.OrderId),
                new NTF.Parameter("LOGIN", service.Login),
                new NTF.Parameter("NOME", customer.Nome),
                new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
            };

            notificationHelper.SendCustomerNotification(service, serviceNotificationData.OrderId, notification);

            return true;
        }

        public override void Reverse()
        {
        }

        private class ProcessingResult
        {
            public MessageCode ErrorCode { get; set; }
            public Exception Exception { get; set; }
            public bool IsProcessed { get; set; }
        }
    }
}