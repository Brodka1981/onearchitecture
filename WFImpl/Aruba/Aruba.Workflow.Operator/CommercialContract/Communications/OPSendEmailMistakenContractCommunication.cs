using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using NTF = Aruba.WebApi.Client.Notifications;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPSendEmailMistakenContractCommunication : OperationBase<DTO.WFSendEmailMistakenContractCommunication_Request, ReadModel.WFSendEmailMistakenContractCommunication_Response, NullWorkflowOperationValidator<DTO.WFSendEmailMistakenContractCommunication_Request>>
    {
        public override bool CanReverse
        {
            get{return true;}
        }
        public override bool CanRetry
        {
            get{ return true; }
        }
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
       
        protected string _operationType;
        protected NTF.NotificationTypes _notificationTypeCode;
        protected DateTime _communicationDataOnUtc;
        protected string _uniqueContextCode;
        protected int _totCommunicationsMistaken;
        public string operationType { set { _operationType = value; _notificationTypeCode = getNotificationTypes(_operationType); } get { return _operationType; }}
        public string languageISOCode { get { return "it"; } }
        public NTF.ServiceTypes serviceTypeCode { get { return NTF.ServiceTypes.CommercialContract; } }
        public NTF.NotificationTypes notificationTypeCode{ get { return _notificationTypeCode; }}
        public DateTime communicationDataOnUtc { set { _communicationDataOnUtc = value; } get { return _communicationDataOnUtc; } }
        public string uniqueContextCode{ set { _uniqueContextCode = value; } get { return _uniqueContextCode; }}
        public int totCommunicationsMistaken { set { _totCommunicationsMistaken = value; } get { return _totCommunicationsMistaken; } }
        public OPSendEmailMistakenContractCommunication(DTO.WFSendEmailMistakenContractCommunication_Request parameter) : base(parameter) { }
        public override void Run()
        {
            int? maxCommunicationsToProcess = Parameter.MaxCommunicationsToProcess;
            DateTime? minDateToProcess = Parameter.MinDateToProcess;
            DateTime? maxDateToProcess = Parameter.MaxDateToProcess;
            operationType = Parameter.OperationType;
            totCommunicationsMistaken=0;

            Result = new ReadModel.WFSendEmailMistakenContractCommunication_Response();

            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

            MessageCode processingResult;
            try
            {
                // da rivedere il metodo di caricamento
                List<ReadModel.CommercialContractCommunicationMistakenData> communicationsToProcess = GetCommunicationsToProcess(operationType,maxCommunicationsToProcess, minDateToProcess, maxDateToProcess);
                totCommunicationsMistaken = communicationsToProcess.Count();
                processingResult = ProcessCommunications(operationType,maxCommunicationsToProcess,communicationsToProcess);
            }
            catch (Exception ex)
            {
                processingResult = ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_SENDEMAILMISTAKENCONTRACTCOMMUNICATIONS_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
        }
        private List<ReadModel.CommercialContractCommunicationMistakenData> GetCommunicationsToProcess(string operationType, int? maxCommunicationsToProcess, DateTime? minDateToProcess, DateTime? maxDateToProcess)
        {
            var communicationsToProcess = new List<ReadModel.CommercialContractCommunicationMistakenData>();

            communicationsToProcess = technoCommReadModelInterface.GetCommercialContractCommunicationMistakenData(operationType,maxCommunicationsToProcess, minDateToProcess, maxDateToProcess);
            if (maxCommunicationsToProcess.Value > 0)
            {
                return communicationsToProcess.Take(maxCommunicationsToProcess.Value).ToList();
            }
            else
            {
                return communicationsToProcess.ToList();
            }
        }
        private MessageCode ProcessCommunications(string operationType, int? maxCommunicationsToProcess,List<ReadModel.CommercialContractCommunicationMistakenData> mistakenData)
        {

           
          
            foreach (ReadModel.CommercialContractCommunicationMistakenData data in mistakenData)
            {
                communicationDataOnUtc = DateTime.UtcNow;
                uniqueContextCode = Guid.NewGuid().ToString(); 

                var communicationProcessingResult = new ReadModel.WFSendEmailMistakenContractCommunication_Response_CommunicationProcessed
                {
                    CommunicationId = data.CommunicationID,
                    CommContractsId = data.CommContractsID,
                    ContractCode= data.ContractCode,
                    CustomerID=data.CustomerID,
                    LoginID=data.LoginID,
                    CompanyID=data.CompanyID,
                    LanguageISOCode = languageISOCode,
                    ServiceTypeCode = serviceTypeCode.ToString(),
                    NotificationTypeCode = notificationTypeCode.ToString(),
                    Recipient = data.Recipient,
                    CommunicationDataOnUtc = communicationDataOnUtc,
                    UniqueContextCode = uniqueContextCode, 
                    CommContractsVersionID = data.CommContractsVersionID,
                    MultiOrdersID = data.MultiOrdersID,
                    RecipientType = data.RecipientType,
                    Success = true,
                    Error = string.Empty
                };


                try
                {
                   DataSendResult result = TrySendCommunicationData(operationType,data);
                }
                catch (Exception ex)
                {
                    communicationProcessingResult.Success = false;
                    communicationProcessingResult.Error = ex.Message;
                }

                Result.CommunicationsProcessed.Add(communicationProcessingResult);
            }
            
            if (Result.CommunicationsProcessed.Count == (maxCommunicationsToProcess.Value > 0 ? maxCommunicationsToProcess.Value : totCommunicationsMistaken) && Result.CommunicationsProcessed.All(communication => !communication.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_SENDEMAILMISTAKENCONTRACTCOMMUNICATIONS_BLOCKING;

            }

            if (Result.CommunicationsProcessed.Any(communication => !communication.Success))
            {
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTCOMMUNICATION_SENDEMAILMISTAKENCONTRACTCOMMUNICATIONS_INCOMPLETE;
            }

            return null;
        }
        private DataSendResult TrySendCommunicationData(string operationType, ReadModel.CommercialContractCommunicationMistakenData communicationData)
        {
            DataSendResult result = new DataSendResult();
            DTO.CommercialContractCommunication communication = new DTO.CommercialContractCommunication();
            /* parametri per NotificationV2 */
            List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
            NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
            List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */

            int contractId = communicationData.CommContractsID;
            int? versionId = communicationData.CommContractsVersionID;
            string multiOrderId = string.IsNullOrWhiteSpace(communicationData.MultiOrdersID) ? string.Empty : communicationData.MultiOrdersID;
            string contractCode = communicationData.ContractCode;
            int loginId = communicationData.LoginID;
            int companyId = communicationData.CompanyID;
            int customerId = communicationData.CustomerID;
            string customerRecipient = communicationData.Recipient;
            int recipientType = communicationData.RecipientType;
            recipients.Add(new NTF.Recipient(customerRecipient.Trim(), NTF.AddressTypes.Mail));
            string originallyNotificationType = communicationData.NotificationTypeCode;
            bool canSendMail = true;

            try
            {
                switch (notificationTypeCode.ToString())
                {
                    case "RettificaEvasionExpDate":

                        DateTime expirationDate = communicationData.ContractExpirationDate.Value;
                        ntfParameters.Add(new NTF.Parameter("CONTRACTCODE", contractCode));
                        ntfParameters.Add(new NTF.Parameter("EXPIRATIONDATE", expirationDate));
                        ntfParameters.Add(new NTF.Parameter("TIPO_NOTIFICA", communicationData.NotificationTypeCode)); /*  ConfAttivazioneContratto or ConfPrimoUpgradeOrdine */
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
                    communication.LanguageISOCode = languageISOCode;
                    communication.ServiceTypeCode = serviceTypeCode.ToString();
                    communication.NotificationTypeCode = notificationTypeCode.ToString();
                    communication.Recipient = customerRecipient;
                    communication.CommunicationDataOnUtc = communicationDataOnUtc;
                    communication.UniqueContextCode = uniqueContextCode;
                    communication.CommContractsVersionID = versionId;
                    communication.MultiOrdersID = multiOrderId.Trim();
                    communication.RecipientType = recipientType;

                    additionalInfo.CustomerID = customerId;
                    additionalInfo.CompanyID = companyId;
                    additionalInfo.OrderID = 0.ToString();
                    additionalInfo.ServiceID = 0;
                    additionalInfo.ContractCode = contractCode;
                    additionalInfo.UniqueContextCode = uniqueContextCode;

                    NTF.NotificationsCaller.SendNotification(
                       serviceTypeCode,
                       notificationTypeCode,
                       recipients: recipients,
                       parameters: ntfParameters,  /* Parametri della notifica */
                       languageIsoCode: languageISOCode,  /* lingua del template */
                       additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                       customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                       );

                    int communicationId = technoCommModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);

                }


                result = new DataSendResult
                {
                    Success = true,
                    ErrorCode = 0,
                    ErrorDescription = null
                };

            }
            catch (Exception ex)
            {
                result = new DataSendResult
                {
                    Success = false,
                    ErrorCode = ex.HResult,
                    ErrorDescription = string.Format("Error while processing communication data: ({0}) {1}", ex.HResult, ExceptionHelper.GetMessage(ex))
                };
                throw new InvalidOperationException(result.ErrorDescription);
            }
            return result;

        }
       
        private NTF.NotificationTypes getNotificationTypes(string notificationTypeName)
        {
            NTF.NotificationTypes notificationTypes = null;

            switch (notificationTypeName)
            {
                case "RettificaEvasionExpDate":
                    notificationTypes = NTF.NotificationTypes.RettificaEvasionExpDate;
                    break;
                default:
                    notificationTypes = NTF.NotificationTypes.RettificaEvasionExpDate;
                    break;
            }
            return notificationTypes;
        }
       

        public override void Reverse()
        {

        }
        class DataSendResult
        {
            public bool Success { get; set; }
            public int ErrorCode { get; set; }
            public string ErrorDescription { get; set; }
        }

    }
}
