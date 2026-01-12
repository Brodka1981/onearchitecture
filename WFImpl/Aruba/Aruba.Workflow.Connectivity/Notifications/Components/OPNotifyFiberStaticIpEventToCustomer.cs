using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberStaticIpEventToCustomer : OperationBase<DTO.FiberStaticIpEventCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberStaticIpEventCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberStaticIpEventToCustomer(DTO.FiberStaticIpEventCustomerNotification parameter) : base(parameter) { }

        DELIVERY_ReadModelInterface deliveryReadModelInterface;
        CUST_ReadModelInterface custReadModelInterface;

        private ReadModel.FiberService service;
        private ReadModel.Anagrafica customer;
        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                FiberCustomerNotification notificationData = GetNotificationData();
                if (notificationData != null)
                {
                    notificationHelper.SendCustomerNotification(service, null, notificationData);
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

        public override void Reverse()
        {
        }

        private FiberCustomerNotification GetNotificationData()
        {
            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.StaticIpv4Activated:
                    if (service.StaticIpv4AdditionalServiceId != Parameter.StaticIpAdditionalServiceId || Parameter.IsOnDemandRequest && service.StaticIpv4ServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
                    {
                        return null;
                    }

                    ReadModel.FiberServiceIpAddress ipv4Address = deliveryReadModelInterface.GetFiberServiceIpAddresses(Parameter.ServiceId)
                        .Single(ipAddress => ipAddress.AddressType == ReadModel.Enums.FiberServiceIpAddressType.Ipv4);

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.IPV4_Attivo,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                            new NTF.Parameter("IS_MISE", service.IsMise ? "SI" : "NO"),
                            new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("INDIRIZZO_IPV4", ipv4Address.Address),
                            new NTF.Parameter("LINEA", Parameter.IsOnDemandRequest ? "ATTIVO" : "NONATTIVO"),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = !Parameter.ForceNotification,
                        ContextCode = GetEventContextCode("IPv4")
                    };

                case DTO.Enums.FiberServiceEventType.StaticIpv4DeactivationRequested:
                    {
                        return new FiberCustomerNotification
                        {
                            Type = NTF.NotificationTypes.IPV4_richiesta_Disattivazione,
                            Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                            new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                            SendEmailToCustomer = true,
                            SendSmsToCustomer = false,
                            SendSmsToContactPerson = false,
                            SendOnce = true,
                            ContextCode = GetEventContextCode("IPv4")
                        };
                    }

                case DTO.Enums.FiberServiceEventType.StaticIpv4Deactivated:
                    {
                        return new FiberCustomerNotification
                        {
                            Type = NTF.NotificationTypes.IPV4_Disattivato,
                            Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                            new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)

                        },
                            SendEmailToCustomer = true,
                            SendSmsToCustomer = false,
                            SendSmsToContactPerson = false,
                            SendOnce = true,
                            ContextCode = GetEventContextCode("IPv4")
                        };
                    }

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        private string GetEventContextCode(string type) => $"{type}_{Parameter.StaticIpAdditionalServiceId}";
    }
}