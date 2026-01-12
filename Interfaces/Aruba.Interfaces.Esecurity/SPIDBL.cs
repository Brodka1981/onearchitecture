using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.ESecurity.Response;
using Aruba.Business.DTO.ExternalServices.Exentrica;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.Entities.Mapping.Esecurity.Spid.Interface;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.DELIVERY.ESecurity;
using Aruba.Business.ReadModel.TECHNORAIL.Services.ESecurity;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.Model;
using Aruba.ServiceReferences.ExentricaSignUpService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

namespace Aruba.Interfaces.Esecurity
{
    public class SPIDBL : BusinessLayer, ISpidBusinessLayer
    {
        private bool transactionPaymentOpen;
        private bool transactionDeliveryOpen;
        private readonly DELIVERY_ModelInterface _deliveryModel;
        private readonly IBusinessMapper _businessMapper;
        private readonly IProviderMapper _providerMapper;

        protected readonly SpidBusinessConfiguration _config;

        public SPIDBL(
            IProviderMapper providerMapper,
            IBusinessMapper businessMapper,
            UserContext userContext,
            SpidBusinessConfiguration config
            ) : base(userContext)
        {

            transactionPaymentOpen = false;
            transactionDeliveryOpen = false;
            _deliveryModel = new DELIVERY_ModelInterface(_userContext);
            _providerMapper = providerMapper;
            _businessMapper = businessMapper;
            _config = config;
            _automaticConfig = Business.ReadModel.Enums.ServiziAddebitiAutomaticiConfig.SPID;
            _automaticServiceType = Business.ReadModel.Enums.ServiceType.SPID;
            _classOfService = ClassOfService.Spid;
        }

        public ServiceStatus ToArubaDeliveryCredentialStateID(ServiceStatus actualState, SpidCredentialType credentialType, AidpCredentialStates newState)
        {

            switch (newState)
            {
                case AidpCredentialStates.ATTIVA:
                    return ServiceStatus.Active;
                // for this 3 cases
                case AidpCredentialStates.DA_ATTIVARE:
                case AidpCredentialStates.DA_CONFERMARE:
                case AidpCredentialStates.DA_TESTARE_OTP:
                    // for only OTP_DISPLAY, don't update if in delivery ( State 8 = ToBeAactivated )
                    if (!credentialType.Equals(SpidCredentialType.OTP_DISPLAY) || !actualState.Equals(ServiceStatus.ToBeActivated))
                        return ServiceStatus.Active;
                    break;
                case AidpCredentialStates.CANCELLATA:
                case AidpCredentialStates.REVOCATA:
                    return ServiceStatus.Deleted;
                case AidpCredentialStates.SCADUTA:
                case AidpCredentialStates.SOSPESA:
                    return ServiceStatus.Suspended;
            }

            return actualState;
        }

        public ServiceStatus ToArubaDeliveryCredentialStateID(tipoStatoCredenzialeEnum stato)
        {
            switch (stato)
            {
                case tipoStatoCredenzialeEnum.ATTIVA:
                case tipoStatoCredenzialeEnum.DA_ATTIVARE:
                case tipoStatoCredenzialeEnum.DA_CONFERMARE:
                case tipoStatoCredenzialeEnum.DA_TESTARE_OTP:
                    return ServiceStatus.Active;
                case tipoStatoCredenzialeEnum.CANCELLATA:
                case tipoStatoCredenzialeEnum.REVOCATA:
                    return ServiceStatus.Deleted;
                case tipoStatoCredenzialeEnum.SCADUTA:
                case tipoStatoCredenzialeEnum.SOSPESA:
                    return ServiceStatus.Suspended;
                default:
                    throw new Exception("Impossibile eseguire il mapping dello stato " + stato.ToString());
            }
        }

        public static List<int> LoadListFomConfig(string key, char separator = ',')
        {
            List<int> result = null;
            var keyValue = ConfigurationManager.AppSettings[key];
            result = keyValue.SplitEx(',').Select(x => int.Parse(x)).ToList();

            return result;
        }

        /// <summary>
        /// Check locking condition on Spid renew order.
        /// </summary>
        /// <param name="serviceId">ServiceID (parent or child to check)</param>
        /// <param name="articleId">Article to check if a renew order to be processed exist. If Null no check is done</param>
        /// <param name="provisioningDetails"></param>
        public RenewLockingCondition GetSpidRenewLockingConditions(int serviceId, int? articleId, Spid spidProvider)
        {
            var result = new RenewLockingCondition();
            SpidOTPDetails otp = null;
            SpidL3Details l3 = null;

            //Get the service detail
            var serviceDetails = _deliveryReadModel.GetSpidServiceDetail(serviceId);

            // check on ArubaDleivery
            if (serviceDetails != null)
            {
                if (spidProvider == null)
                {
                    if (serviceDetails.ServiceStatusID.Equals((int)ServiceStatus.Activating))
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = "Il servizio è in stato 'In attesa di attivazione'";
                    }
                    else if (serviceDetails.ServiceStatusID.Equals((int)ServiceStatus.Deleted))
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = "Il servizio è in stato 'Cancellato'";
                    }
                    else
                    {
                        throw new Exception("Error reading provisioning detail.");
                    }
                }

                //Getting service expire date from spid provisioning data
                DateTime? serviceExpDate = null;
                var today = DateTime.Now;

                if (spidProvider != null)
                {
                    // maybe, OTPExternatID not match with CredentialID
                    if (spidProvider.OTPs != null && spidProvider.OTPs.Any() && serviceDetails.OTPExternatID.HasValue)
                        otp = spidProvider.OTPs.FirstOrDefault(t => t.CredentialID.Equals(serviceDetails.OTPExternatID.Value));

                    // maybe, L3ExternalId not match with CredentialID
                    if (spidProvider.L3s != null && spidProvider.L3s.Any() && serviceDetails.L3ExternalId.HasValue)
                        l3 = spidProvider.L3s.FirstOrDefault(t => t.CredentialID.Equals(serviceDetails.L3ExternalId.Value));

                    if (otp != null
                        && otp.ExpireUtcTime > DateTime.MinValue
                        && otp.ExpireUtcTime < DateTime.MaxValue)
                    {
                        serviceExpDate = otp.ExpireUtcTime;
                    }
                    else if (l3 != null
                          && l3.ExpireUtcTime > DateTime.MinValue
                          && l3.ExpireUtcTime < DateTime.MaxValue)
                    {
                        serviceExpDate = l3.ExpireUtcTime;
                    }
                    //is identity's serviceid
                    else if (spidProvider.Identity != null
                          && spidProvider.Identity.ExpireUtcTime > DateTime.MinValue
                          && spidProvider.Identity.ExpireUtcTime < DateTime.MaxValue)
                    {
                        serviceExpDate = spidProvider.Identity.ExpireUtcTime;
                    }

                }

                if (!serviceExpDate.HasValue
                    //SPID can be renewed in interval [ 90 days from expire - expire ]
                    || !(today.Date >= serviceExpDate.Value.AddDays(_config.RenewDaysLimit * -1).Date && today.Date <= serviceExpDate.Value.Date)
                    )
                {
                    result.ExpireDateLock = true;
                    result.ExpireDateLockValue = serviceExpDate;
                }
            }

            //Check on service status from Provider
            if (spidProvider != null)
            {
                if (serviceDetails.OTPExternatID.HasValue || serviceDetails.L3ExternalId.HasValue)
                {
                    var credentialId = serviceDetails.OTPExternatID ?? serviceDetails.L3ExternalId.Value;

                    otp = spidProvider.OTPs.FirstOrDefault(t => t.CredentialID.Equals(credentialId));
                    l3 = spidProvider.L3s.FirstOrDefault(t => t.CredentialID.Equals(credentialId));

                    if (
                        (otp != null && (otp.Status.Equals(AidpCredentialStates.REVOCATA) || otp.Status.Equals(AidpCredentialStates.CANCELLATA)))
                        ||
                        (l3 != null && (l3.Status.Equals(AidpCredentialStates.REVOCATA) || l3.Status.Equals(AidpCredentialStates.CANCELLATA)))
                        )
                    {

                        result.StatusLock = true;
                        result.StatusLockDescription = otp != null ? otp.Status.ToString() : l3.Status.ToString();
                    }
                }
                else
                {   //if no OTPExternatID and no L3ExternalId is a identity
                    var pdi = spidProvider.Identity;

                    // Non ho il dettaglio di provisioning: l'identita non è ancora stata attivata
                    if (pdi == null)
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = AidpIdentityStates.ALLOCATA.ToString();
                    }
                    else
                    {
                        if (!pdi.Status.Equals(AidpIdentityStates.ATTIVA) && !pdi.Status.Equals(AidpIdentityStates.SOSPESA))
                        {
                            result.StatusLock = true;
                            result.StatusLockDescription = pdi.Status.ToString();
                        }

                    }
                }
            }

            //Get all item to be processed related to serviceID (root services and child)
            var ois = _technoReadOnly.GetSpidServiceToProcess(serviceId);

            if (ois != null && ois.Any())
            {
                //Check for identity order to be processed
                var identityArticles = LoadListFomConfig("Spid.IdentityArticleId");
                if (ois.Any(x => identityArticles.Contains(x.IDArticolo_Items.Value)))
                {
                    result.IdentityOrderToProcessExist = true;
                    var serviceToProcess = ois.First(x => identityArticles.Contains(x.IDArticolo_Items.Value));
                    string lockingOrder = !string.IsNullOrWhiteSpace(serviceToProcess.IdMultiOrdine) ? serviceToProcess.IdMultiOrdine : serviceToProcess.IDOrdine.ToString();
                    result.IdentityLockingOrder = lockingOrder.Trim();
                    result.StatusLockDescription = GetStatusLockDescription(serviceToProcess);
                }

                if (articleId.HasValue)
                {   //If article is passed, it must check if one is present in list
                    //Check same article order item to be processed
                    if (ois.Any(x => x.IDArticolo_Items == articleId))
                    {
                        result.ArticleOrderToProcessExist = true;
                        var serviceToProcess = ois.First(x => x.IDArticolo_Items == articleId);
                        string articleLockingOrder = !string.IsNullOrWhiteSpace(serviceToProcess.IdMultiOrdine) ? serviceToProcess.IdMultiOrdine : serviceToProcess.IDOrdine.ToString();
                        result.ArticleLockingOrder = articleLockingOrder.Trim();
                        result.StatusLockDescription = GetStatusLockDescription(serviceToProcess);
                    }
                }
            }

            return result;
        }

        private static string GetStatusLockDescription(SpidServiceToProcess serviceToProcess)
        {
            if (serviceToProcess.IDPagamento.HasValue && serviceToProcess.IDPagamento.Value > 0)
            {
                return "The order is not processed";
            }
            else
            {
                return "The order is not payed";
            }
        }

        public bool HasPendingOrdersToProcess(int serviceId)
        {
            var ordersToProcess = _technoReadOnly.GetSpidServiceToProcess(serviceId);
            if (ordersToProcess != null && ordersToProcess.Any())
            {
                ordersToProcess = ordersToProcess.Where(x => x.ServiceID == serviceId).ToList();
            }

            return ordersToProcess != null && ordersToProcess.Any();
        }

        public bool HasPendingServicesToProcess(int? serviceId, int? orderId)
        {
            var servicesToProccess = GetServiceOrdersToProcess(serviceId, orderId)
                .Where(s => s.Processed == false);

            return servicesToProccess != null && servicesToProccess.Any();
        }

        /// <summary>
        /// For a list of services passed as input, check if they can be renewed or if some locking codition exists
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> CheckRenewService(SpidServiceAutoRenewItem<ServizioAddebitoAutomatico> item, RenewLockingCondition condition, SpidIdentityRenewabilityData renewabilityData)
        {
            if (condition != null)
            {
                var srvIDMsg = string.Format("Service {0} cannot be renewed. ", item.IDService);

                if (condition.IdentityOrderToProcessExist)
                {
                    if ((item.HasOrderRenew) && (item.ExistingRenewalOrderId.ToString() == condition.IdentityLockingOrder))
                    { /* Locking order is renew order: do not lock order so that payment can be re-processed */ }
                    else
                    {
                        item.CanRenew = false;
                        item.CanRenewLockingMessage = String.Concat(srvIDMsg, "An order for identity is waiting to be processed. Locking order: ", condition.IdentityLockingOrder);
                    }
                }

                if (condition.ArticleOrderToProcessExist)
                {
                    if ((item.HasOrderRenew) && (item.ExistingRenewalOrderId.ToString() == condition.ArticleLockingOrder))
                    { /* Locking order is renew order: do not lock order so that payment can be re-processed */ }
                    else
                    {
                        item.CanRenew = false;
                        item.CanRenewLockingMessage = String.Concat(srvIDMsg, "An order for the article is waiting to be processed. Locking order: ", condition.ArticleLockingOrder);
                    }
                }

                if (condition.StatusLock)
                {
                    item.CanRenew = false;
                    item.CanRenewLockingMessage = String.Concat(srvIDMsg, "Service status does not allow renew. Service status: ", condition.StatusLockDescription);
                }

                if (condition.ExpireDateLock)
                {
                    item.CanRenew = false;
                    item.CanRenewLockingMessage = String.Format("{0} Service is not expired. Order expiring date: {1:dd/MM/yyyy}", srvIDMsg, condition.ExpireDateLockValue.GetValueOrDefault());
                }
            }
            else
            {
                item.CanRenew = false;
                item.CanRenewLockingMessage = String.Format("Error calling GetRenewServicesCheck for ServiceID: {0}.", item.IDService);
            }

            // come da requisiti su SWMP-6971, l'identità può essere rinnovata solo se la chiamata a loadIdentityExtraInfo di spidBE 
            // conferma che l'identità è rinnovabile
            if (item.IsIdentity)
            {
                if (renewabilityData == null || !renewabilityData.IsRenewable)
                {
                    item.CanRenew = false;
                    item.CanRenewLockingMessage = renewabilityData != null
                        ? string.Format(
                            "Cannot renew ServiceId: {0}. loadIdentityExtraInfo returned false, with description: {1}",
                            item.IDService,
                            renewabilityData.RenewType?.Description)
                        : "Cannot retrieve data from loadIdentityExtraInfo for servide " + item.IDService;
                }
            }
            return item;

        }

        #region Procedure_Interne SPEDIZIONI OTP

        /// <summary>
        /// Retrieve all Services SPID that not has been shipped
        /// </summary>
        /// <returns>List<SPIDOrderNotDelivered></returns>
        public List<SPIDOrderNotDelivered> GetSpidOrderNotDelivered()
        {
            return _technoReadService.GetSpidOrderNotDelivered();
        }

        /// <summary>
        /// Retrieve all Services SPID informations
        /// </summary>
        /// <param name="input">SpidShipmentFilterPIRequest</param>
        /// <returns>SpidShipmentFilterPIResponse</returns>
        public List<SpidShipmentOrderDetails> GetRequestedSpidShipment(SpidShipmentFilterPIRequest input)
        {
            // check input is not null
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            try
            {

                IEnumerable<SpidShipmentOrderDetails> list = _technoReadService.GetListOfSpidShipmentDetails().AsEnumerable<SpidShipmentOrderDetails>();

                // if not null
                if (list == null)
                    throw new Exception("GetRequestedShipShipment - Error on retrieving list");

                #region Filter
                // Filter list like request
                if (input.IDShip.HasValue && input.IDShip.Value > 0)
                    list = list.Where(a => a.IDSpedizione.Equals(input.IDShip.Value));

                if (input.IDShipOrder.HasValue && input.IDShipOrder.Value > 0)
                    list = list.Where(b => b.IDSpedizioneOrdine.Equals(input.IDShipOrder.Value));

                if (input.IDOrder.HasValue && input.IDOrder.Value > 0)
                    list = list.Where(c => c.IDOrdine.Equals(input.IDOrder.Value));

                if (input.IDState.HasValue && input.IDState.Value > 0)
                    list = list.Where(e => e.IDStatoSpedizione.Equals(input.IDState.Value));

                if (input.Canceled.HasValue)
                    list = list.Where(f => f.Annullato.Equals(input.Canceled.Value));

                if (!string.IsNullOrEmpty(input.IDMultiOrder))
                    list = list.Where(d => d.IdMultiOrdine.Equals(input.IDMultiOrder));

                if (!string.IsNullOrEmpty(input.Tracking))
                    list = list.Where(g => g.NumeroSpedizione.Equals(input.Tracking));

                if (input.DateInserimentoStart.HasValue)
                    list = list.Where(h => h.DataInserimento >= input.DateInserimentoStart.Value);

                if (input.DateInserimentoFinish.HasValue)
                    list = list.Where(i => i.DataInserimento <= input.DateInserimentoFinish.Value);

                if (input.DateOrdineStart.HasValue)
                    list = list.Where(l => l.DataOrdine >= input.DateOrdineStart.Value);

                if (input.DateOrdineFinish.HasValue)
                    list = list.Where(m => m.DataOrdine <= input.DateOrdineFinish.Value);
                #endregion Filter

                // Mapping list
                return list.ToList();

            }
            catch (Exception ex)
            {
                throw new Exception("An error occured on GetRequestedShipShipment - Message : " + ex.Message);
            }
        }

        #endregion Procedure_Interne SPEDIZIONI OTP

        public bool DeleteSpidServices(int SpidServiceID, out int errorCode, out string errorMessage)
        {
            return _deliveryModel.DeleteSpidService(SpidServiceID, out errorCode, out errorMessage);
        }

        public GetSpidServiceDetailResult GetSpidServiceDetail(int serviceId)
        {
            return _deliveryReadModel.GetSpidServiceDetail(serviceId);
        }

        public string GetSpidIdentityIdFromServiceId(int serviceId)
        {
            return _deliveryReadModel.GetSpidIdentityIdFromServiceId(serviceId).FirstOrDefault();
        }

        public IEnumerable<GetSpidServiceResult> GetSpidChildServices(int parentServiceID, bool includeDeleted = false)
        {
            return _deliveryReadModel.GetSpidChildServices(parentServiceID, includeDeleted);
        }

        public IEnumerable<GetServiceOrdersToProcessResult> GetServiceOrdersToProcess(int? serviceId, int? orderId)
        {
            return _deliveryReadModel.GetServiceOrdersToProcess(serviceId, orderId);
        }

        public bool ChangeIdentificationType(int serviceId, string newIdentificationTypeCode, out int errorCode, out string errorMessage)
        {
            return _deliveryModel.TryUpdateSpidIdentityIdentificationType(serviceId, newIdentificationTypeCode, out errorCode, out errorMessage);
        }

        public IEnumerable<DtoSpidOrder> GetPayedSpidOrders(int daysSpan, bool includeDeleted = false, bool? renew = null)
        {
            return _technoCommReadOnly.GetSpidPayedOrdersInlastDays(daysSpan, includeDeleted, renew);
        }

        public IEnumerable<DtoSpidOrder> GetSpidOrdersInlastDays(int daysRange, bool includeDeleted = false, bool? renew = null)
        {
            return _technoCommReadOnly.GetSpidOrdersInlastDays(daysRange, includeDeleted, renew);
        }

        public List<int> GetUnpaidOrderForServiceIDs(List<int> services)
        {
            var unpaidOrderToDelete = new List<int>();

            //Check for payed orders
            var orders = _technoReadOnly.GetSpidOrdersByServiceIDList(services, false);

            if (orders != null && orders.Any())
            {
                foreach (var o in orders)
                {
                    if (o.IDPagamento == null
                    && !unpaidOrderToDelete.Contains(o.IDOrdine)
                    )
                        unpaidOrderToDelete.Add(o.IDOrdine);
                    else
                    {
                        var query = orders.Where(order => order.IDOrdine == o.IDOrdine).ToList();
                        decimal costoOrdine = 0;
                        foreach (var i in query)
                            costoOrdine += i.Costo.Value;

                        if (costoOrdine == 0
                        && !unpaidOrderToDelete.Contains(o.IDOrdine)
                        )
                            unpaidOrderToDelete.Add(o.IDOrdine);
                    }
                }
            }

            return unpaidOrderToDelete;
        }
      
        public void UpdateSpidService(UpdateSpidService spidService)
        {
            _deliveryModel.UpdateSpidService(spidService.ServiceId, spidService.CredentialId, spidService.LevelType, spidService.ActivationDateUtc, spidService.ExpirationDateUtc, spidService.Status);
        }

        public List<SpidServiceData> GetSpidServiceFromCustomerId(int? idCustomer)
        {
            return _technoReadOnly.GetSpidService(idCustomer);
        }
        
        public IEnumerable<GetSpidIdentityServiceResult> GetSpidServiceAndSubaccountFromCustomerId(int idCustomer, bool includeDeleted = false)
        {
            return _deliveryReadModel.GetSpidIdentityServicesForCustomer(idCustomer, includeDeleted);

        }

        public void BeginDeliveryModelTran()
        {
            if (!transactionDeliveryOpen)
            {
                _deliveryModel.BeginTransaction();
                transactionDeliveryOpen = true;
            }
        }

        public void CommitDeliveryModelTran()
        {
            if (transactionDeliveryOpen)
            {
                _deliveryModel.CommitTransaction();
                transactionDeliveryOpen = false;
            }
        }

        public void RollBackDeliveryModelTran()
        {
            if (transactionDeliveryOpen)
            {
                _deliveryModel.RollbackTransaction();
                transactionDeliveryOpen = false;
            }
        }

        public List<UpdateSpidServiceDataRequest> CreateRequestToUpdate(UpdateSpidDataRequest request)
        {
            var credentials = new List<UpdateSpidServiceDataRequest>();

            int customerId = GetCustomerIdFromSpidCoreExternalId(request.ExternalId);
            // aggiunta con spid professionale e minori upselling
            int serviceId = GetServiceIdFromSpidCoreExternalId(request.ExternalId);


            //Recupera i dettagli sui servizi associati alla richiesta
            var services = _deliveryReadModel.GetSpidServicesByCustomer(customerId, true).Where(x => x.ServiceID.Equals(serviceId) || x.ParentServiceID.Equals(serviceId)).ToList();

            if (!services.Any())
                throw new ArgumentException(string.Format("ERROR: Couldn't find any SPID services linked to CustomerId [{0}]", customerId));

            //Recupera il servizio SPID dell'identità per leggerne l'id e lo stato corrente
            var identityService = services.SingleOrDefault(srv => srv.ParentServiceID == null && srv.SpidID.Equals(request.IdentityId));
            if (identityService == null)
                throw new ArgumentException(string.Format("ERROR: Couldn't find a valid SPID service with IdentityId [{0}]", request.IdentityId));

            ServiceStatus newState = _businessMapper.ToArubaDeliveryIdentityStateID(_businessMapper.ToSpidIdentityStates(_providerMapper.ToExcentricaIdentityState(request.StatusEnum)));

            credentials.Add(new UpdateSpidServiceDataRequest()
            {
                LevelType = (int)AidpLevelType.SPID1,
                ServiceId = identityService.ServiceID,
                CredentialId = request.IdentityId, // AIDP
                NewExpirationDateUtc = request.ExpirationDateUtc,
                NewStatusId = (int)newState
            });

            //Aggiunge all'input del workflow le richieste di update per eventuali credenziali
            if (request.Credentials != null)
            {
                credentials.AddRange(request.Credentials.Select(cred =>
                {
                    //Recupera il servizio SPID della credenziale per leggerne l'id e lo stato corrente
                    var credentialService = services.SingleOrDefault(srv => srv.OTPExternatID.Equals(cred.CredentialId) || srv.L3ExternalId.Equals(cred.CredentialId));

                    if (credentialService == null)
                        throw new ArgumentException(string.Format("ERROR: Couldn't find a valid SPID service with CredentialId [{0}]", cred.CredentialId));

                    //Verifica che il livello della credenziale sia uno di quelli consentiti
                    AidpLevelType credentialLevel;
                    try
                    {
                        credentialLevel = _businessMapper.ToSpidLevelType(_providerMapper.ToExcentricaLevelType(cred.CredentialLevelEnum));

                    }
                    catch (Exception)
                    {
                        throw new ArgumentException(string.Format("ERROR: Couldn't parse CredentialLevelEnum [CRED LEVEL={0}; CRED ID={1}]", cred.CredentialLevelEnum, cred.CredentialId));
                    }

                    //Verifica che il livello della credenziale corrisponda a quello del credential id specificato
                    var l2CredentialFound = credentialLevel.Equals(AidpLevelType.SPID2) && credentialService.OTPServiceTypeId != null;
                    var l3CredentialFound = credentialLevel.Equals(AidpLevelType.SPID3) && credentialService.L3ServiceTypeId != null;
                    if (!l2CredentialFound && !l3CredentialFound)
                        throw new ArgumentException(string.Format("ERROR: Couldn't find a credential with given level and id [CRED LEVEL={0}; CRED ID={1}]", cred.CredentialLevelEnum, cred.CredentialId));

                    //Verifica che il tipo della credenziale sia uno di quelli consentiti
                    SpidCredentialType credentialType;
                    try
                    {
                        credentialType = _businessMapper.ToSpidCredentialType(_providerMapper.ToExentricaCredentialType(cred.CredentialTypeEnum));
                    }
                    catch
                    {
                        throw new ArgumentException(string.Format("ERROR: Couldn't parse CredentialTypeEnum [CRED TYPE={0}; CRED ID={1}]", cred.CredentialTypeEnum, cred.CredentialId));
                    }

                    //Verifica che il tipo della credenziale corrisponda a quello del credential id specificato
                    var mobileCredentialFound = credentialType.Equals(SpidCredentialType.OTP_MOBILE_NEW) && credentialService.OTPServiceTypeId == (int)SpidOtpType.SPID_OTP_MOBILE;

                    var displayCredentialFound = credentialType.Equals(SpidCredentialType.OTP_DISPLAY) &&
                        (credentialService.OTPServiceTypeId == (int)SpidOtpType.SPID_OTP_DISPLAY ||
                         credentialService.OTPServiceTypeId == (int)SpidOtpType.SPID_OTP_USB ||
                         credentialService.OTPServiceTypeId == (int)SpidOtpType.SPID_OTP_DISPLAY_CARD);

                    var l3TypeCredentialFound = credentialType.Equals(SpidCredentialType.SPID3_GENERIC) &&
                        credentialService.L3ServiceTypeId == (int)SpidL3Type.SPID_L3_ASSOCIATION;

                    if (!mobileCredentialFound && !displayCredentialFound && !l3TypeCredentialFound)
                        throw new ArgumentException(string.Format("ERROR: Couldn't find a credential with given type and id [CRED TYPE={0}; CRED ID={1}]", cred.CredentialTypeEnum, cred.CredentialId));

                    newState = ToArubaDeliveryCredentialStateID(
                       _businessMapper.ToServiceState(credentialService.ServiceStatusID),
                       credentialType,
                       _businessMapper.ToSpidCredentialStates(_providerMapper.ToExcentricaCredentialState(cred.CredentialStatusEnum)));

                    return new UpdateSpidServiceDataRequest()
                    {
                        LevelType = (int)credentialLevel,
                        ServiceId = credentialService.ServiceID,
                        CredentialId = cred.CredentialId.ToStringEx(null),
                        NewExpirationDateUtc = cred.CredentialExpirationDateUtc,
                        NewStatusId = (int)newState
                    };
                }));
            }

            return credentials;
        }

        public SpidDevisuType GetSpidIdentificationTypeFromParentServiceID(int serviceId)
        {
            var response = _deliveryReadModel.GetSpidIdentityService(serviceId, true);

            if (response == null)
                throw new Exception("no services founded");

            return GetSpidDevisuType(response.SpidIdentificationTypeId);
        }

        public string GetIdentificationLabel(AidpRecognitionType identification)
        {
            return _businessMapper.GetIdentificationLabel(identification);
        }

        public AidpRecognitionType GetIdentificationType(int idIdentification)
        {
            return _businessMapper.GetIdentificationType(idIdentification);
        }

        public AidpRecognitionType GetIdentificationType(string identification)
        {
            return _businessMapper.GetIdentificationType(identification);
        }

        public SpidDevisuType GetSpidDevisuType(int idIdentification)
        {
            return _businessMapper.GetSpidDevisuType(idIdentification);
        }

        public IEnumerable<Business.ReadModel.TECHNORAIL.ESecurity.Order.OrderToPay> GetEsecurityOrdersToPay(int technorailArticle, DateTime fromDate)
        {
            List<Business.ReadModel.TECHNORAIL.ESecurity.Order.OrderToPay> response = null;

            var result = _technoCommReadOnly.GetEsecurityOrdersToPay(technorailArticle, fromDate);

            if (result != null)
            {
                response = result.ToList().Select(item =>
                   new Business.ReadModel.TECHNORAIL.ESecurity.Order.OrderToPay
                   {
                       IdOrdine = string.IsNullOrWhiteSpace(item.Ordine) ? null : item.Ordine.Trim(),
                       Convenzione = string.IsNullOrWhiteSpace(item.Convenzione) ? null : item.Convenzione.Trim(),
                       Totale = item.Totale,
                       DataOrdine = item.DataOrdine
                   }
                ).ToList();
            }
            return response;
        }

        public DeliveryServiceOrder GetDeliveryServiceOrder(int orderId)
        {
            return _technoCommReadOnly.GetDeliveryServiceOrder(orderId);
        }

        public DeliveryServiceOrder GetOrdersByMultiOrderId(string idMultiOrder)
        {
            return _technoCommReadOnly.GetOrdersByMultiOrderId(idMultiOrder);
        }

        public void BeginPaymentModelTran()
        {
            if (!transactionPaymentOpen)
            {
                _paymentInterface.BeginTransaction();
                transactionPaymentOpen = true;
            }
        }

        public void CommitPaymentModelTran()
        {
            if (transactionPaymentOpen)
            {
                _paymentInterface.CommitTransaction();
                transactionPaymentOpen = false;
            }
        }

        public void RollBackPaymentModelTran()
        {
            if (transactionPaymentOpen)
            {
                _paymentInterface.RollbackTransaction();
                transactionPaymentOpen = false;
            }
        }

        public int SetArubaPayment(ArubaPayment input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            var resultPayment = _paymentInterface.SetArubaPayment(input);

            if (resultPayment == null)
                throw new Exception("Result payment is null");

            if (resultPayment.ReturnValue < 0)
                throw new Exception($"Error ReturnValue : {resultPayment.ReturnValue} - Error : {resultPayment.DescErrore}");

            return resultPayment.ReturnValue;
        }

        public void SetOrdersBilled(IEnumerable<int> ordersToSetPaymentID, int paymentID)
        {
            if (paymentID <= 0)
                throw new ArgumentException("paymentID");

            if (ordersToSetPaymentID == null || !ordersToSetPaymentID.Any())
                throw new ArgumentNullException("ordersToSetPaymentID");

            try
            {
                foreach (var orderId in ordersToSetPaymentID)
                {
                    _paymentInterface.SetOrderBilled(new OrderBilled()
                    {
                        OrderId = orderId,
                        PaymentId = paymentID
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Errore durante la 'SetOrderBilled' - Error : {ex} ");
            }
        }

        public ExistOrderNotPayedResult ExistOrderNotPayed(IEnumerable<int> orderIdList)
        {
            bool result = true;
            List<string> errorMessages = new List<string>();

            foreach (var orderId in orderIdList.Select(j => j.ToString()).ToList())
            {
                try
                {
                    result = result && CheckOrderIsNotPayed(orderId);
                }
                catch (Exception ex)
                {
                    errorMessages.Add($"Error orderId {orderId}: {ex}");
                    result = false;
                }
            }

            var ret = new ExistOrderNotPayedResult(success: !errorMessages.Any(), existOrderNotPayed: result, errorMessages: errorMessages);
            return ret;
        }

        public IEnumerable<ConventionData> GetConventionData(string conventionCode, DateTime? validInDate)
        {
            return _commReadModelInterface.GetConventionData(conventionCode, validInDate);
        }

        public bool IsImportedConvention(string conventionCode)
        {
            if (!string.IsNullOrEmpty(conventionCode))
            {
                DateTime today = DateTime.Now;
                var conventions = GetConventionData(conventionCode, today);

                if (conventions != null && conventions.Any())
                {
                    var conv = conventions.OrderByDescending(h => h.ExpiresOnUtc).FirstOrDefault(t => t.ExpiresOnUtc > today);
                    if (conv != null)
                        return conv.ConventionTypeID.Equals(CommConventionType.Import);
                }
            }
            return false;
        }

        public bool IsConversionConvention(string conventionCode)
        {
            if (!string.IsNullOrEmpty(conventionCode))
            {
                DateTime today = DateTime.Now;
                var conventions = GetConventionData(conventionCode, today);

                if (conventions != null && conventions.Any())
                {
                    var conv = conventions.OrderByDescending(h => h.ExpiresOnUtc).FirstOrDefault(t => t.ExpiresOnUtc > today);
                    if (conv != null)
                        return conv.ConventionTypeID.Equals(CommConventionType.Conversion);
                }
            }
            return false;
        }

        public IEnumerable<Business.ReadModel.COMM.ConventionPayerType> GetConventionPayerTypes(int conventionPayerTypeID)
        {
            List<Business.ReadModel.COMM.ConventionPayerType> result = null;

            var response = _commReadModelInterface.GetConventionPayerTypes(conventionPayerTypeID);

            if (response != null)
            {
                result = new List<Business.ReadModel.COMM.ConventionPayerType>();

                response.ForEach(item =>
                {
                    result.Add(new Business.ReadModel.COMM.ConventionPayerType()
                    {
                        ConventionPayerTypeID = item.ConventionPayerTypeID,
                        Name = item.Name
                    });
                });
            }

            return result;
        }

        //TODOLS spostare tutti i chiamanti su nuovo metodo
        /// <summary>
        /// Obsoleto usare metodo GetSpidServiceDetails(int idCustomer,int serviceId)
        /// </summary>
        /// <param name="idCustomer"></param>
        /// <returns></returns>
        [Obsolete]
        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer, bool onlyPersonal = true)
        {
            GetSpidIdentityServiceResult response = null;

            var spidBase = _deliveryReadModel.GetSpidIdentityServicesForCustomer(idCustomer);
            var otp = GetSpidOtpServiceDetails(idCustomer);
            var l3 = GetSpidL3ServiceDetails(idCustomer);


            if (spidBase != null)
            {
                //TODOLS workaround per spid minori e underage fase 1, in fase 2 eliminare e sistemare
                if (onlyPersonal)
                {
                    spidBase = spidBase.Where(x =>
                    x.SpidIdentityTypeCode.Equals(SpidIdentityType.SPID_IDENTITY_INDIVIDUAL.ToString(), StringComparison.InvariantCultureIgnoreCase)
                    || x.SpidIdentityTypeCode.Equals(SpidIdentityType.SPID_IDENTITY_LEGAL.ToString(), StringComparison.InvariantCultureIgnoreCase)
                    );

                }

                var servicesIds = spidBase.Select(x => x.ServiceID).ToArray();

                if (otp != null)
                    otp = otp.Where(x => x.ParentServiceID.HasValue && servicesIds.Contains(x.ParentServiceID.Value));
                if (l3 != null)
                    l3 = l3.Where(x => x.ParentServiceID.HasValue && servicesIds.Contains(x.ParentServiceID.Value));

            }

            if (spidBase != null && spidBase.Any() && spidBase.FirstOrDefault() != null)
            {
                var otpServices = new List<GetSpidOtpServiceResult>();
                if (otp != null && otp.Any())
                {
                    otp.ToList().ForEach(i =>
                    {
                        otpServices.Add(i);
                    });
                }

                var l3Services = new List<GetSpidL3ServiceResult>();
                if (l3 != null && l3.Any())
                {
                    l3.ToList().ForEach(o =>
                    {
                        l3Services.Add(o);
                    });
                }

                response = spidBase.FirstOrDefault();
                response.OtpServices = otpServices;
                response.L3Services = l3Services;
            }

            return response;
        }

        public List<GetSpidStatusByOrderIdResult> GetServicesStatusByOrderIdOrMultiorder(string orderIdOrMultiorder)
        {
            // TODO cambiare il parametro in stringa
            var servicesInOrders = GetServicesByMultiOrderID(orderIdOrMultiorder);
            if (servicesInOrders == null || !servicesInOrders.Any())
            {
                throw new Exception("No service found by orderId: " + orderIdOrMultiorder);
            }

            var ordersitems = _technoReadOnly.GetSpidOrdersByServiceIDList(servicesInOrders, false);



            if (ordersitems == null || !ordersitems.Any())
            {
                throw new Exception("No service found by orderId: " + orderIdOrMultiorder);
            }

            var serviceResult = _deliveryReadModel.GetServicesStatusResult(servicesInOrders.ToArray());
            var responseObj = new List<GetSpidStatusByOrderIdResult>();
            var articleMappings = _commReadModelInterface.GetProductTechnorailMappingProductsByArticleIds(ordersitems.Select(x => x.IDArticolo_Items.ToString()).ToList<string>());

            // otp mobile non mi interessa perchè ha lo stesso serviceId dell'identità
            ordersitems
                .Where(x => x.ServiceID != null && !x.DescrizioneArt_Items.Equals("otp mobile", StringComparison.InvariantCultureIgnoreCase))
                .ToList()
                .ForEach(i =>
                {
                    var service = serviceResult.Where(x => x.ServiceID == i.ServiceID.GetValueOrDefault()).FirstOrDefault();

                    if (service != null)
                    {
                        responseObj.Add(new GetSpidStatusByOrderIdResult()
                        {
                            ArticleDescription = i.DescrizioneArt_Items,
                            ArticleIdItem = i.IDArticolo_Items,
                            ArticleIdOrder = (int)i.IDArticolo_Ordine,
                            FlagEvaso = i.FlagEvaso,
                            ItemId = i.IDItems,
                            OrderID = i.IDOrdine,
                            ParentServiceID = service.ParentServiceID,
                            ServiceID = service.ServiceID,
                            ServiceStatusID = service.ServiceStatusID,
                            StatusCode = ((Business.ReadModel.Enums.ServiceStatuses)service.ServiceStatusID).ToString(),
                            ProductCode = articleMappings.Where(a => a.TechnorailId == i.IDArticolo_Items).First()?.ProductCode,
                            EncryptedIdentityId = service.EncryptedIdentityId,
                            IsProvisioned = service.NotProvisionedCount == 0
                        });
                    };
                });

            return responseObj;

            // var serviceInfo = _deliveryReadModel.GetServiceStatus(orderId);
            //foreach(int serviceId in ServicesInOrder)
            //{
            //    var serviceInfo = _deliveryReadModel.GetServiceStatus(orderId);

            //}


            //if (result.HasValue) return result.Value;

        }

        public GetSpidIdentityServiceResult GetSpidServiceDetails(int idCustomer, int serviceId)
        {
            GetSpidIdentityServiceResult response = null;

            var spidsForCustomer = _deliveryReadModel.GetSpidIdentityServicesForCustomer(idCustomer);

            // retrocompatibilità vecchie identity spidBE
            if (serviceId == 0)
            {
                // solo spid personal e legal
                // modalità retrocompatibile per vecchie identità con externalId con sola IdAnagrafica
                var spidService = spidsForCustomer
                    .Where(x => x.SpidIdentityTypeCode.Equals(SpidIdentityType.SPID_IDENTITY_INDIVIDUAL.ToString(), StringComparison.InvariantCultureIgnoreCase)
                    || x.SpidIdentityTypeCode.Equals(SpidIdentityType.SPID_IDENTITY_LEGAL.ToString(), StringComparison.InvariantCultureIgnoreCase)
                    ).OrderByDescending(x => x.SpidIdentityId)
                    .FirstOrDefault();

                if (spidService == null)
                {
                    throw new Exception("GetSpidServiceDetails called with serviceId=0 (retrocompatibility mode) but neither personal or legal service founded by idanagrafica: " + idCustomer.ToString());
                }

                serviceId = spidService.ServiceID;
            }

            var spidBase = spidsForCustomer.Where(x => x.ServiceID == serviceId);
            var otp = GetSpidOtpServiceDetails(idCustomer).Where(x => x.ParentServiceID.HasValue && x.ParentServiceID == serviceId);
            var l3 = GetSpidL3ServiceDetails(idCustomer).Where(x => x.ParentServiceID.HasValue && x.ParentServiceID == serviceId);

            if (spidBase != null && spidBase.Any() && spidBase.FirstOrDefault() != null)
            {


                var otpServices = new List<GetSpidOtpServiceResult>();
                if (otp != null && otp.Any())
                {
                    otp.ToList().ForEach(i =>
                    {
                        otpServices.Add(i);
                    });
                }

                var l3Services = new List<GetSpidL3ServiceResult>();
                if (l3 != null && l3.Any())
                {
                    l3.ToList().ForEach(o =>
                    {
                        l3Services.Add(o);
                    });
                }

                response = spidBase.FirstOrDefault();
                response.OtpServices = otpServices;
                response.L3Services = l3Services;
            }

            return response;
        }

        public IEnumerable<GetSpidOtpServiceResult> GetSpidOtpServiceDetails(int idCustomer)
        {
            return _deliveryReadModel.GetSpidOtpServicesForCustomer(idCustomer);
        }

        public IEnumerable<GetSpidL3ServiceResult> GetSpidL3ServiceDetails(int idCustomer)
        {
            return _deliveryReadModel.GetSpidL3ServicesForCustomer(idCustomer);
        }

        public ServiceStatus ToArubaDeliveryIdentityStateID(AidpIdentityStates state)
        {
            return _businessMapper.ToArubaDeliveryIdentityStateID(state);
        }

        public ServiceStatus ToServiceState(int state)
        {
            return _businessMapper.ToServiceState(state);
        }

        public GetSpidCustomerDataByIdentityIdResult GetSpidCustomerDataByIdentityId(string identityID)
        {
            if (string.IsNullOrWhiteSpace(identityID))
                throw new ArgumentNullException(nameof(identityID));

            //Getting userData from SpidIdentityID
            return _deliveryReadModel.GetSpidCustomerDataByIdentityId(identityID);
        }

        public IEnumerable<GetSpidIdentityServiceResult> GetSpidIdentityServiceByIdentityId(string identityID, bool includeDeleted = false)
        {
            if (string.IsNullOrWhiteSpace(identityID))
                throw new ArgumentNullException(nameof(identityID));

            //Getting userData from SpidIdentityID
            return _deliveryReadModel.GetListSpidIdentityServicesByIdentityService(identityID, includeDeleted);
        }

        public string GetSpidAdminPanelLink(string buildTokenLink, string adminPanelLink)
        {
            if (string.IsNullOrWhiteSpace(buildTokenLink) && string.IsNullOrWhiteSpace(adminPanelLink))
                throw new ArgumentException("Invalid input");

            return new ServiceReferences.ServiceManager().GetSpidAdminPanelLink(buildTokenLink, adminPanelLink);
        }

        public SpidImportCheckResponse GetConditionsImport(PostImportSpidServiceRequest request)
        {
            // check inputs
            if (request == null)
                throw new ArgumentNullException("PostImportSpidServiceRequest");

            if (string.IsNullOrWhiteSpace(request.ConventionCode))
                throw new Exception("ConventionCode is null");
            else if (!IsImportedConvention(request.ConventionCode))
                throw new Exception(string.Format("ConventionCode {0} is not accepted for this purpose", request.ConventionCode));

            if (request.OptServices == null || request.OptServices.Count().Equals(0))
                throw new Exception("OptServices is null or empty");

            if (request.CustomerData == null)
                throw new Exception("Missing CustomerData");

            //Using VatNumber                    
            string vatTrimmed = request.CustomerData.VATNumber.RemoveWhitespacesSmart()
                , CFTrimmed = request.CustomerData.FiscalCode.RemoveWhitespacesSmart()
                , countryCode = request.CustomerData.CoutryCode.RemoveWhitespacesSmart().ToUpper();

            Business.ReadModel.Enums.SubjectLegalType custType = GetSubjectLegalTypeID(new SubjectLegalTypeRequest(
                    countryCode,
                    request.CustomerData.FirstName,
                    request.CustomerData.LastName,
                    request.CustomerData.BusinessName,
                    CFTrimmed,
                    vatTrimmed
                    ));

            // not recognized
            if (custType.Equals(Business.ReadModel.Enums.SubjectLegalType.Other)
                || custType.Equals(Business.ReadModel.Enums.SubjectLegalType.Unknown)
                )
                throw new Exception("Customer not recognized.");

            if (!request.CustomerData.CustomerType.Equals((int)custType))
                throw new Exception(string.Format("Customertype not recognized - Input : {0} Calc {1}", request.CustomerData.CustomerType, (int)custType));

            Business.ReadModel.Anagrafica anagraphic = null;

            if (!string.IsNullOrWhiteSpace(request.CustomerData.FirstName)
               && (custType.Equals(Business.ReadModel.Enums.SubjectLegalType.Individual)
                || custType.Equals(Business.ReadModel.Enums.SubjectLegalType.IndividualBusiness)
                || custType.Equals(Business.ReadModel.Enums.SubjectLegalType.Freelance))
               && !Utils.FiscalValidator.IsFormalFiscalCodeValid(CFTrimmed, IT_STATE_CODE)
            )
                throw new Exception(string.Format("Invalid FiscalCode: '{0}'", request.CustomerData.FiscalCode));

            // if length is 13, then the first 2 chars is = "IT"
            string vatWithoutITNation = null;

            if (!string.IsNullOrWhiteSpace(vatTrimmed))
                vatWithoutITNation = vatTrimmed.Replace(IT_STATE_CODE, string.Empty);

            if (custType.Equals(Business.ReadModel.Enums.SubjectLegalType.Company_Business)
                && (string.IsNullOrWhiteSpace(request.CustomerData.BusinessName)
                    || string.IsNullOrWhiteSpace(vatWithoutITNation)
                    || !vatWithoutITNation.Length.Equals(11)
                    )
                )
                throw new Exception(string.Format("Invalid VatCode: {0}", request.CustomerData.VATNumber));


            // Using FiscalCode
            if (ExistsFiscalCode(CFTrimmed) || ExistsVatNumber(vatTrimmed, countryCode))
                anagraphic = GetAnagraphic(CFTrimmed, vatTrimmed);

            bool newLoginRequired = false;
            string aidpFounded = string.Empty;
            string loginFounded = string.Empty;

            if (anagraphic == null)
                newLoginRequired = true;
            else
            {
                if (!string.IsNullOrWhiteSpace(anagraphic.CodiceFiscale.RemoveWhitespacesSmart())
                 && !string.IsNullOrWhiteSpace(CFTrimmed)
                 && !anagraphic.CodiceFiscale.RemoveWhitespacesSmart().Equals(CFTrimmed))
                    throw new Exception("FiscalCode passed is different from current data.");

                if (anagraphic != null)
                {
                    List<string> logins = GetLoginsByAnagraphicID(anagraphic.IDAnagrafica);
                    if (logins.Any())
                    {
                        loginFounded = logins.LastOrDefault();
                        if (logins.Count() > 1)
                            newLoginRequired = true;
                    }
                }

                // Get SPID from CustomerID
                GetSpidIdentityServiceResult serviceData = GetSpidServiceDetails(anagraphic.IDAnagrafica);

                if (serviceData != null
                    // only service with AIDP
                    && !string.IsNullOrWhiteSpace(serviceData.SpidIdentityId)
                    // only service active or suspended
                    && (serviceData.ServiceStatusID.Equals((int)ServiceStatus.Active)
                        || serviceData.ServiceStatusID.Equals((int)ServiceStatus.Suspended)
                       )
                    )
                    aidpFounded = serviceData.SpidIdentityId;
            }

            bool requirePayments =
                   // is for legal 
                   custType.Equals(Business.ReadModel.Enums.SubjectLegalType.Company_Business)
                // has L3
                || (request.L3Services != null && request.L3Services.Any())
                // has more then otp mobile
                || (request.OptServices != null && request.OptServices.Any(o => !o.OTPType.Equals(SpidOtpType.SPID_OTP_MOBILE))
                // has more then otp mobile
                || (request.IdentityService != null && request.IdentityService.IdentityTypeCode.Equals(SpidIdentityType.SPID_IDENTITY_LEGAL))
                );

            return new SpidImportCheckResponse(
                !string.IsNullOrWhiteSpace(loginFounded),
                !string.IsNullOrWhiteSpace(aidpFounded),
                newLoginRequired,
                requirePayments,
                aidpFounded,
                loginFounded
                );
        }

        public string GetGdprServiceCodeFromIdentityType(Business.ReadModel.Enums.SubjectLegalType type)
        {
            return _businessMapper.GetGdprServiceCode(type);
        }

        public bool IsImportedConventionForGenerateRenewOrder(string conventionCode)
        {
            return IsImportedConvention(conventionCode) && conventionCode.Equals(_config.ImportRenewConventionCode);
        }

        public List<int> GetServicesByMultiOrderID(string MultiOrderID)
        {
            List<int> result = new List<int>();

            var response = _technoReadOnly.USP_SPID_GetServicesByMultiOrderID(MultiOrderID);

            foreach (var item in response)
            {
                if (item.HasValue)
                    result.Add(item.Value);
            }

            return result;
        }

        public void FinalizeServiceIdentity(int serviceId, string identityId, string encryptedIdentityId, DateTime? activateOnUtc, int durationYears, int state)
        {
            int errorCode;
            string errorMessage;
            if (!_deliveryModel.TryUpdateRootSpidServiceProvisioningDataExt(
                            serviceId,
                            identityId,
                            encryptedIdentityId,
                            state,
                            activateOnUtc,
                            durationYears,
                            out errorCode, out errorMessage))
                throw new Exception(string.Format("ErrorCode: {0} ErrorMessage: {1}", errorCode, errorMessage));

        }

        public SpidStatesForPAT GetIdentityPATState(AidpIdentityStates state)
        {
            return _businessMapper.GetIdentityPATState(state);
        }

        public SpidStatesForPAT GetCredentialPATState(AidpCredentialStates state)
        {
            return _businessMapper.GetCredentialPATState(state);
        }

        public void FinalizeServiceOTP(int serviceId, int deviceId, DateTime activationDate, int state)
        {
            int errorCode;
            string errorMessage;
            if (!_deliveryModel.TryUpdateSpidOtpServiceProvisioningDataExt(
                serviceId,
                deviceId,
                activationDate,
                state, //(int)ServiceStatus.Active,
                out errorCode,
                out errorMessage))
                throw new Exception(string.Format("ErrorCode: {0} ErrorMessage: {1}", errorCode, errorMessage));

        }

        public void UpdateRootSpidService(int serviceId, string identityId, string encryptedIdentityId)
        {
            int errorCode;
            string errorMessage;
            if (!_deliveryModel.TryUpdateRootSpidServiceIdentytyId(
                serviceId,
                identityId,
                encryptedIdentityId,
                out errorCode,
                out errorMessage))
                throw new Exception(string.Format("ErrorCode: {0} ErrorMessage: {1}", errorCode, errorMessage));
        }

        public void FinalizeServiceL3(int serviceID, int deviceId, int state)
        {
            int errorCode;
            string errorMessage;

            if (!_deliveryModel.TryUpdateSpidL3ServiceProvisioningData(
                serviceID,
                deviceId,
                state, //(int)ServiceStatus.Active,
                out errorCode,
                out errorMessage))
                throw new Exception(string.Format("ErrorCode: {0} ErrorMessage: {1}", errorCode, errorMessage));

        }

        public SpidOtpType ToSpidOtpType(int id)
        {
            return _businessMapper.ToSpidOtpType(id);
        }

        public SpidL3Type ToSpidL3Type(int id)
        {
            return _businessMapper.ToSpidL3Type(id);
        }

        public SpidIdentityType ToIdentityType(string input)
        {
            return _businessMapper.ToIdentityType(input);
        }

        public Business.DTO.PhoneNumber GetPhoneNumber(string number)
        {
            return _businessMapper.GetPhoneNumber(number);
        }

        private const string SpidCoreExternalIdPrefix = "ARUBASPA-";

        public string FormatSpidCoreExternalId(AidpCustomerType aidpCustomerType, int customerId, int serviceId)
        {
            if (String.IsNullOrWhiteSpace(customerId.ToString()))
            {
                throw new ArgumentException("Value cannot be null or empty.", "customerId");
            }

            if (String.IsNullOrWhiteSpace(serviceId.ToString()))
            {
                throw new ArgumentException("Value cannot be null or empty.", "serviceId");
            }

            // con spid minori e professionale upselling si è deciso di uniformare l'externalid per tutte le tipologie
            return $"{customerId}-{serviceId}";

            //switch (aidpCustomerType)
            //{
            //    case AidpCustomerType.Individual: 
            //        return $"{customerId}";
            //    case AidpCustomerType.LegalEntity:
            //        return $"{customerId}";
            //    case AidpCustomerType.Professional:
            //        return $"{SpidCoreExternalIdPrefix}{serviceId}";
            //    case AidpCustomerType.Underage:
            //        return $"{SpidCoreExternalIdPrefix}{serviceId}";
            //}

            throw new Exception($"Unable to create a valid external id. AidpCustomerType: {aidpCustomerType}. CustomerId: {customerId}. ServiceId: {serviceId}.");
        }

        public int GetCustomerIdFromSpidCoreExternalId(string spidCoreExternalId)
        {
            int customerId;

            if (!spidCoreExternalId.Contains("-")) // dopo modifiche spidBE valutare eliminazione del metodo legacy
            {
                // Metodo legacy, con spid minori e professionale upselling externalid è per tutti gli spid customerId-serviceId
                return GetCustomerIdFromSpidCoreExternalIdOld(spidCoreExternalId);
            }

            var externalIdParts = spidCoreExternalId.Split('-');
            if (externalIdParts.Length < 2)
                throw new Exception($"Unable to retrieve customer id from external id {spidCoreExternalId}  externalId string format shuold be [customerId]-[serviceId].");


            if (!Int32.TryParse(externalIdParts[0], out customerId))
            {
                throw new Exception($"Unable to retrieve customer id from external id {spidCoreExternalId}.");
            }

            return customerId;

        }

        public int GetServiceIdFromSpidCoreExternalId(string spidCoreExternalId)
        {
            int serviceId;

            var externalIdParts = spidCoreExternalId.Split('-');
            if (externalIdParts.Length < 2)
                throw new Exception($"Unable to retrieve serviceId from externalId {spidCoreExternalId}  externalId string format shuold be [customerId]-[serviceId].");


            if (!Int32.TryParse(externalIdParts[1], out serviceId))
            {
                throw new Exception($"Unable to retrieve serviceId from externalId {spidCoreExternalId}.");
            }
            return serviceId;

        }

        /// <summary>
        /// Metodo legacy, sanati externalid in spidBE, i nuovi externalId sono del tipo customerId-serviceId
        /// </summary>
        /// <param name="spidCoreExternalId"></param>
        /// <returns></returns>
        [Obsolete]
        int GetCustomerIdFromSpidCoreExternalIdOld(string spidCoreExternalId)
        {
            int customerId;

            if (spidCoreExternalId.IndexOf(SpidCoreExternalIdPrefix) > 0)
            {
                int spidServiceId;
                if (!Int32.TryParse(spidCoreExternalId.Substring(SpidCoreExternalIdPrefix.Length - 1), out spidServiceId))
                {
                    throw new Exception($"Unable to retrieve service id from external id {spidCoreExternalId}.");
                }

                var spidService = _deliveryReadModel.GetSpidServiceDetail(spidServiceId);
                if (spidService == null)
                {
                    throw new Exception($"Unable to retrieve service from external id {spidCoreExternalId}.");
                }

                customerId = spidService.CustomerID;
            }
            else
            {
                int spidCustomerId;
                if (!Int32.TryParse(spidCoreExternalId, out spidCustomerId))
                {
                    throw new Exception($"Unable to retrieve customer id from external id {spidCoreExternalId}.");
                }

                customerId = spidCustomerId;
            }

            return customerId;
        }

        public List<SpidSubAccountResult> GetSpidSubAccountByServiceId(int serviceId)
        {
            return _deliveryReadModel.GetSpidSubAccount(serviceId);
        }

        public AidpCustomerType ToAidpCustomerType(string customerType)
        {
            return _businessMapper.ToAidpCustomerType(customerType);
        }

        public bool HasAlreadyBoughtArticle(int serviceId, string code)
        {
            var orders = _technoReadOnly.GetSpidOrdersByServiceIDList(new List<int> { serviceId }, false);
            if (orders == null || orders.Count() == 0)
            {
                return false;
            }

            var articleIds = orders.Where(o => o.IDArticolo_Items != null).Select(o => o.IDArticolo_Items.Value).ToList();
            var mappingResult = _commReadModelInterface.MapTechnorailArticlesToCatalogProducts(articleIds);
            var purchased = mappingResult.Mappings.Values.FirstOrDefault(x => x.Product.ProductCode == code);
            return purchased != null;
        }

        public GetSpidChildAccountsResult GetSpidChildAccounts(string idSpid)
        {
            return _deliveryReadModel.GetSpidChildAccounts(idSpid);
        }

        public List<IdentitySpidSubAccount> GetIdentitySubAccountsFromParentServiceId(int serviceId, bool includeDeleted = false)
        {
            List<IdentitySpidSubAccount> res = null;
            var temp = _deliveryReadModel.GetIdentitySubAccountsFromParentServiceId(serviceId, includeDeleted);

            if (temp != null && temp.Any())
                res = new List<IdentitySpidSubAccount>(temp.Select(a => new IdentitySpidSubAccount(a.ServiceId, a.ServiceStatusID, a.IdentityId, _businessMapper.ToIdentityType(a.Code))));

            return res;
        }

        public Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig()
        {
            return GetServiziAddebitiAutomaticiConfig(_automaticConfig);
        }

        public bool UpdateAutomaticConfig(DateTime date)
        {
            return base.UpdateAutomaticConfig(_automaticConfig, date);
        }

        public ServizioAddebitoAutomatico GetServizioAddebitoAutomatico(int serviceID)
        {
            return _technoReadService.GetServizioAddebitoAutomatico((int)_automaticServiceType, serviceID);
        }

        public int? GetTechnorailArticleIdByCommSysProductCode(string productCode)
        {
            return _commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(productCode);
        }

        public List<SpidServiceAutoRenewItem<ServizioAddebitoAutomatico>> GetSPIDAutoRenewExpiringServices(int daysFrom, int daysTo)
        {
            return _technoReadService.GetSPIDAutoRenewExpiringServices(daysFrom, daysTo);
        }

        public List<SpidServicesOrderDuration> GetSpidServicesOrderDuration(List<int> services)
        {
            var res = _technoReadService.GetSpidServicesOrderDuration(string.Join(",", services.Select(x => x.ToString()).Distinct()));
            if (res == null || !res.Any())
                return null;

            var result = new List<SpidServicesOrderDuration>();

            foreach (var item in res.Where(a => a.ServiceID.HasValue).OrderBy(b => b.ServiceID))
                result.Add(new SpidServicesOrderDuration() { Durata = item.Durata, IDArticolo = item.IDArticolo_Items, ServiceID = item.ServiceID.Value });

            return result;
        }

        public List<UnpayedOrderByIDArtAndIDServices> GetUnpayedOrderByIDArtAndIDServices(List<int> services, int idArticoloOrder)
        {
            var res = GetUnpayedOrderByIDArtAndIDServices((int)_automaticServiceType, services, idArticoloOrder);
            if (res == null || !res.Any())
                return null;

            var result = new List<UnpayedOrderByIDArtAndIDServices>();

            foreach (var item in res.OrderBy(b => b.ServiceID))
                result.Add(new UnpayedOrderByIDArtAndIDServices() { HasOrderRenew = item.HasOrderRenew, OrderId = item.OrderId, ServiceID = item.ServiceID });

            return result;
        }

        public bool IsSubAccount(SpidIdentityType type)
        {
            switch (type)
            {
                default:
                    return false;
                case SpidIdentityType.SPID_IDENTITY_UNDERAGE:
                    return true;
            }
        }

        public bool IsSubAccount(AidpPersonType type)
        {
            switch (type)
            {
                default:
                    return false;
                case AidpPersonType.Underage:
                    return true;
            }
        }

        public bool IsSubAccount(AidpCustomerType type)
        {
            switch (type)
            {
                default:
                    return false;
                case AidpCustomerType.Underage:
                    return true;
            }
        }

        public SpidIdentityType ToIdentityType(int input)
        {
            return _businessMapper.ToIdentityType(input);
        }

        public List<int> GetIdentityArticleIds()
        {
            return LoadListFomConfig("Spid.IdentityArticleId");
        }

        public List<SpidServiceToProcess> GetSpidOrdersToProcess(List<int> serviceIds)
        {
            return _technoReadOnly.GetSpidOrdersToProcess(serviceIds);
        }

        public IEnumerable<RevokeSpidResult> GetExpiredSpidServicesFromDate(DateTime? fromDate)
        {
            var t = _deliveryReadModel.GetExpiredSpidServicesFromDate(fromDate);

            if (t != null)
                return t.Select(s =>
                         new RevokeSpidResult
                         {
                             ServiceId = s.ServiceID,
                             AnagraficId = s.CustomerID,
                             ExpiresOnUtc = s.ExpiresOnUtc.Value.Date,
                         });

            return null;
        }

        public IEnumerable<int?> GetServicesHasOrderFromDate(DateTime fromDate, bool includeDeleted = false, bool? renew = null)
        {
            return _technoCommReadOnly.USP_SPID_GetServicesHasOrderFromDate(fromDate, includeDeleted, renew);
        }

        public int? GetSpidServicesToRevoke(DateTime expirationMinDate, int orderWindowDays, int dayFromNoteToSkip, int offset)
        {
            var data = _technoCommReadOnly.GesSpidServicesToRevoke(expirationMinDate, orderWindowDays, dayFromNoteToSkip, offset);

            if (data != null && data.Any())
            {
                Technorail.DAL.USP_SPID_GetServicesToRevoke_Result parentServiceId =null;

                if (data.Any(d => !d.ParentServiceID.HasValue))
                    parentServiceId = data.Where(d => !d.ParentServiceID.HasValue).FirstOrDefault();
                else
                    parentServiceId = data.Where(e => e.ParentServiceID.HasValue).OrderBy(n => n.ServiceID).FirstOrDefault();

                if (parentServiceId != null)
                    return parentServiceId.ServiceID;
            }

            return null;
        }

        public string GetSpidIdentificationTypeMessage(string identificationType)
        {
            return _businessMapper.GetSpidIdentificationTypeMessage(identificationType);
        }

        public ArubaPaymentTypes GetPaymentType(string paymentCode)
        {
            return _businessMapper.GetPaymentType(paymentCode);
        }

        public IEnumerable<int> GetOrdersToProcessIdFromServiceId(int serviceId)
        {
            var get = _deliveryReadModel.GetOrdersToProcessIdFromServiceId(serviceId);
            
            if(get == null) 
                return null;
            
            return get.Where(s => s.HasValue).Select(v => v.Value).Distinct();
        }

        public IEnumerable<Business.ReadModel.SpidOrder> GetSpidOrdersByServiceIDList(IEnumerable<int> serviceIDs, bool includeDeleted)
        {
          return _technoReadOnly.GetSpidOrdersByServiceIDList(serviceIDs.ToList(), includeDeleted);
        }

        public RevokeSpidConservationFile GetRevokeSpidConservationFile()
        {
            RevokeSpidConservationFile file = null;
            try
            {
                var fileName = ConfigurationManager.AppSettings["Spid.RevokeModuleFileName"];
                if (string.IsNullOrEmpty(fileName))
                    throw new Exception("RevokeConservationFile - Unable to get the file name from cofiguration file");

                string remotePath = ConfigurationManager.AppSettings["Spid.RevokeModuleFilePath"];
                if (string.IsNullOrEmpty(remotePath))
                    throw new Exception("RevokeConservationFile - Unable to get the remote path from cofiguration file");

                remotePath =Path.Combine(remotePath, fileName);
                if (File.Exists(remotePath))
                {
                    file = new RevokeSpidConservationFile()
                    {
                        FileName = fileName,
                        Content = File.ReadAllBytes(remotePath),
                    };
                }
                else
                    throw new FileNotFoundException("The specified file was not found.", remotePath);
            }
            catch // (Exception ex)
            { }

            return file;
        }

        public void InsertNotDuplicatedNote(int idTabServizio, string noteText, string operatore)
        {
            base.InsertNotDuplicatedNote(idTabServizio, "Arubadelivery.SPIDServices", noteText, operatore);
        }

        public List<ESecurityPaymentReminder> GetSpidPaymentReminder(int daysFromOrder, bool renew)
        {
            List<ESecurityPaymentReminder> results = null;

            var reminders = _technoReadOnly.GetSpidPaymentReminder(daysFromOrder, renew ? 1 : 0);
            if (reminders != null)
            {
                results = new List<ESecurityPaymentReminder>();
                foreach (var r in reminders)
                {
                    //(ESecurityPaymentReminder)
                    var spidPaymentReminder = new SpidPaymentReminder()
                    {
                        MultiOrderId = r.IdMultiOrdine,
                        OrderArticleId = r.IDArticolo_Ordine,
                        AnagraficId = r.IDAnagrafica,
                        OrderDate = r.DataOrdine,
                        Renew = r.Rinnovo.Equals(1),
                        SalesTypeId = r.IDTipoVendita,
                        ExpirationOrderDate = r.DataScadenzaOrdine,
                        Email = r.Email,
                        DaysFromOrder = r.GiorniDaOrdine ?? default(int),
                        OtpCost = r.CostoOtp,
                        OtpDuration = r.DurataOtp,
                        OtpOrderId = r.IDOrdineOtp,
                        OtpServiceId = r.ServiceIDOtp,
                        OtpQuantity = r.QuantityOTP,
                        OtpDisplayCost = r.CostoOtpDisplay,
                        OtpDisplayDuration = r.DurataOtpDisplay,
                        OtpDisplayOrderId = r.IDOrdineOtpDisplay,
                        OtpDisplayServiceId = r.ServiceIDOtpDisplay,
                        OtpDisplayQuantity = r.QuantityOTPDisplay,
                        OtpUsbCost = r.CostoOtpUsb,
                        OtpUsbDuration = r.DurataOtpUsb,
                        OtpUsbOrderId = r.IDOrdineOtpUsb,
                        OtpUsbServiceId = r.ServiceIDOtpUsb,
                        OtpUsbQuantity = r.QuantityOTPUsb,
                        OtpDisplayCardCost = r.CostoOtpDisplayCard,
                        OtpDisplayCardDuration = r.DurataOtpDisplayCard,
                        OtpDisplayCardOrderId = r.IDOrdineOtpDisplayCard,
                        OtpDisplayCardServiceId = r.ServiceIDOtpDisplayCard,
                        OtpDisplayCardQuantity = r.QuantityOTPDisplayCard,
                        DeVisuCost = r.CostoDevisu,
                        DeVisuDuration = r.DurataDeVisu,
                        DeVisuOrderId = r.IDOrdineDeVisu,
                        DeVisuServiceId = r.ServiceIDDeVisu,
                        DeVisuQuantity = r.QuantityDeVisu,
                        DeliveryCost = r.CostoSpedizione,
                        CredentialL3Cost = r.CostoCredentialL3,
                        CredentialL3Duration = r.DurataCredentialL3,
                        CredentialL3OrderId = r.IDOrdineCredentialL3,
                        CredentialL3Quantity = r.QuantityCredentialL3,
                        CredentialL3ServiceId = r.ServiceIDCredentialL3,
                        TotalDiscount = r.TotalDiscount,
                    };

                    if (r.ServiceIDOtp.HasValue)
                    {
                        spidPaymentReminder.ServiceId = r.ServiceIDOtp.Value;
                        spidPaymentReminder.OrderId = r.IDOrdineOtp.Value;
                    }
                    else if (r.ServiceIDOtpDisplay.HasValue)
                    {
                        spidPaymentReminder.ServiceId = r.ServiceIDOtpDisplay.Value;
                        spidPaymentReminder.OrderId = r.IDOrdineOtpDisplay.Value;
                    }
                    else if (r.ServiceIDOtpDisplayCard.HasValue)
                    {
                        spidPaymentReminder.ServiceId = r.ServiceIDOtpDisplayCard.Value;
                        spidPaymentReminder.OrderId = r.IDOrdineOtpDisplayCard.Value;
                    }
                    else if (r.ServiceIDOtpUsb.HasValue)
                    {
                        spidPaymentReminder.ServiceId = r.ServiceIDOtpUsb.Value;
                        spidPaymentReminder.OrderId = r.IDOrdineOtpUsb.Value;
                    }
                    else if (r.ServiceIDCredentialL3.HasValue)
                    {
                        spidPaymentReminder.ServiceId = r.ServiceIDCredentialL3.Value;
                        spidPaymentReminder.OrderId = r.IDOrdineCredentialL3.Value;
                    }
                    else if (r.ServiceIDDeVisu.HasValue)
                    {
                        spidPaymentReminder.ServiceId = r.ServiceIDDeVisu.Value;
                        spidPaymentReminder.OrderId = r.IDOrdineDeVisu.Value;
                    }
                    else
                    {
                        spidPaymentReminder.ServiceId = r.ServiceIDOtp.Value;
                        spidPaymentReminder.OrderId = r.IDOrdineOtp.Value;
                    }

                    results.Add(spidPaymentReminder);
                }
            }

            return results;
        }


        public bool CancelOrder(int orderId, bool deleteMultiOrder)
        {
            if (deleteMultiOrder)
            {
                var response = _technoComm.CancelSpidMultiOrder(orderId);
                return response != null && response.ReturnValue.Equals(1);
            }
            else
                return base.CancelOrder(orderId);

        }

    }
}
