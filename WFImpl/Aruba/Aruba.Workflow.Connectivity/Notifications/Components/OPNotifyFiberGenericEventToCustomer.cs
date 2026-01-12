using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPNotifyFiberGenericEventToCustomer : OperationBase<DTO.FiberGenericEventCustomerNotification, ReadModel.FiberNotificationEmptyResult, NullWorkflowOperationValidator<DTO.FiberGenericEventCustomerNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPNotifyFiberGenericEventToCustomer(DTO.FiberGenericEventCustomerNotification parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private ReadModel.FiberService service;
        private ReadModel.Anagrafica customer;

        public override void Run()
        {
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var notificationHelper = new NotificationHelper(custReadModelInterface);

            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            try
            {
                service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);
                customer = custReadModelInterface.GetAnagraficaByIDAnagrafica(service.CustomerID);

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

        public override void Reverse()
        {
        }

        private FiberCustomerNotification GetNotificationData()
        {
            switch (Parameter.EventType)
            {
                case DTO.Enums.FiberServiceEventType.ActivationSuspended:
                    return GetSuspensionNotification(Parameter.ReasonCode);

                case DTO.Enums.FiberServiceEventType.ActivationCancelled:
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.Attivazione_Annullata,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("CIVICO", service.ActivationAddressNumber),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("COMUNE", service.ActivationCity),
                            new NTF.Parameter("INDIRIZZO", service.ActivationAddress),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = false,
                        SendOnce = true,
                        ContextCode = GetEventContextCode()
                    };

                case DTO.Enums.FiberServiceEventType.LineActivated:
                    DateTime? activationDate = service.ActivatedOnUtc;
                    DateTime? expirationDate = service.ExpiresOnUtc;

                    if (!activationDate.HasValue)
                    {
                        ReadModel.FiberServiceWorkOrder workOrder = deliveryReadModelInterface.GetFiberServiceActiveWorkOrder(service.ServiceID, DTO.Enums.FiberServiceWorkOrderType.Activation);

                        activationDate = workOrder.CompletionDateUtc.Value.Date;
                        expirationDate = activationDate.Value.AddMonths(service.Duration);
                    }

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.ConfAttivazione,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("CIVICO", service.ActivationAddressNumber),
                            new NTF.Parameter("IS_MISE", service.IsMise ? "SI" : "NO"),
                            new NTF.Parameter("CODICE_IDENTIFICATIVO_LINEA", service.OFResourceId),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("COMUNE", service.ActivationCity),
                            new NTF.Parameter("DATA_ATTIVAZIONE", activationDate.Value),
                            new NTF.Parameter("DATA_SCADENZA_ORDINE", expirationDate.Value.ToString("D", CultureInfo.CreateSpecificCulture("it-IT"))),
                            new NTF.Parameter("INDIRIZZO", service.ActivationAddress),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = true,
                        SendOnce = !Parameter.ForceNotification
                    };

                case DTO.Enums.FiberServiceEventType.LineActivationFailed:
                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.Attivazione_Fallita,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                            new NTF.Parameter("CIVICO", service.ActivationAddressNumber),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("COMUNE", service.ActivationCity),
                            new NTF.Parameter("INDIRIZZO", service.ActivationAddress),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                            new NTF.Parameter("TEL_CONTRATTO", !string.IsNullOrWhiteSpace(customer.Cell) ? customer.Cell : customer.Telefono)
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = true,
                        SendOnce = true,
                        ContextCode = Parameter.EventId
                    };

                case DTO.Enums.FiberServiceEventType.DacConfirmed:

                    NTF.NotificationTypes notificationType;
                    var parameters = new List<NTF.Parameter>
                    {
                        new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                        new NTF.Parameter("CIVICO", service.ActivationAddressNumber),
                        new NTF.Parameter("COGNOME", customer.CognomeRs),
                        new NTF.Parameter("COMUNE", service.ActivationCity),
                        new NTF.Parameter("DATA", Parameter.ActivationAppointmentDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)),
                        new NTF.Parameter("INDIRIZZO", service.ActivationAddress),
                        new NTF.Parameter("LOGIN", service.Login),
                        new NTF.Parameter("NOME", customer.Nome),
                        new NTF.Parameter("ORARIO", Parameter.ActivationAppointmentDate.Value.ToString("HH:mm", CultureInfo.InvariantCulture)),
                        new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                    };

                    bool isXgspon = service.ConnectionTypeVariant == ReadModel.Enums.FiberServiceConnectionTypeVariant.XgsponOfFtth;

                    if (!service.ActivationType.IsMigration())
                    {
                        notificationType = NTF.NotificationTypes.ConfAppuntamentoAttivazione;

                        parameters.Add(new NTF.Parameter("AREACODE", service.AreaCode));
                        parameters.Add(new NTF.Parameter("CONNECTION_TYPE_CODE", service.ConnectionTypeCode));
                        parameters.Add(new NTF.Parameter("PROFILO_10_GBPS", isXgspon ? "SI" : "NO"));
                        parameters.Add(new NTF.Parameter("PROVIDER_CODE", service.ProviderCode));
                    }
                    else
                    {
                        bool containsRouter = service.RouterTypeCode != null;
                        if (containsRouter)
                        {
                            notificationType = NTF.NotificationTypes.Conf_Appunt_Migraz;
                            parameters.Add(new NTF.Parameter("PROFILO_10_GBPS", isXgspon ? "SI" : "NO"));
                        }
                        else
                        {
                            notificationType = NTF.NotificationTypes.Conf_Data_Migraz_No_router;
                        }
                    }

                    return new FiberCustomerNotification
                    {
                        Type = notificationType,
                        Parameters = parameters,
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = true,
                        SendOnce = true,
                        ContextCode = GetEventContextCode()
                    };

                case DTO.Enums.FiberServiceEventType.DacModificationRequestSent:

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.ModificaAppuntamentoAttivazione,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription),
                            new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()),
                            new NTF.Parameter("NOME", customer.Nome),
                            new NTF.Parameter("COGNOME", customer.CognomeRs),
                            new NTF.Parameter("LOGIN", service.Login),
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
                        },
                        SendEmailToCustomer = true,
                        SendSmsToCustomer = false,
                        SendSmsToContactPerson = true,
                        SendOnce = true,
                        ContextCode = GetEventContextCode()
                    };

                case DTO.Enums.FiberServiceEventType.LineDeactivated:

                    return new FiberCustomerNotification
                    {
                        Type = NTF.NotificationTypes.LineaDismessa,
                        Parameters = new List<NTF.Parameter>
                        {
                            new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year.ToString()),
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
                        ContextCode = $"ExpirationDate_{service.ExpiresOnUtc.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}"
                    };

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_NOTIFICATIONS_COMMON_EVENTTYPENOTSUPPORTED.AddPar(Parameter.EventType.ToString()));
            }
        }

        private FiberCustomerNotification GetSuspensionNotification(string reasonCode)
        {
            if (service.FiberServiceOrderCustomerTypeId == ReadModel.Enums.FiberServiceOrderCustomerType.PianetaFibra)
            {
                reasonCode = null;
            }

            var result = new FiberCustomerNotification
            {
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Now.Year),
                    new NTF.Parameter("CIVICO", service.ActivationAddressNumber),
                    new NTF.Parameter("COGNOME", customer.CognomeRs),
                    new NTF.Parameter("COMUNE", service.ActivationCity),
                    new NTF.Parameter("IDORDINE", Parameter.OrderId),
                    new NTF.Parameter("INDIRIZZO", service.ActivationAddress),
                    new NTF.Parameter("LOGIN", service.Login),
                    new NTF.Parameter("NOME", customer.Nome),
                    new NTF.Parameter("SERVIZIO", service.FiberServiceTypeDescription)
                },
                SendEmailToCustomer = false,
                SendSmsToCustomer = false,
                SendSmsToContactPerson = false,
                SendOnce = true,
                ContextCode = GetEventContextCode()
            };

            switch (reasonCode)
            {
                case "B06":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_B06;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D04":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D04;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D05":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D05;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D02":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D02;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D07":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D07;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = false;

                    break;

                case "D03":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D03;
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D06":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D06;
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D08":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D08;
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;
                    break;

                case "D09":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D09;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D10":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D10;
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D27":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D27;
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D11":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D11;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C05":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C05;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C09":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C09;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C10":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C10;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C11":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C11;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C13":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C13;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D25":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D25;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "D26":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_D26;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C12":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C12;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C32":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C32;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                case "C30":
                    result.Type = NTF.NotificationTypes.Sosp_Attivaz_C30;
                    result.Parameters.Add(new NTF.Parameter("TEL_REFERENTE", service.ContactPhoneNumber.ToString()));
                    result.SendEmailToCustomer = true;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = true;

                    break;

                default:
                    result.SendEmailToCustomer = false;
                    result.SendSmsToCustomer = false;
                    result.SendSmsToContactPerson = false;

                    break;
            }

            return result;
        }

        private string GetEventContextCode()
        {
            return $"EventId_{(!string.IsNullOrWhiteSpace(Parameter.EventId) ? Parameter.EventId : Guid.NewGuid().ToString())}";
        }
    }
}