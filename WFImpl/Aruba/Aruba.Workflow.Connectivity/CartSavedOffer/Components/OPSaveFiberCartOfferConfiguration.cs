using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{    
    public class OPSaveFiberCartOfferConfiguration : OperationBase<DTO.FiberCartOfferConfigurationSaveRequest, ReadModel.FiberCartOfferConfigurationSaveResponse, NullWorkflowOperationValidator<DTO.FiberCartOfferConfigurationSaveRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private static readonly string CartUrl = ConfigurationManager.AppSettings.Get("Fiber.SavedOfferConfiguration.CartUrl");

        public OPSaveFiberCartOfferConfiguration(DTO.FiberCartOfferConfigurationSaveRequest parameter) : base(parameter) { }

        private string configurationCode;

        public override void Run()
        {
            if (string.IsNullOrWhiteSpace(CartUrl)) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CARTSAVEDOFFER_SAVECONFIG_CARTURLNOTSET);

            configurationCode = Guid.NewGuid().ToString();
            string configurationUrl = string.Format(CartUrl, configurationCode);

            try
            {
                SaveConfiguration();

                List<NTF.Recipient> notificationRecipients = GetNotificationRecipients();
                if (notificationRecipients.Count > 0)
                {
                    SendNotification(notificationRecipients, configurationUrl);
                }

                Result = new ReadModel.FiberCartOfferConfigurationSaveResponse
                {
                    ConfigurationUrl = configurationUrl,
                    ConfigurationCode = configurationCode
                };
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CARTSAVEDOFFER_SAVECONFIG_OPERATIONFAILURE, ex);
            }
        }

        private void SaveConfiguration()
        {
            var configurationEntries = Parameter.ConfigurationEntries ?? new List<DTO.FiberCartOfferConfigurationSaveRequest.ConfigurationEntry>();

            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            try
            {
                deliveryModelInterface.BeginTransaction();

                int addedConfigurationId = deliveryModelInterface.AddFiberCartSavedOfferConfiguration(configurationCode);

                foreach (DTO.FiberCartOfferConfigurationSaveRequest.ConfigurationEntry configurationEntry in configurationEntries)
                {
                    deliveryModelInterface.AddFiberCartSavedOfferConfigurationEntry(
                        configurationId: addedConfigurationId,
                        entryKey: configurationEntry.Key ?? string.Empty,
                        entryValue: configurationEntry.Value);
                }

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CARTSAVEDOFFER_SAVECONFIG_SAVEFAILURE, ex);
            }
        }

        private List<NTF.Recipient> GetNotificationRecipients()
        {
            var recipients = new List<NTF.Recipient>();

            if (!string.IsNullOrEmpty(Parameter.NotificationPhoneNumber))
            {
                recipients.Add(new NTF.Recipient(Parameter.NotificationPhoneNumber, NTF.AddressTypes.Phone));
            }

            if (!string.IsNullOrEmpty(Parameter.NotificationEmailAddress))
            {
                recipients.Add(new NTF.Recipient(Parameter.NotificationEmailAddress, NTF.AddressTypes.Mail));
            }

            return recipients;
        }

        private void SendNotification(List<NTF.Recipient> recipients, string configurationUrl)
        {
            var notification = new FiberNotification
            {
                ServiceType = NTF.ServiceTypes.Fibra,
                Type = NTF.NotificationTypes.SavedCartLink,
                Recipients = recipients,
                Parameters = new List<NTF.Parameter>()
                {
                    new NTF.Parameter("ANNOCOPYRIGHT", DateTime.Today.Year.ToString()),
                    new NTF.Parameter("LINK", configurationUrl)
                }
            };

            NotificationHelper.SendNotification(notification);
        }

        public override void Reverse()
        {
        }
    }
}
