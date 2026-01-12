using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberDeletePaymentDeviceToCustomer : OperationBase<DTO.FiberDeletePaymentDeviceCustomerNotification, ReadModel.FiberDeletePaymentDeviceCustomerNotificationResult, NullWorkflowOperationValidator<DTO.FiberDeletePaymentDeviceCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberDeletePaymentDeviceToCustomer(DTO.FiberDeletePaymentDeviceCustomerNotification parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private NotificationHelper notificationHelper;


        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);

            var processingResults = new List<ReadModel.FiberDeletePaymentDeviceCustomerNotificationResultDetail>();
            Result = new ReadModel.FiberDeletePaymentDeviceCustomerNotificationResult { Details = processingResults };

            try
            {
                foreach (var fiberServiceId in Parameter.FiberServiceIds)
                {
                    ReadModel.FiberDeletePaymentDeviceCustomerNotificationResultDetail processingResult = ProcessNotification(fiberServiceId);
                    processingResults.Add(processingResult);
                }

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }

            if (processingResults.Any(result => !result.IsProcessed))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_DELETEDEVICE_PROCESSINGINCOMPLETE);
            }
        }

        private ReadModel.FiberDeletePaymentDeviceCustomerNotificationResultDetail ProcessNotification(int fiberServiceId)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;
            var isProcessed = false;
            try
            {
                ReadModel.FiberService serviceDetails = deliveryReadModelInterface.GetFiberService(fiberServiceId);
                FiberCustomerNotification notification = GetNotificationData(serviceDetails);

                notificationHelper.SendCustomerNotification(serviceDetails, serviceDetails.OrderID, notification);
                isProcessed = true;
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_DELETEDEVICE_PROCESSINGFAILURE;
                processingException = ex;
            }

            return new ReadModel.FiberDeletePaymentDeviceCustomerNotificationResultDetail()
            {
                ServiceId = fiberServiceId,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            };
        }

        public override void Reverse()
        {
        }

        private FiberCustomerNotification GetNotificationData(ReadModel.FiberService service)
        {
            var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

            return new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.RimozioneMetodoPagamento,
                Parameters = new List<NTF.Parameter>
                {
                  new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                  new NTF.Parameter("COGNOME", customer.CognomeRs),
                  new NTF.Parameter("LOGIN", service.Login),
                  new NTF.Parameter("NOME", customer.Nome),
                  new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                  new NTF.Parameter("INDIRIZZO", service.ActivationAddress)
                },
                SendEmailToCustomer = true,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = $"FiberServiceID_{service.ServiceID}"
            };
        }
    }
}