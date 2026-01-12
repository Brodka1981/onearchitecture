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
using Aruba.Business.ReadModel.Enums;
using System.Net;
using System.Text.RegularExpressions;
using Aruba.Workflow.Connectivity.PiracyShieldAgent.Helpers;

namespace Aruba.Workflow.Connectivity
{
    public class OPPiracyShieldAgentAutoProcess : OperationBase<DTO.PiracyShieldAgentAutoProcessParameter, ReadModel.PiracyShieldAgentAutoProcessResult, NullWorkflowOperationValidator<DTO.PiracyShieldAgentAutoProcessParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPPiracyShieldAgentAutoProcess(DTO.PiracyShieldAgentAutoProcessParameter parameter) : base(parameter) { }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private PiracyShieldAgentHelper piracyShieldAgentHelper;

        private WebexHelper webexHelper = new WebexHelper();
        private BlackHoleHelper blackHoleHelper = new BlackHoleHelper();
        private PowerDnsHelper powerDnsHelper = new PowerDnsHelper();

        private ItemsToNotificate itemsWithInternalError = new ItemsToNotificate { Items = new List<string>(), notificationErrorType = NotificationErrorType.Internal };
        private ItemsToNotificate itemsWithExternalError = new ItemsToNotificate { Items = new List<string>(), notificationErrorType = NotificationErrorType.External };

        private static readonly string[] emailAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.EmailAlertRecipients"]?.Split(',');
        private static readonly string[] phoneNumberAlertRecipients = ConfigurationManager.AppSettings["Connectivity.PiracyShieldAgent.PhoneNumberAlertRecipients"]?.Split(',');
        private static readonly string webhookToken = ConfigurationManager.AppSettings["Connectivity.Webex.WebhookToken"];
        private static readonly string powerDnsIpINsLookup = ConfigurationManager.AppSettings["Connectivity.PowerDns.IpNsLookup"];
        private static readonly string powerDnsInhibitionType = ConfigurationManager.AppSettings["Connectivity.PowerDns.InhibitionType"];
        private static readonly string powerDnsNote = ConfigurationManager.AppSettings["Connectivity.PowerDns.Note"];
        private static readonly string blackHoleNote = ConfigurationManager.AppSettings["Connectivity.BlackHole.Note"];
        private static readonly int blackHoleTtl = ConfigurationManager.AppSettings["Connectivity.BlackHole.Ttl"].ToInt();
        
        public override void Run()
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            piracyShieldAgentHelper = new PiracyShieldAgentHelper(deliveryReadModelInterface, deliveryModelInterface);

            Result = new ReadModel.PiracyShieldAgentAutoProcessResult
            {
                Details = new List<ReadModel.PiracyShieldAgentAutoProcessDetail>()
            };

            try
            {
                var itemsToProcess = deliveryReadModelInterface.GetPSAItems(processingStatusId: PiracyShieldAgentProcessingStatuses.Pending);
                Result.ToProcess = itemsToProcess.TotalRecord;

                foreach (var item in itemsToProcess.Items)
                {
                    Process(item);
                }

                List<ItemsToNotificate> notifications = new List<ItemsToNotificate>();
                notifications.Add(itemsWithInternalError);
                notifications.Add(itemsWithExternalError);

                foreach (var notification in notifications)
                {
                    if (notification.Items.Count > 0)
                    {
                        try
                        {
                            SendWebexMessage(notification.Items, notification.notificationErrorType);
                        }
                        catch { }

                        try
                        {
                            SendNotifications(notification.Items, notification.notificationErrorType);
                        }
                        catch { }
                    }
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

        private void Process(ReadModel.PiracyShieldAgentItem item)
        {
            MessageCode processingErrorCode = null;
            Exception processingException = null;

            try
            {
                var itemCanBeProcessed = deliveryReadModelInterface.GetPSAItem(item.Value).PSAProcessingStatus == PiracyShieldAgentProcessingStatuses.Pending;

                if (itemCanBeProcessed)
                {
                    //update item status
                    deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.Processing);
                    deliveryModelInterface.SetPSAProcessingStartDate(item.Value, DateTime.Now);
                    //check if item is valid
                    if (FormalControl(item))
                    {
                        //block item on aruba
                        if (BlockItemOnArubaSystems(item))
                        {
                            //set item processed on agcom piracy shield agent
                            if (SetItemProcessedOnAgcomSystems(item))
                            {
                                //update item status
                                deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.Processed);
                                //update errordescription
                                deliveryModelInterface.SetPSAItemErrorDescription(item.Value, string.Empty);
                            }
                        }
                    }
                    //update processing date and last update time.
                    deliveryModelInterface.SetPSAProcessingEndDate(item.Value, DateTime.Now);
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
            finally
            {
                try
                {
                    deliveryModelInterface.SetPSAProcessingEndDate(item.Value, DateTime.Now);
                }
                catch (Exception)
                {
                }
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

            Result.Details.Add(new ReadModel.PiracyShieldAgentAutoProcessDetail
            {
                Value = item.Value,
                IsProcessed = isProcessed,
                ProcessingError = ProcessingErrorUtility.GetDescription(processingErrorCode, processingException),
            });
        }

        private bool SetItemProcessedOnAgcomSystems(ReadModel.PiracyShieldAgentItem item)
        {
            try
            {
                var result = piracyShieldAgentHelper.SetItemProcessed(item.Value);

                if (result?.Status != "success")
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_SETITEMONAGICOM.AddPar(item.Value, result.ErrorMessage));
                }

                return true;
            }
            catch (WorkflowOperationException ex)
            {
                itemsWithExternalError.Items.Add(item.Value);
                deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.AgcomSetStatusFailed);
                deliveryModelInterface.SetPSAItemErrorDescription(item.Value, ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                itemsWithExternalError.Items.Add(item.Value);
                deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.AgcomSetStatusFailed);
                deliveryModelInterface.SetPSAItemErrorDescription(item.Value, ex.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_SETITEMPROCESSEDONAGCOMSYSTEMSFAILURE, ex);
            }
        }

        private bool SetItemUnprocessedOnAgcomSystems(ReadModel.PiracyShieldAgentItem item, string reason, string note)
        {
            try
            {
                var result = piracyShieldAgentHelper.SetItemUnprocessed(item.Value, reason, note);

                if (result?.Status != "success")
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_SETITEMONAGICOM.AddPar(item.Value, result.ErrorMessage));
                }

                return true;
            }
            catch (WorkflowOperationException ex)
            {
                itemsWithExternalError.Items.Add(item.Value);
                deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.AgcomSetStatusFailed);
                deliveryModelInterface.SetPSAItemErrorDescription(item.Value, ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                itemsWithExternalError.Items.Add(item.Value);
                deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.AgcomSetStatusFailed);
                deliveryModelInterface.SetPSAItemErrorDescription(item.Value, ex.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_SETITEMUNPROCESSEDONAGCOMSYSTEMS, ex);
            }
        }

        private bool BlockItemOnArubaSystems(ReadModel.PiracyShieldAgentItem item)
        {
            try
            {
                if (item.Type == "ipv4" || item.Type == "ipv6")
                {
                    blackHoleHelper.BlockItem(item.Value, blackHoleTtl, blackHoleNote);
                }
                else if (item.Type == "fqdn")
                {
                    powerDnsHelper.BlockItem(item.Value, powerDnsIpINsLookup, powerDnsInhibitionType, powerDnsNote);
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_ITEMTYPENOTIMPLEMENTED);
                }

                return true;
            }
            catch (WorkflowOperationException ex)
            {
                itemsWithInternalError.Items.Add(item.Value);
                deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.ArubaBlockItemFailed);
                deliveryModelInterface.SetPSAItemErrorDescription(item.Value, ex.Message);
                throw ex;
            }
            catch (Exception ex)
            {
                itemsWithInternalError.Items.Add(item.Value);
                deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.ArubaBlockItemFailed);
                deliveryModelInterface.SetPSAItemErrorDescription(item.Value, ex.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_BLOCKITEMONARUBASYSTEMSFAILURE, ex);
            }
        }

        private bool FormalControl(ReadModel.PiracyShieldAgentItem item)
        {
            try
            {
                bool result;
                IPAddress address;
                IPAddress.TryParse(item.Value, out address);

                switch (item.Type)
                {
                    case "ipv4":
                        result = address?.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork;
                        break;

                    case "ipv6":
                        result = address?.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6;
                        break;

                    case "fqdn":
                        result = !string.IsNullOrWhiteSpace(item.Value)
                                 && item.Value.Trim().Length < 253;
                        break;

                    default:
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_COMMON_ITEMTYPENOTIMPLEMENTED);
                }

                if (!result)
                {
                    string errorMessage = "Item formalmente errato.";
                    deliveryModelInterface.SetPSAItemStatus(item.Value, PiracyShieldAgentProcessingStatuses.FormalCheckFailed);
                    deliveryModelInterface.SetPSAItemErrorDescription(item.Value, errorMessage);
                    SetItemUnprocessedOnAgcomSystems(item, "UNKNOWN", errorMessage);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_FORMALCONTROLFAILURE, ex);
            }
        }

        private void SendNotifications(List<string> items, NotificationErrorType notificationErrorType)
        {
            NTF.NotificationTypes notificationType = null;
            string itemValues = string.Join(",", items);

            switch (notificationErrorType)
            {
                case NotificationErrorType.Internal:
                    notificationType = NTF.NotificationTypes.PSA_ItemsBlockInternalError;
                    break;
                case NotificationErrorType.External:
                    notificationType = NTF.NotificationTypes.PSA_ItemsBlockAgcomError;
                    break;
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_NOTIFICATIONTYPENOTIMPLEMENTED);
            }

            var notificationData = new FiberCustomerNotification
            {
                Type = notificationType,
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

        private void SendWebexMessage(List<string> items, NotificationErrorType notificationErrorType)
        {
            string itemValues = string.Join(",", items);
            string message = string.Empty;

            switch (notificationErrorType)
            {
                case NotificationErrorType.Internal:
                    message = $"Sono stati rilevati errori interni nel blocco degli items: {itemValues}";
                    break;
                case NotificationErrorType.External:
                    message = $"Sono stati rilevati errori esterni nel blocco degli items: {itemValues}";
                    break;
                default:
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_NOTIFICATIONTYPENOTIMPLEMENTED);
            }

            webexHelper.CreateWebhookMessage(message, webhookToken);
        }

        public override void Reverse()
        {
        }

        private class ItemsToNotificate
        {
            public List<string> Items { get; set; }
            public NotificationErrorType notificationErrorType { get; set; }
        }

        private enum NotificationErrorType
        {
            Internal = 1,
            External = 2
        }
    }
}