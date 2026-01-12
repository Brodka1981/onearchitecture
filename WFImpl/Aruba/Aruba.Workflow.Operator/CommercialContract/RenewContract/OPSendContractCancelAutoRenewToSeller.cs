using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.Operator
{
    public class OPSendContractCancelAutoRenewToSeller : OperationBase<DTO.CommercialContractCancelAutomaticRenewalMailSeller, bool, NullWorkflowOperationValidator<DTO.CommercialContractCancelAutomaticRenewalMailSeller>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPSendContractCancelAutoRenewToSeller(DTO.CommercialContractCancelAutomaticRenewalMailSeller parameter) : base(parameter) { }

        private string GenerateServiceDetails(IEnumerable<CustomerCommercialContractServiceForEmail> services)
        {
            var htmlBuilder = new StringBuilder();
            htmlBuilder.AppendLine("<table style=\"width:100%;\">");

            foreach (var service in services)
            {
                htmlBuilder.AppendFormat("<tr><td colspan=3 style=\"text-align:left; \"><b>{0}</b></td></tr>", service.ServiceName);
                htmlBuilder.AppendLine("<tr>");
                htmlBuilder.AppendLine("<td style=\"text-align:left\">&nbsp;</td>");
                htmlBuilder.AppendLine("<td style=\"text-align:left\"><b>Articolo</b></td>");
                htmlBuilder.AppendLine("<td style =\"text-align:right;white-space: nowrap;\"><b>Qta</b></td>");
                htmlBuilder.AppendLine("</tr>");

                foreach (var description in service.Descriptions)
                {
                    htmlBuilder.AppendLine("<tr>");
                    htmlBuilder.AppendFormat("<td>&nbsp;</td>");
                    htmlBuilder.AppendFormat("<td>{0}</td>", description.Description);
                    htmlBuilder.AppendFormat("<td style =\"text-align:right\">{0}</td>", description.Quantity);
                    htmlBuilder.AppendLine("</tr>");
                }

                htmlBuilder.Append("<tr><td colspan=3>&nbsp;</td></tr>");
            }

            htmlBuilder.Append("</table>");

            return htmlBuilder.ToString();
        }

        private IEnumerable<string> GetSellerEmails(Business.ReadModel.CommercialContract contract)
        {
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var salesOperatorAddressId = contract.SalesOperatorAddressId.GetValueOrDefault();
            if (salesOperatorAddressId > 0)
            {
                var email = technoCommReadModelInterface.GetCommercialContractOperatorsAddresses()
                    .Where(x => x.OperatorAddressId == contract.SalesOperatorAddressId)
                    .Select(x => x.Email)
                    .SingleOrDefault();

                if (email != null)
                {
                    return email.Split(';').Select(x => x.Trim()).ToArray();
                }
            }

            var defaultEmail = ConfigurationManager.AppSettings["mail.sales.operator.default"];
            if (!string.IsNullOrWhiteSpace(defaultEmail))
            {
                return new[] { defaultEmail.Trim() };
            }

            return Enumerable.Empty<string>();
        }

        public override void Reverse()
        {
        }

        public override void Run()
        {
            try
            {
                var commReadModel = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

                var nextRenewCloudInDays = Convert.ToInt32(ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"]);
                var contract = commReadModel.GetCustomerCommercialContractForEmail(Parameter.ContractId, nextRenewCloudInDays);
                if (contract == null)
                {
                    throw new Exception(string.Format("Contract not found for id {0}", Parameter.ContractId));
                }

                var contractAdditionalInfo = technoCommReadModelInterface.GetCommercialContract(contract.CommContractsID);
                var sellerEmails = GetSellerEmails(contractAdditionalInfo);
                if (!sellerEmails.Any())
                {
                    return;
                }

                var recipients = sellerEmails.Select(email => new NTF.Recipient(email, NTF.AddressTypes.Mail)).ToList();
                var subject = technoCustReadModelInterface.GetSubjectInfo(contract.LoginId);
                var modelAnagrafica = technoCustReadModelInterface.GetAnagraficaByLoginId(contract.LoginId);
                var uniqueContextCodeAdditionalInfo = Guid.NewGuid().ToString();
                var serviceType = NTF.ServiceTypes.CommercialContract;
                var notificationType = NTF.NotificationTypes.CommercialContractsCancelRenewSeller;
                var languageIsoCode = "it";

                decimal servicePriceRounded = decimal.Round(contract.ServicePrice.Value, 2);
                string strServicePriceRounded = String.Format("{0:N2}", servicePriceRounded);
                var parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("CONTRACTCODE", contract.ContractCode),
                    new NTF.Parameter("EXPIRYDATE", contract.ContractExpirationDate),
                    new NTF.Parameter("LOGIN", subject.Username),
                    new NTF.Parameter("RAGIONESOCIALE", subject.Name),
                    new NTF.Parameter("PARTITAIVA", subject.Code),
                    new NTF.Parameter("SERVICESDETAILS", GenerateServiceDetails(contract.ContractServices)),
                    new NTF.Parameter("MONTHBILLINGNOVAT", strServicePriceRounded)
                };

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
                    languageIsoCode: "it",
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
                communication.RecipientType = 2;
                communication.MultiOrdersID = "";

                var technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                foreach(var email in sellerEmails)
                {
                    communication.Recipient = email;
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
