using Aruba.Business.DTO;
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
    public class OPNotifyFiberStopGoEventToCustomer : OperationBase<DTO.FiberServiceStopGoParameters, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberServiceStopGoParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberStopGoEventToCustomer(DTO.FiberServiceStopGoParameters parameter) : base(parameter) { }

        CUST_ReadModelInterface custReadModelInterface;
        NotificationHelper notificationHelper;
        DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public override void Run()
        {
            custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            notificationHelper = new NotificationHelper(custReadModelInterface);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            try
            {
                //se arrivo dal Job per l'invio di comunicazioni per il rinnovo dello stop&Go
                if (Parameter.EventType == DTO.Enums.FiberServiceEventType.StopGoPeriodReactivated)
                {
                    //recupera gli stop&go scaduti
                    List<ReadModel.StopGoItemRenewal> stopGoToRenewal = deliveryReadModelInterface.GetFiberServiceRenewals();
                    //per ogni stop&go scaduto invio la notifica
                    foreach (ReadModel.StopGoItemRenewal stopGo in stopGoToRenewal)
                    {
                        BuildAndSendNotification(new FiberServiceStopGoParameters()
                        {
                            EventType = DTO.Enums.FiberServiceEventType.StopGoPeriodReactivated,
                            ServiceId = stopGo.ServiceId,
                            RenewContractDate = stopGo.RenewContractDate,
                            SendEmail = Parameter.SendEmail,
                            SendSMS = Parameter.SendSMS
                        });
                    }
                    return;
                }

                //se arrivo dal controller per l'attivazione dello stop&Go
                BuildAndSendNotification(Parameter);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }
        }

        private void BuildAndSendNotification(FiberServiceStopGoParameters param)
        {
            try
            {
                ReadModel.FiberService service = deliveryReadModelInterface.GetFiberService(param.ServiceId);

                if (service.EnableStopGo)
                {
                    if (param.SendSMS)
                    {
                        notificationHelper.SendCustomerNotification(service, param.OrderId, BuildSmsNotifications(service, param));
                    }
                    if (param.SendEmail)
                    {
                        notificationHelper.SendCustomerNotification(service, param.OrderId, BuildEmailNotifications(service, param));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONFAILURE, ex);
            }
        }

        private FiberCustomerNotification BuildSmsNotifications(ReadModel.FiberService service, FiberServiceStopGoParameters param)
        {
            switch (param.EventType)
            {
                case DTO.Enums.FiberServiceEventType.StopGoActivation:
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.StopGoActivationSms,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("DATA_FINE_PAUSA", DateTime.SpecifyKind(param.EndDate.Value, DateTimeKind.Utc).ToString("dd/MM/yyyy")),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = false,
                        SendSmsToCustomer = true,
                        SendSmsToContactPerson = true,
                        SendOnce = true,
                        ContextCode = GetEventContextCode(param)
                    };
                case DTO.Enums.FiberServiceEventType.StopGoFinished:
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.StopGoFinished,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                        },
                        SendEmailToCustomer = false,
                        SendSmsToCustomer = true,
                        SendSmsToContactPerson = true,
                        SendOnce = true,
                        ContextCode = GetEventContextCode(param)
                    };
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED);
            }
        }

        private FiberCustomerNotification BuildEmailNotifications(ReadModel.FiberService service, FiberServiceStopGoParameters param)
        {
            switch (param.EventType)
            {
                case DTO.Enums.FiberServiceEventType.StopGoActivation:

                    var customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.StopGoActivationEmail,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("DATA_INIZIO_PAUSA",  Parameter.StartDate.Value.ToLocalTime().ToString("dd/MM/yyyy")),
                            new NTF.Parameter("DATA_FINE_PAUSA", Parameter.EndDate.Value.ToLocalTime().ToString("dd/MM/yyyy")),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = GetEventContextCode(param)
                    };
                case DTO.Enums.FiberServiceEventType.StopGoPeriodReactivated:
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.StopGoPeriodReactivated,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                            new NTF.Parameter("DATA_RINNOVO_STOP", DateTime.SpecifyKind(param.RenewContractDate.Value, DateTimeKind.Utc).ToString("dd/MM/yyyy")),
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = GetEventContextCode(param)
                    };
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED);
            }
        }

        private string GetEventContextCode(FiberServiceStopGoParameters param)
        {
            return $"EventId_{(!string.IsNullOrWhiteSpace(param.EventId) ? param.EventId : Guid.NewGuid().ToString())}";
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
