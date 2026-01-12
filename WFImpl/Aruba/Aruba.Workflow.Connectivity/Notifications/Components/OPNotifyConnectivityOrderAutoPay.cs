using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyConnectivityOrderAutoPay : OperationBase<DTO.ConnectivityOrderAutoPayNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.ConnectivityOrderAutoPayNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyConnectivityOrderAutoPay(DTO.ConnectivityOrderAutoPayNotification parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;

        private ReadModel.FiberService service;
        private ReadModel.FiberOrderInfo orderInfo;
        private ReadModel.Anagrafica customer;
        public override void Run()
        {
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            try
            {
                orderInfo = technoServReadModelInterface.GetFiberOrderInfo(Parameter.OrderId);
                if (orderInfo != null)
                {
                    service = deliveryReadModelInterface.GetFiberService(orderInfo.ServiceId);
                    customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                    FiberCustomerNotification notificationData = GetNotificationData();
                    if (notificationData != null)
                    {
                        notificationHelper.SendCustomerNotification(service, Parameter.OrderId, notificationData);
                    }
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
        }

        private FiberCustomerNotification GetNotificationData()
        {
            NTF.NotificationTypes notificationType = GetNotificationType(orderInfo);

            if (notificationType == NTF.NotificationTypes.AutoPagOK)
            {
                ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());

                var nextExpirationDate = service.ExpiresOnUtc;
                if (service.PendingRenewOrderId.HasValue)
                {
                    nextExpirationDate = nextExpirationDate.Value.AddMonths(service.Duration);
                }

                return new FiberCustomerNotification
                {
                    Type = NTF.NotificationTypes.AutoPagOK,
                    Parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                        new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                        new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                        new NTF.Parameter("COGNOME", customer.CognomeRs),
                        new NTF.Parameter("DATA_SCADENZA_ORDINE", orderInfo.OrderDate),
                        new NTF.Parameter("IDORDINE", Parameter.OrderId),
                        new NTF.Parameter("LOGIN", service.Login),
                        new NTF.Parameter("NOME", customer.Nome),
                        new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                    },
                    SendEmailToCustomer = true,
                    SendSmsToCustomer = false,
                    SendSmsToContactPerson = false,
                    SendOnce = true
                };
            }
            else if (notificationType == NTF.NotificationTypes.AutoPagInstallazOK)
            {
                ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());

                return new FiberCustomerNotification
                {
                    Type = notificationType,
                    Parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                        new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                        new NTF.Parameter("COGNOME", customer.CognomeRs),
                        new NTF.Parameter("IDORDINE", Parameter.OrderId),
                        new NTF.Parameter("INSTALLAZ_PERSONALIZ", orderTotal.TotalWithVat),
                        new NTF.Parameter("LOGIN", service.Login),
                        new NTF.Parameter("NOME", customer.Nome),
                        new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                    },
                    SendEmailToCustomer = true,
                    SendSmsToCustomer = false,
                    SendSmsToContactPerson = false,
                    SendOnce = true
                };
            }
            else if (notificationType == NTF.NotificationTypes.AutoPagInstallazKO)
            {
                ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());

                return new FiberCustomerNotification
                {
                    Type = notificationType,
                    Parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                        new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                        new NTF.Parameter("COGNOME", customer.CognomeRs),
                        new NTF.Parameter("DATA_SCADENZA_ORDINE", orderInfo.OrderDate),
                        new NTF.Parameter("IDORDINE", Parameter.OrderId),
                        new NTF.Parameter("INSTALLAZ_PERSONALIZ", orderTotal.TotalWithVat),
                        new NTF.Parameter("LOGIN", service.Login),
                        new NTF.Parameter("NOME", customer.Nome),
                        new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                    },
                    SendEmailToCustomer = true,
                    SendSmsToCustomer = false,
                    SendSmsToContactPerson = false,
                    SendOnce = true
                };
            }
            else
            {
                return null;
            }
        }

        private NTF.NotificationTypes GetNotificationType(ReadModel.FiberOrderInfo order)
        {
            if (service.CustomInstallationOrderId.HasValue && service.CustomInstallationOrderId.Value == Parameter.OrderId)
            {
                return Parameter.IsSuccess ? NTF.NotificationTypes.AutoPagInstallazOK : NTF.NotificationTypes.AutoPagInstallazKO;
            }
            else if (order.IsRenew)
            {
                return Parameter.IsSuccess ? NTF.NotificationTypes.AutoPagOK : null;
            }
            else
            {
                return null;
            }
        }

        public override void Reverse()
        {
        }
    }
}