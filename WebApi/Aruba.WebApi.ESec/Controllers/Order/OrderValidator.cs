using Aruba.Business.DTO;
using Aruba.Business.DTO.ESecurity;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Esecurity.Interfaces;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ESecurity.Conventions;
using Aruba.Workflow.ESecurity.Conventions.Config;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;


namespace Aruba.WebApi.ESecurity.Controllers.Order
{
    public class OrderValidator : ApiControllerValidatorBase<ESecurityOrder>
    {
        private readonly ISpidBusinessLayer _spidBl;
        private readonly ISpidProvisioningProvider _spidProvider;
        private readonly ISubConservationBL _subConservationBL;

        private readonly string _rootIndividualProductCode;
        private readonly string _rootLegalProductCode;
        private readonly string _rootProfessionalProductCode;
        private readonly string _rootUnderageProductCode;
        private readonly string _spidOtpCategoryCode;
        private readonly string _spidMaxOtpFeatureCode;
        private readonly string _storageGbProductCode;
        private readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        private readonly TECHNO_PEC_ReadModelInterface _technoPecRead;
        private readonly COMM_ReadModelInterface _commReadModelInterface;

        public OrderValidator(
            ISpidBusinessLayer spidBl, 
            ISpidProvisioningProvider provider, 
            ISubConservationBL subConservationBL, 
            ApiControllerBase controller
            ) : base(controller)
        {
            _spidBl = spidBl;
            _spidProvider = provider;
            _subConservationBL = subConservationBL;

            _storageGbProductCode = ConfigurationManager.AppSettings["SubConservation.StorageGbProductCode"];
            _rootIndividualProductCode = ConfigurationManager.AppSettings["Spid.RootIndividualProductCode"];
            _rootLegalProductCode = ConfigurationManager.AppSettings["Spid.RootLegalProductCode"];
            _rootProfessionalProductCode = ConfigurationManager.AppSettings["Spid.RootProfessionalProductCode"];
            _rootUnderageProductCode = ConfigurationManager.AppSettings["Spid.RootUnderageProductCode"];
            _spidOtpCategoryCode = ConfigurationManager.AppSettings["Spid.OtpProductCategoryCode"];
            _spidMaxOtpFeatureCode = ConfigurationManager.AppSettings["Spid.MaxOtpFeatureName"];
            _deliveryReadModelInterface = new DELIVERY_ReadModelInterface(controller.UserContext);
            _technoPecRead = new TECHNO_PEC_ReadModelInterface(controller.UserContext);
            _commReadModelInterface = new COMM_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(ESecurityOrder body)
        {
            //Controller.UserContext
            if (body == null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_BODY_NULL);

            if (body.SpidOrder != null && body.SubConservationOrder != null)
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_MULTIPLE_NOT_ALLOWED);

            var subjectLegalType = SubjectLegalType.Unknown;

            if (body.AnagraphicData.Anagrafica.IDTipoUtenteAnagrafica.HasValue)
                subjectLegalType = _spidBl.ConvertToSubjectLegalType(body.AnagraphicData.Anagrafica.IDTipoUtenteAnagrafica.Value);
            else
            {
                subjectLegalType = _spidBl.GetSubjectLegalTypeID(new SubjectLegalTypeRequest(
                    body.AnagraphicData.Anagrafica.Stato,
                    body.AnagraphicData.Anagrafica.Nome,
                    body.AnagraphicData.DatiAggiuntivi != null ? body.AnagraphicData.DatiAggiuntivi.Cognome : string.Empty,
                    body.AnagraphicData.Anagrafica.CognomeRs,
                    body.AnagraphicData.Anagrafica.CodiceFiscale,
                    body.AnagraphicData.Anagrafica.PartitaIva
                    ));
            }

            if (subjectLegalType.Equals(SubjectLegalType.Unknown) || subjectLegalType.Equals(SubjectLegalType.Other))
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_ORDER_INVALID_ANAGRAPHIC.AddPar(new string[] { subjectLegalType.ToString() }));

            if (body.SubConservationOrder != null)
            {
                if (subjectLegalType == SubjectLegalType.Individual)
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INDIVIDUAL_CANT_BUY_SUBCONS);

                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(null);
                var subConservationServices = deliveryReadModelInterface.GetSubConservationServicesForCustomer(body.AnagraphicData.Anagrafica.IDAnagrafica);

                // fix rinnovi DEV-29327
                if (body.SubConservationOrder.PricingType == PricingType.FirstPurchase)
                {
                    subConservationServices = PurgeCancelledSubconservationOrders(subConservationServices)
                        ?.OrderByDescending(s => s.ServiceID);
                }

                var subConservationService = subConservationServices.FirstOrDefault();

                if (body.SubConservationOrder.ServiceId.HasValue)
                {
                    if (subConservationService == null)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_SERVICE_NOT_PRESENT);

                    if (!subConservationService.ServiceID.Equals(body.SubConservationOrder.ServiceId.Value))
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_SERVICE_NOT_VALID);

                    var subConservationServiceOrders = _technoPecRead.GetSubConservationOrders(subConservationService.ServiceID);

                    if (subConservationServiceOrders.Any(o => !o.FlagEvaso && (o.Annullato == null || !o.Annullato.Value)))
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONSERVATION_RENEW_ALREADY_PRESENT);

                    if (body.SubConservationOrder.RootProductCode != null)
                    {
                        //Renew or renew + upgrade check.
                        if (body.SubConservationOrder.Duration < 1)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONSERVATION_INCONSISTENT_DATA);

                        var itemChildRenew = body.SubConservationOrder.OrderItems.SingleOrDefault(i => i.ProductCode.Equals(_storageGbProductCode) && i.PricingType.Equals(PricingType.Renew));
                        if (itemChildRenew != null && itemChildRenew.Quantity < 1)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONSERVATION_INCONSISTENT_DATA);

                        var itemChildUpgrade = body.SubConservationOrder.OrderItems.SingleOrDefault(i => i.ProductCode.Equals(_storageGbProductCode) && i.PricingType.Equals(PricingType.Upgrade));
                        if (itemChildUpgrade != null && itemChildUpgrade.Quantity != 1)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONSERVATION_INCONSISTENT_DATA);
                    }
                    else
                    {
                        //Upgrade check.
                        var itemChild = body.SubConservationOrder.OrderItems.SingleOrDefault(i => i.ProductCode.Equals(_storageGbProductCode) && i.PricingType.Equals(PricingType.Upgrade));
                        if (itemChild == null || itemChild.Quantity != 1)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONSERVATION_INCONSISTENT_DATA);
                    }
                }
                else if (subConservationService != null)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_SERVICE_ALREADY_PRESENT.AddPar(subConservationService.ServiceID));                
            }

            if (body.SpidOrder != null)
            {
                // CHECK FISCALCODE
                if ((body.SpidOrder.RootProductCode.Equals(_rootIndividualProductCode)
                    || body.SpidOrder.RootProductCode.Equals(_rootProfessionalProductCode))
                   && !string.IsNullOrWhiteSpace(body.AnagraphicData.Anagrafica.CodiceFiscale)
                   && !Utils.FiscalValidator.IsFormalFiscalCodeValid(
                        body.AnagraphicData.Anagrafica.CodiceFiscale,
                        body.AnagraphicData.Anagrafica.Stato, true)
                    )
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INVALID_FISCALCODE);

                //DEV-21342
                // check, for only physical person, if already exists a service with same fiscal code
                var identityTypeRequested = _spidBl.ToIdentityType(body.SpidOrder.RootProductCode);

                if (identityTypeRequested.Equals(Business.DTO.Enums.SpidIdentityType.SPID_IDENTITY_INDIVIDUAL)
                     || identityTypeRequested.Equals(Business.DTO.Enums.SpidIdentityType.SPID_IDENTITY_PROFESSIONAL))
                {
                    // first order
                    if (!body.SpidOrder.SpidIdentityId.HasValue)
                    {
                        // get all AIDP
                        var listOfAidps = _spidProvider.GetListOfAidps(
                            body.AnagraphicData.Anagrafica.CodiceFiscale,
                            _spidBl.ToAidpCustomerType(body.SpidOrder.RootProductCode),
                            new List<Business.DTO.Enums.AidpIdentityStates>()
                            {
                            Business.DTO.Enums.AidpIdentityStates.ATTIVA,
                            Business.DTO.Enums.AidpIdentityStates.SOSPESA,
                            Business.DTO.Enums.AidpIdentityStates.RICHIESTA,
                            Business.DTO.Enums.AidpIdentityStates.RIFIUTATA,
                            });

                        // cycle on aidps
                        if (listOfAidps != null && listOfAidps.Any())
                        {
                            if (listOfAidps.Any(h => h.StateIdentity.HasValue && (
                                            h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.ATTIVA)
                                         || h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.SOSPESA)))
                                )
                            {
                                if (identityTypeRequested.Equals(Business.DTO.Enums.SpidIdentityType.SPID_IDENTITY_INDIVIDUAL))
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT);

                                if (identityTypeRequested.Equals(Business.DTO.Enums.SpidIdentityType.SPID_IDENTITY_PROFESSIONAL))
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_PROFESSIONAL_ALREADY_PRESENT);
                            }
                            else
                            {
                                foreach (var aidp in listOfAidps.Where(h =>
                                               !h.StateIdentity.HasValue
                                             || h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.RICHIESTA)
                                             || h.StateIdentity.Equals(Business.DTO.Enums.AidpIdentityStates.RIFIUTATA))
                                    )
                                {
                                    // check if have a VERIFICA_UNIVOCITA_ID
                                    // if found a aidp that not respect condition, break
                                    if (aidp.Success
                                        && !string.IsNullOrWhiteSpace(aidp.IdentityId)
                                        && _spidProvider.CheckUniquenessIdentity(aidp.IdentityId)
                                    )
                                    {
                                        if (identityTypeRequested.Equals(Business.DTO.Enums.SpidIdentityType.SPID_IDENTITY_INDIVIDUAL))
                                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT);

                                        if (identityTypeRequested.Equals(Business.DTO.Enums.SpidIdentityType.SPID_IDENTITY_PROFESSIONAL))
                                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_PROFESSIONAL_ALREADY_PRESENT);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        CheckAidpDuplicates(body.AnagraphicData.Anagrafica.CodiceFiscale, body.SpidOrder.RootProductCode);
                    }
                }
                else if(identityTypeRequested.Equals(Business.DTO.Enums.SpidIdentityType.SPID_IDENTITY_LEGAL) 
                    && body.SpidOrder.SpidIdentityId.HasValue)
                {
                    CheckAidpDuplicates(body.AnagraphicData.Anagrafica.CodiceFiscale, body.SpidOrder.RootProductCode);
                }
                //DEV-21342
                var spidServiceListAll = _deliveryReadModelInterface.GetSpidIdentityServicesForCustomer(body.AnagraphicData.Anagrafica.IDAnagrafica, true).ToList();
                var spidServiceList = spidServiceListAll?.Where(x => x.ServiceStatusID != 10).ToList(); // Non include i cancellati
                var spidServiceIndividual = spidServiceList?.Where(x => x.SpidIdentityTypeCode == _rootIndividualProductCode).FirstOrDefault();
                var spidServiceLegal = spidServiceList?.Where(x => x.SpidIdentityTypeCode == _rootLegalProductCode).FirstOrDefault();
                var spidServiceProfessional = spidServiceList?.Where(x => x.SpidIdentityTypeCode == _rootProfessionalProductCode).FirstOrDefault();
                var spidServiceUnderage = spidServiceList?.Where(x => x.SpidIdentityTypeCode == _rootUnderageProductCode);
                var spidServiceUnderageDeleted = spidServiceListAll?.Where(x => x.SpidIdentityTypeCode == _rootUnderageProductCode && x.ServiceStatusID == 10);

                string spidPriceListCode = OrderHelper.SpidDefaultPriceListCode;
                //Check convention
                var conventionCode = body.SpidOrder.ConventionCode;
                if (!string.IsNullOrEmpty(conventionCode))
                {
                    var conventionData = _commReadModelInterface.GetConventionData(conventionCode, DateTime.Now.Date);
                    if (conventionData != null && conventionData.Any())
                    {
                        spidPriceListCode = conventionData.FirstOrDefault().PriceListCode;

                        var serviceTypeId = (int)Business.DTO.Enums.ServiceType.SPID;
                        var customerEmail = body.AnagraphicData.Anagrafica.Email;

                        #region SOLUZIONE INTERNA A ONE ARCH
                        var ownerData = new OwnerData() {
                            Email = customerEmail 
                        };

                        // istanziamo la factory che raccoglie le logiche di validazione delle convenzioni
                        var conventionCheckerFactory = new ConventionCheckerFactory();

                        // recuperiamo la configurazione per la calidazione della convenzione Prysmian
                        var sectionName = PrysmianConventionConfigurationSection.Name;
                        var configSection = ConfigurationManager.GetSection(sectionName);
                        var checkerConfig = (PrysmianConventionConfigurationSection)configSection;

                        // Aggiungiamo il validatore Prysmian alla factory
                        conventionCheckerFactory.AddConventionChecker(new ConventionCheckerPrysmian(checkerConfig));

                        // verifichiamo la validità della convenzione per la richiesta
                        var res = new ConventionManager(conventionCheckerFactory, _commReadModelInterface).CheckUserEnabledToConvention(serviceTypeId, conventionCode, ownerData);

                        if (!res.Success)
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_CONVENTION_CUSTOMER_EMAIL_NOT_VALID.AddPar(new[] { customerEmail, conventionCode }));
                        #endregion SOLUZIONE INTERNA A ONE ARCH

                    }
                    else
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_CONVENTION_NOT_FOUND);
                }

                //Loading catalog

                var catalog = _commReadModelInterface.GetCatalog(null, "Aruba", "SPID", false, null, spidPriceListCode);

                //Checking collision spidSelectedType<->SubjectType
                if ((body.SpidOrder.RootProductCode == _rootIndividualProductCode || body.SpidOrder.RootProductCode == _rootProfessionalProductCode) && subjectLegalType == SubjectLegalType.Company_Business)
                {
                    //Check if user can select LegalProductRoot
                    bool canPurchaseLegal = catalog.Products.Any(x => x.ProductCode == _rootLegalProductCode);
                    //Controllo del messaggio: è diverso in base al fatto che il catalog contenga spid business
                    //il messaggio viene mostrato sul frontend è può essere fuorviante
                    if (canPurchaseLegal)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INDIVIDUAL_CANT_BUY_LEGAL_BUNDLE);
                    else
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_INDIVIDUAL_LEGAL_NOT_ENABLED);
                }
                else if (body.SpidOrder.RootProductCode == _rootLegalProductCode && (subjectLegalType == SubjectLegalType.Individual || subjectLegalType == SubjectLegalType.IndividualBusiness || subjectLegalType == SubjectLegalType.Freelance))
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_LEGAL_CANT_BUY_LEGAL_BUNDLE);

                var identityProduct = catalog.Products.FirstOrDefault(p => p.ProductCode == body.SpidOrder.RootProductCode);
                var maxOtpQuantityFeature = identityProduct.ProductFeatures.FirstOrDefault(f => f.ProductFeatureCode == _spidMaxOtpFeatureCode);

                // valido univocità dei nomi inseriti in subaccount
                // renderlo slegato da minori e fare un controllo su spidServiceListAll
                if (body.SubAccount != null && spidServiceUnderage != null && spidServiceUnderage.Any(x => x.SpidSubAccountName != null && x.SpidSubAccountName.Equals(body.SubAccount.Nome, StringComparison.InvariantCultureIgnoreCase)))
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_UNDERAGE_ALREADY_PRESENT);

                //Upselling Or Renew
                if (body.SpidOrder.SpidIdentityId.HasValue)
                {
                    var spidService = spidServiceList
                        ?.Where(x => x.SpidIdentityTypeCode == body.SpidOrder.RootProductCode
                        && (!body.SpidOrder.RootProductCode.Equals(_rootUnderageProductCode, StringComparison.InvariantCultureIgnoreCase)
                            || x.ServiceID.Equals(body.SpidOrder.SpidIdentityId)))
                        .FirstOrDefault();

                    if (spidService == null || body.SpidOrder.SpidIdentityId.Value != spidService.ServiceID)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_TO_UPSELLING_NOT_VALID.AddPar(spidService.ServiceID));

                    if (spidService.SpidIdentificationTypeCode == body.SpidOrder.IdentityRecognitionSelectedCode && body.SpidOrder.OrderItems.Any(oi => oi.ProductCode == spidService.SpidIdentificationTypeCode))
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IDENTIFICATIONTYPE_ALREADY_PRESENT.AddPar(spidService.ServiceID, body.SpidOrder.IdentityRecognitionSelectedCode));

                    // si fa un ulteriore controllo sugli items, perché il metodo di riconoscimento su delivery viene aggiornato solo quando viene provisionato
                    // così si evita l'acquisto di un riconoscimento già acquistato, ma non ancora provisionato.
                    if (_spidBl.HasAlreadyBoughtArticle(spidService.ServiceID, body.SpidOrder.IdentityRecognitionSelectedCode))
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IDENTIFICATIONTYPE_ALREADY_PRESENT.AddPar(spidService.ServiceID, body.SpidOrder.IdentityRecognitionSelectedCode));

                    // get data from spidbe provider
                    Business.DTO.ExternalServices.Exentrica.Spid spidUpdated = null;
                    try
                    {
                        var identificationType = _spidBl.GetSpidIdentificationTypeFromParentServiceID(spidService.ParentServiceID ?? spidService.ServiceID);
                        spidUpdated = _spidProvider.GetEntireSpidService(spidService.SpidIdentityId, identificationType);
                    }
                    catch (Exception ex)
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_GET_FROM_EXT_PROVIDER.AddPar(ex.Message, ex.StackTrace));
                    }

                    if (maxOtpQuantityFeature != null)
                    {
                        var maxOtpQuantity = Convert.ToInt32(maxOtpQuantityFeature.Value);
                        var spidOtps = _spidBl.GetSpidOtpServiceDetails(body.AnagraphicData.Anagrafica.IDAnagrafica);

                        foreach (var item in body.SpidOrder.OrderItems)
                        {
                            //Renew item
                            if (item.Renew_ServiceID.HasValue && item.Renew_ServiceID > 0)
                            {
                                int checkServiceID = item.Renew_ServiceID.Value;
                                int? checkArticleID = _spidBl.GetTechnorailArticleIdByCommSysProductCode(item.ProductCode);

                                //check if there are locking codition
                                var checkResult = _spidBl.GetSpidRenewLockingConditions(checkServiceID, checkArticleID, spidUpdated);

                                if (checkResult.IdentityOrderToProcessExist)
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_RENEW_LOCKING_CONDITION.AddPar(checkResult.IdentityLockingOrder));

                                if (checkResult.ArticleOrderToProcessExist)
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_RENEW_LOCKING_CONDITION.AddPar(checkResult.ArticleLockingOrder));
                            }
                            else
                            {
                                //Upselling
                                var catalogProd = catalog.Products.FirstOrDefault(p => p.ProductCode == item.ProductCode);

                                // check if product exists into catalog
                                if (catalogProd != null && catalogProd.CategoryCode == _spidOtpCategoryCode)
                                {
                                    var otpService = spidOtps.Where(o => o.SpidOtpCode == item.ProductCode && o.ParentServiceID.Equals(spidService.ServiceID));
                                    int countOTP = otpService == null ? 0 : otpService.Count();
                                    if ((item.Quantity + countOTP) > maxOtpQuantity)
                                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_OTP_QUANTITY_NOT_VALID);
                                }
                            }
                        }
                    }

                    // if is renew than check renewability data from spidBE
                    if (body.SpidOrder.IsIdentityRenew
                        && (spidUpdated.SpidIdentityRenewabilityData == null || !spidUpdated.SpidIdentityRenewabilityData.IsRenewable))
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_LOADIDENTITYEXTRAINFO_DATA.AddPar(body.SpidOrder.SpidIdentityId.Value, spidUpdated.SpidIdentityRenewabilityData.RenewType.Description));
                    }

                }
                else
                {
                    //First purchase individual e professional, added underage
                    // se ho spid personal posso acquistare spid_professional
                    // se ho spid_professional posso acquistare spid_personal
                    // se ho spid_professional e spid_personal posso acquistare soltanto spid minori

                    // ACQUISTO SPID INDIVIDUAL MA SPID INDIVIDUAL PRESENTE
                    if (body.SpidOrder.RootProductCode == _rootIndividualProductCode && spidServiceIndividual != null)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_ALREADY_PRESENT.AddPar(spidServiceList.Select(x => x.ServiceID.ToString()).Aggregate((p, s) => p + "," + s)));

                    // ACQUISTO SPID PROFESSIONAL MA SPID PROFESSIONAL PRESENTE
                    if (body.SpidOrder.RootProductCode == _rootProfessionalProductCode && spidServiceProfessional != null)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_PROFESSIONAL_ALREADY_PRESENT.AddPar(spidServiceList.Select(x => x.ServiceID.ToString()).Aggregate((p, s) => p + "," + s)));

                    // SPID MINORI DEVE AVERE UNO SPID PERSONALE O PREOFESSIONALE ATTIVO
                    if (body.SpidOrder.RootProductCode == _rootUnderageProductCode && spidServiceIndividual == null && spidServiceProfessional == null)
                    {
                        if (spidServiceUnderageDeleted != null && spidServiceUnderageDeleted.Any()) // Spid revocato
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_UNDERAGE_NOPREREQUISITES_DELETED.AddPar(spidServiceList.Select(x => x.ServiceID.ToString()).Aggregate((p, s) => p + "," + s)));
                        else if (!string.IsNullOrEmpty(body.SubAccount.ParentIdentityId))
                        {

                            //acquisto da canale partner, valido prerequisiti acquisto spid minore

                            var listOfIndividual = _spidProvider.GetListOfAidps(
                                body.AnagraphicData.Anagrafica.CodiceFiscale,
                                Business.DTO.Enums.AidpCustomerType.Individual,
                                new List<Business.DTO.Enums.AidpIdentityStates>()
                                {
                                    Business.DTO.Enums.AidpIdentityStates.ATTIVA,
                                    Business.DTO.Enums.AidpIdentityStates.SOSPESA
                                })
                                .Where(x => x.IdentityId == body.SubAccount.ParentIdentityId);

                            var listOfProfessional = _spidProvider.GetListOfAidps(
                               body.AnagraphicData.Anagrafica.CodiceFiscale,
                               Business.DTO.Enums.AidpCustomerType.Professional,
                               new List<Business.DTO.Enums.AidpIdentityStates>()
                               {
                                    Business.DTO.Enums.AidpIdentityStates.ATTIVA,
                                    Business.DTO.Enums.AidpIdentityStates.SOSPESA
                               })
                                .Where(x => x.IdentityId == body.SubAccount.ParentIdentityId);

                            if (!listOfIndividual.Any() && !listOfProfessional.Any())
                                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_UNDERAGE_NOPREREQUISITES.AddPar(spidServiceList.Select(x => x.ServiceID.ToString()).Aggregate((p, s) => p + "," + s)));
                        }
                        else

                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_UNDERAGE_NOPREREQUISITES.AddPar(spidServiceList.Select(x => x.ServiceID.ToString()).Aggregate((p, s) => p + "," + s)));

                    }
                    else if (body.SpidOrder.RootProductCode == _rootUnderageProductCode)
                    {
                        if (body.SubAccount == null || string.IsNullOrEmpty(body.SubAccount.Nome))
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_UNDERAGE_MISSING_SUBACCOUNT.AddPar(spidServiceList.Select(x => x.ServiceID.ToString()).Aggregate((p, s) => p + "," + s)));
                    }


                    //First purchase legal
                    // sto acquistando un secondo spid dello spesso tipo
                    if (spidServiceLegal != null && body.SpidOrder.RootProductCode == _rootLegalProductCode)
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_SERVICE_LEGAL_ALREADY_PRESENT.AddPar(spidServiceLegal.ServiceID));

                    if (maxOtpQuantityFeature != null)
                    {
                        var maxOtpQuantity = Convert.ToInt32(maxOtpQuantityFeature.Value);

                        foreach (var item in body.SpidOrder.OrderItems)
                        {
                            var catalogProd = catalog.Products.FirstOrDefault(p => p.ProductCode == item.ProductCode);

                            if (catalogProd != null && catalogProd.CategoryCode == _spidOtpCategoryCode)
                            {
                                if (item.Quantity > maxOtpQuantity)
                                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_OTP_QUANTITY_NOT_VALID);
                            }
                        }
                    }
                }

            }

        }

        private void CheckAidpDuplicates(string fiscalCode, string customerType)
        {
            if (string.IsNullOrWhiteSpace(fiscalCode) || string.IsNullOrWhiteSpace(customerType))
            {
                return;
            }

            var listOfAidps = _spidProvider.GetListOfAidps(
                            fiscalCode,
                            _spidBl.ToAidpCustomerType(customerType),
                            new List<Business.DTO.Enums.AidpIdentityStates>()
                            {
                            Business.DTO.Enums.AidpIdentityStates.ATTIVA,
                            Business.DTO.Enums.AidpIdentityStates.SOSPESA,
                            });

            // more than 1 identity for the same tax code. Not ok!
            if (listOfAidps != null && listOfAidps.Count > 1)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SPID_IDENTITY_ALREADY_ASSOCIATED_WITH_TAX_CODE);
            }
        }

        private IEnumerable<Business.ReadModel.GetSubConservationServiceResult> PurgeCancelledSubconservationOrders(
                IEnumerable<Business.ReadModel.GetSubConservationServiceResult> subConservationServices)
        {
            if ( subConservationServices == null 
             || !subConservationServices.Any())
                return null;

            var servicesWithCancelledOrder = _subConservationBL.GetCancelledSubConservationServices(subConservationServices.Select(s => s.ServiceID).Distinct());
           
            if (servicesWithCancelledOrder.Any())            
                return subConservationServices.Where(s => !servicesWithCancelledOrder.Contains(s.ServiceID));

            return subConservationServices;
            
        }

    }
}