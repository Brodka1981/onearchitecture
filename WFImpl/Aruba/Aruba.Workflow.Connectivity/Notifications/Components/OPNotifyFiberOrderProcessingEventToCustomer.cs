using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberOrderProcessingEventToCustomer : OperationBase<DTO.FiberOrderProcessingEventCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberOrderProcessingEventCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberOrderProcessingEventToCustomer(DTO.FiberOrderProcessingEventCustomerNotification parameter) : base(parameter)
        {
        }

        TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        TECHNO_SERV_ReadModelInterface technoServReadModelInterface;
        TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        CUST_ReadModelInterface custReadModelInterface;

        private ReadModel.FiberService service;

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                notificationHelper.SendCustomerNotification(service, Parameter.OrderId, GetNotificationData());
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
            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.ActivationRequestSent:
                {
                    NTF.NotificationTypes notificationType;
                    ReadModel.CustomerResult customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, service.LoginID, true).Customers.FirstOrDefault();
                    ReadModel.FiberOrderInfo orderInfo = technoServReadModelInterface.GetFiberOrderInfo(Parameter.OrderId);

                    var offerta = service.IsMise ? "SI_MISE" : "NO_MISE";
                    if (service.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.NewActivation)
                    {
                        offerta += "_NO_PORTABILITY";
                    }
                    else if (service.VoiceServiceActivationType == ReadModel.Enums.FiberServiceVoiceActivationType.Migration)
                    {
                        offerta += "_SI_PORTABILITY";
                    }
                    
                    var parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                        new NTF.Parameter("COGNOME", customer.CustomerLastName),
                        new NTF.Parameter("IDORDINE", Parameter.OrderId),
                        new NTF.Parameter("IS_MISE", service.IsMise ? "SI" : "NO"),
                        new NTF.Parameter("LOGIN", service.Login),
                        new NTF.Parameter("NOME", customer.CustomerFirstName),
                        new NTF.Parameter("OFFERTA", offerta),
                        new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                        new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString())
                    };

                    switch (service.ActivationType)
                    {
                        case ReadModel.Enums.FiberServiceActivationType.Migration:
                            notificationType = !orderInfo.IsSddPaymentInProgress ? NTF.NotificationTypes.Pagamento_Ordine_Reg_Migraz : NTF.NotificationTypes.Pagamento_Programmato_Migraz;
                            break;

                        default:
                            notificationType = !orderInfo.IsSddPaymentInProgress ? NTF.NotificationTypes.ConfPrimoOrdinePagato : NTF.NotificationTypes.Pagamento_Programmato;
                            break;
                    }

                    return new FiberCustomerNotification
                    {
                        Type = notificationType,
                        Parameters = parameters,
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true
                    };
                }

                case DTO.Enums.FiberServiceEventType.ActivationCancelled:
                {
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.CancellazioneAC,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("IDORDINE", Parameter.OrderId)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true
                    };
                }

                case DTO.Enums.FiberServiceEventType.LineResumed:
                {
                    ReadModel.FiberOrderInfo order = technoServReadModelInterface.GetFiberOrderInfo(Parameter.OrderId);
                    ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());
                    ReadModel.CustomerResult customer = technoCustReadModelInterface.GetCustomers(null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, service.LoginID, true).Customers.FirstOrDefault();

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.RiattivazioneLinea,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("CANONE_MENSILE", orderTotal.TotalWithVat),
                            new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                            new NTF.Parameter("COGNOME", customer.CustomerLastName),
                            new NTF.Parameter("IDORDINE", Parameter.OrderId),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.CustomerFirstName),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true
                    };
                }

                case DTO.Enums.FiberServiceEventType.LineDeactivated:
                {
                    ReadModel.OrderTotal orderTotal = technoCommReadModelInterface.GetOrderTotal(Parameter.OrderId.ToString());
                    ReadModel.Anagrafica customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.LineaDismessaRecuperoInsoluto,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("IDORDINE", Parameter.OrderId),
                            new NTF.Parameter("IMPORTO", orderTotal.TotalWithVat),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = true,
                        SendSmsToContactPerson = false,
                        SendOnce = true
                    };
                }

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        public override void Reverse()
        {
        }
    }
}