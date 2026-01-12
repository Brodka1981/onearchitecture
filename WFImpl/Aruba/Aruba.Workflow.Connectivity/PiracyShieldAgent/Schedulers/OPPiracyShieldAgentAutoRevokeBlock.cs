using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Configuration;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Common;
using Aruba.Workflow.Connectivity.Notifications.Helpers;
using NTF = Aruba.WebApi.Client.Notifications;
using System.Linq;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Workflow.Connectivity
{
    public class OPPiracyShieldAgentAutoRevokeBlock : OperationBase<DTO.PiracyShieldAgentAutoRevokeBlockParameter, ReadModel.PiracyShieldAgentAutoRevokeBlockResult, NullWorkflowOperationValidator<DTO.PiracyShieldAgentAutoRevokeBlockParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPiracyShieldAgentAutoRevokeBlock(DTO.PiracyShieldAgentAutoRevokeBlockParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private PiracyShieldAgentHelper piracyShieldAgentHelper;
        private WebexHelper webexHelper = new WebexHelper();
        private List<string> itemsToNotificate;

        private readonly List<string> itemTypes = new List<string> { "fqdn", "ipv4", "ipv6" };
        private static readonly string[] emailAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.EmailAlertRecipients"]?.Split(',');
        private static readonly string[] phoneNumberAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.PhoneNumberAlertRecipients"]?.Split(',');
        private static readonly string webhookToken = ConfigurationManager.AppSettings["Connectivity.Webex.WebhookToken"];

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            piracyShieldAgentHelper = new PiracyShieldAgentHelper(deliveryReadModelInterface, deliveryModelInterface);
            itemsToNotificate = new List<string>();

             Result = new ReadModel.PiracyShieldAgentAutoRevokeBlockResult
            {
                Details = new List<ReadModel.PiracyShieldAgentAutoRevokeBlockDetail>()
            };

            try
            {
                Result.ToProcess = itemTypes.Count;
                foreach (var itemType in itemTypes)
                {
                    Process(itemType);
                }

                if (itemsToNotificate.Count > 0)
                {
                    try
                    {
                        SendWebexMessage();
                    }
                    catch { }

                    try
                    {
                        SendNotifications();
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGFAILURE, ex);
            }

            if (Result.Failed > 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGINCOMPLETE);
            }
        }

        private void Process(string itemType)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                //get items from agcom
                var agcomItems = piracyShieldAgentHelper.GetItems(itemType).Items;

                //get items from aruba db
                var internalItemValues = deliveryReadModelInterface.GetPSAItemsNotRevoked(itemType);

                //get difference from items compared
                var itemsToRevoke = internalItemValues.Where(w => !agcomItems.Contains(w.Value)).ToList();

                //if there are difference
                if (itemsToRevoke != null)
                {
                    foreach (var itemToRevoke in itemsToRevoke)
                    {
                        //add ticket to notificationlist
                        itemsToNotificate.Add(itemToRevoke.Value);
                        //set status revoked
                        deliveryModelInterface.SetPSAItemStatus(itemToRevoke.Value, PiracyShieldAgentProcessingStatuses.SuspensionRevoked);
                    }
                }
            }
            catch (WorkflowOperationException ex)
            {
                processingErrorCode = ex.MessageCode;
                processingException = ex.SystemException;
            }
            catch (Exception ex)
            {
                processingErrorCode = MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGFAILURE;
                processingException = ex;
            }

            bool isProcessed = processingErrorCode == null;
            if (isProcessed)
            {
                Result.Processed++;
            }
            else
            {
                Result.Failed++;
            }

            Result.Details.Add(new ReadModel.PiracyShieldAgentAutoRevokeBlockDetail
            {
                ItemType = itemType,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private void SendNotifications()
        {
            string itemValues = string.Join(",", itemsToNotificate);

            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.PSA_ItemsBlockRevoked,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("TIMESTAMP", DateTime.Now.ToString("yyMMddHHmmssffff")),
                    new NTF.Parameter("ITEMS", itemValues)
                },
                SendOnce = false,
                ContextCode = $"EventId_{Guid.NewGuid()}"
            };

            var recipients = new List<NTF.Recipient>();
            foreach (var email in emailAlertRecipients)
            {
                if (!string.IsNullOrEmpty(email))
                    recipients.Add(new NTF.Recipient(email?.Trim(), NTF.AddressTypes.Mail));
            };

            foreach (var phoneNumber in phoneNumberAlertRecipients)
            {
                if (!string.IsNullOrEmpty(phoneNumber))
                    recipients.Add(new NTF.Recipient(phoneNumber?.Trim(), NTF.AddressTypes.Phone));
            }

            if (recipients.Count > 0)
            {
                NotificationHelper.SendCustomerNotification(notificationData, recipients, null, null, null);
            }
        }

        private void SendWebexMessage()
        {
            string itemValues = string.Join(",", itemsToNotificate);
            string message = $"Sono state rilevate revoche degli items: { itemValues}";
            webexHelper.CreateWebhookMessage(message, webhookToken);
        }

        public override void Reverse()
        {
        }
    }
}