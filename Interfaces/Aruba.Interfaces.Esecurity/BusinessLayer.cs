using Aruba.Business.DTO.ESecurity;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.Interfaces.Esecurity
{
    public class BusinessLayer
    {
        private bool transactionTechnoOpen;
        protected readonly int IT_FISCALCODE_LENGTH;
        protected readonly int IT_VAT_MIN_LENGTH;
        protected readonly int IT_VAT_MAX_LENGTH;
        protected readonly string IT_STATE_CODE;
        protected readonly string ArubaCompany;
        protected readonly UserContext _userContext;
        protected readonly TECHNO_CUST_ReadModelInterface _technoCustReadmodelInterface;
        protected readonly DELIVERY_ReadModelInterface _deliveryReadModel;
        protected readonly TECHNO_COMM_ModelInterface _technoComm;
        protected readonly TECHNO_COMM_ReadModelInterface _technoCommReadOnly;
        protected readonly TECHNO_PEC_ReadModelInterface _technoReadOnly;
        protected readonly TECHNO_SERV_ReadModelInterface _technoReadService;
        protected readonly TECHNO_SERV_ModelInterface _technoService;
        protected readonly COMM_ReadModelInterface _commReadModelInterface;
        protected readonly Payment_ModelInterface _paymentInterface;
        protected readonly ServiceReferences.ServiceManager _sm;
        protected Business.DTO.Enums.ClassOfService _classOfService;
        protected ServiziAddebitiAutomaticiConfig _automaticConfig;
        protected ServiceType _automaticServiceType;

        public BusinessLayer()
        {
            ArubaCompany = "Aruba";
            IT_STATE_CODE = "IT";
            IT_FISCALCODE_LENGTH = 16;
            IT_VAT_MIN_LENGTH = 11;
            IT_VAT_MAX_LENGTH = 13;
            transactionTechnoOpen = false;
        }

        public BusinessLayer(UserContext userContext) : this()
        {
            if (userContext == null)
                throw new ArgumentNullException(nameof(userContext));
            _userContext = userContext;

            _technoCustReadmodelInterface = new TECHNO_CUST_ReadModelInterface(_userContext);
            _deliveryReadModel = new DELIVERY_ReadModelInterface(_userContext);
            _technoCommReadOnly = new TECHNO_COMM_ReadModelInterface(_userContext);
            _technoReadOnly = new TECHNO_PEC_ReadModelInterface(_userContext);
            _technoReadService = new TECHNO_SERV_ReadModelInterface(_userContext);
            _technoService = new TECHNO_SERV_ModelInterface(_userContext);
            _commReadModelInterface = new COMM_ReadModelInterface(_userContext);
            _technoComm = new TECHNO_COMM_ModelInterface(_userContext);
            _paymentInterface = new Payment_ModelInterface(_userContext);
            _sm = new ServiceReferences.ServiceManager();
        }

        public decimal AddVatToPrice(decimal price)
        {
            decimal vatValue = Convert.ToDecimal(ConfigurationManager.AppSettings["ESecurity.VatRate"]);
            decimal vatValuePrice = price * (1 + vatValue / 100);
            return Math.Round(vatValuePrice, 2);
        }

        public int GetLoginID(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentNullException("login");

            int? loginID = _technoCustReadmodelInterface.GetLoginFromAnagrafica(login);

            if (!loginID.HasValue)
                throw new Exception(string.Format("Unable to retrieve loginID for login: {0}", login));

            return loginID.Value;
        }

        public SubjectLegalType GetSubjectLegalTypeID(SubjectLegalTypeRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            bool hasName = !string.IsNullOrWhiteSpace(request.Name);                 //Anagrafica.Nome
            bool hasSurname = !string.IsNullOrWhiteSpace(request.Surname);           //AnagraficaDatiAggiuntivi.Cognome
            bool hasBusinessName = !string.IsNullOrWhiteSpace(request.Businessname); //Anagrafica.CognomeRs
            bool hasCF = !string.IsNullOrWhiteSpace(request.Fiscalcode);             //Anagrafica.CodiceFiscale
            bool hasVat = !string.IsNullOrWhiteSpace(request.Vat);                   //Anagrafica.PartitaIva
            bool hasState = !string.IsNullOrWhiteSpace(request.ResidenceState);
            bool IsItalian = hasState && request.ResidenceState.ToUpperInvariant().Equals(IT_STATE_CODE);
            bool correctCF = hasCF
                && request.Fiscalcode.Length.Equals(IT_FISCALCODE_LENGTH)
                && Utils.FiscalValidator.IsFormalFiscalCodeValid(request.Fiscalcode, request.ResidenceState.ToUpperInvariant(), IsItalian);

            // il valore di cf, qualora il profilo fosse una azienda, è o equivalente alla piva oppure rispetta le regole sintattiche delle piva
            bool cfIsVat = hasCF && (request.Fiscalcode.Length.Equals(IT_VAT_MIN_LENGTH) || request.Fiscalcode.Length.Equals(IT_VAT_MAX_LENGTH));

            if (IsItalian)
            {
                if (hasName && (hasSurname || hasBusinessName) && correctCF && !hasVat)
                    return SubjectLegalType.Individual;

                if (hasName && hasBusinessName && correctCF && hasVat)
                    return hasSurname ? SubjectLegalType.IndividualBusiness : SubjectLegalType.Freelance;

                if (!hasName && !hasSurname && hasBusinessName && hasVat)
                {
                    if (correctCF)
                        return SubjectLegalType.IndividualBusiness;

                    if (!hasCF || cfIsVat)
                        return SubjectLegalType.Company_Business;

                }
            }
            else if (hasState)
            {
                if (!hasVat)
                    return SubjectLegalType.Individual;
                else if (hasCF)
                    return SubjectLegalType.Freelance;
                else
                    return SubjectLegalType.Company_Business;
            }

            return SubjectLegalType.Unknown;

        }

        public SubjectLegalType ConvertToSubjectLegalType(int type)
        {
            switch (type)
            {
                case 0:
                    return SubjectLegalType.Other;
                case 1:
                    return SubjectLegalType.Individual;
                case 2:
                    return SubjectLegalType.Freelance;
                case 3:
                    return SubjectLegalType.Company_Business;
                case 4:
                    return SubjectLegalType.IndividualBusiness;
                default:
                    return SubjectLegalType.Unknown;
            }
        }

        public bool ExistsFiscalCode(string fiscalCode)
        {
            return _technoCustReadmodelInterface.ExistsFiscalCode(fiscalCode);
        }

        public bool ExistsVatNumber(string vatCode, string countryCode)
        {
            return _technoCustReadmodelInterface.ExistsVatNumber(vatCode, countryCode);
        }

        public List<string> GetLoginsByAnagraphicID(int idAnagraphic)
        {
            return _technoCustReadmodelInterface.GetLoginsByIdAnagrafica(idAnagraphic);
        }

        public CustomerResult GetCustomerByID(int idAnagraphic)
        {
            return _technoCustReadmodelInterface.GetCustomerByID(idAnagraphic);
        }

        /// <summary>
        /// Get Anagrafica that has fiscalCode or vatCode or both
        /// </summary>
        /// <param name="fiscalCode">string</param>
        /// <param name="vatCode">string</param>
        /// <returns>Aruba.Business.ReadModel.Anagrafica</returns>
        public Anagrafica GetAnagraphic(string fiscalCode, string vatCode)
        {
            if (string.IsNullOrWhiteSpace(fiscalCode) && string.IsNullOrWhiteSpace(vatCode))
                throw new ArgumentNullException("Inputs is null or whitespace");

            Business.ReadModel.Anagrafica anagraphics;

            // check with vatCode
            if (string.IsNullOrWhiteSpace(fiscalCode))
                // use this because the USP search into fields "CodFisPi" and "PartitaIva"
                anagraphics = _technoCustReadmodelInterface.GetAnagraficaByPIVA(vatCode.RemoveWhitespacesSmart());
            else
            {

                // use this because the USP search into fields "CodiceFiscale"
                anagraphics = _technoCustReadmodelInterface.GetAnagraficaByCodiceFiscaleExt(
                    vatCode.RemoveWhitespacesSmart(),
                    fiscalCode.RemoveWhitespacesSmart(),
                    !string.IsNullOrWhiteSpace(vatCode)
                    ? 2 // search with fiscalCode and vatcode
                    : 1  // search with fiscalCode
                    );

                if (anagraphics != null
                    && !string.IsNullOrWhiteSpace(fiscalCode)
                    && !string.IsNullOrWhiteSpace(anagraphics.CodiceFiscale)
                    && !anagraphics.CodiceFiscale.RemoveWhitespacesSmart().Equals(fiscalCode)
                    )
                    throw new Exception("FiscalCode passed is different from current data.");
            }

            return anagraphics;
        }

        public List<Business.ReadModel.TECHNORAIL.ESecurity.SubConservation.SuspendReminder> GetSuspendedReminder(int serviceID)
        {
            var suspended = _sm.GetTechnorailSecService().SospensioneComunicazioniConservazioneGet(new ServiceReferences.TechnorailSec.SospensioneComunicazioniConservazioneRequest()
            {
                IdService = serviceID,
                IdTypeComunication = null
            });

            if (suspended != null
             && suspended.Success
             && suspended.Value != null
             && suspended.Value.Any()
            )
            {
                var res = new List<Business.ReadModel.TECHNORAIL.ESecurity.SubConservation.SuspendReminder>();
                foreach (var item in suspended.Value)
                {
                    res.Add(new Business.ReadModel.TECHNORAIL.ESecurity.SubConservation.SuspendReminder(
                        idComunicationType: item.IdTipoComunicazione,
                        login: item.Login,
                        pec: item.Pec
                    ));
                }

                return res;
            }

            return null;
        }

        public bool RemoveSuspendedReminder(int serviceID)
        {
            var suspended = _sm.GetTechnorailSecService().SospensioneComunicazioniConservazioneDelete(serviceID);
            return suspended != null && suspended.Success;
        }

        public IEnumerable<ServiceResult> GetServicesExpiringInDate(int classOfServiceId, int expireDaysLeft, int expireDaysRight, string overrideStatuses)
        {
            return _deliveryReadModel.GetServicesExpiringInDate(classOfServiceId, expireDaysLeft, expireDaysRight, overrideStatuses);
        }

        public Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico GetServizioAddebitoAutomatico(int serviceType, int serviceID)
        {
            return _technoReadService.GetServizioAddebitoAutomatico(serviceType, serviceID);
        }

        public void BeginTechnoModelTran()
        {
            if (!transactionTechnoOpen)
            {
                _technoReadService.BeginTransaction();
                transactionTechnoOpen = true;
            }
        }

        public void CommitTechnoModelTran()
        {
            if (transactionTechnoOpen)
            {
                _technoService.CommitTransaction();
                transactionTechnoOpen = false;
            }
        }

        public void RollBackTechnoModelTran()
        {
            if (transactionTechnoOpen)
            {
                _technoService.RollbackTransaction();
                transactionTechnoOpen = false;
            }
        }

        protected Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig(ServiziAddebitiAutomaticiConfig config)
        {
            return _technoReadService.GetAutomaticConfig((int)config);
        }

        protected bool UpdateAutomaticConfig(ServiziAddebitiAutomaticiConfig config, DateTime date)
        {
            return _technoService.UpdateAutomaticConfig((int)config , date);
        }

        public Dictionary<string, int> GetProductTechnorailMappingArticleIDs(List<string> productCodes)
        {
            return _commReadModelInterface.GetProductTechnorailMappingArticleIDs(productCodes);
        }

        public List<RegionITA> GetITRegions()
        {
            return _technoReadOnly.GetRegions();
        }

        public List<ProvinceITA> GetProvince(int? regionID, bool includeCancelled)
        {
            return _technoReadOnly.GetProvince(regionID, includeCancelled);
        }

        public List<CityITA> GetCity(int? provinceID, bool includeCancelled)
        {
            return _technoReadOnly.GetCity(provinceID, includeCancelled);
        }

        protected List<UnpayedOrderByIDArtAndIDServices> GetUnpayedOrderByIDArtAndIDServices(int serviceType, List<int> services, int idArticoloOrder)
        {
            var res = _technoReadService.GetUnpayedOrderByIDArtAndIDServices(serviceType, string.Join(",", services.Select(x => x.ToString()).Distinct()), idArticoloOrder);
            if (res == null || !res.Any())
                return null;

            var result = new List<UnpayedOrderByIDArtAndIDServices>();

            foreach (var item in res.Where(a => a.ServiceID.HasValue).OrderBy(b => b.ServiceID))
                result.Add(new UnpayedOrderByIDArtAndIDServices() { HasOrderRenew = item.HasOrderRenew, OrderId = item.IdOrdine, ServiceID = item.ServiceID.Value });

            return result;

        }

        public List<UnprovisionedOrdersByIDArtAndIDServices> GetUnprovisionedOrdersByIDArtAndIDServices(List<int> services, int idArticoloOrder)
        {
            var res = _technoReadService.GetUnprovisionedOrdersByIDArtAndIDServices(string.Join(",", services.Select(x => x.ToString()).Distinct()), idArticoloOrder);
            if (res == null || !res.Any())
                return null;

            var result = new List<UnprovisionedOrdersByIDArtAndIDServices>();

            foreach (var item in res)
                result.Add(new UnprovisionedOrdersByIDArtAndIDServices() { OrderID = item.IdOrdine, ServiceID = item.ServiceID });

            return result;
        }

        public void InsertNotDuplicatedNote(int iDTabServizio, string serviceTabName, string noteText, string operatore)
        {
            _technoComm.InsertNotDuplicatedNote(iDTabServizio, serviceTabName, noteText, operatore);
        }

        public CustomerInfoContactData GetAnagraficaDetails(int anagraficaID)
        {
            return _technoCustReadmodelInterface.GetAnagraficaDetails(anagraficaID);

        }

        public bool CheckOrderIsNotPayed(string orderId)
        {
            return _paymentInterface.CheckOrderIsNotPayed(orderId, null);
        }

        public bool CancelOrder(int orderId)
        {
            var response = _technoComm.CancelOrder(orderId);

            return response != null && response.ReturnValue.Equals(1);
        }

        public ESecurityCancellationMailDetails GetESecurityCancellationMailDetails(int orderId)
        {
            return _technoReadOnly.GetESecurityCancellationMailDetails(orderId);
        }

        public OrderTotal GetOrderTotal(string orderID)
        {
           return _technoCommReadOnly.GetOrderTotal(orderID);
        }

    }
}
