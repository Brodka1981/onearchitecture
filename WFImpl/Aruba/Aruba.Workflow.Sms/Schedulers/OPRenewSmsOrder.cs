using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AddebitiService;
using Aruba.Workflow.Services.Payment;
using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.Business.DTO.Enums;
using ServiziAddebitiAutomaticiConfig = Aruba.Business.DTO.COMM.ServiziAddebitiAutomaticiConfig;

namespace Aruba.Workflow.Sms
{
    public class OPRenewSmsOrder : OperationBase<GetSmsServicesToRenew, GetSmsServicesToRenew, NullWorkflowOperationValidator<GetSmsServicesToRenew>>
    {
        private ServiziAddebitiAutomaticiConfig _automaticServiceConfig;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly COMM_ReadModelInterface _commReadModelInterface;
        private readonly CUST_ReadModelInterface _custReadModelInterface;

        public OPRenewSmsOrder(GetSmsServicesToRenew parameter)
            : base(parameter)
        {
            this._technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            this._commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _custReadModelInterface = new CUST_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = Parameter;

            var cbaService = new CbaServiceHelper();
            var autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper();
            var serviceTypeId = (int)Parameter.ServiceAutoRenewConfig.ServiceType;
            var serviziAddebitiAutomaticiConfigId = (int)Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig;
            var nomeTabCollegamento = Parameter.ServiceAutoRenewConfig.NomeTabCollegamento;
            var userInsert = UserContext.UserName;
            var clientIp = GetMachineIP();
            var renewOrderNotify = Parameter.ServiceAutoRenewConfig.NotifyUserRenewOrder;
            var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(serviziAddebitiAutomaticiConfigId);
            var numberOfAttemptsToRetry = serviziAddebitiAutomaticiConfig.NumberOfAttemptsToSetTicketFailed;
            Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico saa = null;

            foreach (var item in Parameter.SmsServicesToRenew)
            {
                try
                {
                    saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico(serviceTypeId, item.ServiceID);
                    if (saa == null)
                    {
                        continue;
                    }

                    item.DeviceID = saa.DeviceID;
                    item.DeviceType = saa.DeviceType;
                    item.ProductType = saa.ProductType;

                    if (saa.Blocked)
                    {
                        var error = string.Format(Messages.BlockedService, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.BlockedService, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                        SetErrorMessage(item, error);
                        continue;
                    }

                    //var existsUnprovisionedRenewOrder = _technorailReadModelInterface.ExistsUnprovisionedRenewOrder(item.ServiceID, nomeTabCollegamento);
                    var unprovisionedRenewOrderList = _technorailReadModelInterface.UnprovisionedRenewOrderList(item.ServiceID, nomeTabCollegamento);
                    if (unprovisionedRenewOrderList.Count > 0)
                    {
                        var message = string.Format(Messages.ExistUnprovisionedOrder, string.Join(",", unprovisionedRenewOrderList), item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.ExistUnprovisionedOrder, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, message, userInsert);
                        SetInfoMessage(item, message);
                        continue;
                    }

                    try
                    {
                        cbaService.Validate(item);
                    }
                    catch (CBAException ex)
                    {
                        var error = string.Format(Messages.CBAValidation, item.IDOrdine, item.IDCollegamento, ex);
                        autoRenewService.SetInfoLog(Actions.CBAValidation, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                        SetErrorMessage(item, error);
                        SetTicketSendMailAlert(saa, item);
                        continue;
                    }

                    var existingRenewalOrderId = _technorailReadModelInterface.GetServiceRenewNotPaid(item.ServiceID, nomeTabCollegamento, serviceTypeId);
                    if (existingRenewalOrderId > 0 && _technorailReadModelInterface.IsAutomaticRenewalOrder(existingRenewalOrderId))
                    {
                        var error = string.Format(Messages.ExistingNotPaidOrder, existingRenewalOrderId, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.ExistingNotPaidOrder, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                        SetErrorMessage(item, error);
                        continue;
                    }

                    var orderResult = GenerateRenewOrder(item);
                    if (orderResult == null)
                    {
                        var error = string.Format(Messages.AutoRenewCreation, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.AutoRenewCreation, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                        SetErrorMessage(item, error);
                        SetTicketSendMailAlert(saa, item);
                    }
                    else
                    {
                        item.IDOrdine = orderResult.OrderID;
                        var items = _technorailReadModelInterface.GetItemsIdByOrderId(item.IDOrdine);

                        //Reset TotalAmount
                        orderResult.TotalAmount = 0;
                        foreach (var itemId in items)
                        {
                            if (itemId.HasValue)
                                orderResult.TotalAmount += ServiceHelper.CalculateOrderTotalPrice(item.IDOrdine, itemId.Value);
                        }

                        if (!orderResult.TotalAmount.HasValue)
                        {
                            var error = string.Format(Messages.CalculateTotalAmount, item.IDOrdine, item.IDCollegamento, "Totale ordine non calcolato");
                            autoRenewService.SetInfoLog(Actions.CalculateTotalAmount, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                            SetErrorMessage(item, error);
                            continue;
                        }

                        item.TotalGrossAmount = orderResult.TotalAmount.Value;
                        saa.OrderID = orderResult.OrderID.ToString();
                        var message = string.Format(Messages.AutoRenewSuccess, item.IDOrdine, item.TotalGrossAmount, saa);
                        SetInfoMessage(item, message);

                        //Insert order on ServiziAddebitiAutomaticiOrdini
                        _technorailModelInterface.SaveAutomaticRenewalOrderId(item.IDOrdine, saa.IDServizioAddebitoAutomatico);

                        //Enqueue CBA auto payment
                        cbaService.SetQueueCbaAutopay(item);

                        //Set ticket blocked, 
                        saa.Blocked = true;
                        var successfullyBlocked = _technorailModelInterface.SetOrderIDAndBlockRenew(saa);
                        if (!successfullyBlocked)
                        {
                            var error = string.Format(Messages.SetBlocked, item.IDOrdine, item.IDCollegamento);
                            saa.Blocked = false;
                            saa.RenewMessage = error;
                            autoRenewService.SetInfoLog(Actions.SetBlocked, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                            SetErrorMessage(item, error);
                        }

                        //Set success ticket
                        saa.RenewMessage = string.Format("creato l'ordine di rinnovo  per il profilo {0}, login {1}", item.UsernameMobyt, item.Login);
                        SetTicketSendMailAlert(saa, item);

                        this.Parameter.RenewItemMessages.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
                        {
                            ServiceID = item.ServiceID,
                            Message = string.Format("Successfully renewed, orderID:{0}", item.IDOrdine)
                        });

                        if (renewOrderNotify)
                        {
                            //Notify user for the renew of his service
                            SendOrderSavedRechargeNotification(orderResult.OrderID, orderResult.SmsQuantity, item.TotalGrossAmount, item.UsernameMobyt, item.IDAnagrafica);
                        }
                    }
                }
                catch (CBAException cbaEr)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, cbaEr.Message);
                    autoRenewService.SetInfoLog(Actions.EnqueueAutoPay, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                    SetTicketSendMailAlert(saa, item);
                    SetErrorMessage(item, error);
                    this.Parameter.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
                    {
                        ServiceID = item.ServiceID,
                        Message = error
                    });
                }
                catch (Exception er)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, er);
                    autoRenewService.SetInfoLog(Actions.GenericError, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                    SetErrorMessage(item, error);
                    this.Parameter.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
                    {
                        ServiceID = item.ServiceID,
                        Message = error
                    });
                }
            }

            if (cbaService != null)
            {
                try
                {
                    cbaService.Dispose();
                }
                catch
                { }
            }

            if (Result.RenewItemErrors.Any())
            {
                var error = string.Join(Environment.NewLine, Result.RenewItemErrors.Select(i => string.Format("ServiceID:{0}, Message:{1}", i.ServiceID, i.Message)));
                throw new WorkflowOperationException(MessageCodesSms.ERR_SMS_AUTORENEW_FAILED, error);
            }
            else
            {
                _technorailModelInterface.UpdateAutomaticConfig(serviziAddebitiAutomaticiConfigId, DateTime.Now);
            }
        }

        private SmsOrderResult GenerateRenewOrder(SmsAutoRenewService item)
        {
            var productCode = this._commReadModelInterface.GetProductCodeByIdVarianteArticolo(item.AutoRenewIDVarianteArticolo.Value);
            var order = new SmsOrder()
            {
                BrandCode = "Aruba",
                Login = item.Login,
                SmsProfileId = item.IDSmsMobyt,
                ProductCode = productCode,
                CustomerId = item.IDAnagrafica                
            };

            order.CompanyCode = this.CompanyCode;

            var wfExecution = base.ExecuteWorkflow("Aruba.Workflow.Sms", "Aruba.Workflow.Sms.WFSaveOrderSms", order, false);
            var result = wfExecution.GetResultValue<SmsOrderResult>();

            return result;
        }

        private void SetTicketSendMailAlert(Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico saa, SmsAutoRenewService item)
        {
            try
            {
                var idServiziAddebitiAutomaticiConfig = (int)Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig;
                var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(idServiziAddebitiAutomaticiConfig);
                var allowedTriesNumber = serviziAddebitiAutomaticiConfig.NumberOfAttemptsToSetTicketFailed;
                var renewStatus = TicketStatus.AutoRenewFailed;

                DateTime currentDate = DateTime.Now;
                DateTime? nextDateToRenewRetry = DateTime.Now.AddDays(1);

                if (!saa.Blocked)
                {
                    renewStatus = TicketStatus.WaitingNextAutoRenewAttempt;
                    if (saa.Ticket != null && saa.Ticket.AttemptsToAutoRenew >= allowedTriesNumber)
                    {
                        renewStatus = TicketStatus.AutoRenewFailed;
                    }
                }
                else
                {
                    // Success renew
                    renewStatus = TicketStatus.WaitingPaymentFromCBA;
                }

                var mailsToSend = serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.First();
                int? mailToSendPayOK = mailsToSend.MailToSendPayOK;
                int? mailToSendPayKO = mailsToSend.MailToSendPayKO;

                if (saa.Ticket == null)
                {
                    saa.Ticket = new Business.DTO.TECHNORAIL.ServizioAddebitoAutomaticoTicket()
                    {
                        AttemptsToAutoRenew = 1,
                        RenewOrderAndPayQueueMessage = saa.RenewMessage,
                        NextDateToRenewRetry = nextDateToRenewRetry,
                        CreationDate = currentDate,
                        EditDate = currentDate,
                        IDServizioAddebitoAutomatico = saa.IDServizioAddebitoAutomatico,
                        IDServizioAddebitoAutomaticoTicket = 0,
                        MailToSendPayOK = mailToSendPayOK,
                        MailToSendPayKO = mailToSendPayKO,
                        RenewOrderAndPayQueueStatus = GetQueueStatus(renewStatus),
                        TicketStatus = renewStatus.ToString()
                    };
                }
                else
                {
                    saa.Ticket.RenewOrderAndPayQueueMessage = saa.RenewMessage;
                    saa.Ticket.NextDateToRenewRetry = nextDateToRenewRetry;
                    saa.Ticket.EditDate = currentDate;
                    saa.Ticket.MailToSendPayOK = mailToSendPayOK;
                    saa.Ticket.MailToSendPayKO = mailToSendPayKO;
                    saa.Ticket.RenewOrderAndPayQueueStatus = GetQueueStatus(renewStatus);
                    saa.Ticket.TicketStatus = renewStatus.ToString();

                    if (saa.Ticket.TicketStatus.ToUpper().Equals("AUTORENEWSUCCESS"))
                    {
                        saa.Ticket.AttemptsToAutoRenew = 1;
                        saa.Ticket.NextDateToRenewRetry = null;
                    }
                    else
                    {
                        saa.Ticket.AttemptsToAutoRenew++;
                    }
                }

                try
                {
                    _technorailModelInterface.SetServiziAddebitiAutomaticiTicket(saa.Ticket);
                }
                catch (Exception e)
                {
                    var message = "SetServiziAddebitiAutomaticiTicket error:" + e;
                    SetInfoMessage(item, message);
                }

                if (renewStatus == TicketStatus.AutoRenewFailed || renewStatus == TicketStatus.AutoRenewOrderFailed)
                {
                    using (var autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper())
                    {
                        autoRenewService.NotifyToArubaFailedCreateRenewOrder(saa.ServiceType, saa.ServiceID, saa.RenewMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_AUTORENEW_SET_TICKET_FAILED, ex);
            }
        }

        private static string GetQueueStatus(TicketStatus status)
        {
            string result = string.Empty;
            switch (status)
            {
                case TicketStatus.AutoRenewFailed:
                case TicketStatus.AutoRenewOrderFailed:
                    result = "Failed";
                    break;
                case TicketStatus.AutoRenewSkipped:
                    result = "Skipped";
                    break;
                case TicketStatus.WaitingPaymentFromCBA:
                    result = "Success";
                    break;
                case TicketStatus.WaitingNextAutoRenewAttempt:
                    result = "Waiting";
                    break;
                case TicketStatus.ServiceTransfered:
                    result = "Skipped";
                    break;
                default:
                    throw new Exception(string.Format("TicketStatus not recognized ({0})", status));
            }
            return result;
        }

        protected ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig(int automaticConfigId)
        {
            if (_automaticServiceConfig == null)
            {
                _automaticServiceConfig = _technorailReadModelInterface.GetAutomaticConfig(automaticConfigId);
            }

            return _automaticServiceConfig;
        }

        private void SetErrorMessage(SmsAutoRenewService item, string message)
        {
            Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
            {
                Message = message,
                ServiceID = item.IDCollegamento
            });
        }

        private void SetInfoMessage(SmsAutoRenewService item, string message)
        {
            Result.RenewItemMessages.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
            {
                Message = message,
                ServiceID = item.IDCollegamento
            });
        }

        private void SendOrderSavedRechargeNotification(int idOrder, int smsQuantity, decimal totalAmount, string usernameMobyt, int idAnagrafica)
        {
            var eventParameters = new List<PostNotificationEventParameter>
            {
                new PostNotificationEventParameter { Name = "IDORDINE", Value = idOrder.ToString() },
                new PostNotificationEventParameter { Name = "TIPOPACCHETTO", Value = smsQuantity.ToString() },
                new PostNotificationEventParameter { Name = "IMPORTOTOTALECONIVA", Value = totalAmount.ToString("N") },
                new PostNotificationEventParameter { Name = "DATAORDINE", Value = DateTime.Now.ToString("dd/MM/yyyy") },
                new PostNotificationEventParameter { Name = "USERNAMEMOBYT", Value = usernameMobyt }
            };

            var anagrafica = _custReadModelInterface.GetAnagraficaByIDAnagrafica(idAnagrafica);

            var notificationEvent = new PostNotificationEvent
            {
                BrandCode = "Aruba",
                CompanyCode = "ARUBA",
                NotificationTypeID = (int)NotificationType.SMS_Order_Saved_Recharge_Client,
                Username = UserContext.UserName,
                LanguageID = 1,
                NotificationEventParameters = eventParameters,
                DeliveryData = new List<PostDeliveryData>
                {
                    new PostDeliveryData
                    {
                        ChannelID = 1,
                        Recipient = anagrafica.Email,
                        ID = Guid.NewGuid()
                    }
                }
            };

            //execute workflow async to send email notification
            ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
        }

        private static string GetMachineIP()
        {
            var dnsHostName = System.Net.Dns.GetHostName();
            var ipList = System.Net.Dns.GetHostEntry(dnsHostName).AddressList;
            foreach (var ip in ipList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return string.Empty;
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        protected class Actions
        {
            public static string BlockedService = "Servizio Blocked";
            public static string ExistUnprovisionedOrder = "Check ordine pagato";
            public static string CBAValidation = "Validazione CBA";
            public static string AutoRenewCreation = "Creazione ordine rinnovo";
            public static string ExistingNotPaidOrder = "Check presenza ordine non pagato";
            public static string CalculateTotalAmount = "Calcolo totale ordine";
            public static string EnqueueAutoPay = "Accodamento pagamento";
            public static string SetBlocked = "Impostazione Blocked";
            public static string GenericError = "Errore Generico";
        }

        protected class Messages
        {
            public static string BlockedService = "Il servizio è in stato Blocked [IdOrdine:{0}, IdServizio:{1}]";
            public static string ExistUnprovisionedOrder = "Ordine di rinnovo già pagato presente [IdOrdine:{0}, IdServizio:{1}]";
            public static string CBAValidation = "Fallita la validazione CBA [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string AutoRenewCreation = "Impossibile creare l'ordine di rinnovo [IdOrdine:{0}, IdServizio:{1}]";
            public static string ExistingNotPaidOrder = "Impossibile creare l'ordine di rinnovo poichè è già presente l'ordine {0} non pagato [IdOrdine:{1}, IdServizio:{2}]";
            public static string CalculateTotalAmount = "Impossibile calcolare il costo totale dell'ordine [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string EnqueueAutoPay = "Errore accodamento pagamento [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string SetBlocked = "Errore durante il blocco del servizio [IdOrdine:{0}, IdServizio:{1}]";
            public static string GenericError = "Errore generico durante il rinnovo del servizio [IdOrdine:{0}, IdServizio:{1}, Errore:{2}]";
            public static string AutoRenewSuccess = "Rinnovo di Sms eseguito [IdOrdine:{0}, Totale:f{1}, Automatic payment:{2}]";
            public static string ServiceNotes = "Creato ordine automatico di rinnovo {0}";
        }
    }
}
