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

namespace Aruba.Workflow.Connectivity
{
    public class OPPiracyShieldAgentAlerts : OperationBase<DTO.PiracyShieldAgentAlertsParameter, ReadModel.PiracyShieldAgentAlertsResult, NullWorkflowOperationValidator<DTO.PiracyShieldAgentAlertsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPiracyShieldAgentAlerts(DTO.PiracyShieldAgentAlertsParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private PiracyShieldAgentHelper piracyShieldAgentHelper;

        private WebexHelper webexHelper = new WebexHelper();

        private readonly List<string> itemTypes = new List<string> { "fqdn", "ipv4", "ipv6" };
        private static readonly string[] emailAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.EmailAlertRecipients"]?.Split(',');
        private static readonly string[] phoneNumberAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.PhoneNumberAlertRecipients"]?.Split(',');
        private static readonly string webhookToken = ConfigurationManager.AppSettings["Connectivity.Webex.WebhookToken"];

        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            piracyShieldAgentHelper = new PiracyShieldAgentHelper(deliveryReadModelInterface, deliveryModelInterface);

            Result = new ReadModel.PiracyShieldAgentAlertsResult
            {
                Details = new List<ReadModel.PiracyShieldAgentAlertsDetail>()
            };

            try
            {
                Result.ToProcess = itemTypes.Count;
                foreach (var itemType in itemTypes)
                {
                    Process(itemType);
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
                string fileCheckSum = GetFileCheckSum(itemType);

                bool isChanged = FileChecksumIsChanged(itemType, fileCheckSum);

                if (isChanged)
                {
                    try
                    {
                        SendWebexMessage(itemType);
                    }
                    catch { }

                    try
                    {
                        SendNotifications();
                    }
                    catch {}

                    InsertItems(itemType);
                    SetFileChecksumProcessed(itemType, fileCheckSum);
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

            Result.Details.Add(new ReadModel.PiracyShieldAgentAlertsDetail
            {
                ItemType = itemType,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private void InsertItems(string itemType)
        {
            var tickets = GetTickets(itemType);

            foreach (var ticket in tickets)
            {
                //check if item exist
                if (!TicketTypeExist(ticket.TicketId, itemType))
                {
                    //get items from ticket
                    var creationDate = ticket.Metadata.CreationDate;
                    var exipirationDate = creationDate.AddMinutes(30);
                    var ticketId = ticket.TicketId;
                    var items = GetItemsFromTicket(ticket, itemType);

                    foreach (var item in items)
                    {
                        var itemExipirationDate = ticket.Metadata.CreationDate.AddMinutes(30);
                        //insert item
                        //for the moment we put processed because the process is not completed
                        deliveryModelInterface.CreatePSAItem(ticketId, ReadModel.Enums.PiracyShieldAgentProcessingStatuses.Pending, item.Type, item.Value, creationDate, DateTime.Now, DateTime.Now, exipirationDate);
                    }
                }
            }
        }

        private List<Ticket> GetTickets(string itemType)
        {
            List<Ticket> tickets = piracyShieldAgentHelper
                .GetAllTicket();

            switch (itemType)
            {
                case "ipv4":
                    return tickets.Where(w => w.Ipv4.Count > 0).ToList();
                case "ipv6":
                    return tickets.Where(w => w.Ipv6.Count > 0).ToList();
                case "fqdn":
                    return tickets.Where(w => w.Fqdn.Count > 0).ToList();
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGFAILURE);
            }
        }

        private List<Item> GetItemsFromTicket(Ticket ticket, string itemType)
        {
            var items = new List<Item>();

            switch (itemType)
            {
                case "ipv4":
                    foreach (var item in ticket.Ipv4)
                    {
                        items.Add(new Item { Type = "ipv4", Value = item });
                    }
                    break;

                case "ipv6":
                    foreach (var item in ticket.Ipv6)
                    {
                        items.Add(new Item { Type = "ipv6", Value = item });
                    }
                    break;

                case "fqdn":
                    foreach (var item in ticket.Fqdn)
                    {
                        items.Add(new Item { Type = "fqdn", Value = item });
                    }
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGFAILURE);
            }

            return items;
        }

        private bool TicketTypeExist(string ticketId, string itemType)
        {
            return deliveryReadModelInterface.PSAItemExist(ticketId, itemType);
        }

        private string GetFileCheckSum(string itemType)
        {
            string fileChecksum = piracyShieldAgentHelper.GetFileCheckSum(itemType);
            return fileChecksum;
        }

        private bool FileChecksumIsChanged(string itemType, string checksum)
        {
            if (string.IsNullOrEmpty(checksum))
            { return false; }

            string previousChecksum = deliveryReadModelInterface.GetPSAFileChecksum(itemType)?.Checksum;

            if (checksum != previousChecksum)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void SetFileChecksumProcessed(string itemType, string checksum)
        {
            deliveryModelInterface.SetPSAFileChecksum(itemType, checksum);
        }

        private void SendNotifications()
        {
            var notificationData = new FiberCustomerNotification
            {
                Type = NTF.NotificationTypes.PSA_ItemListChangeDetected,
                Parameters = new List<NTF.Parameter>
                {
                    new NTF.Parameter("TIMESTAMP", DateTime.Now.ToString("yyMMddHHmmssffff"))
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

        private void SendWebexMessage(string ticketType)
        {
            string message = $"E' stata rilevata una modifica nella lista degli item di tipo {ticketType}";
            webexHelper.CreateWebhookMessage(message, webhookToken);
        }

        public override void Reverse()
        {
        }

        private class Item
        {
            public string Type { get; set; }
            public string Value { get; set; }
        }
    }
}