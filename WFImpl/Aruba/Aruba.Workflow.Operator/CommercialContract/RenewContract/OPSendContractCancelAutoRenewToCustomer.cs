using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Operator
{
    public class OPSendContractCancelAutoRenewToCustomer : OperationBase<DTO.CommercialContractCancelAutomaticRenewalMailCustomer, bool, NullWorkflowOperationValidator<DTO.CommercialContractCancelAutomaticRenewalMailCustomer>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSendContractCancelAutoRenewToCustomer(DTO.CommercialContractCancelAutomaticRenewalMailCustomer parameter) : base(parameter) { }

        private string GetCustomerEmail(CustomerCommercialContractForEmail contract)
        {
            if (!string.IsNullOrWhiteSpace(contract.ContractEmail))
            {
                return contract.ContractEmail.Trim();
            }

            var technorailDal = new ArubaTechnorailDAL();
            var customer = technorailDal.ArubaTechnorailContext.USP_Anagrafica_GetCustomerDetail(contract.LoginId).SingleOrDefault();
            if (customer != null && !string.IsNullOrWhiteSpace(customer.Email))
            {
                return customer.Email.Trim();
            }

            return null;
        }

        public override void Reverse()
        {
        }

        public override void Run()
        {
            try
            {                
                var commReadModel = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);

                var nextRenewCloudInDays = Convert.ToInt32(ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"]);
                var contract = commReadModel.GetCustomerCommercialContractForEmail(Parameter.ContractId, nextRenewCloudInDays);
                if (contract == null)
                {
                    throw new Exception(string.Format("Contract not found for id {0}", Parameter.ContractId));
                }

                var customerEmail = GetCustomerEmail(contract);
                if (string.IsNullOrEmpty(customerEmail))
                {
                    return;
                }

                var recipients = new List<NTF.Recipient>()
                {
                    new NTF.Recipient(customerEmail, NTF.AddressTypes.Mail)
                };

                var parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("CONTRACTCODE", contract.ContractCode),
                    new NTF.Parameter("DATADISDETTA", DateTime.Now),
                    new NTF.Parameter("EXPIRYDATE", contract.ContractExpirationDate)
                };

                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                var modelAnagrafica = technoCustReadModelInterface.GetAnagraficaByLoginId(contract.LoginId);
                var contractAdditionalInfo = technoCommReadModelInterface.GetCommercialContract(contract.CommContractsID);
                var uniqueContextCodeAdditionalInfo = Guid.NewGuid().ToString();
                var serviceType = NTF.ServiceTypes.CommercialContract;
                var notificationType = NTF.NotificationTypes.CommercialContractsCancelRenewCustomer;
                var languageIsoCode = "it";

                if (!contractAdditionalInfo.IsFlexible) /*SWOCF21-161*/
                {

                    NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo
                    {
                        CustomerID = modelAnagrafica.IDAnagrafica,
                        CompanyID = contractAdditionalInfo.CompanyId,
                        OrderID = 0.ToString(),
                        ServiceID = 0,
                        ContractCode = contract.ContractCode,
                        UniqueContextCode = uniqueContextCodeAdditionalInfo
                    };

                    NTF.NotificationsCaller.SendNotification(
                        serviceType: serviceType,
                        notificationType: notificationType,
                        recipients: recipients,
                        parameters: parameters,
                        additionalInfo: additionalInfo,
                        languageIsoCode: languageIsoCode,
                        customInfo: null);

                    var communication = new DTO.CommercialContractCommunication();
                    communication.CommContractsId = contract.CommContractsID;
                    communication.CustomerId = modelAnagrafica.IDAnagrafica;
                    communication.LoginId = contract.LoginId;
                    communication.LanguageISOCode = languageIsoCode;
                    communication.ServiceTypeCode = serviceType.ToString();
                    communication.NotificationTypeCode = notificationType.ToString();
                    communication.CommunicationDataOnUtc = DateTime.UtcNow;
                    communication.UniqueContextCode = uniqueContextCodeAdditionalInfo;
                    communication.CommContractsVersionID = contractAdditionalInfo.ContractVersionId;
                    communication.Recipient = customerEmail;
                    communication.RecipientType = 0;
                    communication.MultiOrdersID = "";

                    var technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                    technorailModelInterface.InsertCommContractsCommunications(communication.CommContractsId, communication.CustomerId, communication.LoginId, communication.LanguageISOCode, communication.ServiceTypeCode, communication.NotificationTypeCode, communication.Recipient, communication.Subject, communication.Content, communication.CommunicationDataOnUtc, communication.UniqueContextCode, communication.CommContractsVersionID, communication.MultiOrdersID, communication.RecipientType);
                }

                Result = true;
            }
            catch (Exception e)
            {
                Result = false;

                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CANCEL_RENEW_SEND_MAIL_FAILED, e))
                {
                    SystemException = e
                };
            }
        }
    }
}
