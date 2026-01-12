using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.ExentricaSignUpService;
using Aruba.Workflow.ESecurity.ExternalProviders.Exentrica;
using System.Configuration;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.DTO.ESecurity;
using Aruba.Workflow.ESecurity.Common;

namespace Aruba.Workflow.ESecurity.Spid
{
    public class SPIDBL : BusinessLayer
    {
        private readonly UserContext _userContext;

        public SPIDBL(UserContext userContext)
        {
            _userContext = userContext;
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
        public RenewLockingCondition CheckSpidRenewLockingConditions(int serviceId, int? articleId, List<SpidProvisioningDetailResponse> provisioningDetails)
        {
            var SpidRenewDaysLimit = int.Parse(ConfigurationManager.AppSettings["Spid.Renew.DaysBeforeExpire"]);

            var result = new RenewLockingCondition();

            var technoReadOnly = new TECHNO_PEC_ReadModelInterface(_userContext);
            var deliveryReadOnly = new DELIVERY_ReadModelInterface(_userContext);

            //SPID can be renewed 90 days before expire
            //Get the service detail
            var service = deliveryReadOnly.GetSpidServiceDetail(serviceId);
            if (service != null)
            {
                if (provisioningDetails == null)
                {
                    if (service.ServiceStatusID == 1)
                    {
                        result.StatusLock = true;
                        result.StatusLockDescription = "Il servizio è in stato 'In attesa di attivazione'";
                    }
                    else if (service.ServiceStatusID == 10)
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
                if ((provisioningDetails != null) && (provisioningDetails.Any()))
                {
                    if ((service.OTPExternatID.HasValue) || (service.L3ExternalId.HasValue))
                    {
                        var credential = service.OTPExternatID.HasValue ? service.OTPExternatID.Value : service.L3ExternalId.Value;
                        var pd = provisioningDetails.FirstOrDefault(x => x.idCredenziale == credential);
                        if ((pd != null) && (pd.tsScadenzaCredenziale != DateTime.MinValue))
                        {
                            serviceExpDate = pd.tsScadenzaCredenziale;
                        }
                    }
                    else
                    {   //if no OTPExternatID and no L3ExternalId is a identity
                        var pdi = provisioningDetails.FirstOrDefault(x => x.tipoLivelloSpid.id.Equals(1));
                        if (pdi != null)
                        {
                            serviceExpDate = pdi.tsScadenzaCredenziale.Equals(DateTime.MinValue) ? default(DateTime?) : pdi.tsScadenzaCredenziale;
                        }
                    }
                }

                if (serviceExpDate == null || serviceExpDate > DateTime.Now.AddDays(SpidRenewDaysLimit))
                {
                    result.ExpireDateLock = true;
                    result.ExpireDateLockValue = serviceExpDate;
                }
            }

            //Check on service status
            if ((provisioningDetails != null) && (provisioningDetails.Any()))
            {
                if ((service.OTPExternatID.HasValue) || (service.L3ExternalId.HasValue))
                {
                    var credential = service.OTPExternatID ?? service.L3ExternalId.Value;

                    var provdet = provisioningDetails.FirstOrDefault(x => x.idCredenziale == credential);
                    if ((provdet != null) && (provdet.tipoStatoCredenziale != null))
                    {
                        //list state not allowed for renew
                        var revCode = new List<string>()
                        {
                            "REVOCATA",
                            "CANCELLATA"
                        };

                        if (revCode.Contains(provdet.tipoStatoCredenziale.typeCode))
                        {
                            result.StatusLock = true;
                            result.StatusLockDescription = provdet.tipoStatoCredenziale.descrizione;
                        }
                    }
                }
                else
                {   //if no OTPExternatID and no L3ExternalId is a identity
                    var pdi = provisioningDetails.FirstOrDefault(x => x.tipoLivelloSpid.id.Equals(1));
                    if (pdi == null)
                    {   // Non ho il dettaglio di provisioning: l'identitò non è ancora stata attivatas
                        result.StatusLock = true;
                        result.StatusLockDescription = "DA_ATTIVARE";
                    }
                    else
                    {
                        List<string> revCode = new List<string>()
                        {
                            "REVOCATA",
                            "CANCELLATA",
                            "DA_ATTIVARE"
                        };

                        if (revCode.Contains(pdi.tipoStatoCredenziale.typeCode))
                        {
                            result.StatusLock = true;
                            result.StatusLockDescription = pdi.tipoStatoCredenziale.descrizione;
                        }
                    }
                }
            }

            //Get all item to be processed related to serviceID (root services and child)
            var ois = technoReadOnly.GetSpidServiceToProcess(serviceId);

            if ((ois != null) && (ois.Any()))
            {
                //Check for identity order to be processed
                var identityArticles = LoadListFomConfig("Spid.IdentityArticleId");
                if (ois.Any(x => identityArticles.Contains(x.IDArticolo_Items.Value)))
                {
                    result.IdentityOrderToProcessExist = true;
                    result.IdentityLockingOrder = ois.First(x => identityArticles.Contains(x.IDArticolo_Items.Value)).IDOrdine.ToString();
                }

                if (articleId.HasValue)
                {   //If article is passed, it must check if one is present in list
                    //Check same article order item to be processed
                    if (ois.Any(x => x.IDArticolo_Items == articleId))
                    {
                        result.ArticleOrderToProcessExist = true;
                        result.ArticleLockingOrder = ois.First(x => x.IDArticolo_Items == articleId).IDOrdine.ToString();
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        public SpidProvisioningDetailResponse ConvertExentricaUtentiCredenziali(utentiCredenziali from)
        {
            SpidProvisioningDetailResponse to = null;

            if (from != null)
            {

                to = new SpidProvisioningDetailResponse()
                {
                    idCredenziale = from.idCredenziale,
                    tsScadenzaCredenziale = from.tsScadenzaCredenziale,
                    flagNotificaEmail = from.flagNotificaEmailSpecified && from.flagNotificaEmail == trueFalseEnum.TRUE ? true : false,
                    flagNotificaSms = from.flagNotificaSmsSpecified && from.flagNotificaSms == trueFalseEnum.TRUE ? true : false,
                    tsUltimoUtilizzo = from.tsUltimoUtilizzo,
                    tipoLivelloSpid = from.tipoLivelloSpid == null ? null : new Tipolivellospid()
                    {
                        id = from.tipoLivelloSpid.id,
                        codice = from.tipoLivelloSpid.codice,
                        descrizione = from.tipoLivelloSpid.descrizione,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoLivelloSpidEnum), from.tipoLivelloSpid.codiceEnum)

                    },
                    tipoCredenziale = from.tipoCredenziale == null ? null : new Tipocredenziale()
                    {
                        id = from.tipoCredenziale.id,
                        codice = from.tipoCredenziale.codice,
                        descrizione = from.tipoCredenziale.descrizione,
                        alwaysEnabled = from.tipoCredenziale.alwaysEnabledSpecified && from.tipoCredenziale.alwaysEnabled == ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE ? true : false,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoCredenzialeEnum), from.tipoCredenziale.codiceEnum)
                    },
                    tipoStatoCredenziale = from.tipoStatoCredenziale == null ? null : new Tipostatocredenziale()
                    {
                        id = from.tipoStatoCredenziale.id,
                        codice = from.tipoStatoCredenziale.codice,
                        descrizione = from.tipoStatoCredenziale.descrizione,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoStatoCredenzialeEnum), from.tipoStatoCredenziale.codiceEnum),
                    },
                    tipoCausaStatoCredenziale = from.tipoCausaStatoCredenziale == null ? null : new Tipocausastatocredenziale()
                    {
                        id = from.tipoCausaStatoCredenziale.id,
                        codice = from.tipoCausaStatoCredenziale.codice,
                        descrizione = from.tipoCausaStatoCredenziale.descrizione,
                        typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoCausaStatoCredenzialeEnum), from.tipoCausaStatoCredenziale.codiceEnum)
                    },
                    dettaglioCredenzialeSpid2 = from.dettaglioCredenzialeSpid2 == null ? null : new Dettagliocredenzialespid2()
                    {
                        tokenType = from.dettaglioCredenzialeSpid2.tokenType == null ? null : new Tokentype()
                        {
                            id = from.dettaglioCredenzialeSpid2.tokenType.id,
                            codice = from.dettaglioCredenzialeSpid2.tokenType.codice,
                            descrizione = from.dettaglioCredenzialeSpid2.tokenType.descrizione,
                            label = from.dettaglioCredenzialeSpid2.tokenType.label,
                            totp = from.dettaglioCredenzialeSpid2.tokenType.totpSpecified && from.dettaglioCredenzialeSpid2.tokenType.totp == ServiceReferences.ExentricaSignUpService.trueFalseEnum.TRUE ? true : false,
                            typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoTokenEnum), from.dettaglioCredenzialeSpid2.tokenType.codiceEnum)
                        },
                        seriale = from.dettaglioCredenzialeSpid2.seriale,
                        tsScadenzaSupporto = from.dettaglioCredenzialeSpid2.tsScadenzaSupporto,
                        aidUsername = from.dettaglioCredenzialeSpid2.aidUsername,
                        aidDomain = from.dettaglioCredenzialeSpid2.aidDomain,
                        codiceAttivazione = from.dettaglioCredenzialeSpid2.codiceAttivazione
                    },
                    dettaglioCredenzialeSpid3 = from.dettaglioCredenzialeSpid3 == null ? null : new Dettagliocredenzialespid3()
                    {
                        tsScadenzaCertificato = from.dettaglioCredenzialeSpid3.tsScadenzaCertificato,
                        tipoCertificato = from.dettaglioCredenzialeSpid3.tipoCertificato == null ? null : new Tipocertificato()
                        {
                            id = from.dettaglioCredenzialeSpid3.tipoCertificato.id,
                            codice = from.dettaglioCredenzialeSpid3.tipoCertificato.codice,
                            descrizione = from.dettaglioCredenzialeSpid3.tipoCertificato.descrizione,
                            typeCode = Enum.GetName(typeof(ServiceReferences.ExentricaSignUpService.tipoCertificatoEnum), from.dettaglioCredenzialeSpid3.tipoCertificato.codiceEnum)

                        },
                        serialeSmartcard = from.dettaglioCredenzialeSpid3.serialeSmartcard
                    },
                };
            }

            return to;
        }

        /// <summary>
        /// For a list of services passed as input, check if they can be renewed or if some locking codition exists
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public SpidOrderToRenewResult<ServizioAddebitoAutomatico> GetRenewServiceCheck(SpidOrderToRenewResult<ServizioAddebitoAutomatico> result)
        {
            //--> Check autorenew blocking conditions
            //Check renew per controllo blocchi su rinnovi
            result.ServiceAutoRenewItems.ForEach(item =>
            {
                try
                {
                    var checkResp = GetRenewServicesCheck(item.IDService, item.ArticleID);

                    if (checkResp != null)
                    {
                        var srvIDMsg = string.Format("Service {0} cannot be renewed. ", item.IDService);

                        if (checkResp.IdentityOrderToProcessExist)
                        {
                            if ((item.HasOrderRenew) && (item.ExistingRenewalOrderId.ToString() == checkResp.IdentityLockingOrder))
                            { /* Locking order is renew order: do not lock order so that payment can be re-processed */ }
                            else
                            {
                                item.CanRenew = false;
                                item.CanRenewLockingMessage = String.Concat(srvIDMsg, "An order for identity is waiting to be processed. Locking order: ", checkResp.IdentityLockingOrder);
                            }
                        }

                        if (checkResp.ArticleOrderToProcessExist)
                        {
                            if ((item.HasOrderRenew) && (item.ExistingRenewalOrderId.ToString() == checkResp.ArticleLockingOrder))
                            { /* Locking order is renew order: do not lock order so that payment can be re-processed */ }
                            else
                            {
                                item.CanRenew = false;
                                item.CanRenewLockingMessage = String.Concat(srvIDMsg, "An order for the article is waiting to be processed. Locking order: ", checkResp.ArticleLockingOrder);
                            }
                        }

                        if (checkResp.StatusLock)
                        {
                            item.CanRenew = false;
                            item.CanRenewLockingMessage = String.Concat(srvIDMsg, "Service status does not allow renew. Service status: ", checkResp.StatusLockDescription);
                        }

                        if (checkResp.ExpireDateLock)
                        {
                            item.CanRenew = false;
                            item.CanRenewLockingMessage = String.Format("{0} Service is not expired. Order expiring date: {1:dd/MM/yyyy}", srvIDMsg, checkResp.ExpireDateLockValue.GetValueOrDefault());
                        }
                    }
                    else
                    {
                        item.CanRenew = false;
                        item.CanRenewLockingMessage = String.Format("Error calling GetRenewServicesCheck for ServiceID: {0}.", item.IDService);
                    }
                }
                catch (Exception ex)
                {
                    result.RenewItemErrors.Add(new Business.ReadModel.TECHNORAIL.Services.ServiceRenewItemError()
                    {
                        Message = String.Format("ERROR getting duration for the checking renew conditions for service: {0}. Error: {1}", item.IDService, ex.Message),
                        ServiceId = item.IDService
                    });
                }
            });

            return result;
        }

        /// <summary>
        /// Check if a service can be renewed (No locking condition exists)
        /// </summary>
        /// <param name="serviceId">Spid Service ID</param>
        /// <param name="articleId">Technorail Article ID</param>
        /// <returns></returns>
        public RenewLockingCondition GetRenewServicesCheck(int serviceId, int? articleId)
        {
            List<Business.ReadModel.SpidProvisioningDetailResponse> provDetails = null;

            var pDetails = GetSpidProvisioningDetail(serviceId);

            if (pDetails != null && pDetails.Any())
            {
                provDetails = pDetails;
            }

            return CheckSpidRenewLockingConditions(serviceId, articleId, provDetails);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ServiceID"></param>
        /// <returns></returns>
        public List<SpidProvisioningDetailResponse> GetSpidProvisioningDetail(int ServiceID)
        {          
            var drm = new DELIVERY_ReadModelInterface(_userContext);
            var resIS = drm.GetSpidIdentityIdFromServiceId(ServiceID);

            if (string.IsNullOrWhiteSpace(resIS))
                return null;

            // get all associated services
            List<GetSpidServiceDetailResult> listServices = new List<GetSpidServiceDetailResult>();

            var serviceDetails = drm.GetSpidServiceDetail(ServiceID);
            var parentID = serviceDetails.ParentServiceID ?? serviceDetails.ServiceID;

            // add parent
            listServices.Add(drm.GetSpidServiceDetail(parentID));

            //add childrens
            foreach (var a in drm.GetSpidChildServices(parentID))
            {
                listServices.Add(drm.GetSpidServiceDetail(a.ServiceID));
            }

            var results = new List<utentiCredenziali>();
            //get data for all levels
            using (var ss = ExentricaSpidProvisioningService())
            {
                results.Add(ss.GetIdentity(resIS));

                // CREDENTIALS LEVEL 2
                var res2 = ss.GetIdentityCredential(resIS, tipoLivelloSpidEnum.SPID2);
                if (res2 != null && res2.Any())
                {
                    results.AddRange(res2);
                }

                // CREDENTIALS LEVEL 3
                var res3 = ss.GetIdentityCredential(resIS, tipoLivelloSpidEnum.SPID3);
                if (res3 != null && res3.Any())
                {
                    results.AddRange(res3);
                }
            }

            //Update SPID data on delivery database.
            UpdateDeliveryData(listServices, results, resIS);

            var resList = new List<SpidProvisioningDetailResponse>();

            results.ForEach(item => { resList.Add(ConvertExentricaUtentiCredenziali(item)); });

            return resList;
        }

        private void ExecuteWorkflow<T>(string workflowClassAssembly, string workflowClassName, T parameter, bool isAsync)
        {
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(parameter);
            messageBrokerRequest.IsAsync = isAsync;
            messageBrokerRequest.WorkflowClassAssembly = workflowClassAssembly;
            messageBrokerRequest.WorkflowClassName = workflowClassName;
            messageBrokerRequest.UserContext = _userContext;

            var producer = new MessageBrokerSystem.Client.Producer();
            var response = producer.EnqueueMessage(messageBrokerRequest);
            if (!response.Success)
            {
                throw response.Error;
            }
        }

        private ExentricaSpidProvisioningService ExentricaSpidProvisioningService()
        {
            var exentricaApiDomain = ConfigurationManager.AppSettings["Spid.ExentricaApiDomain"] ?? "";
            var exentricaApiUserName = ConfigurationManager.AppSettings["Spid.ExentricaApiUserName"] ?? "";
            var exentricaApiPassword = ConfigurationManager.AppSettings["Spid.ExentricaApiPassword"] ?? "";
            var exentricaApiSecret = ConfigurationManager.AppSettings["Spid.ExentricaApiSecret"] ?? "";


            return new ExentricaSpidProvisioningService(exentricaApiDomain,
                exentricaApiUserName,
                exentricaApiPassword);
        }

        public void UpdateDeliveryData(List<GetSpidServiceDetailResult> services, List<utentiCredenziali> credentials, string resIS)
        {
            if (services == null || !services.Any())
                return;

            if (credentials == null || !credentials.Any())
                return;

            if (credentials.Any(z => z.tipoLivelloSpid.id.Equals(1)) && string.IsNullOrWhiteSpace(resIS))
                throw new Exception("Error on update SPID IDENTITY : AIDP is null or empty.");

            //Update SPID data on delivery database.
            try
            {
                //Conversione dei risultati nell'oggetto corrispondente
                var spidServiceToUpdate = credentials.Select(c => new UpdateSpidServiceDataRequest()
                {
                    LevelType = c.tipoLivelloSpid.id,
                    CredentialId = c.tipoLivelloSpid.id.Equals(1) ? resIS : c.idCredenziale.ToString(),
                    CredentialType = Enum.GetName(typeof(tipoCredenzialeEnum), c.tipoCredenziale.codiceEnum),
                    ExpirationDateUtc = c.tsScadenzaCredenziale.Equals(DateTime.MinValue) ? default(DateTime?) : c.tsScadenzaCredenziale,
                    TargetSpidStatus = Enum.GetName(typeof(tipoStatoCredenzialeEnum), c.tipoStatoCredenziale.codiceEnum)
                }).ToList();

                // Merge with ServiceId
                GetSpidServiceDetailResult temp = null;
                int tempID = 0;
                foreach (var item in spidServiceToUpdate)
                {
                    if (int.TryParse(item.CredentialId, out tempID))
                    {
                        temp = services.First(i =>
                               (i.OTPExternatID.HasValue && i.OTPExternatID.Equals(tempID))
                            || (i.L3ExternalId.HasValue && i.L3ExternalId.Equals(tempID))
                            );
                    }
                    else
                        temp = services.First(i => !string.IsNullOrWhiteSpace(i.SpidID) && i.SpidID.Equals(item.CredentialId));
                    
                    item.ServiceId = temp.ServiceID;
                    item.CurrentStatusId = temp.ServiceStatusID;
                }

                ExecuteWorkflow("Aruba.Workflow.ESecurity", "Aruba.Workflow.ESecurity.Spid.WFUpdateSpidServiceData", spidServiceToUpdate, true);
            }
            catch (Exception)
            {
                //Ignored.
            }

        }

        #region Procedure_Interne SPEDIZIONI OTP
        /// <summary>
        /// Retrieve all Services SPID that not has been shipped
        /// </summary>
        /// <returns>List<SPIDOrderNotDelivered></returns>
        public List<SPIDOrderNotDelivered> GetSpidOrderNotDelivered()
        {
            // check context if exists
            if (_userContext == null)
                throw new ArgumentNullException(nameof(_userContext));

            TECHNO_SERV_ReadModelInterface _technoService = new TECHNO_SERV_ReadModelInterface(_userContext);

            // check interface if exists
            if (_technoService == null)
                throw new NullReferenceException(nameof(_userContext));

            return _technoService.GetSpidOrderNotDelivered();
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

            // check context if exists
            if (_userContext == null)
                throw new NullReferenceException(nameof(_userContext));

            try
            {
                TECHNO_SERV_ReadModelInterface _technoService = new TECHNO_SERV_ReadModelInterface(_userContext);

                // check interface if exists
                if (_technoService == null)
                    throw new NullReferenceException(nameof(_technoService));

                IEnumerable<SpidShipmentOrderDetails> list = _technoService.GetListOfSpidShipmentDetails().AsEnumerable<SpidShipmentOrderDetails>();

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

        /// <summary>
        /// Get Only Description of identity spid from SPIDBE
        /// Internally, update data from SPIDBE to ArubaDelivery
        /// </summary>
        /// <param name="serviceID"></param>
        /// <returns></returns>
        public SpidIdentityResponse GetServiceStatus(int serviceID)
        {
            if (serviceID < 0)
                throw new Exception("Invalid ServiceID");

            var _dal = new DELIVERY_ReadModelInterface(_userContext);

            // get service
            var serviceResult = _dal.GetSpidServiceDetail(serviceID);

            // throw error if not exists
            if (serviceResult == null)
                throw new Exception("No service found for ServiceID requested");

            SpidIdentityResponse result = new SpidIdentityResponse();

            // get all associated services
            List<GetSpidServiceDetailResult> listServices = new List<GetSpidServiceDetailResult>();

            var parentID = serviceResult.ParentServiceID ?? serviceResult.ServiceID;

            // add parent
            listServices.Add(_dal.GetSpidServiceDetail(parentID));

            //add childrens
            foreach (var a in _dal.GetSpidChildServices(parentID))
            {
                listServices.Add(_dal.GetSpidServiceDetail(a.ServiceID));
            }

            // get aidp
            result.AIDP = listServices.First(u => !string.IsNullOrWhiteSpace(u.SpidID)).SpidID;

            // retrieve data from spidbe
            var credentials = GetSpidBEDetails(result.AIDP);

            // if not exists on SPIDBE
            if (credentials == null || !credentials.Any())
            {
                result.Status = "DA ATTIVARE";
                result.StatusID = 2;
            }
            else
            {
                //Update SPIDBE data on delivery database.
                UpdateDeliveryData(listServices, credentials, result.AIDP);

                // get updated info
                serviceResult = _dal.GetSpidServiceDetail(serviceID);

                utentiCredenziali cred = null;

                // get state from OTPMOBILE ( like areaclienti.pec.it )
                if (serviceResult.ParentServiceID == null)
                {
                    cred =
                        credentials.First(c =>
                        c.tipoLivelloSpid.codiceEnum.Equals(tipoLivelloSpidEnum.SPID2)
                        && (c.tipoCredenziale.codiceEnum.Equals(tipoCredenzialeEnum.OTP_MOBILE_NEW) || c.tipoCredenziale.codiceEnum.Equals(tipoCredenzialeEnum.OTP_MOBILE))
                        );
                }
                else
                {
                    // if OTP
                    if (serviceResult.OTPExternatID.HasValue)
                        cred = credentials.First(c => c.idCredenziale.Equals(serviceResult.OTPExternatID));
                    else // if L3
                        cred = credentials.First(c => c.idCredenziale.Equals(serviceResult.L3ExternalId));
                }

                result.StatusID = cred.tipoStatoCredenziale.id;
                result.Status = cred.tipoStatoCredenziale.descrizione.ToUpper();
            }

            return result;
        }

        public List<utentiCredenziali> GetSpidBEDetails(string aidp)
        {
            if (string.IsNullOrWhiteSpace(aidp))
                return null;

            var result = new List<utentiCredenziali>();

            //get data for all levels
            using (var exentricaSpidProvisioningService = ExentricaSpidProvisioningService())
            {
                //Identity
                var res1 = exentricaSpidProvisioningService.GetIdentity(aidp);
                if (res1 != null)
                {
                    result.Add(res1);
                }

                // CREDENTIALS LEVEL 2
                var res2 = exentricaSpidProvisioningService.GetIdentityCredential(aidp, tipoLivelloSpidEnum.SPID2);
                if (res2 != null && res2.Any())
                {
                    result.AddRange(res2);
                }

                // CREDENTIALS LEVEL 3
                var res3 = exentricaSpidProvisioningService.GetIdentityCredential(aidp, tipoLivelloSpidEnum.SPID3);
                if (res3 != null && res3.Any())
                {
                    result.AddRange(res3);
                }
            }

            return result;
        }
    }
}
