using Aruba.Business.DTO;
using Aruba.Business.DTO.COMM;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public partial class OPRenewSubConservationOrder : OperationBase<GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>, GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>, NullWorkflowOperationValidator<GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico>>>
    {
        private Aruba.Business.DTO.COMM.ServiziAddebitiAutomaticiConfig _automaticServiceConfig;
        private readonly DELIVERY_ModelInterface _deliveryModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly CUST_ReadModelInterface _custReadModelInterface;

        public OPRenewSubConservationOrder(GetSubConservationOrdersToRenewResult<ServizioAddebitoAutomatico> parameter) : base(parameter)
        {
            _deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            _technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            _technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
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

            foreach (var item in Parameter.ServiceAutoRenewItems.Where(x => x.AutomaticServiceCharge != null).ToList())
            {
                try
                {
                    item.DeviceID = item.AutomaticServiceCharge.DeviceID;
                    item.DeviceType = item.AutomaticServiceCharge.DeviceType;
                    item.ProductType = item.AutomaticServiceCharge.ProductType;

                    if (item.AutomaticServiceCharge.Blocked)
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
                        SetTicketSendMailAlert(item);
                        continue;
                    }

                    if (item.ExistsUnprovisionedRenewOrder)
                    {
                        var message = string.Format(Messages.ExistUnprovisionedOrder, item.IDOrdine, item.IDCollegamento);
                        autoRenewService.SetInfoLog(Actions.ExistUnprovisionedOrder, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, message, userInsert);
                        SetInfoMessage(item, message);
                        continue;
                    }

                    if (item.DaysToServiceExpiration == GetReminderDays())
                    {
                        //Send reminder mail
                        try
                        {
                            SendRemainderMail(item, serviceTypeId);
                        }
                        catch (Exception ex)
                        {
                            var message = String.Format(Messages.MailAutoRenewNoticeError, item.IDCollegamento, ex);
                            SetInfoMessage(item, message);
                        }

                        //********************************************************************
                        //********************************************************************
                        //********************************************************************
                        //** IMPORTANTE il "continue" per evitare l'addebito 15 gg prima,
                        //** questo step serve solo per intercettare le scadenze a 15gg 
                        //** ed effettuare l'invio dell'avviso di addebito futuro via mail 
                        //********************************************************************
                        //********************************************************************
                        continue;
                        //********************************************************************
                        //********************************************************************
                        //********************************************************************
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
                        SetTicketSendMailAlert(item);
                        continue;
                    }

                    ESecurityOrderResult orderResult;
                    if (item.HasOrderRenew)
                    {
                        orderResult = new ESecurityOrderResult()
                        {
                            OrderID = item.ExistingRenewalOrderId.ToString()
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
                        SetTicketSendMailAlert(item);
                    }
                    else
                    {
                        item.IDOrdine = Int32.Parse(orderResult.OrderID);
                        var items = _technorailReadModelInterface.GetItemsIdByOrderId(item.IDOrdine);

                        //Reset TotalAmount
                        decimal totalAmount = 0;
                        foreach (var itemId in items)
                        {
                            if (itemId.HasValue)
                                totalAmount += ServiceHelper.CalculateOrderTotalPrice(item.IDOrdine, itemId.Value);
                        }

                        item.TotalGrossAmount = totalAmount;
                        item.AutomaticServiceCharge.OrderID = orderResult.OrderID;
                        var message = string.Format(Messages.AutoRenewSuccess, item.IDOrdine, item.TotalGrossAmount, item.AutomaticServiceCharge);
                        SetInfoMessage(item, message);

                        //Insert order on ServiziAddebitiAutomaticiOrdini
                        _technorailModelInterface.SaveAutomaticRenewalOrderId(item.IDOrdine, item.AutomaticServiceCharge.IDServizioAddebitoAutomatico);

                        //Set service notes
                        PostGenerateRenewOrder(orderResult, item.IDService);

                        //Enqueue CBA auto payment
                        cbaService.SetQueueCbaAutopay(item);

                        //Set ticket blocked, 
                        item.AutomaticServiceCharge.Blocked = true;

                        var successfullyBlocked = _technorailModelInterface.SetOrderIDAndBlockRenew(item.AutomaticServiceCharge);
                        if (!successfullyBlocked)
                        {
                            var error = string.Format(Messages.SetBlocked, item.IDOrdine, item.IDCollegamento);
                            item.AutomaticServiceCharge.Blocked = false;
                            autoRenewService.SetInfoLog(Actions.SetBlocked, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                            SetErrorMessage(item, error);
                        }

                        SetTicketSendMailAlert(item); //Set success ticket

                        if (renewOrderNotify)
                            autoRenewService.NotifyCreatedRenewOrder(item.CompanyId, item.AutomaticServiceCharge.ServiceType, item.AutomaticServiceCharge.DeviceType, item.AutomaticServiceCharge.DeviceID, item.AutomaticServiceCharge.OrderID, item.TotalGrossAmount);
                    }
                }
                catch (CBAException cbaEr)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, cbaEr.Message);
                    autoRenewService.SetInfoLog(Actions.EnqueueAutoPay, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, userInsert);
                    SetTicketSendMailAlert(item);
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
                try { cbaService.Dispose(); }
                catch { }
            }

            if (Result.RenewItemErrors.Any())
            {
                var error = string.Join(Environment.NewLine, Result.RenewItemErrors.Select(i => string.Format("ServiceID:{0}, Message:{1}", i.ServiceID, i.Message)));
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_AUTORENEW_FAILED, error);
            }
            else
            {
                _technorailModelInterface.UpdateAutomaticConfig(serviziAddebitiAutomaticiConfigId, DateTime.Now);
            }
        }

        private ESecurityOrderResult GenerateRenewOrder(SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            var order = GetESecurityOrder(item);
            var wfExecution = base.ExecuteWorkflow("Aruba.Workflow.ESecurity", "Aruba.Workflow.ESecurity.WFSaveOrderESecurity", order, false);
            var result = wfExecution.GetResultValue<ESecurityOrderResult>();
            return result;
        }

        private ESecurityOrder GetESecurityOrder(SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            var rootProductCategoryCode = System.Configuration.ConfigurationManager.AppSettings["SubConservation.RootProductCategoryCode"];
            var storageGbProductCode = System.Configuration.ConfigurationManager.AppSettings["SubConservation.StorageGbProductCode"];
            var storageGbNvProductCode = System.Configuration.ConfigurationManager.AppSettings["SubConservation.StorageGbNvProductCode"];
            var subConservationCategoryCode = System.Configuration.ConfigurationManager.AppSettings["SubConservation.CategoryCode"];

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);

            var eSecurityOrder = new ESecurityOrder();

            //Check and Get and Anagraphic Info     
            var anagraphicData = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(item.IDAnagrafica);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_CUSTOMERID_NOT_FOUND.AddPar(item.IDAnagrafica));

            eSecurityOrder.AnagraphicData = anagraphicData;

            eSecurityOrder.SubConservationOrder = new SubConservationOrder()
            {
                IsAutoRenew = true,
                ServiceId = item.IDService,
                OrderItems = new List<ESecurityOrderItem>(),
                RootProductCode = rootProductCategoryCode,
                Duration = item.Duration,
                PricingType = PricingType.Renew
            };

            var catalog = readModelInterface.GetCatalog(null, "Aruba", subConservationCategoryCode, false, null, ServiceHelper.SubConservationDefaultPriceListCode);
            var baseConfiguration = catalog.BaseConfigurations.First();
            var baseConfigProduct = baseConfiguration.Products.SingleOrDefault(p => p.ProductCode.Equals(storageGbNvProductCode));
            int baseConfigQuantity = baseConfigProduct != null ? baseConfigProduct.Quantity : 0;

            var subConservationService = deliveryReadModelInterface.GetSubConservationServicesForCustomer(item.IDAnagrafica).OrderByDescending(s => s.ServiceID).FirstOrDefault();
            int renewGbPart = subConservationService.NGBStorage - baseConfigQuantity;

            if (renewGbPart > 0)
            {
                eSecurityOrder.SubConservationOrder.OrderItems.Add(new ESecurityOrderItem()
                {
                    IsRoot = false,
                    ProductCode = storageGbProductCode,
                    Quantity = renewGbPart,
                    Duration = item.Duration,
                    PricingType = PricingType.Renew
                });
            }

            return eSecurityOrder;
        }

        private void PostGenerateRenewOrder(ESecurityOrderResult item, int serviceId)
        {
            if (serviceId > 0)
            {
                var notesText = string.Format(Messages.ServiceNotes, item.OrderID);
                _deliveryModelInterface.InsertServiceNote(serviceId, notesText, UserContext.UserName);
            }
        }

        private int? GetDaysToExpireID(SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> item, int idServiziAddebitiAutomaticiConfig)
        {
            int daysToExpire = (item.ExpirationDate.Value.Date - DateTime.UtcNow.Date).Days;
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
                    result = config[i];
            }

            return result;
        }

        private void SetTicketSendMailAlert(SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            try
            {
                var idServiziAddebitiAutomaticiConfig = (int)Parameter.ServiceAutoRenewConfig.ServiziAddebitiAutomaticiConfig;
                var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(idServiziAddebitiAutomaticiConfig);
                var serviceExpirationDate = item.ExpirationDate.Value;
                var allowedTriesNumber = serviziAddebitiAutomaticiConfig.NumberOfAttemptsToSetTicketFailed;
                var renewStatus = TicketStatus.AutoRenewFailed;
                var saa = item.AutomaticServiceCharge;

                DateTime currentDate = DateTime.Now;
                DateTime? nextDateToRenewRetry = null;

                if (serviceExpirationDate.Date >= DateTime.Now.Date)
                {
                    nextDateToRenewRetry = DateTime.Now.AddDays(1);

                    if (saa.Ticket != null && saa.Ticket.AttemptsToAutoRenew >= allowedTriesNumber)
                        nextDateToRenewRetry = null;
                }

                if (!saa.Blocked)
                {
                    renewStatus = TicketStatus.WaitingNextAutoRenewAttempt;

                    if (serviceExpirationDate >= DateTime.Now.Date)
                    {
                        if (saa.Ticket != null && saa.Ticket.AttemptsToAutoRenew >= allowedTriesNumber)
                            renewStatus = TicketStatus.AutoRenewFailed;
                    }
                }
                else // Success renew
                    renewStatus = TicketStatus.WaitingPaymentFromCBA;

                var dayToServiceExpiredAndMailToSendID = GetDaysToExpireID(item, idServiziAddebitiAutomaticiConfig);
                var mailsToSend = serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.First(x => x.DayToServiceExpired == dayToServiceExpiredAndMailToSendID);

                int? mailToSendPayOK = mailsToSend.MailToSendPayOK;
                int? mailToSendPayKO = mailsToSend.MailToSendPayKO;

                if (saa.Ticket == null)
                {
                    saa.Ticket = new ServizioAddebitoAutomaticoTicket()
                    {
                        AttemptsToAutoRenew = 1,
                        RenewOrderAndPayQueueMessage = string.IsNullOrWhiteSpace(saa.RenewMessage) ? string.Empty : saa.RenewMessage,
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
                    saa.Ticket.RenewOrderAndPayQueueMessage = string.IsNullOrWhiteSpace(saa.RenewMessage) ? string.Empty : saa.RenewMessage;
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
                        saa.Ticket.AttemptsToAutoRenew++;
                }

                var insertOrUpdateResult = _technorailModelInterface.UpdateOrInsertServiziAddebitiAutomaticiTicket(saa.Ticket);
                if (!insertOrUpdateResult)
                {
                    throw new Exception($"{nameof(SetTicketSendMailAlert)}: UpdateOrInsertServiziAddebitiAutomaticiTicket returned false. Ticket: {saa.Ticket.ToString()}");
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

        private void SendRemainderMail(SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> autoRenew, int serviceTypeId)
        {
            var templateNote = ConfigurationManager.AppSettings["RinnovoAutomatico.NotaComunicazione"];

            using (var addebitiService = new Services.AutoRenew.AutoRenewServiceHelper())
            {
                var saa = _technorailReadModelInterface.GetServizioAddebitoAutomatico(serviceTypeId, autoRenew.IDService);
                var note = string.Format(templateNote, GetReminderDays(), saa.ServiceID, autoRenew.ExpirationDate.Value.Year);
                var comunicationSent = _technorailReadModelInterface.ExistsSentCommunicationByNote(note);
                // la data deve essere quella del rinnovo e non della scadenza, il rinnovo viene fatto 7 giorni prima
                if (!comunicationSent)
                    addebitiService.NotifyServiceAutoRenewDate(saa.Company, saa.ServiceType, saa.ServiceID, saa.DeviceType, saa.DeviceID, autoRenew.ExpirationDate.Value.AddDays(-7), ServiceReferences.AddebitiService.EmailType.Days_15, note);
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

        protected Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig(int automaticConfigId)
        {
            if (_automaticServiceConfig == null)
                _automaticServiceConfig = _technorailReadModelInterface.GetAutomaticConfig(automaticConfigId);

            return _automaticServiceConfig;
        }

        protected int[] GetDaysToExpireConfig(int automaticConfigId)
        {
            var serviziAddebitiAutomaticiConfig = GetServiziAddebitiAutomaticiConfig(automaticConfigId);
            return Array.ConvertAll(serviziAddebitiAutomaticiConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.
                        Where(it => it.DayToServiceExpired.HasValue).
                        OrderByDescending(it => it.DayToServiceExpired.Value).ToArray(), it => it.DayToServiceExpired.Value);
        }

        public static int GetReminderDays()
        {
            return 15;
        }

        private void SetErrorMessage(SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> item, string message)
        {
            Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
            {
                Message = message,
                ServiceID = item.IDCollegamento
            });
        }

        private void SetInfoMessage(SubConservationServiceAutoRenewItem<ServizioAddebitoAutomatico> item, string message)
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
                    return ip.ToString();
            }
            return string.Empty;
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public override void Reverse()
        { }
    }
}