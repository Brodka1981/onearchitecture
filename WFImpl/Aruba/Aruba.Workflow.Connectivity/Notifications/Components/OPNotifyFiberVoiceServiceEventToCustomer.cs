using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberVoiceServiceEventToCustomer : OperationBase<DTO.FiberVoiceServiceEventCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberVoiceServiceEventCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberVoiceServiceEventToCustomer(DTO.FiberVoiceServiceEventCustomerNotification parameter) : base(parameter) { }

        COMM_ReadModelInterface commReadModelInterface;
        DELIVERY_ReadModelInterface deliveryReadModelInterface;
        TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        IMessageNetServiceProvider messageNetServiceProvider;

        private ReadModel.FiberService service;
        private ReadModel.FiberServiceVoice voiceService;
        private ReadModel.Anagrafica customer;
        private List<ReadModel.FiberServiceVoiceModule> allModules;
        private ApiResult<ReadModel.CONNECTIVITY.MessageNet.MNPortabilityDocumentsResult> mnNpDocuments;

        public override void Run()
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            messageNetServiceProvider = MessageNetServiceProviderFactory.GetProvider();

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                voiceService = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
                customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);
                allModules = deliveryReadModelInterface.GetFiberServiceVoiceModules(Parameter.ServiceId);
                mnNpDocuments = messageNetServiceProvider.GetPortabilityDocuments(voiceService.MessageNetUserId);

                if (voiceService != null)
                {
                    notificationHelper.SendCustomerNotification(service, Parameter.OrderId, GetNotificationData());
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
            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.VoiceActivated: //notifica con id=16408
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.VoiceActivated,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("MIGRAZIONE", service.ActivationType.IsMigration() ? "SI": "NO"),
                            new NTF.Parameter("NOME", customer.Nome),
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = GetEventContextCode()
                    };

                case DTO.Enums.FiberServiceEventType.VoiceMNNPDocumentRejected: //notifica con id=16407
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.VoiceMNNPDocumentRejected,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("NOTE_VALIDATORE", GetNoteValidatore()),
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = GetEventContextCode()
                    };

                case DTO.Enums.FiberServiceEventType.VoiceNPProcessVerified: //notifica con id = 16406
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.VoiceNPProcessVerified,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("MIGRAZIONE", service.ActivationType.IsMigration() ? "SI": "NO"),
                            new NTF.Parameter("NOME", customer.Nome),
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

        private string GetEventContextCode()
        {
            return $"EventId_{(!string.IsNullOrWhiteSpace(Parameter.EventId) ? Parameter.EventId : Guid.NewGuid().ToString())}";
        }

        private string GetNoteValidatore()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var npDocument in mnNpDocuments.ResponseContent.Documents)
            {
                var module = allModules.FirstOrDefault(x => x.MessageNetDocumentId == npDocument.DocumentId);
                if (module != null)
                {
                    if (!string.IsNullOrEmpty(module.RejectionReason))
                    {
                        sb.Append("Il documento con nome '" + module.SourceFileName + "' non è valido per il seguente motivo: " + module.RejectionReason);
                        sb.Append("\r\n");
                    }
                }
            }
            return sb.ToString();
        }

        public override void Reverse()
        {
        }
    }
}