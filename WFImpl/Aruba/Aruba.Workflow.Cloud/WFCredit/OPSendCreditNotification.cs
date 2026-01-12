using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.Helpers.NV3;

namespace Aruba.Workflow.Cloud
{
    public class OPSendCreditNotification : OperationBase<DTO.CloudCreditNotificationRequest, ReadModel.CloudCreditNotificationResponse, NullWorkflowOperationValidator<DTO.CloudCreditNotificationRequest>>
    {
        private TECHNO_CLOUD_ReadModelInterface technoCloudReadModelInterface;
        private TECHNO_CUST_ReadModelInterface tecnoCustReadModelInterface;
        private CUST_ReadModelInterface custReadModelInterface;
        private NotificationApiClient notificationApiClient;

        public OPSendCreditNotification(DTO.CloudCreditNotificationRequest parameter) : base(parameter)
        {
        }

        public override bool CanReverse => false;

        public override bool CanRetry => true;

        public override void Reverse() { /* Nothing to do... */ }

        public override void Run()
        {
            StringBuilder resultMessages = new StringBuilder();
            CloudComputing cloudComputing = null;
            technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);
            tecnoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(this.UserContext);
            custReadModelInterface = new CUST_ReadModelInterface(this.UserContext);
            notificationApiClient = new NotificationApiClient(base.ClientIP);
            var request = this.Parameter;
            Result = new CloudCreditNotificationResponse();

            try
            {
                //Get Cloud Computing
                cloudComputing = technoCloudReadModelInterface.GetClodComputingByUserName(request.Username);


                //Get Company Settings
                var companyID = cloudComputing.ParentCompanyId.HasValue ? cloudComputing.ParentCompanyId.Value : cloudComputing.CompanyID.Value;
                var companySettings = technoCloudReadModelInterface.GetCloudCompanySettings(companyID);

                //Get Cloud Contacts
                var account = tecnoCustReadModelInterface.GetAnagraficaByLoginId(cloudComputing.IDLogin);
                var cloudOwner = technoCloudReadModelInterface.GetCloudOwner(cloudComputing.IDCloudComputing);
                var login = tecnoCustReadModelInterface.GetLoginByLoginId(cloudComputing.IDLogin);
                var cloudContacts = technoCloudReadModelInterface.GetCustomerCloudDetails(login.Login).GetAwaiter().GetResult();
                var anagrafica = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(account.IDAnagrafica);


                var emailAddress = string.IsNullOrEmpty(cloudContacts.Email) ? account.Email : cloudContacts.Email;
                var phoneNumber = cloudContacts.Phone;

                //Check email if empty warn and exit
                if (string.IsNullOrEmpty(emailAddress))
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CREDITNOTIFICATION_EMAIL_MISSING);
                }

                #region NV2 CreditLimitAlert || CreditLimitAlertAutorecharge || CreditLimitExausted


                var recipients = new List<NTF.Recipient>()
                {
                    new NTF.Recipient(emailAddress, NTF.AddressTypes.Mail)
                };

                var parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("COGNOMEORAGIONESOCIALE", anagrafica.Anagrafica.CognomeRs),
                    new NTF.Parameter("COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("P:COMPANY_MAIN_WEBSITE", companySettings.CompanyMainWebSite),
                    new NTF.Parameter("NOME", anagrafica.Anagrafica.Nome),
                    new NTF.Parameter("USERNAME", request.Username),
                    new NTF.Parameter("ISSUE_DATE", request.EventDateTime),
                    new NTF.Parameter("LOGIN", login.Login),
                    new NTF.Parameter("P:LOGIN", login.Login),
                };

                //Specific notification parameters
                if (request.CreditNotificationType == NTF.NotificationTypes.CreditLimitAlert || request.CreditNotificationType == NTF.NotificationTypes.CreditLimitAlertAutorecharge)
                    parameters.Add(new NTF.Parameter("CREDIT_THRESHOLD", request.ThresholdCredit));
                else if (request.CreditNotificationType == NTF.NotificationTypes.CreditLimitExausted)
                    parameters.Add(new NTF.Parameter("AUTORECHARGE_ENABLED", cloudComputing.EnableAutoRecharge.ToString().ToLower()));

                string languageIsoCode = anagrafica.DatiAggiuntivi != null ? anagrafica.DatiAggiuntivi.CommLanguage : string.Empty;
                NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo()
                {
                    CompanyID = UserContext.CompanyID,
                    CustomerID = account.IDAnagrafica
                };
                var customInfo = new
                {
                    CompanyCode = UserContext.CompanyCode,
                    BrandCode = CompanyCode
                };
                NTF.NotificationsCaller.SendNotification(
                    serviceType: NTF.ServiceTypes.CLOUD,
                    notificationType: request.CreditNotificationType,
                    recipients: recipients,
                    parameters: parameters,
                    languageIsoCode: languageIsoCode,
                    additionalInfo: additionalInfo,
                    customInfo: customInfo);

                #endregion

                if (CanSendSms(request.CreditNotificationType, cloudComputing.SMSAlert, phoneNumber))
                {
                    var notificationResponse = SendSmsNotification(phoneNumber, request.CreditNotificationType, languageIsoCode, parameters, additionalInfo, customInfo);
                    resultMessages.Append(notificationResponse.ResultSuccess?.Message);
                }

                //Save result and state
                this.Result.Recipients = recipients.Select(dd => dd.Address).ToList();
            }
            catch (Exception e)
            {
                resultMessages.AppendFormat("Unable to send credit notification. Details: '{0}'", e.Message).AppendLine();
            }
            finally
            {
                //If user has autorecharge enabled schedule WF
                if (cloudComputing != null && cloudComputing.EnableAutoRecharge)
                {
                    //Schedule
                    resultMessages.AppendFormat("Scheduling WFCloudAutoRecharge");
                    var wfCloudAutoRechargeRequest = new DTO.CloudAutoRechargeRequest() { Username = request.Username };
                    ExecuteWorkflow<DTO.CloudAutoRechargeRequest>("Aruba.Workflow.Cloud",
                        "Aruba.Workflow.Cloud.WFCloudAutoRecharge",
                        wfCloudAutoRechargeRequest,
                        true);
                    //Set result
                    Result.AutoRechargeScheduled = true;
                    Result.AutoRechargeAmount = cloudComputing.CreditToAutoRecharge;
                }
                else
                {
                    //Log user hasn't autorecharge
                    if (cloudComputing != null)
                        resultMessages.AppendFormat("User hasn't autorecharge enabled skipping schedule...");
                }

                Result.Message = resultMessages.ToString();
            }
        }

        private ApiResult<SendNotificationResponse> SendSmsNotification(string mobileNumber, string notificationType, string langIsoCode, List<NTF.Parameter> parameters, NTF.AdditionalInfo additionalInfo, object customInfo)
        {
            SendNotificationRequest requestSendNotification = new SendNotificationRequest(
                        NV3ServiceType.Cloud,
                        EnumExtensions.GetEnumFromString<NV3NotificationType>(notificationType),
                        langIsoCode);

            requestSendNotification.AddRecipent(mobileNumber, Recipient.AddressTypes.Phone);
            parameters.ForEach(parameter => requestSendNotification.AddParameter(parameter.ParameterName, parameter.ParameterValue));
            requestSendNotification.AddAdditionalParams(additionalInfo.CustomerID, additionalInfo.CompanyID, additionalInfo.UniqueContextCode, customInfo);
            var notificationResult = notificationApiClient.SendNotification(requestSendNotification);
            notificationResult.EnsureSuccess();

            return notificationResult;
        }

        private bool IsNotificationSupport(string notificationType) => 
            notificationType == NTF.NotificationTypes.CreditLimitAlert || notificationType == NTF.NotificationTypes.CreditLimitExausted ||
            notificationType == NTF.NotificationTypes.CreditLimitAlertAutorecharge;

        private bool CanSendSms(string notificationType, bool isSmsAlertEnabled, string phoneNumber) => IsNotificationSupport(notificationType) && isSmsAlertEnabled && !string.IsNullOrEmpty(phoneNumber);

    }
}
