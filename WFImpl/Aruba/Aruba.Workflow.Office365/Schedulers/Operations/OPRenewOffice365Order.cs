using Aruba.Business.DTO;
using Aruba.Business.DTO.COMM;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Office365.Schedulers
{
    public partial class OPRenewOffice365Order : OperationBase<GetOrdersToRenewResult, GetOrdersToRenewResult, NullWorkflowOperationValidator<GetOrdersToRenewResult>>
    {
        private ServiziAddebitiAutomaticiConfig _automaticServiceConfig;
        private readonly DELIVERY_ModelInterface _deliveryModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;

        public OPRenewOffice365Order(GetOrdersToRenewResult parameter)
            : base(parameter)
        {
            this._deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            this._technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            this._technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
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
            ServizioAddebitoAutomatico saa = null;

            foreach (var item in Parameter.ServiceAutoRenewItems)
            {
                try
                {
                    saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico(serviceTypeId, item.IDService);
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

                    if (!item.ExpirationDate.HasValue)
                    {
                        var error = string.Format(Messages.CheckExpirationDate, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.CheckExpirationDate, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                        SetErrorMessage(item, error);
                        SetTicketSendMailAlert(saa, item);
                        continue;
                    }

                    //var existsUnprovisionedRenewOrder = _technorailReadModelInterface.ExistsUnprovisionedRenewOrder(item.IDService, nomeTabCollegamento);
                    var unprovisionedRenewOrderList = _technorailReadModelInterface.UnprovisionedRenewOrderList(item.IDService, nomeTabCollegamento);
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

                    bool hasOrderRenew = false;
                    var existingRenewalOrderId = _technorailReadModelInterface.GetServiceRenewNotPaid(item.IDService, nomeTabCollegamento, serviceTypeId);
                    if (existingRenewalOrderId > 0)
                    {
                        hasOrderRenew = _technorailReadModelInterface.IsAutomaticRenewalOrder(existingRenewalOrderId);
                    }
                    
                    OrderResult orderResult;
                    if (hasOrderRenew)
                    {
                        orderResult = new OrderResult()
                        {
                            OrderID = existingRenewalOrderId,
                            ServiceID = item.IDService
                        };
                    }
                    else
                    {
                        orderResult = GenerateRenewOrder(item);
                    }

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

                        //Set service notes
                        PostGenerateRenewOrder(orderResult);

                        //Enqueue CBA auto payment
                        cbaService.SetQueueCbaAutopay(item);

                        //Set ticket blocked, 
                        saa.Blocked = true;
                        var successfullyBlocked = _technorailModelInterface.SetOrderIDAndBlockRenew(saa);
                        if (!successfullyBlocked)
                        {
                            var error = string.Format(Messages.SetBlocked, item.IDOrdine, item.IDCollegamento);
                            saa.Blocked = false;
                            autoRenewService.SetInfoLog(Actions.SetBlocked, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                            SetErrorMessage(item, error);
                        }

                        //Set success ticket
                        SetTicketSendMailAlert(saa, item);

                        if (renewOrderNotify)
                        {
                            //Notify user for the renew of his service
                            autoRenewService.NotifyCreatedRenewOrder(item.CompanyId, saa.ServiceType, saa.DeviceType, saa.DeviceID, saa.OrderID, item.TotalGrossAmount);
                        }
                    }
                }
                catch (CBAException cbaEr)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, cbaEr.Message);
                    autoRenewService.SetInfoLog(Actions.EnqueueAutoPay, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                    SetTicketSendMailAlert(saa, item);
                    SetErrorMessage(item, error);
                }
                catch (Exception er)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, er);
                    autoRenewService.SetInfoLog(Actions.GenericError, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                    SetErrorMessage(item, error);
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
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_AUTORENEW_FAILED, error);                
            }
            else
            {
                _technorailModelInterface.UpdateAutomaticConfig(serviziAddebitiAutomaticiConfigId, DateTime.Now);
            }
        }

        private OrderResult GenerateRenewOrder(ServiceAutoRenewItem item)
        {
            var order = new Office365OrderInternal();
            order.SendMail = false;
            order.Order = new OrderInternal();

            order.Order.CustomerCode = item.IDAnagrafica.ToString();
            order.Order.CompanyCode = UserContext.CompanyCode;
            order.Order.BrandCode = UserContext.ParentCompanyBrandCode;
            order.Order.IdToRenew = item.IDService;
            order.Order.IsRenewal = true;
            order.Order.OrderElements = new List<OrderElementInternal>(1);
            order.Order.OrderElements.Add(new OrderElementInternal()
            {
                ElementNumber = 1,
                ProductCode = item.ProductCode,
                Quantity = item.Quantity,
                Periods = item.Duration
            });

            var wfExecution = base.ExecuteWorkflow("Aruba.Workflow.Office365", "Aruba.Workflow.Office365.Order.WFSaveOrderOffice365", order, false);
            var result = wfExecution.GetResultValue<OrderResult>();

            return result;
        }

        private void PostGenerateRenewOrder(OrderResult item)
        {
            if (item.ServiceID.HasValue)
            {                
                var notesText = string.Format(Messages.ServiceNotes, item.OrderID);
                _deliveryModelInterface.InsertServiceNote(item.ServiceID.Value, notesText, UserContext.UserName);
            }
        }

        private int? GetDaysToExpireID(ServiceAutoRenewItem serviceItem, int idServiziAddebitiAutomaticiConfig)
        {
            int daysToExpire = (serviceItem.ExpirationDate.Value.Date - DateTime.UtcNow.Date).Days;
            if (daysToExpire < 0)
                return null;

            int result = 0;
            int[] config = GetDaysToExpireConfig(idServiziAddebitiAutomaticiConfig);

            for (int i = 0; i < config.Length; i++)
            {
                if (result == 0)
                {
                    result = config[i];
                    continue;
                }

                int nextIndex = i + 1;
                bool isLastTry = false;

                if (nextIndex >= config.Length)
                {
                    nextIndex = i;
                    isLastTry = true;
                }

                if (daysToExpire <= config[i] && (isLastTry || daysToExpire > config[nextIndex]))
                {
                    result = config[i];
                }
            }

            return result;
        }

        private void SetTicketSendMailAlert(ServizioAddebitoAutomatico saa, ServiceAutoRenewItem item)
        {
            try
            {
                var idServiziAddebitiAutomaticiConfig = (int)Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig;
                var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(idServiziAddebitiAutomaticiConfig);
                var serviceExpirationDate = item.ExpirationDate.Value;
                var allowedTriesNumber = serviziAddebitiAutomaticiConfig.NumberOfAttemptsToSetTicketFailed;
                var renewStatus = TicketStatus.AutoRenewFailed;

                DateTime currentDate = DateTime.Now;
                DateTime? nextDateToRenewRetry = null;

                if (serviceExpirationDate.Date >= DateTime.Now.Date)
                {
                    nextDateToRenewRetry = DateTime.Now.AddDays(1);

                    if (saa.Ticket != null && saa.Ticket.AttemptsToAutoRenew >= allowedTriesNumber)
                    {
                        nextDateToRenewRetry = null;
                    }
                }

                if (!saa.Blocked)
                {
                    renewStatus = TicketStatus.WaitingNextAutoRenewAttempt;

                    if (serviceExpirationDate >= DateTime.Now.Date)
                    {
                        if (saa.Ticket != null && saa.Ticket.AttemptsToAutoRenew >= allowedTriesNumber)
                        {
                            renewStatus = TicketStatus.AutoRenewFailed;
                        }
                    }
                }
                else
                {
                    // Success renew
                    renewStatus = TicketStatus.WaitingPaymentFromCBA;
                }

                var dayToServiceExpiredAndMailToSendID = GetDaysToExpireID(item, idServiziAddebitiAutomaticiConfig);
                var mailsToSend = serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.
                                                               DaysToServiceExpiredAndMailsToSend.First(x => x.DayToServiceExpired == dayToServiceExpiredAndMailToSendID);

                int? mailToSendPayOK = mailsToSend.MailToSendPayOK;
                int? mailToSendPayKO = mailsToSend.MailToSendPayKO;

                if (saa.Ticket == null)
                {
                    saa.Ticket = new ServizioAddebitoAutomaticoTicket()
                    {
                        AttemptsToAutoRenew = 1,
                        RenewOrderAndPayQueueMessage = string.IsNullOrWhiteSpace(saa.RenewMessage) ? null : saa.RenewMessage,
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
                    saa.Ticket.RenewOrderAndPayQueueMessage = string.IsNullOrWhiteSpace(saa.RenewMessage) ? null : saa.RenewMessage;
                    saa.Ticket.NextDateToRenewRetry = nextDateToRenewRetry;
                    saa.Ticket.EditDate = currentDate;
                    saa.Ticket.MailToSendPayOK = mailToSendPayOK;
                    saa.Ticket.MailToSendPayKO = mailToSendPayKO;
                    saa.Ticket.RenewOrderAndPayQueueStatus = GetQueueStatus(renewStatus);
                    saa.Ticket.TicketStatus = renewStatus.ToString();

                    if (saa.Ticket.TicketStatus.ToUpper().Equals("AUTORENEWSUCCESS"))
                    {
                        saa.Ticket.AttemptsToAutoRenew = 1;
                        saa.Ticket.NextDateToRenewRetry = item.ExpirationDate.Value.AddMonths(item.Duration);
                    }
                    else
                    {
                        saa.Ticket.AttemptsToAutoRenew++;
                    }
                }
                
                _technorailModelInterface.UpdateOrInsertServiziAddebitiAutomaticiTicket(saa.Ticket);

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

        protected int[] GetDaysToExpireConfig(int automaticConfigId)
        {
            var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(automaticConfigId);
            return Array.ConvertAll(serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.
                        Where(it => it.DayToServiceExpired.HasValue).
                        OrderByDescending(it => it.DayToServiceExpired.Value).ToArray(), it => it.DayToServiceExpired.Value);
        }
        
        private void SetErrorMessage(ServiceAutoRenewItem item, string message)
        {
            Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
            {
                Message = message,
                ServiceID = item.IDCollegamento
            });
        }

        private void SetInfoMessage(ServiceAutoRenewItem item, string message)
        {
            Result.RenewItemMessages.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
            {
                Message = message,
                ServiceID = item.IDCollegamento
            });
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
    }
}
