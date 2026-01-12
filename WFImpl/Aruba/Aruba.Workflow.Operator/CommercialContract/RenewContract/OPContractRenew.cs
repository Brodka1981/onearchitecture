using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPContractRenew : OperationBase<DTO.ContractRenewPar, ReadModel.ContractRenewResult, ContractRenewValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPContractRenew(DTO.ContractRenewPar parameter) : base(parameter)
        {
        }

        private TECHNO_COMM_ReadModelInterface technorailReadModelInterface;
        private TECHNO_COMM_ModelInterface technorailModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private CommercialContractHelpers ccHelper;

        public override void Run()
        {
            string contractCode = Parameter.ContractCode;
            int renewMonths = Parameter.RenewalMonths;
            DateTime renewDate = DateTime.Now;
            bool isAutoRenew = Parameter.IsAutoRenew.HasValue && Parameter.IsAutoRenew.Value;
            string renewedBy = isAutoRenew ? "system" : UserContext.UserName;

            technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            ccHelper = new CommercialContractHelpers();

            try
            {
                int contractId = technorailReadModelInterface.GetCommercialContractId(contractCode).Value;
                int versionId = technorailReadModelInterface.GetCommercialContractLastContractVersionEvaded(contractCode).Value;
                ReadModel.CommercialContract contract = technorailReadModelInterface.GetCommercialContract(contractId, versionId);
                    using (var transaction = new TransactionScope())
                    {
                        int newDuration = contract.ContractDurationMonth.Value + renewMonths;
                        DateTime newExpirationDate = ccHelper.GetContractExpirationDate(contract.ContractEffectiveDate.Value, newDuration, contract.BillingMonthlyFrequency.Value,contract.IsFlexible, contract.ForcedActivationDate);

                        technorailModelInterface.RenewCommercialContract(contractCode, newDuration, newExpirationDate, renewedBy, renewDate);
                        int renewedContractVersion = versionId + 1;

                        ReadModel.CommercialContract renewedContract = technorailReadModelInterface.GetCommercialContract(contractId, renewedContractVersion);
                        UpdateDuration(renewedContract, newDuration);

                        transaction.Complete();

                        Result = new ReadModel.ContractRenewResult
                        {
                            ContractCode = contractCode,
                            ContractVersion = renewedContractVersion
                        };
                    }
                    //Disabilitato vedi confluence Contratti Commerciali - Interfaccia SysInt
                    //SendMailsIfRequired();
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_RENEWCONTRACT_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private void UpdateDuration(ReadModel.CommercialContract contract, int newDuration)
        {
            for (int versionId = contract.ContractVersionId.Value + 1; versionId <= contract.NumberOfVersions; ++versionId)
            {
                ReadModel.CommercialContract contractVersion = technorailReadModelInterface.GetCommercialContract(contract.ContractId, versionId);
                DateTime? versionExpirationDate = null;

                if (contractVersion.ContractEffectiveDate.HasValue && contractVersion.BillingMonthlyFrequency.HasValue)
                {
                    versionExpirationDate = ccHelper.GetContractExpirationDate(contractVersion.ContractEffectiveDate.Value, newDuration, contractVersion.BillingMonthlyFrequency.Value,contractVersion.IsFlexible, contract.ForcedActivationDate);
                }

                technorailModelInterface.UpdateCommercialContractDuration(contract.ContractId, versionId, newDuration, versionExpirationDate);
            }
        }

        private void SendMailsIfRequired()
        {
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

            List<CommunicationRecipient> communicationRecipients = new List<CommunicationRecipient>();
            string defaultMailSalesOperator = String.IsNullOrWhiteSpace(ConfigurationManager.AppSettings.Get("mail.sales.operator.default")) ? "" : ConfigurationManager.AppSettings.Get("mail.sales.operator.default");

            string contractCode = "";
            if (Parameter.ContractCode != null) { contractCode = Parameter.ContractCode; }else { throw new Exception("no ContractCode"); }
            int? minContractDuration = 0;
            if (Parameter.MinContractDuration != null) minContractDuration = Parameter.MinContractDuration;
            bool sendMailToCustomer = false; //default sendMailToCustomer
            bool sendMailToSellers = false; //default sendMailToSellers
            sendMailToCustomer = Parameter.sendMailToCustomer.Equals(true) ? true : false;
            sendMailToSellers = Parameter.sendMailToSellers.Equals(true) ? true : false;
            bool par_isAutoRenew = Parameter.IsAutoRenew.Equals(true) ? true : false;

            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            var contractInfo = technoCommReadModelInterface.GetCommercialContractBasicInfo(contractCode);
            var contract = technoCommReadModelInterface.GetCommercialContract(contractInfo.ContractId);
            var customerAddress = string.IsNullOrEmpty(contract.ContractEmail) ? contract.Customer.Email : contract.ContractEmail;

                // MAIL INTERNE
                /* parametri per NotificationV2 */
                NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
                NTF.NotificationTypes notificationType = NTF.NotificationTypes.CommercialContractsRenewNotificationInternal;
                List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
                NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */
                DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();
                DateTime dataSendUtc = DateTime.UtcNow;
                string languageIsoCode = "it";

                string uniqueContextCodeAdditionalInfo = Guid.NewGuid().ToString();

                var modelAnagrafica = technoCustReadModelInterface.GetAnagraficaByLoginId(contract.LoginId);

                ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", Parameter.ContractCode));
                ntfParameters.Add(new NTF.Parameter("EXPIRATIONDATE", contract.ContractExpirationDate?.ToString("dd/MM/yyyy")));

                additionalInfo.CustomerID = modelAnagrafica.IDAnagrafica; //customerId
                additionalInfo.CompanyID = contract.CompanyId;  // companyId;
                additionalInfo.OrderID = 0.ToString();
                additionalInfo.ServiceID = 0;
                additionalInfo.ContractCode = Parameter.ContractCode;
                additionalInfo.UniqueContextCode = uniqueContextCodeAdditionalInfo;

                /*****************/
                communication.CommContractsId = contract.ContractId;
                communication.CustomerId = modelAnagrafica.IDAnagrafica;
                communication.LoginId = contract.LoginId;
                communication.LanguageISOCode = languageIsoCode;
                communication.ServiceTypeCode = serviceType.ToString();
                communication.NotificationTypeCode = notificationType.ToString();
                communication.CommunicationDataOnUtc = dataSendUtc;
                communication.UniqueContextCode = uniqueContextCodeAdditionalInfo;
                communication.CommContractsVersionID = contract.ContractVersionId;
                communication.MultiOrdersID = "";
                /*****************/
                bool isAutoRenew = contract.IsAutoRenew.HasValue && contract.IsAutoRenew.Value;
                // Only for AutoRenew i cann send Email to seller if Required
                if (par_isAutoRenew && isAutoRenew && contract.RenewDurationMonth > minContractDuration && sendMailToSellers)
                {
                    List<string> sellerRecipients = new List<string>();
                    int salesOperatorId = contract.SalesOperatorAddressId.HasValue ? contract.SalesOperatorAddressId.Value : 0;
                    if (salesOperatorId > 0)
                    {
                        var listaSellersEmails = technoCommReadModelInterface.GetCommercialContractOperatorsAddresses()
                                                                                .Where(x => x.OperatorAddressId == contract.SalesOperatorAddressId)
                                                                                    .Select(x => x.Email).SingleOrDefault();

                        if (listaSellersEmails != null)
                        {
                            sellerRecipients = listaSellersEmails.Trim().Split(';').ToList();
                        }
                    }
                    if (salesOperatorId <= 0 || sellerRecipients.Count == 0)
                    {
                        if (!string.IsNullOrWhiteSpace(defaultMailSalesOperator))
                        {
                            sellerRecipients.Add(defaultMailSalesOperator);
                        }
                    }
                    if (sendMailToSellers && (sellerRecipients.Count == 0 || string.IsNullOrWhiteSpace(defaultMailSalesOperator)))
                    {
                        throw new Exception("No seller email");
                    }

                    foreach (var email in sellerRecipients)
                    {
                        recipients.Add(new NTF.Recipient(email.Trim(), NTF.AddressTypes.Mail));
                        communicationRecipients.Add(new CommunicationRecipient
                        {
                            Email = email.Trim(),
                            RecipientType = 2
                        });
                    }
                    //ReadModel.CommContractsOperatorsAddressesInfo emailContract = technoCommReadModelInterface.GetCommercialContractOperatorsAddresses().Where(x => x.OperatorAddressId == contractAdditionalInfo.SalesOperatorAddressId).SingleOrDefault();



                    NTF.NotificationsCaller.SendNotification(
                         serviceType,
                         notificationType,
                         recipients: recipients,
                         parameters: ntfParameters,  /* Parametri della notifica */
                         languageIsoCode: languageIsoCode,  /* lingua del template */
                         additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                         customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                         );

                    /* save commcontractscommunications for each email in email list */
                    foreach (CommunicationRecipient communicationRecipient in communicationRecipients)
                    {
                        communication.Recipient = communicationRecipient.Email;
                        communication.RecipientType = communicationRecipient.RecipientType;
                        int communicationId = technorailModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);
                    }
                }

                if (Parameter.sendMailToCustomer.HasValue && Parameter.sendMailToCustomer.Value)
                {
                    NTF.NotificationsCaller.SendNotification(
                        serviceType,
                        NTF.NotificationTypes.CommercialContractsRenewNotificationCustomer,
                        recipients: new List<NTF.Recipient> { new NTF.Recipient(customerAddress, NTF.AddressTypes.Mail) },
                        parameters: ntfParameters,  /* Parametri della notifica */
                        languageIsoCode: languageIsoCode,  /* lingua del template */
                        additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                        customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                        );
                    communication.RecipientType = 0;
                    communication.Recipient = customerAddress;
                    communication.NotificationTypeCode = NTF.NotificationTypes.CommercialContractsRenewNotificationCustomer.ToString();
                    technorailModelInterface.InsertCommContractsCommunications(
                        communication.CommContractsId,
                        communication.CustomerId,
                        communication.LoginId,
                        communication.LanguageISOCode,
                        communication.ServiceTypeCode,
                        communication.NotificationTypeCode,
                        communication.Recipient,
                        communication.Subject,
                        communication.Content,
                        communication.CommunicationDataOnUtc,
                        communication.UniqueContextCode,
                        communication.CommContractsVersionID,
                        communication.MultiOrdersID,
                        communication.RecipientType);
                }
        }

        class internalRecipientAddressData
        {
            public string Email { get; set; }
            public int AddressId { get; set; }
        }

        class CommunicationRecipient
        {
            public string Email { get; set; }
            public int RecipientType { get; set; }
        }
        public override void Reverse()
        {
        }
    }
}