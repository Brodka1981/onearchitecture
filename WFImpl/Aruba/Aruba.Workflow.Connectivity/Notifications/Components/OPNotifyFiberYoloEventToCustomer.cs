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
    public class OPNotifyFiberYoloEventToCustomer : OperationBase<DTO.FiberYoloEventToCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberYoloEventToCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberYoloEventToCustomer(DTO.FiberYoloEventToCustomerNotification parameter) : base(parameter) { }

        private ReadModel.FiberService fiberService;
        private ReadModel.Anagrafica customer;

        public override void Run()
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            try
            {
                fiberService = deliveryReadModelInterface.GetFiberService(Parameter.FiberServiceId);
                customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(fiberService.CustomerID);

                notificationHelper.SendCustomerNotification(fiberService, orderId: null, notification: GetNotificationData());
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
                case DTO.Enums.FiberServiceEventType.YoloServiceActivationRequestSent:
                    return new FiberCustomerNotification
                    {
                        Type = GetActivationNotificationType(Parameter.ServiceType),
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", fiberService.Login),
                            new NTF.Parameter("NOME", customer.Nome)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = GetEventContextCode()
                    };

                case DTO.Enums.FiberServiceEventType.YoloServiceDeactivationScheduled:
                    return new FiberCustomerNotification
                    {
                        Type = GetDeactivationNotificationType(Parameter.ServiceType),
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", fiberService.OFResourceId),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", fiberService.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", fiberService.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = GetEventContextCode()
                    };

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        private string GetEventContextCode() => $"YoloServiceId_{Parameter.YoloServiceId}";

        private NTF.NotificationTypes GetActivationNotificationType(DTO.Enums.FiberServiceAdditionalServiceType serviceType)
        {
            switch (serviceType)
            {
                case DTO.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                    return NTF.NotificationTypes.Attivazione_Cybersecurity_Plus;

                case DTO.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                    return NTF.NotificationTypes.Attivazione_Assistenza_Casa;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONTYPEUNKNOWN);
            }
        }

        private NTF.NotificationTypes GetDeactivationNotificationType(DTO.Enums.FiberServiceAdditionalServiceType serviceType)
        {
            switch (serviceType)
            {
                case DTO.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                    return NTF.NotificationTypes.Disattivazione_Cybersecurity_Plus;

                case DTO.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                    return NTF.NotificationTypes.Disattivazione_Assistenza_Casa;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_NOTIFICATIONTYPEUNKNOWN);
            }
        }
    }
}