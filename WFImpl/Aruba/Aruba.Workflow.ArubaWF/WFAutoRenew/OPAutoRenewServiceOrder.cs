using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFAutoRenew
{
    public partial class OPAutoRenewServiceOrder : OPBaseAutoRenewServiceOrder<GetOrdersToRenewResult, GetOrdersToRenewResult, WFAutoRenewOrderValidator>
    {        
        public OPAutoRenewServiceOrder(GetOrdersToRenewResult parameter) 
            : base(parameter)
        { }

        public override void Run()
        {
            Result = Parameter;

            var cbaService = new Services.Payment.CbaServiceHelper();
            var autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper();
            var technorailReadModel = Get_TECHNORAIL_ReadModelInterface();
            var technorailModel = Get_TECHNORAIL_ModelInterface();
            var serviceTypeId = (int)Parameter.ServiceAutoRenewConfig.ServiceType;
            var serviziAddebitiAutomaticiConfigId = (int)Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig;
            var nomeTabCollegamento = Parameter.ServiceAutoRenewConfig.NomeTabCollegamento;
            var userInsert = UserContext.UserName;
            var clientIp = base.GetMachineIP();
            var renewOrderFunction = Parameter.ServiceAutoRenewConfig.SaveOrder;
            var postRenewOrderFunction = Parameter.ServiceAutoRenewConfig.PostOrder;
            var renewOrderNotify = Parameter.ServiceAutoRenewConfig.NotifyUserRenewOrder;
            var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(serviziAddebitiAutomaticiConfigId);
            var numberOfAttemptsToRetry = serviziAddebitiAutomaticiConfig.NumberOfAttemptsToSetTicketFailed;

            foreach (var item in Parameter.ServiceAutoRenewItems)
            {
                try
                {
                    var saa = technorailReadModel.GetServizioAddebitoAutomatico(serviceTypeId, item.IDService);
                    if (saa == null)
                    {
                        var error = string.Format(Messages.CheckAutoRenew, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.CheckAutoRenew, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                        SaveRenewError(item, error);
                        continue;
                    }

                    if (saa.Blocked)
                    {
                        var error = string.Format(Messages.BlockedService, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.BlockedService, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                        SetItemMessage(item, error);
                        continue;
                    }

                    if (!item.ExpirationDate.HasValue)
                    {
                        var error = string.Format(Messages.CheckExpirationDate, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.CheckExpirationDate, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                        SaveRenewError(item, error);
                        SetTicketSendMailAlert(saa, item);
                        continue;
                    }

                    item.DeviceID = saa.DeviceID;
                    item.DeviceType = saa.DeviceType;
                    item.ProductType = saa.ProductType;

                    try
                    {
                        cbaService.Validate(item);
                    }
                    catch (Exception ex)
                    {
                        var error = string.Format(Messages.CBAValidation, item.IDOrdine, item.IDCollegamento, ex.ToString());
                        autoRenewService.SetInfoLog(Actions.CBAValidation, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                        SaveRenewError(item, error);
                        SetTicketSendMailAlert(saa, item);
                        continue;
                    }

                    bool hasOrderRenew = false;
                    var existingRenewalOrderId = technorailReadModel.GetServiceRenewNotPaid(item.IDService, nomeTabCollegamento, serviceTypeId);
                    if (existingRenewalOrderId > 0)
                    {
                        hasOrderRenew = technorailReadModel.IsAutomaticRenewalOrder(existingRenewalOrderId);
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
                        orderResult = renewOrderFunction(item);
                    }

                    if (orderResult == null)
                    {
                        var error = string.Format(Messages.AutoRenewCreation, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.AutoRenewCreation, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                        SaveRenewError(item, error);
                        SetTicketSendMailAlert(saa, item);
                    }
                    else
                    {
                        item.IDOrdine = orderResult.OrderID;
                        item.OrderIdToPay = orderResult.OrderID;
                        orderResult.TotalAmount = CalculateOrderTotalPrice(item.IDOrdine);
                        if (!orderResult.TotalAmount.HasValue)
                        {
                            var error = string.Format(Messages.CalculateTotalAmount, item.IDOrdine, item.IDCollegamento, "Totale ordine non calcolato");
                            autoRenewService.SetInfoLog(Actions.CalculateTotalAmount, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                            SaveRenewError(item, error);
                            continue;
                        }

                        item.TotalGrossAmount = orderResult.TotalAmount.Value;
                        saa.OrderID = orderResult.OrderID.ToString();
                        item.Messages.Add(string.Format(Messages.AutoRenewSuccess, item.IDOrdine, item.TotalGrossAmount, saa));

                        technorailModel.SaveAutomaticRenewalOrderId(item.IDOrdine, saa.IDServizioAddebitoAutomatico);

                        if (postRenewOrderFunction != null)
                        {
                            postRenewOrderFunction.Invoke(orderResult);
                        }

                        var cbaResult = cbaService.SetQueueCbaAutopay(item);
                        if (cbaResult.Error != null)
                        {
                            var error = string.Format(Messages.EnqueueAutoPay, item.IDOrdine, item.IDCollegamento, cbaResult.Error.Message);
                            saa.RenewMessage = error;

                            Parameter.RenewItemErrors.Add(cbaResult.Error);
                            autoRenewService.SetInfoLog(Actions.EnqueueAutoPay, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                            SetTicketSendMailAlert(saa, item);
                            SaveRenewError(item, error);
                        }
                        else
                        {
                            saa.Blocked = true;
                            var successfullyBlocked = technorailModel.SetOrderIDAndBlockRenew(saa);
                            if (!successfullyBlocked)
                            {
                                var error = string.Format(Messages.SetBlocked, item.IDOrdine, item.IDCollegamento);
                                saa.Blocked = false;
                                item.Messages.Add(error);

                                autoRenewService.SetInfoLog(Actions.SetBlocked, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                                SaveRenewError(item, error);
                            }

                            //send success ticket
                            SetTicketSendMailAlert(saa, item);

                            if (renewOrderNotify)
                            {
                                autoRenewService.NotifyCreatedRenewOrder(UserContext.CompanyID, saa.ServiceType, saa.DeviceType, saa.DeviceID, saa.OrderID, item.TotalGrossAmount);
                            }
                        }
                    }
                }
                catch (Exception er)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, er);
                    autoRenewService.SetInfoLog(Actions.GenericError, clientIp, UserContext.CompanyID, item.DeviceID, item.DeviceType, error, userInsert);
                    SaveRenewError(item, error);
                }
            }

            if (!Result.RenewItemErrors.Any())
            {
                technorailModel.UpdateAutomaticConfig((int)Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig, DateTime.Now);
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

        private void SetTicketSendMailAlert(Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico saa, ServiceAutoRenewItem item)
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
                    saa.Ticket = new Business.DTO.TECHNORAIL.ServizioAddebitoAutomaticoTicket()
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

                var technorailModelInterface = Get_TECHNORAIL_ModelInterface();
                technorailModelInterface.UpdateOrInsertServiziAddebitiAutomaticiTicket(saa.Ticket);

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

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
