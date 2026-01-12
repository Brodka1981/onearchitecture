using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.ArubaWF.WFNotification;
using CommonConfig = Aruba.Workflow.WebApi.Common;

namespace Aruba.Workflow.ArubaWF.WFContract
{
    public class OPAlertExpiringContracts : OperationBase<DTO.AlertExpiringContract, List<ReadModel.AlertExpiringContractResult>, NullWorkflowOperationValidator<DTO.AlertExpiringContract>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPAlertExpiringContracts(DTO.AlertExpiringContract parameter) : base(parameter) { }

        public override void Run()
        {
            var actionResult = new List<ReadModel.AlertExpiringContractResult>();
            List<ReadModel.ExpiringContract> expiringContracts;
            int destinationLanguageID;
            CultureInfo destinationCulture;
            string monthTemplate;
            string contractTemplate;

            try
            {
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var notfReadModelInterface = new NOTF_ReadModelInterface(UserContext);
                var custReadModelInterface = new CUST_ReadModelInterface(UserContext);


                int brandID = commReadModelInterface.GetBrandIdFromCode(Parameter.BrandCode);
                int companyID = custReadModelInterface.GetCompanyIdByCode(Parameter.CompanyCode);

                expiringContracts = commReadModelInterface.GetExpiringContracts(brandID, Parameter.MaxMonthsBeforeExpiration);

                // for now take default language settings
                int defaultCommunicationLanguageID = CommonConfig.Config.GetDefaultLanguageID();
                var defaultCommunicationLanguageCode = "it";
                var defaultCommunicationLanguageCodeEntry = ConfigurationManager.AppSettings["DefaultCommunicationLanguageCode"];
                if (!String.IsNullOrWhiteSpace(defaultCommunicationLanguageCodeEntry))
                {
                    defaultCommunicationLanguageCode = defaultCommunicationLanguageCodeEntry;
                }
                destinationLanguageID = defaultCommunicationLanguageID; // for now default value but should be set dynamically
                destinationCulture = new CultureInfo(defaultCommunicationLanguageCode); // for now default value but should be set dynamically

                // load partial templates for months
                var monthTemplateID = notfReadModelInterface.GetNotificationID(UserContext.CompanyID, brandID, null, null, (int)NotificationType.ContractsExpirationMonthSubtemplate);
                var contractTemplateID = notfReadModelInterface.GetNotificationID(UserContext.CompanyID, brandID, null, null, (int)NotificationType.ContractsExpirationContractSubtemplate);
                monthTemplate = notfReadModelInterface.GetNotificationTemplate(monthTemplateID.Value, destinationLanguageID, (int)DTO.Enums.DeliveryChannel.Mail).TemplateContent;
                contractTemplate = notfReadModelInterface.GetNotificationTemplate(contractTemplateID.Value, destinationLanguageID, (int)DTO.Enums.DeliveryChannel.Mail).TemplateContent;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesContract.ERR_CONTRACT_ALERT_EXPIRING_CONTRACTS_FAILED)
                {
                    SystemException = e
                };
            }

            var groupedContracts = expiringContracts.GroupBy(contract => contract.CustomerCode)
                .ToDictionary(customerGroup => customerGroup.Key, customerGroupElement =>
                    customerGroupElement.GroupBy(contract => contract.ExpiresOnUtc.Value.Year)
                    .ToDictionary(yearGroup => yearGroup.Key, yearGroupElement =>
                        yearGroupElement.GroupBy(contract => contract.ExpiresOnUtc.Value.Month)
                        .ToDictionary(monthGroup => monthGroup.Key)));

            var localizedMonthNames = destinationCulture.DateTimeFormat.MonthNames;

            foreach (var customerGroup in groupedContracts)
            {
                var messageDetailsBuilder = new StringBuilder();

                var firstMonth = 0;
                var lastMonth = 0;
                var customerCode = customerGroup.Key;
                var customerEmail = "";
                var customerUserName = "";
                var customerAlertResult = new ReadModel.AlertExpiringContractResult
                {
                    IsSuccess = false,
                    CustomerCode = customerCode
                };

                var contractsByYear = customerGroup.Value;
                var orderedYears = contractsByYear.Keys.OrderBy(year => year).ToArray();

                foreach (var year in orderedYears)
                {
                    var contractsByMonth = contractsByYear[year];
                    var orderedMonths = contractsByMonth.Keys.OrderBy(month => month).ToArray();

                    if (firstMonth == 0)
                    {
                        firstMonth = orderedMonths[0];
                    }
                    lastMonth = orderedMonths[orderedMonths.Length - 1];

                    foreach (var monthNumber in orderedMonths)
                    {
                        messageDetailsBuilder.AppendLine(monthTemplate.Replace("@MONTH@", localizedMonthNames[monthNumber - 1]));

                        foreach (var contract in contractsByMonth[monthNumber].OrderBy(contract => contract.ExpiresOnUtc))
                        {
                            customerEmail = contract.Email;
                            customerUserName = contract.UserName;
                            messageDetailsBuilder.AppendLine(contractTemplate
                                .Replace("@DESCRIPTION@", contract.Description)
                                .Replace("@EXPIRYDATE@", contract.ExpiresOnUtc.Value.ToString("d", destinationCulture))
                            );
                        }

                        messageDetailsBuilder.AppendLine();
                    }
                }

                var notificationEvent = new DTO.PostNotificationEvent
                {
                    DeliveryData = new[]
                    {
                        new DTO.PostDeliveryData
                        {
                            ChannelID = (int) DeliveryChannel.Mail,
                            Recipient = customerEmail,
                            ID = Guid.NewGuid()
                        }
                    },
                    NotificationTypeID = (int)NotificationType.ContractsExpiration,
                    Username = customerUserName,
                    CompanyCode = Parameter.CompanyCode,
                    BrandCode = Parameter.BrandCode,
                    LanguageID = new CUST_ReadModelInterface(UserContext).GetCustomerLanguageId(customerCode),
                    NotificationEventParameters = new[]
                    {
                        new DTO.PostNotificationEventParameter
                        {
                            Name = "CUSTOMERCODE",
                            Value = "" // TODO: add real customer code here (for now we don't have it)
                        },
                        new DTO.PostNotificationEventParameter
                        {
                            Name = "MINMONTH",
                            Value = localizedMonthNames[firstMonth - 1]
                        },
                        new DTO.PostNotificationEventParameter
                        {
                            Name = "MAXMONTH",
                            Value = localizedMonthNames[lastMonth - 1]
                        },
                        new DTO.PostNotificationEventParameter
                        {
                            Name = "EXPIRATIONDETAILS",
                            Value = messageDetailsBuilder.ToString()
                        }
                    }
                };

                var mailSender = new OPSendNotificationEvent(notificationEvent);
                try
                {
                    mailSender.Run();
                }
                catch (WorkflowOperationException wex)
                {
                    customerAlertResult.ErrorMessage = wex.GetDescription();
                }
                catch (Exception e)
                {
                    customerAlertResult.ErrorMessage = e.ToString();
                }

                if (mailSender.Result != null && mailSender.Result.DeliveryData != null)
                {
                    var mailSenderResults = mailSender.Result.DeliveryData.ToArray();
                    // we are sending one message at a time so it's ok to check only first element for success
                    customerAlertResult.IsSuccess = mailSenderResults.Length > 0 && mailSenderResults[0].Success;
                }

                if (!customerAlertResult.IsSuccess && String.IsNullOrWhiteSpace(customerAlertResult.ErrorMessage))
                {
                    customerAlertResult.ErrorMessage = mailSender.GetErrorDescription();
                }

                actionResult.Add(customerAlertResult);
            }

            Result = actionResult;
        }

        public override void Reverse()
        {
        }
    }
}