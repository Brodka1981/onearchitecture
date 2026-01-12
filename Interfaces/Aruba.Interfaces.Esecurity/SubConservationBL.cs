using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Esecurity.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace Aruba.Interfaces.Esecurity
{
    public class SubConservationBL : BusinessLayer, ISubConservationBL
    {
        private readonly string RootCategoryCode;
        private readonly string SubConservationDefaultPriceListCode;


        public SubConservationBL(UserContext userContext) : base(userContext)
        {
            SubConservationDefaultPriceListCode = ConfigurationManager.AppSettings["SubConservation.DefaultPriceListCode"];
            RootCategoryCode = ConfigurationManager.AppSettings["SubConservation.RootProductCategoryCode"];

            _classOfService = Business.DTO.Enums.ClassOfService.SubConservation;
            _automaticConfig = Business.ReadModel.Enums.ServiziAddebitiAutomaticiConfig.ConservazioneSostitutiva;
            _automaticServiceType = Business.ReadModel.Enums.ServiceType.ConservazioneSostitutiva;
        }

        public IEnumerable<int> GetCancelledSubConservationServices(IEnumerable<int> serviceIds)
        {
            return _technoCommReadOnly.GetCancelledSubConservationServices(serviceIds);
        }

        public IEnumerable<Business.ReadModel.TECHNORAIL.ESecurity.SubConservation.SuspendReminder> SuspendedReminderGet(int serviceID, int? idTypeComunication)
        {
            var suspended = _sm.GetTechnorailSecService().SospensioneComunicazioniConservazioneGet(new ServiceReferences.TechnorailSec.SospensioneComunicazioniConservazioneRequest()
            {
                IdService = serviceID,
                IdTypeComunication = idTypeComunication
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

        public bool SuspendedReminderRemove(int serviceID)
        {
            var suspended = _sm.GetTechnorailSecService().SospensioneComunicazioniConservazioneDelete(serviceID);
            return suspended != null && suspended.Success;
        }

        public IEnumerable<ServiceResult> GetServicesExpiringInDate(int expireDaysLeft, int expireDaysRight, string overrideStatuses)
        {
            return GetServicesExpiringInDate((int)_classOfService, expireDaysLeft, expireDaysRight, overrideStatuses);
        }

        public IEnumerable<CustomerSubConservationOrder> GetSubConservationOrders(int serviceId)
        {
            return _technoReadOnly.GetSubConservationOrders(serviceId);
        }

        public Business.DTO.TECHNORAIL.ServizioAddebitoAutomatico GetServizioAddebitoAutomatico(int serviceID)
        {
            return _technoReadService.GetServizioAddebitoAutomatico((int)_automaticServiceType, serviceID);
        }

        public GetSubConservationServiceResult GetSubConservationService(int serviceId, bool includeDeleted = false)
        {
            return _deliveryReadModel.GetSubConservationService(serviceId, includeDeleted);
        }

        public CustomerInfoContactData GetAnagraficaDetails(int anagraficaID)
        {
            return _technoCustReadmodelInterface.GetAnagraficaDetails(anagraficaID);
        }

        public Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetServiziAddebitiAutomaticiConfig()
        {
            return base.GetServiziAddebitiAutomaticiConfig(_automaticConfig);
        }

        public bool UpdateAutomaticConfig(DateTime date)
        {
            return base.UpdateAutomaticConfig(_automaticConfig, date);
        }

        public Catalog GetCatalog()
        {
            return _commReadModelInterface.GetCatalog(null, ArubaCompany, RootCategoryCode, false, null, SubConservationDefaultPriceListCode);
        }

        /// <summary>
        /// for each service, get first order or last renew orders provisioned from any serviceid   
        /// </summary>
        /// <param name="serviceIDs"></param>
        /// <returns></returns>
        public List<LastOrderRenewOfServiceID> GetLastOrderProvisionedByIDServices(List<int> serviceIDs)
        {
            List<LastOrderRenewOfServiceID> result = null;

            if (serviceIDs != null && serviceIDs.Any())
            {
                // get first order or last renew orders provisioned from any serviceid               
                var res = _technoReadService.GetOrdersByIDServices(string.Join(",", serviceIDs.Select(x => x.ToString()).ToArray()));
                if (res != null && res.Any())
                {
                    result = new List<LastOrderRenewOfServiceID>();
                    res.ForEach(i => result.Add(new LastOrderRenewOfServiceID(i.ServiceID.Value, i.IDOrdine, i.Durata)));
                }
            }

            return result;
        }

        public IEnumerable<GetSubConservationServiceResult> GetSubConservationServicesForCustomer(int customerId, bool includeDeleted = false)
        {
            return _deliveryReadModel.GetSubConservationServicesForCustomer(customerId, includeDeleted);
        }
    }
}
