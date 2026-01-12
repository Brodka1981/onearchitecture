using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Esecurity;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.PEC_FWServiceReference;
using Aruba.ServiceReferences.TechnorailSec;
using Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities;
using Aruba.Workflow.ESecurity.SubConservation;
using Aruba.Workflow.Services.Payment;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Runtime.ConstrainedExecution;
using System.Web.UI.WebControls.WebParts;

namespace Aruba.Workflow.ESecurity.Spid
{
    public partial class OPAutoRenewSpidOrder : OperationBase<SpidOrderToRenewResult<ServizioAddebitoAutomatico>,
                                                              SpidOrderToRenewResult<ServizioAddebitoAutomatico>,
                                                              NullWorkflowOperationValidator<SpidOrderToRenewResult<ServizioAddebitoAutomatico>>
                                                              >
    {
        private Business.DTO.COMM.ServiziAddebitiAutomaticiConfig _automaticServiceConfig;
        private CbaServiceHelper _cbaService;

        private readonly string _pkOtpMobile;
        private readonly ISpidBusinessLayer _bl;
        private readonly Services.AutoRenew.AutoRenewServiceHelper _autoRenewService;
        private readonly DELIVERY_ModelInterface _deliveryModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technorailModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technorailReadModelInterface;
        private readonly CUST_ReadModelInterface _custReadModelInterface;
        private readonly COMM_ReadModelInterface _commReadModelInterface;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private readonly TECHNO_PEC_ReadModelInterface _technoPECRMI;
        private readonly ISpidProvisioningProvider _spidProvider;

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public OPAutoRenewSpidOrder(
            ISpidBusinessLayer bl,
            ISpidProvisioningProvider spidProvider,
            string pkOtpMobile,
            SpidOrderToRenewResult<ServizioAddebitoAutomatico> parameter
            ) : base(parameter)
        {
            _deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            _technorailModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            _technorailReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            _custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            _technoPECRMI = new TECHNO_PEC_ReadModelInterface(UserContext);
            _bl = bl;
            _pkOtpMobile = pkOtpMobile;
            _autoRenewService = new Services.AutoRenew.AutoRenewServiceHelper();
            _cbaService = new CbaServiceHelper();
            _spidProvider = spidProvider;
        }

        public override void Reverse() { }

        public override void Run()
        {
            Result = Parameter; 
           
            var clientIp = GetMachineIP();


            //Main loop - the list is filtered by automaticServiceCheck flag, OTP mobile article and order by OTPTypeCode (otp sono in cime e null sono in fondo
            foreach (var item in Parameter.ServiceAutoRenewItems.Where(x => x.AutomaticServiceCharge != null).OrderByDescending(y => y.OTPTypeCode).ToList())
            {
                
                // imposto parametri rinnovabilità
                SetItemToRenewParameters(item);

                
                try
                {
                    item.DeviceID = item.AutomaticServiceCharge.DeviceID;
                    item.DeviceType = item.AutomaticServiceCharge.DeviceType;
                    item.ProductType = item.AutomaticServiceCharge.ProductType;


                    if (item.AutomaticServiceCharge.Blocked)
                    {
                        var error = string.Format(Messages.BlockedService, item.IDOrdine, item.IDCollegamento);
                        SetAutoRenewInfoLog(Actions.BlockedService, item, clientIp, error);
                        SetErrorMessage(item, error);
                        continue;
                    }

                    if (!item.ExpirationDate.HasValue)
                    {
                        var error = string.Format(Messages.CheckExpirationDate, item.IDOrdine, item.IDCollegamento);
                        SetAutoRenewInfoLog(Actions.CheckExpirationDate, item, clientIp, error);
                        SetErrorMessage(item, error);
                        SetTicketSendMailAlert(item);
                        continue;
                    }

                    if (!item.CanRenew && item.ExistsUnprovisionedRenewOrder)
                    {
                        var message = string.Format(Messages.ExistUnprovisionedOrder, item.IDOrdine, item.IDCollegamento);
                        SetAutoRenewInfoLog(Actions.ExistUnprovisionedOrder, item, clientIp, message);
                        SetInfoMessage(item, message);
                        continue;
                    }

                    if (!item.CanRenew && item.HasPendingOrderToProcess)
                    {
                        var message = string.Format(Messages.ExistOrderToProcess, item.IDService);
                        SetAutoRenewInfoLog(Actions.ExistPendingOrderToProcess, item, clientIp, message);
                        SetInfoMessage(item, message);
                        continue;
                    }

                    if (!item.CanRenew)
                    {
                        var message = item.CanRenewLockingMessage;
                        SetAutoRenewInfoLog(Actions.GenericError, item, clientIp, message);
                        SetInfoMessage(item, message);
                        continue;
                    }

                    try
                    {
                        _cbaService.Validate(item);
                    }
                    catch (CBAException ex)
                    {
                        var error = string.Format(Messages.CBAValidation, item.IDOrdine, item.IDCollegamento, ex);
                        SetAutoRenewInfoLog(Actions.CBAValidation, item, clientIp, error);
                        SetErrorMessage(item, error);
                        SetTicketSendMailAlert(item);
                        continue;
                    }

                    ESecurityOrderResult orderResult;
                    if (item.CanRenew && item.HasOrderRenew)
                    {
                        orderResult = new ESecurityOrderResult()
                        {
                            OrderID = item.ExistingRenewalOrderId.ToString()
                        };
                    }
                    else
                    {
                        bool canRenew = CheckParentRenewOrder(item);
                        if (!canRenew)
                        {
                            //It cannot be renewed: must be removed the autorenew option
                            _autoRenewService.DeleteServiceCardCba(item.Login,
                                                                   item.CompanyId,
                                                                   0,
                                                                   (int)Parameter.SpidAutoRenewConfig.ServiceType,
                                                                   item.IDService,
                                                                   clientIp,
                                                                   UserContext.UserName,
                                                                   "SPIDAutoRenew"
                                                                   );

                            
                            var error = string.Format(Messages.AutoRenewCreation, item.IDOrdine, item.IDCollegamento);
                            SetAutoRenewInfoLog(Actions.AutoRenewCreation, item, clientIp, error);
                            SetErrorMessage(item, error);

                            continue;
                        }

                        orderResult = GenerateRenewOrder(item);
                    }

                    if (orderResult != null && (!string.IsNullOrWhiteSpace(orderResult.OrderID)))
                    {
                        item.IDOrdine = int.Parse(orderResult.OrderID);
                        var items = _technorailReadModelInterface.GetItemsIdByOrderId(item.IDOrdine);

                        //Reset TotalAmount
                        decimal totalAmount = 0;
                        foreach (var itemId in items)                        
                            if (itemId.HasValue)
                                totalAmount += ServiceHelper.CalculateOrderTotalPrice(item.IDOrdine, itemId.Value);                        

                        item.TotalGrossAmount = totalAmount;
                        item.AutomaticServiceCharge.OrderID = orderResult.OrderID;
                        var message = string.Format(Messages.AutoRenewSuccess, item.IDOrdine, item.TotalGrossAmount, item.AutomaticServiceCharge);
                        SetInfoMessage(item, message);

                        // Insert order on ServiziAddebitiAutomaticiOrdini
                        _technorailModelInterface.SaveAutomaticRenewalOrderId(item.IDOrdine, item.AutomaticServiceCharge.IDServizioAddebitoAutomatico);

                        //Set service notes
                        PostGenerateRenewOrder(orderResult, item.IDService);

                        //Enqueue CBA auto payment 
                        if (item.TotalGrossAmount > 0)    //Only if there is something to pay
                        {
                            _cbaService.SetQueueCbaAutopay(item);

                            //Set ticket blocked, 
                            item.AutomaticServiceCharge.Blocked = true;

                            var successfullyBlocked = _technorailModelInterface.SetOrderIDAndBlockRenew(item.AutomaticServiceCharge);
                            if (!successfullyBlocked)
                            {
                                var error = string.Format(Messages.SetBlocked, item.IDOrdine, item.IDCollegamento);
                                item.AutomaticServiceCharge.Blocked = false;
                                SetAutoRenewInfoLog(Actions.SetBlocked, item, clientIp, error);
                                SetErrorMessage(item, error);
                            }

                            SetTicketSendMailAlert(item); //Set success ticket
                        }

                        if (Parameter.SpidAutoRenewConfig.NotifyUserRenewOrder)
                            _autoRenewService.NotifyCreatedRenewOrder(item.CompanyId, item.AutomaticServiceCharge.ServiceType, item.AutomaticServiceCharge.DeviceType, item.AutomaticServiceCharge.DeviceID, item.AutomaticServiceCharge.OrderID, item.TotalGrossAmount);
                    }
                    else
                    {   //Error creating order - writing log
                        var error = string.Format(Messages.AutoRenewCreation, item.IDOrdine, item.IDCollegamento);
                        SetAutoRenewInfoLog(Actions.AutoRenewCreation, item, clientIp, error);
                        SetErrorMessage(item, error);
                        SetTicketSendMailAlert(item);
                    }
                }
                catch (CBAException cbaEr)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, cbaEr.Message);
                    SetAutoRenewInfoLog(Actions.EnqueueAutoPay, item, clientIp, error);
                    SetTicketSendMailAlert(item);
                    SetErrorMessage(item, error);
                }
                catch (WorkflowOperationException wfexc)
                {
                    var error = string.Format("OPAutoRenewSpidOrder - WFUpdateSpidServiceFromProvider threw an exception. Exception message: {0}", wfexc.Message);
                    SetErrorMessage(item, error);
                    continue;
                }
                catch (Exception er)
                {
                    var error = string.Format(Messages.GenericError, item.IDOrdine, item.IDCollegamento, er);
                    SetAutoRenewInfoLog(Actions.GenericError, item, clientIp, error);
                    SetErrorMessage(item, error);
                }
            }

            if (_cbaService != null)
            {
                try 
                {
                    _cbaService.Dispose();
                }
                catch { }
            }

            if (_autoRenewService != null)
            {
                try
                {
                    _autoRenewService.Dispose();
                }
                catch { }
            }

            if (Result.RenewItemErrors.Any())
            {
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_SPID_AUTORENEW_FAILED,
                    string.Join(Environment.NewLine, Result.RenewItemErrors.Select(i => string.Format("ServiceID:{0}, Message:{1}", i.ServiceId, i.Message)))
                    );
            }
            else
            {
                _bl.UpdateAutomaticConfig(DateTime.Now);
            }
        }

        private bool CheckParentRenewOrder(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            bool canRenew = true;

            //Check if parent service has active renew options active
            if (item.ParentServiceId.HasValue)
            {
                //Getting all services liked to parent
                var servs = _deliveryReadModelInterface.GetSpidChildServices(item.ParentServiceId.Value, false).ToList();

                //Getting OPTMobile detail
                var otp = GetOTPMObileServiceDetail(servs);

                //OTPMobile Not found!!!
                if (otp == null)
                    return false; 

                //Check if has automaticRewnew option active
                if (!HasActiveRenewOption(otp.ServiceID))
                {
                    var newExpDate = item.ExpirationDate.Value.AddMonths(item.Duration);

                    //OTP renew expiration date is greater than identity expiration date. AutoRenew must be removed!
                    if (newExpDate > otp.ExpiresOnUtc)                    
                        canRenew = false;                    
                }
            }

            return canRenew;
        }

        private bool HasActiveRenewOption(int serviceID)
        {
            bool hasActiveRenew = false;
            var addebitiServ = _bl.GetServizioAddebitoAutomatico(serviceID);
            if (addebitiServ != null)
                hasActiveRenew = addebitiServ.Enabled;

            return hasActiveRenew;
        }

        private GetSpidServiceDetailResult GetOTPMObileServiceDetail(List<GetSpidServiceResult> services)
        {
            //--> OTPMObile not found!!!!
            if (services == null || !services.Any())            
                return null;
            
            GetSpidServiceDetailResult r = null;
            
            foreach (var s in services)
            {
                var servDetail = _deliveryReadModelInterface.GetSpidServiceDetail(s.ServiceID);
                
                //Check if OTP type is OTPMobile 
                if (servDetail != null 
                    && servDetail.OTPServiceTypeId.GetValueOrDefault() == 1
                )
                    r = servDetail;
            }

            return r;


        }

        /// <summary>
        /// Save AutoRenew log with error check
        /// </summary>
        private void SetAutoRenewInfoLog(string action, SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, string clientIp, string error)
        {
            try
            {
                _autoRenewService.SetInfoLog(action, clientIp, item.CompanyId, item.DeviceID, item.DeviceType, error, UserContext.UserName);
            }
            catch (Exception ex)
            {
                error = String.Concat("Error saving message to ServiziAddebitiAutomaticiLog: ", ex.Message);
                SetErrorMessage(item, error);
            }
        }

        private ESecurityOrderResult GenerateRenewOrder(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            var order = GetESecurityOrder(item);
            
            
                var wfExecution = base.ExecuteWorkflow<ESecurityOrder>("Aruba.Workflow.ESecurity", "Aruba.Workflow.ESecurity.WFSaveOrderESecurity", order, false);
                var result = wfExecution.GetResultValue<ESecurityOrderResult>();
                return result;
        }

        private ESecurityOrder GetESecurityOrder(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {


            var eSecurityOrder = new ESecurityOrder();

            string productRootCode = string.Empty;
            int parentServiceID = item.ParentServiceId ?? item.IDService;
            string conventionCode = string.Empty;     

            //recupero product root code 
            var identityData = _deliveryReadModelInterface.GetSpidIdentityService(parentServiceID, false);
            if (identityData != null)
            {
                productRootCode = identityData.SpidIdentityTypeCode;

                //Checking if previous order has convention - for this purpose, get all orders
                var services = _bl.GetSpidServiceFromCustomerId(item.IDAnagrafica);

                //Getting parentService Orders
                if(services != null 
                && services.Any(a => a.ServiceID.Equals(parentServiceID))
                ) 
                {
                    // get only parent service's details
                    var orders = services.Where(x => x.ServiceID.Equals(parentServiceID)).FirstOrDefault();

                    // get orders
                    if (orders != null && orders.Orders != null && orders.Orders.Any())
                    {
                        // get last order
                        var ord = orders.Orders.OrderByDescending(o => o.IdOrdine).FirstOrDefault();

                        if (   ord != null
                            && !string.IsNullOrWhiteSpace(ord.CodiceConvenzione)
                            )
                        {
                            var today = DateTime.Now;

                            // get conv is usable
                            var conv = _bl.GetConventionData(ord.CodiceConvenzione, today).SingleOrDefault();

                            if(conv != null
                            && conv.ExpiresOnUtc >= today
                            && conv.ConventionTypeID.Equals((int)Business.DTO.Enums.CommConventionType.Standard)
                            )                       
                                conventionCode = ord.CodiceConvenzione; // assign convention
                        }
                    }
                }
            }

            //Check and Get and Anagraphic Info     
            var anagraphicData = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(item.IDAnagrafica);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_CUSTOMERID_NOT_FOUND.AddPar(item.IDAnagrafica));

            eSecurityOrder.AnagraphicData = anagraphicData;

            eSecurityOrder.SpidOrder = new Business.DTO.SpidOrder()
            {
                IsAutoRenew = true,
                ServiceId = null,
                OrderItems = new List<ESecurityOrderItem>(),
                RootProductCode = productRootCode,
                PricingType = Business.ReadModel.Enums.PricingType.Renew,
                SpidIdentityId = parentServiceID,
                IdentityRecognitionSelectedCode = null,
                ConventionCode = conventionCode
            };

            string artProductCode = null;

            //recupero il product code dell'articolo           
            var productData = _commReadModelInterface.GetProductFromTechnorailArticleId(item.ArticleID);
            if (productData != null)            
                artProductCode = productData.ProductCode;            

            int identityDuration = 0;

            bool bIsOtpMobile = artProductCode == _pkOtpMobile;
            bool bIsIdentity = !item.ParentServiceId.HasValue;
            
            if (bIsOtpMobile)            
                identityDuration = item.Duration;

            //// identity item always present (parentServiceID) duration 0 if not to renew
            // Identità + otpmobile vengono impostate come estensione da bIsOtpMobile
            var orderItem = GetOrderItem(true, productRootCode, identityDuration, parentServiceID, 0, bIsOtpMobile);
            eSecurityOrder.SpidOrder.OrderItems.Add(orderItem);


           
            int renewExpMonths = 0; int iDuration = 0;
            //deve passare come mesi di rinnovo
            // Identità e otp mobile sono master
            if (bIsOtpMobile || bIsIdentity)
            {
                // identity e otp mobile devono avere stessa scadenza
                identityDuration = item.Duration;
                renewExpMonths = item.Duration;
            }
            else
            {

                // entra solo per credenziali, no otpmobile e no identity
                // item.ParentServiceId sempre valorizzato
                // caso di rinnovo di identità e credenziale, renewExpMonths
                renewExpMonths = item.Duration;
                
                if (identityData.ExpiresOnUtc.HasValue)
                {
                    var credentialNewExpDate = item.ExpirationDate.Value.AddMonths(item.Duration);
                    // identità scade prima della credenziale
                    if(identityData.ExpiresOnUtc < credentialNewExpDate)
                    {
                        // prendo i mesi da oggi alla scadenza dell'identità per allineare le date
                        // se scadono lo stesso mese passo 0
                        renewExpMonths = DateHelper.GetMounthDifference(item.ExpirationDate.Value, identityData.ExpiresOnUtc.Value);
                    }
                    else
                    {
                        renewExpMonths = item.Duration;
                    }
                }

                iDuration = item.Duration / 12;
            }

           
               // Identità + otpmobile vengono impostate come estensione da bIsOtpMobile
               var credentialItem = GetOrderItem(false, artProductCode, renewExpMonths, item.IDService, iDuration, bIsOtpMobile);
               eSecurityOrder.SpidOrder.OrderItems.Add(credentialItem);

           

            return eSecurityOrder;
        }

        private ESecurityOrderItem GetOrderItem(bool isRoot, string productCode, int? renewExpMonth, int ServiceID, int duration,bool isExtension)
        {
            var item = new ESecurityOrderItem()
            {
                IsRoot = isRoot,
                ProductCode = productCode,
                Quantity = 1,
                Renew_ExpMonths = renewExpMonth,
                Renew_ServiceID = ServiceID,
                PricingType = isExtension ? Business.ReadModel.Enums.PricingType.Extend : Business.ReadModel.Enums.PricingType.Renew,
                Duration = duration
            };
            return item;
        }

        private void PostGenerateRenewOrder(ESecurityOrderResult item, int serviceId)
        {
            if (serviceId > 0)
            {
                var notesText = string.Format(Messages.ServiceNotes, item.OrderID);
                _deliveryModelInterface.InsertServiceNote(serviceId, notesText, UserContext.UserName);
            }
        }

        private void SetTicketSendMailAlert(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            try
            {
                GetServiziAddebitiAutomaticiConfig();
                var serviceExpirationDate = item.ExpirationDate.Value;
                var allowedTriesNumber = _automaticServiceConfig.NumberOfAttemptsToSetTicketFailed;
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

                var dayToServiceExpiredAndMailToSendID = GetDaysToExpireID(item);
                var mailsToSend = _automaticServiceConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.First(x => x.DayToServiceExpired == dayToServiceExpiredAndMailToSendID);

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
                        saa.Ticket.AttemptsToAutoRenew++;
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

        private int? GetDaysToExpireID(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            int daysToExpire = (item.ExpirationDate.Value.Date - DateTime.UtcNow.Date).Days;
            if (daysToExpire < 0)
                return null;

            int result = 0;
            int[] config = GetDaysToExpireConfig();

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

        private int[] GetDaysToExpireConfig()
        {
            GetServiziAddebitiAutomaticiConfig();
            return Array.ConvertAll(_automaticServiceConfig.DaysToServiceExpiredAndMailsToSend.DaysToServiceExpiredAndMailsToSend.
                        Where(it => it.DayToServiceExpired.HasValue).
                        OrderByDescending(it => it.DayToServiceExpired.Value).ToArray(), it => it.DayToServiceExpired.Value);
        }

        private void SetErrorMessage(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, string message)
        {
            Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemError()
            {
                Message = message,
                ServiceId = item.IDCollegamento
            });
        }

        private void SetInfoMessage(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, string message)
        {
            Result.RenewItemMessages.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemMessage()
            {
                Message = message,
                ServiceID = item.IDCollegamento
            });
        }

        private Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig()
        {
            if (_automaticServiceConfig == null)
                _automaticServiceConfig = _bl.GetServiziAddebitiAutomaticiConfig();

            return _automaticServiceConfig;
        }

        private string GetMachineIP()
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

        private string GetQueueStatus(TicketStatus status)
        {
            switch (status)
            {
                case TicketStatus.AutoRenewFailed:
                case TicketStatus.AutoRenewOrderFailed:
                    return "Failed";
                case TicketStatus.AutoRenewSkipped:
                    return "Skipped";
                case TicketStatus.WaitingPaymentFromCBA:
                    return "Success";
                case TicketStatus.WaitingNextAutoRenewAttempt:
                    return "Waiting";
                case TicketStatus.ServiceTransfered:
                    return "Skipped";
                default:
                    throw new Exception(string.Format("TicketStatus not recognized ({0})", status));
            }
        }

        void SetItemToRenewParameters(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            
            var idsToCheck = new List<int>()
            {
                item.IDService
            };

            if (item.ParentServiceId.HasValue)
            {
                idsToCheck.Add(item.ParentServiceId.Value);
            };

            // allineamento con spid BE
            try
            {
                updateSpidFromProvider(item.IDAnagrafica, item.IDService);
            }
            catch(Exception ex)
            {
                item.CanRenew = false;
                item.CanRenewLockingMessage =ex.Message;
                return;
            }

            // imposto durata
            try
            {
                setItemDuration(item);
            }
            catch (Exception ex)
            {
                item.CanRenew = false;
                item.CanRenewLockingMessage = ex.Message;
                return;
            }

            var _idArticleOrder = int.Parse(ConfigurationManager.AppSettings["Spid.IDArticleOrder"]);
            var unpaiddServiceRenewOrderList = _bl.GetUnpayedOrderByIDArtAndIDServices(idsToCheck, _idArticleOrder);
            var unProvisionedOrderList = _bl.GetUnprovisionedOrdersByIDArtAndIDServices(idsToCheck, _idArticleOrder);
            var pendigProcessingOrders = _bl.HasPendingServicesToProcess(item.IDService, null) || (item.ParentServiceId.HasValue ? _bl.HasPendingServicesToProcess(item.ParentServiceId.Value, null) : false);

             // c'è un ordine di rinnovo non pagato, va riprocessato il pagamento senza inserire ulteriore ordine
            // l'ordine di rinnovo presente ha precedenza sui controlli di seguito
            if (unpaiddServiceRenewOrderList!=null && unpaiddServiceRenewOrderList.Any())
            {
                item.CanRenew = true;
                item.HasOrderRenew = unpaiddServiceRenewOrderList.FirstOrDefault().HasOrderRenew > 0;
                item.ExistingRenewalOrderId = unpaiddServiceRenewOrderList.FirstOrDefault().OrderId;
                // non esco
            }
            // c'è un ordine pagato non evaso, non devo procedere
            if (!item.HasOrderRenew && unProvisionedOrderList != null && unProvisionedOrderList.Any())
            {
                item.CanRenew = false;
                item.ExistsUnprovisionedRenewOrder = true;
                item.CanRenewLockingMessage = string.Format("Exists Unprovisioned Renew Order: {0}", unProvisionedOrderList.FirstOrDefault().OrderID);
                return;
            }
            // protrebbe essere ridondante in quanto dovrebbe verificarsi prima la condizione unProvisionedOrderList
            // non devo procedere
            if (!item.HasOrderRenew && pendigProcessingOrders)
            {
                item.CanRenew = false;
                item.HasPendingOrderToProcess = true;
                item.CanRenewLockingMessage = string.Format("Exists Pending order to process for serviceId: {0} but no order waiting to provisioning exists", item.IDService);
                return;
            }

            // renewlocking condition
            try
            {
                setRenewLockingCondition(item);
            }
            catch (Exception ex) {
                item.CanRenew = false;
                item.CanRenewLockingMessage = ex.Message;
                return;
            }

		}

		void updateSpidFromProvider(int idAnagrafica,int serviceId)
        {
            try
            {
                var wfResponse = ExecuteWorkflow<WFUpdateSpidDataFromProviderRequest>(
                       "Aruba.Workflow.ESecurity",
                       "Aruba.Workflow.ESecurity.Spid.WFUpdateSpidServiceFromProvider",
                       new WFUpdateSpidDataFromProviderRequest()
                       {
                           IDAnagraficaTechnorail = idAnagrafica
                       },
                       false);

                if (wfResponse == null || !wfResponse.Success)
                {
                    throw new Exception(string.Format("Failed to update service {0} from provider.", serviceId));
                }
            }
            catch(Exception ex)
            {
                throw new Exception(string.Format("Failed to update service {0} from provider with service error: '{1}'.", serviceId, ex.Message),ex);
            }
        }

        void setItemDuration(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {
            var idsToCheck = new List<int>()
            {
                item.IDService
            };
            var orderList = _bl.GetSpidServicesOrderDuration(idsToCheck);
            if (orderList == null || !orderList.Any())
            {
                throw new Exception(string.Format("No orders found for retrieve duration for serviceId: {0}", item.IDService));
            }

            SpidServicesOrderDuration oData = orderList.LastOrDefault();
            
            if (oData == null)
            {
                throw new Exception(string.Format("No orders found for retrieve duration for serviceId: {0}", item.IDService));
            }

            //Durata espressa in mesi
            item.Duration = oData.Durata;
            item.ArticleID = oData.IDArticolo;

            if (item.Duration % 12 > 0)
            {
                if (oData.Durata <= 12) item.Duration = 12;
                else oData.Durata = 24;
                item.ArticleID = oData.IDArticolo;

                //Check su durate frazionate
                //if (item.Duration % 12 > 0)
                //{
                //    item.CanRenew = false;
                //    item.CanRenewLockingMessage = String.Format("Item cannot be auto-renewed. Duration not valid for autorenew. Current duration: {0:d} months.", item.Duration);
                //}
            }


        }
		void setRenewLockingCondition(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item)
        {

            var parentServiceId = item.ParentServiceId ?? item.IDService;

            try
            {
                // recupero tutti i servizi tramite idanagrafica
              List<SpidServiceData>  serviceDatas = _bl.GetSpidServiceFromCustomerId(item.IDAnagrafica);

                // se non trovo
                if (serviceDatas == null || !serviceDatas.Any())
                    throw new Exception("No services found for CustomerID:" + item.IDAnagrafica);

                // recupero solo l'identità del servizio in esame per prelevare i dati da SPID BE ( o SPID CORE )
                SpidServiceData parent = serviceDatas.Where(a => !a.ParentServiceId.HasValue && a.ServiceID.Equals(parentServiceId) && !string.IsNullOrWhiteSpace(a.SpidId)).FirstOrDefault();

                if (parent == null)
                    throw new Exception("No ParentServiceID found for ServiceId:" + parentServiceId);

                // prelevo il tipo di identificazione
               SpidDevisuType identificationType = _bl.GetSpidIdentificationTypeFromParentServiceID(parentServiceId);

                // prelevo l'identità da SPID BE
                // se l'identità non c'è viene valutato se in fase di attivazione o cancellato nel _bl.GetSpidRenewLockingConditions
                Business.DTO.ExternalServices.Exentrica.Spid spidUpdated = _spidProvider.GetEntireSpidService(parent.SpidId, identificationType);

                item.CanRenew = true;

                // calcolo le condizioni di rinnovo
                RenewLockingCondition cond = _bl.GetSpidRenewLockingConditions(item.IDService, item.ArticleID, spidUpdated);

                // verifico se è possibile proseguire col rinnovo
                
                item = _bl.CheckRenewService(item, cond, spidUpdated.SpidIdentityRenewabilityData);

            }
            catch (Exception ex)
            {
                throw new Exception(string.Format("ERROR getting duration for the checking renew conditions for service: {0}. Error: {1} : StackTrace : {2}", item.IDService, ex.Message, ex.StackTrace));

                //errorMessage = string.Format("ERROR getting duration for the checking renew conditions for service: {0}. Error: {1} : StackTrace : {2}", item.IDService, ex.Message, ex.StackTrace);

                //item.CanRenew = false;
                //item.CanRenewLockingMessage = errorMessage;

                //Result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemError()
                //{
                //    Message = errorMessage,
                //    ServiceId = item.IDService
                //});
            }
        }
    }
}

