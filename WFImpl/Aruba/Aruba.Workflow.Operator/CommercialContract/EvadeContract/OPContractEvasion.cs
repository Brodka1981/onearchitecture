using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using CloudComputing = Aruba.ServiceReferences.CloudComputing;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Text;

namespace Aruba.Workflow.Operator
{
    public class OPContractEvasion : OperationBase<DTO.CommercialContractEvasion, bool, NullWorkflowOperationValidator<DTO.CommercialContractEvasion>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPContractEvasion(DTO.CommercialContractEvasion parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface technorailReadModelInterface;
        private TECHNO_COMM_ModelInterface technorailModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private COMM_ReadModelInterface commReadModelInterface;
        List<DTO.ServizioContrattoDettaglio> serviceToDowngrade = null;



        public override void Run()
        {
            int contractId = Parameter.ContractId;
            int versionId = Parameter.VersionId;
            List<DTO.ServiceItemToEvade> serviceItemsToEvade = Parameter.ServiceItemsToEvade;
            serviceToDowngrade = Parameter.ServiceToDowngrade;
            DateTime evasionDate = Parameter.EvasionDate.Date;



            technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            commReadModelInterface = new COMM_ReadModelInterface(UserContext);

            int transactionTimeout = ConfigurationManager.AppSettings["CommercialContractsEvasionTransactionTimeoutSec"].ToInt(60);

            try
            {
                decimal vatRate = GetCustomerVatRate(contractId);

                using (var transaction = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionTimeout)))
                {
                    ReadModel.CommercialContractEvasion contract = technorailReadModelInterface.GetCommercialContractEvasion(contractId, versionId);
                    ReadModel.CommercialContract dbContract = technorailReadModelInterface.GetCommercialContract(contractId, versionId);

                    bool isFirstEvasion = !contract.LastEvadedConfigurationVersionID.HasValue;
                    DateTime serviceExpirationDate = technorailReadModelInterface.GetCommercialContractEvasionServiceExpirationDate(contract, evasionDate);
                    DateTime contractActivationDate = evasionDate;
                    // per SAP in prima Evasione potrei avere rettificato le date ed avere già inserito la scadenza

                    if (!contract.LastEvadedConfigurationVersionID.HasValue && dbContract.ForcedActivationDate.HasValue && contract.BillingMonthlyFrequency == 0 && dbContract.ContractExpirationDate.HasValue)
                    {
                        serviceExpirationDate = dbContract.ContractExpirationDate.Value < serviceExpirationDate ? dbContract.ContractExpirationDate.Value : serviceExpirationDate;
                        contractActivationDate = dbContract.ForcedActivationDate.Value < evasionDate ? dbContract.ForcedActivationDate.Value : evasionDate;
                    }
                    bool isAlignmentEffective = AlignResourceAssignmentDates(contract, serviceItemsToEvade, Parameter.ResourceAssignmentDatesKind, evasionDate, serviceExpirationDate);

                    if (isAlignmentEffective)
                    {
                        contract = technorailReadModelInterface.GetCommercialContractEvasion(contractId, versionId);
                    }

                    if (isFirstEvasion)
                    {
                        technorailModelInterface.UpdateCommercialContractNextRenewServiceDate(contract.ContractCode, serviceExpirationDate);
                    }
                    List<ReadModel.CommercialContractServiceEvasionData> contractEvasionData = new List<ReadModel.CommercialContractServiceEvasionData>();
                    contractEvasionData = EvadeServices(contract, serviceItemsToEvade, evasionDate, serviceExpirationDate);

                    if (isFirstEvasion)
                    {
                        UpdateEffectiveDate(contract, evasionDate);
                    }

                    PropagateCloudMetadata(contract, serviceItemsToEvade);

                    technorailModelInterface.UpdateCommercialContractEvasionStatus(contract.ContractCode, versionId);

                    AutoEvadeEligibleVersions(contract);

                    PostEvasionAdjustments(contract, serviceItemsToEvade, evasionDate, serviceExpirationDate, vatRate);

                    SetCommContractsServiceItemsDate(contract, serviceItemsToEvade, contractEvasionData, evasionDate, serviceExpirationDate);
                    if (contract.IsFlexible) /*SWOCF21-161*/
                    {
                        SetPricingFlexibleZero(contract, evasionDate, serviceExpirationDate, vatRate);
                    }

                    /*SWOCF21-141*/

                    UpdateDedicatedServerOSBW(contract, serviceItemsToEvade);

                    //Disabilitato vedi confluence Contratti Commerciali - Interfaccia SysInt
                    /*if (Parameter.SendMail.GetValueOrDefault(true) && serviceItemsToEvade.Count > 0)
                    {
                        //SWOCF21-141
                        SendEmailForEvasionToCustomer(contract, serviceItemsToEvade, evasionDate); //controlla se va inviato la email per upgrade o primo ordine
                    }*/
                    var serviceIdToEvade = serviceItemsToEvade.GroupBy(s => s.ServiceId).ToList();

                    bool deletePwdCerbero = false;

                    foreach (var group in serviceIdToEvade)
                    {
                        deletePwdCerbero = false;

                        List<Aruba.Business.ReadModel.CommercialContractServiceMetadata> listMetaDati = technorailReadModelInterface.GetCommercialContractServicesMetadata(group.Key.ToString()).Where(x => x.Key == "Password" && x.Value != "deleted").ToList();
                        if (listMetaDati.Count > 0)
                        {
                            foreach (var metaDato in listMetaDati)
                            {
                                if (metaDato.Key == "Password" && !string.IsNullOrWhiteSpace(metaDato.Value) && metaDato.Value != "deleted")
                                {
                                    deletePwdCerbero = true;
                                }
                            }
                        }

                        if (deletePwdCerbero)
                        {
                            ServiceReferences.CerberoSecService.ResponseResult result = CommercialContractUtilities.DeleteMetadataPassword(group.Key, 1);
                            if (result.Success == true)
                            {
                                technorailModelInterface.InsertCommercialContractServiceMetadata(group.Key, "Password", "deleted");
                            }
                            else
                            {
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_DELETE_EXCEPTION);
                            }
                        }

                    }

                    transaction.Complete();
                }

                Result = true;
            }
            catch (WorkflowOperationException ex)
            {
                throw ex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASION_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }

        private void SetCommContractsServiceItemsDate(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade, List<ReadModel.CommercialContractServiceEvasionData> contractEvasionData, DateTime evasionDate, DateTime serviceExpirationDate)
        {
            string modifiedBy = UserContext.UserName;
            DateTime modifiedOn = DateTime.UtcNow;
            DateTime? serviceItemActivationDate = null;
            DateTime? serviceItemExpirationDate = null;
            foreach (var service in serviceItemsToEvade)
            {
                var item = contract.ContractServices.Where(ser => ser.ServiceId == service.ServiceId).SelectMany(ser => ser.Items).Where(itm => itm.ServiceItemId == service.ServiceItemId).FirstOrDefault();
                if (item != null)
                {
                    serviceItemActivationDate = item.IsAdded ? evasionDate : item.ActivationDate;
                    serviceItemExpirationDate = item.IsDeleted ? evasionDate : item.ExpirationDate;
                    technorailModelInterface.UpdateCommercialContractServiceItemActivationDate(service.ServiceId, service.ServiceItemId, serviceItemActivationDate, serviceItemExpirationDate, modifiedBy, modifiedOn);
                }
            }
        }

        private void SendEmailForEvasionToCustomer(ReadModel.CommercialContractEvasion contractEvasionData, List<DTO.ServiceItemToEvade> serviceItemsToEvade, DateTime evasionDate)
        {
            int contractId = contractEvasionData.ContractId;
            int versionId = contractEvasionData.ContractVersionId;

            DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();

            /*CommercialContracts_EvasionEmail_DEV-12739*/
            List<ReadModel.CommercialContractEvasionService> servicesToEvade = new List<ReadModel.CommercialContractEvasionService>();

            List<ReadModel.CommercialContractEvasionServiceItem> itemsToEvade = new List<ReadModel.CommercialContractEvasionServiceItem>();

            List<int> listServicesId = (serviceItemsToEvade.Select(s => s.ServiceId).Distinct()).ToList();
            List<int> listServicesItemId = serviceItemsToEvade.Select(s => s.ServiceItemId).ToList();
            servicesToEvade = contractEvasionData.ContractServices.Where(s => listServicesId.Contains(s.ServiceId) && (s.IsUpgraded || s.IsAdded)).Select(ser => new ReadModel.CommercialContractEvasionService()
            {
                ServiceId = ser.ServiceId,
                Items = ser.Items.Where(i => listServicesItemId.Contains(i.ServiceItemId) && !(i.IsDowngraded || i.IsDeleted)).Select(ite => new ReadModel.CommercialContractEvasionServiceItem()
                {
                    ServiceItemId = ite.ServiceItemId
                }).ToList()
            }).ToList();

            List<ReadModel.CommercialContractMultiOrderItem> items = new List<ReadModel.CommercialContractMultiOrderItem>();

            ReadModel.CommercialContractEvasionService firstService = new ReadModel.CommercialContractEvasionService();

            firstService = servicesToEvade.Where(s => s.Items.Count > 0).FirstOrDefault();

            if (firstService != null && firstService.Items.Count > 0)
            {
                items = technorailReadModelInterface.GetCommercialContractMultiOrderItems(firstService.Items[0].ServiceItemId); //serviceItemsToEvade[0].ServiceItemId
            }
            /**/

            List<ReadModel.CommercialContractMultiOrderItem> itemsRemovedEvaded = new List<ReadModel.CommercialContractMultiOrderItem>(items);
            string multiOrderId = items.Count() > 0 ? items[0].MultiOrdersID : "";
            int requestSavingTypeId = items.Count() > 0 ? items[0].RequestSavingTypeId.Value : 0;
            bool canSendMail = true;

            /* parametri per NotificationV2 */
            NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
            NTF.NotificationTypes notificationType = getNotificationTypes(requestSavingTypeId);
            List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
            NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
            List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */
            List<SellerRecipient> sellerRecipients = new List<SellerRecipient>();
            List<string> parametersList = CommercialContractUtilities.GetNotificationParameters(serviceType.ToString(), notificationType.ToString());
            ReadModel.CommercialContract contract = technorailReadModelInterface.GetCommercialContract(contractId, versionId);

            String uniqueContextCode = Guid.NewGuid().ToString();
            DateTime dataSendUtc = DateTime.UtcNow;
            String languageIsoCode = "it";
            String contractCode = contractEvasionData.ContractCode;
            int loginId = contractEvasionData.LoginId;
            int companyId = contractEvasionData.CompanyId;
            int customerId = contractEvasionData.AnagraficaId;
            String customerRecipient = String.IsNullOrWhiteSpace(contract.ContractEmail) ? contract.Customer.Email : contract.ContractEmail;
            DateTime effectiveDate = contract.ContractEffectiveDate.Value; // sending email is last operation made during evasion
            DateTime expirationDate = contract.ContractExpirationDate.Value; // so effective & expiration dates will always be present
            int contractDurationMonth = contract.ContractDurationMonth.Value; // same for duration


            if (requestSavingTypeId > 0)
            {
                foreach (DTO.ServiceItemToEvade serviceItemId in serviceItemsToEvade)
                {
                    foreach (ReadModel.CommercialContractMultiOrderItem itemsFilter in items)
                    {
                        if (itemsFilter.ServicesItemsID == serviceItemId.ServiceItemId)
                        {
                            itemsRemovedEvaded.Remove(itemsFilter);
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(contractEvasionData.SalesOperatorAddress))
            {
                var emailsList = contractEvasionData.SalesOperatorAddress.Split(';').ToList();
                foreach (var email in emailsList)
                {
                    recipients.Add(new NTF.Recipient(email.Trim(), NTF.AddressTypes.Mail));
                    sellerRecipients.Add(new SellerRecipient
                    {
                        Email = email.Trim(),
                        RecipientType = 2
                    });
                }
            }

            List<ReadModel.CommercialContractServiceEvasionData> evasionData = technorailReadModelInterface.GetCommercialContractEvasionData(contractCode, versionId);

            var sb = new StringBuilder();
            sb.Append("<table style=\"width:100%;\">");

            switch (requestSavingTypeId)
            {
                case 1:  // Primo Ordine

                    var item = items.Where(x => x.FlagEvaso == false && x.RequestSavingTypeId == requestSavingTypeId).ToList();
                    if (item.Count > 0)
                    {
                        canSendMail = false;
                    }
                    else
                    {
                        ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                        ntfParameters.Add(new NTF.Parameter("CONTRACTLENGHT", contractDurationMonth));
                        ntfParameters.Add(new NTF.Parameter("DATADECORRENZA", effectiveDate.ToString("dd/MM/yyyy")));
                        ntfParameters.Add(new NTF.Parameter("EXPIRATIONDATE", expirationDate.ToString("dd/MM/yyyy")));


                        //creo ciclo per SERVICESDETAILS
                        sb.Append("<tr>");
                        sb.Append("<th style=\"text-align:left\">Descrizione</th>");
                        sb.Append("<th style =\"text-align:right;white-space: nowrap;\">Qta</th>");
                        sb.Append("</tr>");

                        foreach (ReadModel.CommercialContractServiceEvasionData evasiondatService in evasionData)
                        {
                            List<ReadModel.CommercialContractServiceItemEvasionData> evasionDataServiceItems = new List<ReadModel.CommercialContractServiceItemEvasionData>(evasiondatService.Items);

                            foreach (ReadModel.CommercialContractServiceItemEvasionData serviceItemsEvaded in evasionDataServiceItems)
                            {
                                if (!serviceItemsEvaded.IsDiscountArticle)
                                { /* i need to show the all the articles but not the discount items*/
                                    sb.Append("<tr>");
                                    sb.AppendFormat("<td>{0}</td>", serviceItemsEvaded.Description);
                                    sb.AppendFormat("<td style =\"text-align:right\">{0}</td>", serviceItemsEvaded.EvadedQuantity);
                                    sb.Append("</tr>");
                                }
                            }
                        }
                        sb.Append("</table>");
                        ntfParameters.Add(new NTF.Parameter("SERVICESDETAILS", sb.ToString()));
                    }

                    break;

                case 2: // Upgrade

                    var itemUpgrade = itemsRemovedEvaded.Where(x => x.FlagEvaso == true && x.RequestSavingTypeId == requestSavingTypeId).ToList();
                    if (itemUpgrade.Count > 0)
                    {
                        canSendMail = false;
                    }
                    else
                    {
                        ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                        ntfParameters.Add(new NTF.Parameter("DATAEVASIONE", evasionDate.ToString("dd/MM/yyyy")));
                        ntfParameters.Add(new NTF.Parameter("EXPIRATIONDATE", expirationDate.ToString("dd/MM/yyyy")));
                        ntfParameters.Add(new NTF.Parameter("MULTIORDERID", multiOrderId.Trim()));
                        //  ntfParameters.Add(new NTF.Parameter("CODICEOFFERTA", (String.IsNullOrWhiteSpace(contractEvasionData.OfferCodeCurrent) ?"":contractEvasionData.OfferCodeCurrent.ToString())));

                        //creo ciclo per UPGRADEDOWNGRADEDETAIL e DELIVEREDITEMS
                        // Service description

                        var sbDelivered = new StringBuilder();
                        sbDelivered.Append("<table style=\"width:100%;\">");

                        sbDelivered.Append("<tr>");
                        sbDelivered.Append("<th style=\"text-align:left\">Descrizione</th>");
                        sbDelivered.Append("<th style =\"text-align:right;white-space: nowrap;\">Qta</th>");
                        sbDelivered.Append("</tr>");

                        string signedQta = "";

                        int numItemsChanged = 0;
                        int numServicesChanged = 0;
                        int numServices = 0;
                        int numItemsActive = 0;
                        foreach (ReadModel.CommercialContractServiceEvasionData evasionDataService in evasionData)
                        {
                            numItemsChanged = 0;
                            List<ReadModel.CommercialContractServiceItemEvasionData> evasionDataServiceItems = new List<ReadModel.CommercialContractServiceItemEvasionData>(evasionDataService.Items);
                            foreach (DTO.ServiceItemToEvade serviceItemId in serviceItemsToEvade)
                            {

                                var result = evasionDataServiceItems.Where(s => s.ServiceItemId == serviceItemId.ServiceItemId).FirstOrDefault();

                                if (result != null && !result.IsPriceOnlyChange && !result.IsDiscountArticle)
                                {
                                    numItemsChanged++;
                                    if (numItemsChanged == 1)
                                    {
                                        if (numServicesChanged > 0)
                                        {
                                            sb.Append("<tr><td colspan=2 style=\"border-bottom: 2px solid #ccc;padding-bottom: 5px;\">&nbsp;</td></tr>");
                                        }
                                        numServicesChanged++;
                                        // Service description
                                        sb.Append("<tr><th colspan=2 style=\"text-align:left; \">" + evasionDataService.Description + "</th></tr>");
                                        sb.Append("<tr><th style=\"text-align:left;border-bottom: 1px solid #ccc;\">&nbsp;</th><th style =\"text-align:right;border-bottom: 1px solid #ccc;white-space: nowrap;\">Qta</th></tr>");
                                    }
                                    sb.Append("<tr>");
                                    sb.AppendFormat("<td style=\"text-align:left;border-bottom: 1px solid #ccc;padding-left: 20px;\">{0}</td>", result.Description);

                                    signedQta = "";

                                    if (result.IsUpgraded)
                                    {
                                        signedQta = "+" + result.QuantityChange.ToString();
                                    }
                                    else if (result.IsDowngraded || result.IsDeleted)
                                    {
                                        signedQta = result.QuantityChange.ToString();
                                    }
                                    else if (result.IsAdded)
                                    {
                                        signedQta = "+" + result.EvadedQuantity.ToString();
                                    }

                                    sb.AppendFormat("<td style =\"text-align:right;border-bottom: 1px solid #ccc;\">{0}</td>", signedQta);
                                    sb.Append("</tr>");
                                }

                            }
                            numItemsActive = 0;

                            foreach (ReadModel.CommercialContractServiceItemEvasionData serviceItemsEvaded in evasionDataServiceItems)
                            {
                                if (!serviceItemsEvaded.IsDiscountArticle && !serviceItemsEvaded.IsDeleted)
                                {
                                    numItemsActive++;
                                    if (numItemsActive == 1)
                                    {
                                        if (numServices > 0)
                                        {
                                            sbDelivered.Append("<tr><td colspan=2 style=\"border-bottom: 2px solid #ccc;padding-bottom: 5px;\">&nbsp;</td></tr>");
                                        }
                                        numServices++;
                                        // Service description
                                        sbDelivered.Append("<tr><th colspan=2 style=\"text-align:left; \">" + evasionDataService.Description + "</th></tr>");
                                        sbDelivered.Append("<tr><th style=\"text-align:left;border-bottom: 1px solid #ccc;\">&nbsp;</th><th style =\"text-align:right;border-bottom: 1px solid #ccc;white-space: nowrap;\">Qta</th></tr>");
                                    }
                                    /* i need to show the all the articles but not the discount items*/
                                    sbDelivered.Append("<tr>");
                                    sbDelivered.AppendFormat("<td style=\"text-align:left;border-bottom: 1px solid #ccc;padding-left: 20px;\">{0}</td>", serviceItemsEvaded.Description);
                                    sbDelivered.AppendFormat("<td style =\"text-align:right;border-bottom: 1px solid #ccc;\">{0}</td>", serviceItemsEvaded.EvadedQuantity);
                                    sbDelivered.Append("</tr>");
                                }
                            }
                        }
                        sbDelivered.Append("</table>");
                        sb.Append("</table>");

                        ntfParameters.Add(new NTF.Parameter("UPGRADEDOWNGRADEDETAIL", sb.ToString()));

                        ntfParameters.Add(new NTF.Parameter("DELIVEREDITEMS", sbDelivered.ToString()));

                    }


                    break;
                default:
                    canSendMail = false;
                    break;
            }



            if (canSendMail)
            {

                communication.CommContractsId = contractId;
                communication.CustomerId = customerId;
                communication.LoginId = loginId;
                communication.LanguageISOCode = languageIsoCode;
                communication.ServiceTypeCode = serviceType.ToString();
                communication.NotificationTypeCode = notificationType.ToString();
                communication.Recipient = customerRecipient;
                communication.CommunicationDataOnUtc = dataSendUtc;
                communication.UniqueContextCode = uniqueContextCode;
                communication.CommContractsVersionID = versionId;
                communication.MultiOrdersID = multiOrderId.Trim();
                communication.RecipientType = 0;

                recipients.Add(new NTF.Recipient(communication.Recipient.Trim(), NTF.AddressTypes.Mail));
                additionalInfo.CustomerID = communication.CustomerId;
                additionalInfo.CompanyID = companyId;
                additionalInfo.OrderID = 0.ToString();
                additionalInfo.ServiceID = 0;
                additionalInfo.ContractCode = contractCode;
                additionalInfo.UniqueContextCode = uniqueContextCode;

                var parToNotify = CommercialContractUtilities.normalizeNotificationParameters(ntfParameters, parametersList);
                NTF.NotificationsCaller.SendNotification(
                   serviceType,
                   notificationType,
                   recipients: recipients,
                   parameters: parToNotify,  /* Parametri della notifica */
                   languageIsoCode: languageIsoCode,  /* lingua del template */
                   additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                   customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                   );


                int communicationId = technorailModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);

                /* save commcontractscommunications for each email in email list */

                foreach (SellerRecipient sellerRecipient in sellerRecipients)
                {
                    communication.Recipient = sellerRecipient.Email;
                    communication.RecipientType = sellerRecipient.RecipientType;
                    communicationId = technorailModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);

                }

            }


        }
        class SellerRecipient
        {
            public string Email { get; set; }
            public int RecipientType { get; set; }
        }
        private void UpdateEffectiveDate(ReadModel.CommercialContractEvasion contract, DateTime contractEffectiveDate)
        {
            var ccHelper = new CommercialContractHelpers();

            for (int versionId = 1; versionId <= contract.NumberOfVersions; ++versionId)
            {
                ReadModel.CommercialContract contractVersion = technorailReadModelInterface.GetCommercialContract(contract.ContractId, versionId);
                DateTime? versionExpirationDate = null;

                if (contractVersion.ContractDurationMonth.HasValue && contractVersion.BillingMonthlyFrequency.HasValue)
                {

                    versionExpirationDate = ccHelper.GetContractExpirationDate(contractEffectiveDate, contractVersion.ContractDurationMonth.Value, contractVersion.BillingMonthlyFrequency.Value, contractVersion.IsFlexible, contractVersion.ForcedActivationDate);
                }

                technorailModelInterface.UpdateCommercialContractEffectiveDate(contract.ContractId, versionId, contractEffectiveDate, versionExpirationDate);
            }
        }

        private void PropagateCloudMetadata(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> itemsToEvade)
        {
            IEnumerable<ReadModel.CommercialContractEvasionService> servicesToPropagateMetadata = contract.ContractServices.Where(service => service.ServiceType == ReadModel.CommercialContractServiceType.Cloud
                && itemsToEvade.Any(item => item.ServiceId == service.ServiceId) && service.CanEvade);

            foreach (ReadModel.CommercialContractEvasionService service in servicesToPropagateMetadata)
            {
                technorailModelInterface.UpdateCommercialContractServiceMetadata(service.ServiceId);
            }
        }

        private void AutoEvadeEligibleVersions(ReadModel.CommercialContractEvasion contract)
        {
            int[] nextVersionIds = technorailReadModelInterface.GetCommercialContractEvasionVersions(contract.ContractId).Select(version => version.VersionId).ToArray();
            if (nextVersionIds.Length > 0)
            {
                int checkedVersionId = contract.ContractVersionId + 1;
                int maxVersionId = nextVersionIds.Max();
                while (checkedVersionId <= maxVersionId)
                {
                    if (technorailReadModelInterface.IsCommercialContractAutoEvadible(contract.ContractCode, checkedVersionId))
                    {
                        technorailModelInterface.UpdateCommercialContractEvasionStatus(contract.ContractCode, checkedVersionId);
                        ++checkedVersionId;
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }

        private void PostEvasionAdjustments(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> itemsToEvade, DateTime evasionDate, DateTime serviceExpirationDate, decimal vatRate)
        {
            List<ReadModel.CommercialContractEvasionOrderItem> postEvasionOrderItems = technorailReadModelInterface.GetCommercialContractEvasionOrderItems(contract.ContractId, contract.ContractVersionId, evasionDate, serviceExpirationDate);

            FixPricing(contract, postEvasionOrderItems, vatRate);

            LockBilling(contract, itemsToEvade, postEvasionOrderItems);

            //If is Dummy Contract Disable contract
            if (contract.IsDummyContract)
            {
                technorailModelInterface.UpdateCommercialContractStatus(contract.ContractId, (int)DTO.Enums.CommContractsStatus.NotActive);
            }
        }

        private void FixPricing(ReadModel.CommercialContractEvasion contract, List<ReadModel.CommercialContractEvasionOrderItem> evasionOrderItems, decimal vatRate)
        {
            ReadModel.CommercialContractMultiOrderInfoResult multiorders = technorailReadModelInterface.GetCommercialContractMultiOrders(contract.ContractId);

            if (multiorders != null && multiorders.MultiOrders != null)
            {
                ReadModel.CommercialContractMultiOrderInfo upgMultiorder = multiorders
                    .MultiOrders.Where(m => m.ContractVersionId == contract.ContractVersionId && (m.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.Upgrade || m.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.FirstOrder))
                    .FirstOrDefault();

                if (upgMultiorder != null && !contract.PaymentTermIsAnticipated)
                {
                    ReadModel.MultiOrderDetail multiorderDetail = technorailReadModelInterface.GetMultiorderdetail(upgMultiorder.MultiOrderID);

                    if (multiorderDetail != null && multiorderDetail.Orders != null)
                    {
                        decimal totNewPrice = 0;
                        decimal totOriginalPrice = 0;
                        int? paymentId = null;
                        bool priceChanged = false;

                        foreach (ReadModel.OrderDetail order in multiorderDetail.Orders)
                        {
                            foreach (ReadModel.ItemDetail item in order.Items)
                            {
                                decimal newPrice = item.Price;

                                ReadModel.CommercialContractEvasionOrderItem evasionOrderItem = evasionOrderItems.Single(orderItem => orderItem.ItemId == item.ItemId);
                                if (evasionOrderItem.IsEvaded)
                                {
                                    if (evasionOrderItem.IsAdjusted)
                                    {
                                        newPrice = evasionOrderItem.AdjustedPrice.Value;
                                        technorailModelInterface.UpdateCommercialContractOrderItemForUpgrade(item.ItemId, evasionOrderItem.AdjustedDuration.Value, newPrice, newPrice);

                                        if (!paymentId.HasValue && item.PaymentId.HasValue)
                                        {
                                            paymentId = item.PaymentId;
                                        }
                                    }

                                    if (evasionOrderItem.IsFree)
                                    {
                                        technorailModelInterface.SetCommercialContractOrderItemBillingLocked(item.ItemId);
                                    }
                                }

                                totOriginalPrice += item.Price;
                                totNewPrice += newPrice;
                            }
                        }

                        if (totOriginalPrice != totNewPrice)
                            priceChanged = true;

                        // Update Pagamenti
                        if (paymentId.HasValue && priceChanged)
                        {
                            decimal totNewPriceWithVAT = totNewPrice * (1 + (vatRate / 100));
                            technorailModelInterface.UpdateCommercialContractPaymentPrice(paymentId.Value, totNewPriceWithVAT);
                        }
                    }
                }
            }
        }

        private void SetPricingFlexibleZero(ReadModel.CommercialContractEvasion contract, DateTime evasionDate, DateTime serviceExpirationDate, decimal vatRate)
        {
            ReadModel.CommercialContractMultiOrderInfoResult multiorders = technorailReadModelInterface.GetCommercialContractMultiOrders(contract.ContractId);

            if (multiorders != null && multiorders.MultiOrders != null)
            {
                ReadModel.CommercialContractMultiOrderInfo upgMultiorder = multiorders
                    .MultiOrders.Where(m => m.ContractVersionId == contract.ContractVersionId && (m.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.Upgrade || m.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.FirstOrder))
                    .FirstOrDefault();

                if (upgMultiorder != null)
                {
                    ReadModel.MultiOrderDetail multiorderDetail = technorailReadModelInterface.GetMultiorderdetail(upgMultiorder.MultiOrderID);

                    //List<ReadModel.CommercialContractEvasionOrderItem> evasionOrderItems = technorailReadModelInterface.GetCommercialContractEvasionOrderItems(contract.ContractId, contract.ContractVersionId, evasionDate, serviceExpirationDate);

                    if (multiorderDetail != null && multiorderDetail.Orders != null)
                    {
                        int? paymentId = null;

                        foreach (ReadModel.OrderDetail order in multiorderDetail.Orders)
                        {
                            foreach (ReadModel.ItemDetail item in order.Items)
                            {
                                decimal newPrice = 0;

                                //ReadModel.CommercialContractEvasionOrderItem evasionOrderItem = evasionOrderItems.Single(orderItem => orderItem.ItemId == item.ItemId);
                                technorailModelInterface.UpdateCommercialContractOrderItemForUpgrade(item.ItemId, item.Duration, newPrice, newPrice);

                                if (!paymentId.HasValue && item.PaymentId.HasValue)
                                {
                                    paymentId = item.PaymentId;
                                }
                            }
                        }

                        // Update Pagamenti
                        if (paymentId.HasValue)
                        {
                            decimal totNewPriceWithVAT = 0;
                            technorailModelInterface.UpdateCommercialContractPaymentPrice(paymentId.Value, totNewPriceWithVAT);
                        }
                    }
                }
            }
        }

        private void LockBilling(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> itemsToEvade, List<ReadModel.CommercialContractEvasionOrderItem> evasionOrderItems)
        {
            var itemIdsToLock = new List<int>();

            List<int> serviceItemIdsToEvade = itemsToEvade.Select(itemToEvade => itemToEvade.ServiceItemId).ToList();
            List<ReadModel.CommercialContractEvasionOrderItem> evadedOrderItems = evasionOrderItems.Where(item => serviceItemIdsToEvade.Contains(item.ContractItemId)).ToList();
            bool includeAdjustments = !contract.PaymentTermIsAnticipated;

            foreach (IGrouping<int, ReadModel.CommercialContractEvasionOrderItem> orderItems in evadedOrderItems.Where(item => item.RequestSavingType == ReadModel.Enums.CommContractsRequestSavingType.Upgrade).GroupBy(item => item.OrderId))
            {
                decimal evadedItemsTotalPrice = orderItems.Sum(item => (includeAdjustments && item.IsAdjusted) ? item.AdjustedPrice.Value : item.Price);

                if (evadedItemsTotalPrice == 0)
                {
                    itemIdsToLock.AddRange(orderItems.Select(item => item.ItemId));
                }
            }

            List<int> discountServiceItemIds = contract.ContractServices.SelectMany(contractService => contractService.Items)
                .Where(serviceItem => serviceItem.IsDiscountArticle && serviceItemIdsToEvade.Contains(serviceItem.ServiceItemId))
                .Select(serviceItem => serviceItem.ServiceItemId).ToList();

            itemIdsToLock.AddRange(evadedOrderItems.Where(item => discountServiceItemIds.Contains(item.ContractItemId) && ((includeAdjustments && item.IsAdjusted) ? item.AdjustedPrice.Value : item.Price) == 0).Select(item => item.ItemId));

            foreach (int itemId in itemIdsToLock.Distinct())
            {
                technorailModelInterface.SetCommercialContractOrderItemBillingLocked(itemId);
            }
        }

        private bool AlignResourceAssignmentDates(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> itemsToEvade, DTO.CommercialContractEvasionResourceAssignmentDatesKind resourceAssignmentDatesKind, DateTime evasionDate, DateTime serviceExpirationDate)
        {
            bool isEffective = false;

            IEnumerable<ReadModel.CommercialContractEvasionServiceItem> cloudItemsToEvade = contract.ContractServices.Where(service => service.ServiceType == ReadModel.CommercialContractServiceType.Cloud)
                .SelectMany(service => service.Items).Where(item => itemsToEvade.Any(itemToEvade => itemToEvade.ServiceItemId == item.ServiceItemId) && item.ResourceAssignDate.HasValue);

            foreach (ReadModel.CommercialContractEvasionServiceItem cloudItem in cloudItemsToEvade)
            {
                DateTime resourceAssignmentDate = cloudItem.ResourceAssignDate.Value;

                if (resourceAssignmentDatesKind == DTO.CommercialContractEvasionResourceAssignmentDatesKind.EvasionDate && resourceAssignmentDate > evasionDate)
                {
                    resourceAssignmentDate = evasionDate;
                }

                if (resourceAssignmentDate > serviceExpirationDate) // can happen when evading new resource on an expired contract
                {
                    resourceAssignmentDate = serviceExpirationDate;
                }

                if (resourceAssignmentDate != cloudItem.ResourceAssignDate.Value)
                {
                    technorailModelInterface.UpdateCommercialContractServiceItemResource(cloudItem.ServiceItemId, cloudItem.ResourceCode, resourceAssignmentDate, cloudItem.ResourceIsCustomProduct);

                    isEffective = true;
                }
            }

            return isEffective;
        }
        private void UpdateDedicatedServerOSBW(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade)
        {
            try
            {
                List<ReadModel.CommercialContractServiceArticleTypeMap> articleTypeMappings = technorailReadModelInterface.GetCommercialContractServiceTypeMaps();
                var listServiceItemsToEvade = serviceItemsToEvade.Select(item => item.ServiceItemId).ToList();
                var dedicatedServerServices = contract.ContractServices.Where(service => (service.ServiceType == ReadModel.CommercialContractServiceType.DedicatedServer || service.ServiceType == ReadModel.CommercialContractServiceType.Colocation)
                    && (service.IsAdded || service.IsUpgraded));

                if (dedicatedServerServices.Any())
                {
                    var evasionData = technorailReadModelInterface.GetCommercialContractEvasionData(contract.ContractCode, contract.ContractVersionId);

                    foreach (var dedicatedServerService in dedicatedServerServices)
                    {
                        var systemMappings = articleTypeMappings.Where(mapping => mapping.ServiceType == (int)dedicatedServerService.ServiceType && mapping.ArticleType == ReadModel.CommContractsArticleType.OperatingSystem);
                        var bandwidthMappings = articleTypeMappings.Where(mapping => mapping.ServiceType == (int)dedicatedServerService.ServiceType && mapping.ArticleType == ReadModel.CommContractsArticleType.Bandwidth);
                        foreach (var dedicatedServer in dedicatedServerService.AssignedServices)
                        {
                            var serviceEvasionData = evasionData.Single(service => service.ServiceId == dedicatedServer.CommContractsServicesID).Items;

                            if (serviceEvasionData.Any(data => listServiceItemsToEvade.Contains(data.ServiceItemId)))
                            {
                                var itemsToEvade = serviceEvasionData.Where(item => (item.IsAdded || item.IsUpgraded) && listServiceItemsToEvade.Contains(item.ServiceItemId));
                                //var itemsInServer = serviceEvasionData.Where(item => !item.IsAdded && !item.IsDeleted || item.IsEvaded || item.IsDeleted && !listServiceItemsToEvade.Contains(item.ServiceItemId));
                                var itemsInServer = serviceEvasionData.Where(item => item.IsEvaded && !item.IsDeleted && !listServiceItemsToEvade.Contains(item.ServiceItemId));
                                var serverInfo = technorailReadModelInterface.GetCommercialContractDedicatedServerInfo(dedicatedServer.ServiceId);

                                var isUpgrade = serverInfo != null && serverInfo.ServerAttivo.HasValue && serverInfo.ServerAttivo.Value;

                                IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> systemItemsInServer = itemsInServer.Where(item => systemMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                      && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                      && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                      && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));
                                IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> systemItemsToEvade = itemsToEvade.Where(item => systemMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                      && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                      && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                      && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                                IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> bandwidthItemsInServer = itemsInServer.Where(item => bandwidthMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                      && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                      && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                      && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                                IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> bandwidthItemsToEvade = itemsToEvade.Where(item => bandwidthMappings.Any(mapping => mapping.CategoryID.HasValue && item.ArticleCategoryId.HasValue
                                      && mapping.CategoryID.Value == item.ArticleCategoryId.Value
                                      && mapping.SubCategoryID.HasValue && item.ArticleSubcategoryId.HasValue
                                      && mapping.SubCategoryID.Value == item.ArticleSubcategoryId.Value));

                                int? systemArticleId = null;

                                if (systemItemsInServer.Count() + systemItemsToEvade.Count() == 1)
                                {
                                    systemArticleId = (systemItemsInServer.Count() == 1) ? systemItemsInServer.FirstOrDefault().ArticleId : systemItemsToEvade.FirstOrDefault().ArticleId;
                                }
                                technorailModelInterface.UpdateCommercialContractEvasionDedicatedServerOperatingSystem(dedicatedServer.ServiceId, systemArticleId);

                                int? bandwidthArticleId = null;
                                if (bandwidthItemsInServer.Count() + bandwidthItemsToEvade.Count() == 1)
                                {
                                    bandwidthArticleId = (bandwidthItemsInServer.Count() == 1) ? bandwidthItemsInServer.FirstOrDefault().ArticleId : bandwidthItemsToEvade.FirstOrDefault().ArticleId;
                                }
                                technorailModelInterface.UpdateCommercialContractEvasionDedicatedServerBandwidth(dedicatedServer.ServiceId, bandwidthArticleId);

                            }

                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASION_EXCEPTION, e))
                {
                    SystemException = e
                };

            }

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="contract"></param>
        /// <param name="itemsToEvade"></param>
        /// <param name="evasionDate"></param>
        /// <param name="serviceExpirationDate"></param>
        /// <returns></returns>
        private List<ReadModel.CommercialContractServiceEvasionData> EvadeServices(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> itemsToEvade, DateTime evasionDate, DateTime serviceExpirationDate)
        {
            List<ReadModel.CommercialContractEvasionDedicatedServerInfo> dedicatedServerEvasionInfos = technorailReadModelInterface.GetCommercialContractEvasionDedicatedServerInfo(contract.ContractId, contract.ContractVersionId).ToList();
            List<ReadModel.CommercialContractServiceArticleTypeMap> articleTypeMappings = technorailReadModelInterface.GetCommercialContractServiceTypeMaps();

            var groupedResourcesToAssign = new List<DTO.CommercialContractServiceItemAssignedResource>();
            string cloudCustomProductSpecialResourceCode = ConfigurationManager.AppSettings["ContractCloudServiceCustomProductSpecialResourceCode"].ToStringEx("0-0000");
            string productCloudResourceCodeInactive = ConfigurationManager.AppSettings["ContractCloudServiceProductCloudResourceCodeInactive"].ToStringEx("9999-9999");
            var ccEvasionHelper = new EvasionHelper();

            var evadedItemIds = new List<int>();

            List<ReadModel.CommercialContractServiceEvasionData> evasionData = technorailReadModelInterface.GetCommercialContractEvasionData(contract.ContractCode, contract.ContractVersionId);
            List<ReadModel.CommercialContractEvasionOrderItem> evasionOrderItems = technorailReadModelInterface.GetCommercialContractEvasionOrderItems(contract.ContractId, contract.ContractVersionId, evasionDate, serviceExpirationDate);

            foreach (ReadModel.CommercialContractServiceItemEvasionData itemEvasionData in evasionData.SelectMany(data => data.Items).Where(item => item.IsAdded || item.IsDeleted || item.IsUpgraded || item.IsDowngraded || item.IsPriceOnlyChange))
            {
                technorailModelInterface.SaveCommercialContractServiceItemEvasion(contract.ContractId, contract.ContractVersionId,
                    itemEvasionData.CurrentServiceItemId, itemEvasionData.PreviousServiceItemId, itemEvasionData.IsEvaded, itemEvasionData.IsUpgraded || itemEvasionData.IsAdded || itemEvasionData.IsPriceOnlyChange, itemEvasionData.IsDowngraded || itemEvasionData.IsDeleted || itemEvasionData.IsPriceOnlyChange);
            }

            foreach (ReadModel.CommercialContractEvasionService contractService in contract.ContractServices)
            {
                ReadModel.CommercialContractServiceEvasionData serviceEvasionData = evasionData.Single(data => data.CurrentServiceId.HasValue && data.CurrentServiceId.Value == contractService.ServiceId
                    || data.PreviousServiceId.HasValue && data.PreviousServiceId.Value == contractService.ServiceId);

                List<ReadModel.CommercialContractServiceItemEvasionData> itemsEvasionData = serviceEvasionData.Items;

                if (!contractService.IsDeleted)
                {
                    foreach (ReadModel.CommercialContractEvasionAssignedService assignedService in contractService.AssignedServices)
                    {
                        IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> serviceItemsToEvade = itemsEvasionData.Where(data => data.CurrentServiceItemId.HasValue && (data.IsUpgraded || data.IsAdded || data.IsPriceOnlyChange) && data.CanEvadeItem
                            && itemsToEvade.Any(item => item.ServiceItemId == data.CurrentServiceItemId.Value));

                        IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> serviceItemsToDowngrade = itemsEvasionData.Where(data => (data.IsDowngraded || data.IsDeleted) && data.CanEvadeItem
                            && itemsToEvade.Any(item => data.CurrentServiceItemId.HasValue && data.CurrentServiceItemId.Value == item.ServiceItemId || !data.CurrentServiceItemId.HasValue && data.PreviousServiceItemId.HasValue && data.PreviousServiceItemId.Value == item.ServiceItemId));

                        bool isExistingService = serviceEvasionData.PreviousServiceId.HasValue;
                        bool isServiceActivation = !isExistingService && !contractService.ActivationDate.HasValue;
                        if (!isExistingService || !assignedService.ExpirationDate.HasValue)
                        {
                            technorailModelInterface.UpdateCommercialContractEvasionAssignedServiceExpirationDate(contract.ContractId, assignedService.ServiceId, serviceExpirationDate);
                        }

                        //Downgrade server
                        if (serviceToDowngrade != null && serviceToDowngrade.Count() > 0)
                        {
                            DeactivateServer(serviceToDowngrade, contractService);
                        }

                        if (serviceItemsToEvade.Any() || serviceItemsToDowngrade.Any())
                        {
                            if (contractService.EvadedQuantity != contractService.ResultQuantity)
                            {
                                technorailModelInterface.UpdateCommercialContractServiceEvadedQuantity(contractService.ServiceId, contractService.QuantityChange);
                            }

                            if (isServiceActivation)
                            {
                                technorailModelInterface.UpdateCommercialContractEvasionAssignedServiceActivationDate(contractService.ServiceId, assignedService.ServiceId, evasionDate);
                            }

                            foreach (ReadModel.CommercialContractServiceItemEvasionData contractItemEvasionData in serviceItemsToEvade)
                            {
                                foreach (ReadModel.CommercialContractEvasionOrderItem orderItem in evasionOrderItems.Where(item => item.ContractItemId == contractItemEvasionData.CurrentServiceItemId.Value))
                                {
                                    technorailModelInterface.UpdateCommercialContractEvasionActivationDates(orderItem.ItemId, evasionDate, orderItem.StartDate, orderItem.EndDate);
                                }

                                if (!evadedItemIds.Contains(contractItemEvasionData.CurrentServiceItemId.Value) && contractItemEvasionData.QuantityChange != 0)
                                {
                                    technorailModelInterface.UpdateCommercialContractServiceItemEvadedQuantity(contractItemEvasionData.CurrentServiceItemId.Value, contractItemEvasionData.QuantityChange);
                                    evadedItemIds.Add(contractItemEvasionData.CurrentServiceItemId.Value);
                                }

                                technorailModelInterface.SetCommercialContractServiceItemEvasion(contract.ContractId, contract.ContractVersionId,
                                    contractItemEvasionData.CurrentServiceItemId, contractItemEvasionData.PreviousServiceItemId, evasionDate);

                                technorailModelInterface.SetCommercialContractServiceItemActive(contractItemEvasionData.CurrentServiceItemId.Value);
                            }

                            foreach (ReadModel.CommercialContractServiceItemEvasionData contractItem in serviceItemsToDowngrade)
                            {
                                if (contractItem.CurrentServiceItemId.HasValue && !evadedItemIds.Contains(contractItem.CurrentServiceItemId.Value) && contractItem.QuantityChange != 0)
                                {
                                    technorailModelInterface.UpdateCommercialContractServiceItemEvadedQuantity(contractItem.CurrentServiceItemId.Value, contractItem.QuantityChange);
                                    evadedItemIds.Add(contractItem.CurrentServiceItemId.Value);
                                }

                                technorailModelInterface.SetCommercialContractServiceItemEvasion(contract.ContractId, contract.ContractVersionId,
                                    contractItem.CurrentServiceItemId, contractItem.PreviousServiceItemId, evasionDate);
                            }

                            if (contractService.ServiceType == ReadModel.CommercialContractServiceType.DedicatedServer || contractService.ServiceType == ReadModel.CommercialContractServiceType.Colocation)
                            {
                                ReadModel.CommercialContractEvasionDedicatedServerInfo serverEvasionInfo = dedicatedServerEvasionInfos.First(info => info.ServerId == assignedService.ServiceId);

                                if (isServiceActivation)
                                {
                                    string serverName = !string.IsNullOrWhiteSpace(serverEvasionInfo.ServerName) ? serverEvasionInfo.ServerName : "admin" + serverEvasionInfo.OrderId.ToString();

                                    technorailModelInterface.UpdateCommercialContractEvasionDedicatedServerActivation(assignedService.ServiceId, evasionDate, serviceExpirationDate, serverName);
                                }



                                foreach (ReadModel.CommercialContractServiceItemEvasionData itemToDowngrade in serviceItemsToDowngrade)
                                {
                                    int quantityToDowngrade = Math.Abs(itemToDowngrade.QuantityChange);

                                    technorailModelInterface.DeleteCommercialContractEvasionDedicatedServerItem(assignedService.ServiceId, itemToDowngrade.ArticleId, quantityToDowngrade);

                                }


                                /* SWOCF21-141 */
                                /*
                                IEnumerable<ReadModel.CommercialContractServiceArticleTypeMap> systemMappings = articleTypeMappings.Where(mapping => mapping.ServiceType == (int)contractService.ServiceType && mapping.ArticleType == ReadModel.CommContractsArticleType.OperatingSystem);
                                ReadModel.CommercialContractServiceItemEvasionData systemItem = serviceItemsToEvade.Where(item => item.ResultQuantity > 0 && item.ArticleId.HasValue && systemMappings.Any(mapping => mapping.CategoryID == item.ArticleCategoryId && mapping.SubCategoryID == item.ArticleSubcategoryId)).SingleOrDefault();
                               
                                IEnumerable<ReadModel.CommercialContractServiceArticleTypeMap> bandwidthMappings = articleTypeMappings.Where(mapping => mapping.ServiceType == (int)contractService.ServiceType && mapping.ArticleType == ReadModel.CommContractsArticleType.Bandwidth);
                                ReadModel.CommercialContractServiceItemEvasionData bandwidthItem = serviceItemsToEvade.Where(item => item.ResultQuantity > 0 && item.ArticleId.HasValue && bandwidthMappings.Any(mapping => mapping.CategoryID == item.ArticleCategoryId && mapping.SubCategoryID == item.ArticleSubcategoryId)).SingleOrDefault();
                                if (systemItem != null)
                                {
                                    technorailModelInterface.UpdateCommercialContractEvasionDedicatedServerOperatingSystem(assignedService.ServiceId, systemItem.ArticleId);
                                }
                                
                                if (bandwidthItem != null)
                                {
                                    technorailModelInterface.UpdateCommercialContractEvasionDedicatedServerBandwidth(assignedService.ServiceId, bandwidthItem.ArticleId);
                                }
                                */
                                /* SWOCF21-141 */
                                foreach (ReadModel.CommercialContractServiceItemEvasionData evasionItem in serviceItemsToEvade.Where(item => item.ResultQuantity > 0))
                                {
                                    if (!evasionItem.IsDiscountArticle)
                                    {
                                        foreach (ReadModel.CommercialContractEvasionOrderItem orderItem in evasionOrderItems.Where(item => item.ContractItemId == evasionItem.CurrentServiceItemId.Value))
                                        {
                                            for (int k = 0; k < orderItem.Quantity; k++)
                                            {
                                                technorailModelInterface.InsertCommercialContractEvasionDedicatedServerItem(assignedService.ServiceId, orderItem.ItemId,
                                                    orderItem.ArticleId, orderItem.BundleId.HasValue ? serverEvasionInfo.ServiceArticleId : null);
                                            }
                                        }
                                    }
                                }
                            }
                            else if (contractService.ServiceType == ReadModel.CommercialContractServiceType.Cloud || contractService.ServiceType == ReadModel.CommercialContractServiceType.ManagedServices)
                            {
                                // for cloud service there is always one assigned service
                                IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> cloudItemsToGroup = serviceItemsToEvade.Where(item => item.ResultQuantity > 0 && item.ArticleId.HasValue
                                    && !item.IsDiscountArticle && (item.IsAdded || item.IsUpgraded) && item.ResourceCode != cloudCustomProductSpecialResourceCode && item.ResourceCode != productCloudResourceCodeInactive);

                                List<DTO.CommercialContractServiceItemAssignedResource> groupedResources = ccEvasionHelper.PrepareAssignedResourceGroups(cloudItemsToGroup.Select(item => new DTO.CommercialContractServiceItemAssignedResource
                                {
                                    ArticleId = item.ArticleId.Value,
                                    Quantity = item.ResultQuantity,
                                    ResourceAssignDate = item.ResourceAssignDate,
                                    ResourceCode = item.ResourceCode,
                                    ResourceIsCustomProduct = item.ResourceIsCustomProduct,
                                    ServiceItemId = item.ServiceItemId
                                }).ToList());

                                foreach (DTO.CommercialContractServiceItemAssignedResource groupedResource in groupedResources)
                                {
                                    var itemsToGroup = new List<DTO.CommercialContractServiceItemAssignedResource>();

                                    List<DTO.CommercialContractServiceItemAssignedResource> evadedItems = cloudItemsToGroup.Where(item => item.ArticleId.Value == groupedResource.ArticleId && item.ResourceCode == groupedResource.ResourceCode).Select(item => new DTO.CommercialContractServiceItemAssignedResource
                                    {
                                        ArticleId = item.ArticleId.Value,
                                        Quantity = item.ResultQuantity,
                                        ResourceAssignDate = item.ResourceAssignDate,
                                        ResourceCode = item.ResourceCode,
                                        ResourceIsCustomProduct = item.ResourceIsCustomProduct,
                                        ServiceItemId = item.ServiceItemId
                                    }).ToList();

                                    List<DTO.CommercialContractServiceItemAssignedResource> otherItems = contractService.Items.Where(item => item.ArticleId.HasValue && item.ArticleId.Value == groupedResource.ArticleId && item.ResourceCode == groupedResource.ResourceCode
                                        && !itemsToEvade.Any(itemToEvade => itemToEvade.ServiceItemId == item.ServiceItemId)).Select(item => new DTO.CommercialContractServiceItemAssignedResource
                                        {
                                            ArticleId = item.ArticleId.Value,
                                            Quantity = item.IsEvaded ? item.ResultQuantity : item.EvadedQuantity,
                                            ResourceAssignDate = item.ResourceAssignDate,
                                            ResourceCode = item.ResourceCode,
                                            ResourceIsCustomProduct = item.ResourceIsCustomProduct,
                                            ServiceItemId = item.ServiceItemId
                                        }).ToList();

                                    itemsToGroup.AddRange(evadedItems);
                                    itemsToGroup.AddRange(otherItems);

                                    ccEvasionHelper.GroupAssignedResources(groupedResource, itemsToGroup);
                                }

                                groupedResourcesToAssign.AddRange(groupedResources);
                            }
                        }
                    }
                }
                else
                {
                    IEnumerable<ReadModel.CommercialContractServiceItemEvasionData> serviceItemsToDowngrade = itemsEvasionData.Where(data => (data.IsDowngraded || data.IsDeleted) && data.CanEvadeItem
                        && itemsToEvade.Any(item => data.CurrentServiceItemId.HasValue && data.CurrentServiceItemId.Value == item.ServiceItemId || !data.CurrentServiceItemId.HasValue && data.PreviousServiceItemId.HasValue && data.PreviousServiceItemId.Value == item.ServiceItemId));

                    if (serviceItemsToDowngrade.Any())
                    {
                        if (contractService.EvadedQuantity != contractService.ResultQuantity)
                        {
                            technorailModelInterface.UpdateCommercialContractServiceEvadedQuantity(contractService.ServiceId, contractService.QuantityChange);
                        }

                        foreach (ReadModel.CommercialContractServiceItemEvasionData contractItem in serviceItemsToDowngrade)
                        {
                            technorailModelInterface.SetCommercialContractServiceItemEvasion(contract.ContractId, contract.ContractVersionId,
                                contractItem.CurrentServiceItemId, contractItem.PreviousServiceItemId, evasionDate);
                        }

                    }

                    //Downgrade server
                    if (serviceToDowngrade != null && serviceToDowngrade.Count() > 0)
                    {
                        DeactivateServer(serviceToDowngrade, contractService);
                    }


                }
            }

            List<CloudComputing.ContractualResource> contractualResources = groupedResourcesToAssign.Where(groupedResource => groupedResource.ResourceCode != cloudCustomProductSpecialResourceCode && groupedResource.ResourceCode != productCloudResourceCodeInactive)
                .Select(groupedResource => new CloudComputing.ContractualResource()
                {
                    ArticleID = groupedResource.ArticleId,
                    ResourceCode = groupedResource.ResourceCode,
                    TotalQuantity = groupedResource.Quantity,
                    ValidityBeginDate = groupedResource.ResourceAssignDate,
                    ValidityEndDate = serviceExpirationDate
                }).ToList();


            if (!contract.IsFlexible)
            {
                foreach (CloudComputing.ContractualResource contractualResource in contractualResources)
                {
                    technorailModelInterface.SaveCommercialContractResourceCodeStatus(contractualResource.ResourceCode, ReadModel.Enums.CommercialContractServiceStatus.Active);
                }

                if (contractualResources.Count > 0)
                {
                    var serviceManager = new ServiceManager();
                    CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();

                    CloudComputing.WebServiceResult callResult = cloudComputingService.SetContractualResources(contract.LoginId, contractualResources.ToArray());
                    if (!callResult.Success)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASION_CLOUDRESOURCESSET.AddPar(callResult.ResultCode, callResult.ResultMessage));
                    }
                }
            }
            return evasionData;
        }

        private bool HasServiceSameItemPositions(List<DTO.ItemDettaglio> servToDownServiceItems, List<ReadModel.CommercialContractEvasionServiceItem> contractServiceItems)
        {
           return  servToDownServiceItems.Where(s => contractServiceItems.Any(cs => cs.IdPosizioneSAP == s.posizioneSAP)).Count() == servToDownServiceItems.Count();
        }

        private int GetServerIdByContractServiceId(List<ReadModel.CommercialContractEvasionAssignedService> assignedServices, int contractServiceId)
        {
            return assignedServices.FirstOrDefault(x => x.CommContractsServicesID == contractServiceId).ServiceId;
        }
        private void DeactivateServer(List<DTO.ServizioContrattoDettaglio> servicesToDowngrade, ReadModel.CommercialContractEvasionService contractService)
        {

            Dictionary<int, DateTime> serversToDowngrade = new Dictionary<int, DateTime>();

            foreach (var servToDown in servicesToDowngrade)
            {
                if (HasServiceSameItemPositions(servToDown.items, contractService.Items))
                {
                    if(contractService.AssignedServices == null || contractService.AssignedServices.Count() <=0)
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_ASSIGNEDSERVICE_NULL.AddPar(contractService.ServiceId));

                    int serverId = GetServerIdByContractServiceId(contractService.AssignedServices, contractService.ServiceId);

                    serversToDowngrade.Add(serverId, servToDown.dataFineValidita.Value.Date);
                }

            }


                foreach (var server in serversToDowngrade)
                {
                    //1) Set Flags in ServerDedicati
                    technorailModelInterface.EvasionDedicatedServerItem(server.Key, server.Value);
                    //TODO:
                    //2) Deactivate Plesk licenses (chiamata a servizio vedi funzioni_licenzeplesk -> TerminateLicPlesk)
                    //3) Deleting cloud backup inserting data in ServerDedicati_CloudBackup_Provisioning
                    //4) Deleting PTR records intering data in ServerSpianatiRecordPTR
                }
            }

            private decimal GetCustomerVatRate(int contractId)
            {
                ReadModel.CommercialContractBasicInfo contractInfo = technorailReadModelInterface.GetCommercialContractBasicInfo(contractId);
                return commReadModelInterface.GetVatRateForCustomer(contractInfo.CustomerId.ToString()).Rate;
            }
            private NTF.NotificationTypes getNotificationTypes(int requestSavingTypeId)
            {
                NTF.NotificationTypes notificationTypes = null;

                switch (requestSavingTypeId)
                {
                    case 1:  // Primo Ordine
                        notificationTypes = NTF.NotificationTypes.ConfAttivazioneContratto;
                        break;
                    case 2: // Upgrade
                        notificationTypes = NTF.NotificationTypes.ConfPrimoUpgradeOrdine;
                        break;
                    default:
                        notificationTypes = NTF.NotificationTypes.ConfAttivazioneContratto;
                        break;
                }

                return notificationTypes;
            }
        public override void Reverse()
        {

        }
    }
}