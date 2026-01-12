using System;
using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;
using System.Transactions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using CC = Aruba.WebApi.Operator.Controllers.CommercialContract;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFContractEvasion : WorkflowBase<DTO.CommercialContractEvasion, bool, NullWorkflowOperationValidator<DTO.CommercialContractEvasion>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFContractEvasion(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPContractEvasion(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
        
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;

        class SellerRecipient
        {
            public string Email { get; set; }
            public int RecipientType{ get; set; }
        }

        public override void ExecuteNextWorkflowAsync()
        {
            try
            {
                //Disabilitato vedi confluence Contratti Commerciali - Interfaccia SysInt
                //SendMailInternal();

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
             
                throw new InvalidOperationException(string.Format("Error while send CommercialContractEvaded: {0}", CC.ExceptionHelper.GetMessage(ex)), ex);
            }

        }

        private void SendMailInternal() {

            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

            int transactionTimeout = ConfigurationManager.AppSettings["CommercialContractsEvasionTransactionTimeoutSec"].ToInt(60);

            using (var transaction = new TransactionScope(TransactionScopeOption.Required, TimeSpan.FromSeconds(transactionTimeout)))
            {
                DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();

                int contractId = Parameter.ContractId;
                int versionId = Parameter.VersionId;
                List<DTO.ServiceItemToEvade> serviceItemsToEvade = Parameter.ServiceItemsToEvade;
                /* parametri per NotificationV2 */
                NTF.ServiceTypes serviceType = NTF.ServiceTypes.CommercialContract;
                NTF.NotificationTypes notificationType = NTF.NotificationTypes.CommercialContractEvaded;
                List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
                NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */

                string uniqueContextCode = Guid.NewGuid().ToString();
                DateTime dataSendUtc = DateTime.UtcNow;
                string languageIsoCode = "it";
                string contractCode = "";// contractEvasionData.ContractCode;
                string multiOrderID = "";
                int loginId = 0;//contractEvasionData.LoginId;
                int companyId = 0;// contractEvasionData.CompanyId;
                int customerId = 0;// contractEvasionData.AnagraficaId;
                List<SellerRecipient> sellerRecipients = new List<SellerRecipient>();
                string subjectName = "";
                string subjectCode = "";
                string subjectUsername = "";

                //send mail to contract related seller if exist (commerciale del contratto)
                ReadModel.CommercialContractEvasion contract = technoCommReadModelInterface.GetCommercialContractEvasion(contractId, versionId);
                if (contract == null)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACT_DOES_NOT_EXIST);
                }

                if (!string.IsNullOrWhiteSpace(contract.SalesOperatorAddress))
                {
                    var emailsList = contract.SalesOperatorAddress.Split(';').ToList();
                    foreach (var email in emailsList)
                    {
                        recipients.Add(new NTF.Recipient(email.Trim(), NTF.AddressTypes.Mail));
                        sellerRecipients.Add(new SellerRecipient
                        {
                            Email = email.Trim(),
                            RecipientType = 2
                        });
                    }

                    List<ReadModel.CommercialContractMultiOrderItem> items = technoCommReadModelInterface.GetCommercialContractMultiOrderItems(serviceItemsToEvade[0].ServiceItemId);
                    //send mail commercial contract Evaded           
                    var subject = technoCustReadModelInterface.GetSubjectInfo(contract.LoginId);
                    subjectName = subject.Name;
                    subjectCode = subject.Code;
                    subjectUsername = subject.Username;
                    multiOrderID = items.Count() > 0 ? items[0].MultiOrdersID : "";
                    companyId = contract.CompanyId;
                    loginId = contract.LoginId;
                    var modelAnagrafica = technoCustReadModelInterface.GetAnagraficaByLoginId(loginId);
                    customerId = modelAnagrafica.IDAnagrafica;
                    contractCode = contract.ContractCode;

                    ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                    ntfParameters.Add(new NTF.Parameter("LOGIN", subjectUsername));
                    ntfParameters.Add(new NTF.Parameter("PARTITAIVA", subjectCode));
                    ntfParameters.Add(new NTF.Parameter("RAGIONESOCIALE", subjectName));

                    additionalInfo.CustomerID = customerId;
                    additionalInfo.CompanyID = companyId;
                    additionalInfo.OrderID = 0.ToString();
                    additionalInfo.ServiceID = 0;
                    additionalInfo.ContractCode = contractCode;
                    additionalInfo.UniqueContextCode = uniqueContextCode;
                    /*****************/
                    communication.CommContractsId = contractId;
                    communication.CustomerId = customerId;
                    communication.LoginId = loginId;
                    communication.LanguageISOCode = languageIsoCode;
                    communication.ServiceTypeCode = serviceType.ToString();
                    communication.NotificationTypeCode = notificationType.ToString();
                    communication.CommunicationDataOnUtc = dataSendUtc;
                    communication.UniqueContextCode = uniqueContextCode;
                    communication.CommContractsVersionID = versionId;
                    communication.MultiOrdersID = multiOrderID.Trim();
                    /*****************/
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

                    foreach (SellerRecipient sellerRecipient in sellerRecipients)
                    {
                        communication.Recipient = sellerRecipient.Email;
                        communication.RecipientType = sellerRecipient.RecipientType;
                        int communicationId = technoCommModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);

                    }
                }

                transaction.Complete();
            }

        }
    }
}