using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPManageServicesToNotify : OperationBase<DTO.ManageServicesToNotifyRequest, List<ServiceExpiryNotificationItem>, NullWorkflowOperationValidator<DTO.ManageServicesToNotifyRequest>>
    {
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly INVOICE_ReadModelInterface _invoiceReadModelInterface;

        public OPManageServicesToNotify(DTO.ManageServicesToNotifyRequest parameter) : base(parameter)
        {
            _technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _invoiceReadModelInterface = new INVOICE_ReadModelInterface(UserContext);
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            bool isDebug = false;
            string destination_debug = "";
            bool.TryParse(ConfigurationManager.AppSettings["ServiceExpiry_Debug"], out isDebug);
            if (isDebug)
            {
                destination_debug = ConfigurationManager.AppSettings["ServiceExpiry_DebugDestination"];
            }

            List<ServiceExpiryNotificationItem> notificationsToSend = new List<ServiceExpiryNotificationItem>();
            List<TempServicesNotification> tempNotificationsList = new List<TempServicesNotification>();
            try
            {
                //1. I need the services grouped by login
                Dictionary<int, List<ServiceToNotify>> servicesToNotify = Parameter.ServicesToNotify
                        .GroupBy(x => x.IDAnagrafica)
                        .ToDictionary(group => group.Key, group => group.Select(serviceToNotify => serviceToNotify).ToList());

                foreach (int idAnagrafica in servicesToNotify.Keys)
                {
                    // Key is the idAnagrafica, value is a list of services to notify for that anagrafica
                    var servicesForAnagrafica = servicesToNotify[idAnagrafica].ToList();

                    foreach (var service in servicesForAnagrafica)
                    {
                        ServiceExpiryContactInfos technoContactInfos = null;
                        InvoiceData invoiceData = null;
                        string destination = null;
                        foreach (var recipient in Parameter.Recipients.OrderBy(x => x.Index))
                        {
                            //If from technorail (anagrafica or stddatiintestatario) allora chiamo stored procedure su technorail
                            if (IsRecipientFromTechnorail(recipient.RecipientCode)) {
                                if (technoContactInfos == null)
                                {
                                    technoContactInfos = CallStoredProcedureForContacts(Parameter.UserDataSourceIdentifier, idAnagrafica, service.ServiceID,service.NomeTabServizio);
                                }
                                destination = ExtractContactInfo(technoContactInfos, recipient.RecipientCode);
                            } else {
                                //If from Invoicing, I need to call the eInvoicing webservice
                                if (invoiceData == null && !isDebug)
                                {
                                    invoiceData = _invoiceReadModelInterface.GetInvoicingDataByServiceId(service.Login, 1, (Business.ReadModel.enums.InvoiceServiceType) service.ServiceType, service.ServiceID);
                                }

                                if (invoiceData != null)
                                {
                                    destination = ExtractInvoiceContactInfo(invoiceData, recipient.RecipientCode);
                                }
                            }

                            if (!string.IsNullOrWhiteSpace(destination))
                            {
                                break;
                            }
                        }

                        destination = isDebug ? destination_debug : destination;

                        if (!string.IsNullOrWhiteSpace(destination))
                        {
                            var tempNotification = new TempServicesNotification()
                            {
                                Destination = destination,
                                Service = service,
                            };
                            tempNotificationsList.Add(tempNotification);
                        }
                    }
                }

                //Now I can group by final address and send 1 notification for each different address/cell number
                Dictionary<string, List<TempServicesNotification>> tempDictionary = tempNotificationsList.GroupBy(x => x.Destination)
                            .ToDictionary(group => group.Key, group => group.Select(tempService => tempService).ToList());

                foreach (var destination in tempDictionary.Keys)
                {
                    var servicesForDestination = tempDictionary[destination];

                    if (servicesForDestination.Any())
                    {
                        var firstServiceForDestination = servicesForDestination.First();

                        var notificationToSend = new ServiceExpiryNotificationItem()
                        {
                            Destination = destination,
                            Services = servicesForDestination.Select(x => x.Service).ToList(),
                            IdAnagrafica = firstServiceForDestination.Service.IDAnagrafica
                        };

                        notificationsToSend.Add(notificationToSend);
                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.ERR_SERVICEEXPIRY_MANAGESERVICES, e);
            }

            Result = notificationsToSend;
        }
        
        private bool IsRecipientFromTechnorail(RecipientType recipientType)
        {
            RecipientType[] technoRecipients = new RecipientType[] { RecipientType.AccountCell, RecipientType.AccountEmail, RecipientType.AccountPhone, RecipientType.OwnerCell, RecipientType.OwnerEmail, RecipientType.OwnerPhone };
            return technoRecipients.Contains(recipientType);
        }

        private ServiceExpiryContactInfos CallStoredProcedureForContacts(string storedProcedure, int idAnagrafica, int serviceId, string nomeTabServizio)
        {
            //StoredProcedure is in format: [DatabaseName].[Schema].[StoredProcedure]
            string[] storedParts = storedProcedure.Split('.');
            if (storedParts.Length != 3)
            {
                throw new Exception("Error in stored procedure name for contact info");
            }

            string databaseName = storedParts[0].Replace("]", "").Replace("[", "");
            string storedProcedureName = storedParts[2].Replace("]", "").Replace("[", "");

            switch (databaseName.ToLower())
            {
                case "technorail":
                default:
                    return _technorailReadModelInterface.GetContactsInfoByLoginAndService(storedProcedureName, idAnagrafica, serviceId, nomeTabServizio);
            }
        }

        private string ExtractInvoiceContactInfo(InvoiceData invoiceData, RecipientType recipient)
        {
            switch (recipient)
            {
                case RecipientType.InvoicingCell:
                    if (invoiceData.MobileNumber != null && IsPhoneIT(invoiceData.MobileNumber.ToString()))
                    {
                        return invoiceData.MobileNumber.ToString();
                    }
                    else if (!string.IsNullOrWhiteSpace(invoiceData.Cell) && IsPhoneIT(invoiceData.Cell))
                    {
                        return invoiceData.Cell;
                    }
                    break;
                case RecipientType.InvoicingPhone:
                    if (invoiceData.PhoneNumber != null && IsPhoneIT(invoiceData.PhoneNumber.ToString()))
                    {
                        return invoiceData.PhoneNumber.ToString();
                    }
                    else if (!string.IsNullOrWhiteSpace(invoiceData.Phone) && IsPhoneIT(invoiceData.Phone))
                    {
                        return invoiceData.Phone;
                    }
                    break;
            }
            return null;
        }

        private string ExtractContactInfo(ServiceExpiryContactInfos contactInfo, RecipientType recipient)
        {
            switch (recipient)
            {
                case RecipientType.AccountCell:
                    if (!string.IsNullOrEmpty(contactInfo.AccountCell) && IsPhoneIT(contactInfo.AccountCell))
                    {
                        return contactInfo.AccountCell;
                    }
                    break;
                case RecipientType.AccountPhone:
                    if (!string.IsNullOrEmpty(contactInfo.AccountPhone) && IsPhoneIT(contactInfo.AccountPhone))
                    {
                        return contactInfo.AccountPhone;
                    }

                    break;
                case RecipientType.OwnerCell:
                    if (!string.IsNullOrEmpty(contactInfo.OwnerCell) && IsPhoneIT(contactInfo.OwnerCell))
                    {
                        return contactInfo.OwnerCell;
                    }

                    break;
                case RecipientType.OwnerPhone:
                    if (!string.IsNullOrEmpty(contactInfo.OwnerPhone) && IsPhoneIT(contactInfo.OwnerPhone))
                    {
                        return contactInfo.OwnerPhone;
                    }

                    break;
                case RecipientType.AccountEmail:
                    if (!string.IsNullOrEmpty(contactInfo.AccountEmail))
                    {
                        return contactInfo.AccountEmail;
                    }

                    break;
                case RecipientType.OwnerEmail:
                    if (!string.IsNullOrEmpty(contactInfo.OwnerEmail))
                    {
                        return contactInfo.OwnerEmail;
                    }

                    break;
                default:
                    break;
            }

            return null;
        }

        private bool IsPhoneIT(string phone)
        {
            /*
             * Un numero umero per essere considrato italiano:
             *   può iniziare con 0039 o +39 (prefisso internazionale)
             *   può essere separato dal resto del numero da uno spazio o un punto
             *   il prefisso internazionale può essere separato dal resto del numero tramite uno spazio o una virgola
             *   il prefisso del numero deve iniziare per forza con un 3 e deve essere seguito da 2 numeri
             *   il prefisso può essere separato dal numero tramite uno spazio o una virgola
             *   il numero deve essere lungo 6 o 7 numeri
             */
            Regex regex = new Regex(@"^((00|\+)39[\. ]??)??3\d{2}[\. ]??\d{6,7}$");
            return regex.Match(phone).Success;
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }

    public class TempServicesNotification
    {
        public string Destination { get; set; }
        public ServiceToNotify Service { get; set; }
    }
}
