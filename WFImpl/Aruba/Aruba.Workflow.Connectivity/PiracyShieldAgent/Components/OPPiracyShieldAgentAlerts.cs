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

        private readonly WebexHelper WebexHelper = new WebexHelper();
        private readonly List<string> TicketTypes = new List<string> { "fqdn", "ipv4", "ipv6" };
        private static readonly string[] EmailAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.EmailAlertRecipients"]?.Split(',');
        private static readonly string[] PhoneNumberAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.PhoneNumberAlertRecipients"]?.Split(',');
        private static readonly string WebhookToken = ConfigurationManager.AppSettings["Connectivity.Webex.WebhookToken"];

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
                Result.ToProcess = TicketTypes.Count;
                foreach (var ticketType in TicketTypes)
                {
                    Process(ticketType);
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

        private void Process(string ticketType)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                string fileCheckSum = GetFileCheckSum(ticketType);

                bool isChanged = FileChecksumIsChanged(ticketType, fileCheckSum);

                if (isChanged)
                {
                    try
                    {
                        SendAlerts(ticketType);
                        InsertTickets(ticketType);
                    }
                    catch (Exception)
                    {
                    }

                    SetFileChecksumProcessed(ticketType, fileCheckSum);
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
                TicketType = ticketType,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private void InsertTickets(string ticketType)
        {
            var tickets = GetTickets(ticketType);

            foreach (var ticket in tickets)
            {
                //check if item exist
                if (!ItemExist(ticket.TicketId, ticketType))
                {
                    //get items from ticket
                    var creationDate = ticket.Metadata.CreationDate;
                    var exipirationDate = creationDate.AddMinutes(30);
                    var ticketId = ticket.TicketId;
                    var items = GetItemsFromTicket(ticket, ticketType);

                    foreach (var item in items)
                    {
                        var itemExipirationDate = ticket.Metadata.CreationDate.AddMinutes(30);
                        //insert item
                        //for the moment we put processed because the process is not completed
                        deliveryModelInterface.CreatePSAItem(ticketId, ReadModel.Enums.PSAProcessingStatuses.Processed, item.Type, item.Value, creationDate, creationDate, DateTime.Now, exipirationDate);
                    }
                }
            }
        }

        private List<Ticket> GetTickets(string ticketType)
        {
            List<Ticket> tickets = piracyShieldAgentHelper
                .GetAllTicket();

            switch (ticketType)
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

        private List<PSAItem> GetItemsFromTicket(Ticket ticket, string ticketType)
        {
            var items = new List<PSAItem>();

            switch (ticketType)
            {
                case "ipv4":
                    foreach (var item in ticket.Ipv4)
                    {
                        items.Add(new PSAItem { Type = "ipv4", Value = item });
                    }
                    break;

                case "ipv6":
                    foreach (var item in ticket.Ipv6)
                    {
                        items.Add(new PSAItem { Type = "ipv6", Value = item });
                    }
                    break;

                case "fqdn":
                    foreach (var item in ticket.Fqdn)
                    {
                        items.Add(new PSAItem { Type = "fqdn", Value = item });
                    }
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_PROCESSINGFAILURE);
            }

            return items;
        }

        private bool ItemExist(string ticketId, string ticketType)
        {
            return deliveryReadModelInterface.PSAItemExist(ticketId, ticketType);
        }

        private string GetFileCheckSum(string ticketType)
        {
            string fileChecksum = piracyShieldAgentHelper.GetFileCheckSum(ticketType);
            return fileChecksum;
        }

        private bool FileChecksumIsChanged(string ticketType, string checksum)
        {
            if (string.IsNullOrEmpty(checksum))
            { return false; }

            string previousChecksum = deliveryReadModelInterface.GetPSAFileChecksum(ticketType)?.Checksum;

            if (checksum != previousChecksum)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void SetFileChecksumProcessed(string ticketType, string checksum)
        {
            deliveryModelInterface.SetPSAFileChecksum(ticketType, checksum);
        }

        private void SendAlerts(string ticketType)
        {
            SendWebexMessage(ticketType);
            SendMail();
        }

        private void SendMail()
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
            foreach (var email in EmailAlertRecipients)
            {
                if (!string.IsNullOrEmpty(email))
                    recipients.Add(new NTF.Recipient(email?.Trim(), NTF.AddressTypes.Mail));
            };

            foreach (var phoneNumber in PhoneNumberAlertRecipients)
            {
                if (!string.IsNullOrEmpty(phoneNumber))
                    recipients.Add(new NTF.Recipient(phoneNumber?.Trim(), NTF.AddressTypes.Phone));
            }

            if (recipients.Count > 0)
            {
                NotificationHelper.SendCustomerNotification(notificationData, recipients, null, null, null);
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_APIFAILURE);
            }
        }

        private void SendWebexMessage(string ticketType)
        {
            string message = $"E' stata rilevata una modifica nella lista degli item di tipo {ticketType}";
            WebexHelper.CreateWebhookMessage(message, WebhookToken);
        }

        public override void Reverse()
        {
        }
    }

    public class PSAItem
    {
        public string Type { get; set; }
        public string Value { get; set; }
    }
}