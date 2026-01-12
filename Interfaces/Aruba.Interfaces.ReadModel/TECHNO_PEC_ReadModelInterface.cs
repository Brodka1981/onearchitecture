using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Business.ReadModel.Enums;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Aruba.Provisioning.Gateway;
using Aruba.Business.DTO.ESecurity;
using System.Data.Entity.Infrastructure;

namespace Aruba.Interfaces.ReadModel
{
    public class TECHNO_PEC_ReadModelInterface : ModelInterfaceBase
    {
        readonly ArubaTechnorailDAL _dal = new ArubaTechnorailDAL();
        public TECHNO_PEC_ReadModelInterface(UserContext userContext) : base(userContext) { }

        public SubConservationServiceData GetSubConservationService(int idCustomer)
        {
            SubConservationServiceData result;

            var deliveryDal = new ArubaDeliveryReadDAL();
            var scs = deliveryDal.Context.GetSubConservationServiceForCustomer(idCustomer).SingleOrDefault();

            if (scs != null)
            {
                result = new SubConservationServiceData()
                {
                    ServiceID = scs.ServiceID,
                    IdServiceState = scs.ServiceStatusID,
                    ServiceStateDesc = scs.Name,
                    ExpireDate = scs.ExpiresOnUtc,
                    LoginID = scs.LoginID,
                    Login = scs.Login,
                    UserName = scs.UserName
                };
            }
            else
            {
                return null;
            }

            var orders = _dal.ArubaTechnorailContext.USP_SubConservation_GetOrders(scs.ServiceID);

            if (orders != null)
            {
                result.Orders = orders.Select(order => new CustomerSubConservationOrder()
                {
                    IdOrdine = order.IDOrdine,
                    IdArticolo_Ordine = order.IDArticolo_Ordine,
                    DataOrdine = order.DataOrdine,
                    DataScadenzaOrdine = order.DataScadenzaOrdine,
                    Annullato = order.Annullato,
                    ServiceId = order.ServiceID,
                    Costo = order.Costo,
                    MaxDurata = order.Durata,
                    FlagEvaso = order.FlagEvaso,
                    DataEvasione = order.DataEvasione,
                    Rinnovo = order.Rinnovo.GetValueOrDefault(),
                    IdPagamento = order.IDPagamento,
                    IdTipoPagamenti = order.IDTipoPagamenti,
                    IdTipoConversione = order.IDTipoConversione,
                    IdTipoVendita = order.IDTipoVendita,
                    IdAnagrafica = order.IDAnagrafica
                }).ToList();
            }

            return result;
        }

        public List<CustomerSubConservationOrder> GetSubConservationOrders(int serviceId)
        {
            var orders = _dal.ArubaTechnorailContext.USP_SubConservation_GetOrders(serviceId);
            if (orders != null)
            {
                return orders.Select(order => new CustomerSubConservationOrder()
                {
                    IdOrdine = order.IDOrdine,
                    IdArticolo_Ordine = order.IDArticolo_Ordine,
                    DataOrdine = order.DataOrdine,
                    DataScadenzaOrdine = order.DataScadenzaOrdine,
                    Annullato = order.Annullato,
                    ServiceId = order.ServiceID,
                    Costo = order.Costo,
                    MaxDurata = order.Durata,
                    FlagEvaso = order.FlagEvaso,
                    DataEvasione = order.DataEvasione,
                    Rinnovo = order.Rinnovo.GetValueOrDefault(),
                    IdPagamento = order.IDPagamento,
                    IdTipoPagamenti = order.IDTipoPagamenti,
                    IdTipoConversione = order.IDTipoConversione,
                    IdTipoVendita = order.IDTipoVendita,
                    IdAnagrafica = order.IDAnagrafica
                }).ToList();
            }

            return new List<CustomerSubConservationOrder>();
        }

        public List<SpidServiceData> GetSpidService(int? idCustomer)
        {
            if (!idCustomer.HasValue)
            { return null; }

            var deliveryDal = new ArubaDeliveryReadDAL();
            var scs = deliveryDal.Context.GetSpidServiceForCustomer(idCustomer);

            List<SpidServiceData> serviceList = new List<SpidServiceData>();

            foreach (var spidService in scs)
            {
                var result = new SpidServiceData()
                {
                    ServiceID = spidService.ServiceID,
                    IdServiceState = spidService.ServiceStatusID,
                    ServiceStateDesc = spidService.Statusdesc,
                    ActivatedDate = spidService.ActivatedOnUtc,
                    ExpireDate = spidService.ExpiresOnUtc,
                    LoginID = spidService.LoginID,
                    Login = spidService.Login,
                    Duration = spidService.Duration == null ? 0 : (int)spidService.Duration,
                    IdentificationTypeDesc = spidService.Description,
                    IdentificationTypeId = spidService.IdentificationTypeId,
                    OTPExternalID = spidService.OTPExternatID,
                    OTPServiceTypeDesc = spidService.OTPServiceTypeDesc,
                    OTPServiceTypeId = spidService.OTPServiceTypeId,
                    ParentServiceId = spidService.ParentServiceID,
                    SpidId = spidService.SpidID,
                    SpidIdentityTypes_Descr = spidService.SpidIdentityTypes_Descr,
                    SpidIdentityTypes_Id = spidService.SpidIdentityTypes_Id,
                    L3ServiceTypeId = spidService.L3ServiceTypeId,
                    L3Duration = spidService.DurationL3,
                    L3ServiceTypeDescription = spidService.L3ServiceTypeDesc,
                    L3ExternalId = spidService.L3ExternalID,
                    EncryptedIdentityId = spidService.EncryptedIdentityId
                };

                var errDesc = new ObjectParameter("ErrorDesc", typeof(string));
                var retVal = new ObjectParameter("ReturnValue", typeof(int));

                var ordersResult = _dal.ArubaTechnorailContext.USP_Spid_GetCustomerOrder(idCustomer, errDesc, retVal);

                if (ordersResult != null)
                {
                    Aruba.Interfaces.ReadModel.COMM_ReadModelInterface commRM = new COMM_ReadModelInterface(UserContext);
                    var convsData = commRM.GetConventionData(null, null);
                    var orders = ordersResult.ToList();

                    result.Orders = orders.Where(i => i.ServiceID == spidService.ServiceID).Select(order => new CustomerSpidOrder()
                    {
                        IdOrdine = order.IDOrdine,
                        IdMultiOrdine = string.IsNullOrEmpty(order.IdMultiOrdine) ? string.Empty : order.IdMultiOrdine.Trim(),
                        IdArticolo_Ordine = order.IDArticolo_Ordine,
                        IdArticoloItems = order.IDArticolo_Items,
                        DataOrdine = order.DataOrdine,
                        DataScadenzaOrdine = order.DataScadenzaOrdine,
                        Annullato = order.Annullato,
                        ServiceId = order.ServiceID,
                        Costo = order.Costo,
                        MaxDurata = order.MaxDurata,
                        FlagEvaso = order.FlagEvaso,
                        DataEvasione = order.DataEvasione,
                        Rinnovo = order.Rinnovo,
                        IdPagamento = order.IDPagamento,
                        IdTipoPagamenti = order.IDTipoPagamenti,
                        IdTipoConversione = order.IDTipoConversione,
                        IdTipoVendita = order.IDTipoVendita,
                        IdAnagrafica = order.IDAnagrafica,
                        DataScadenzaServizio = result.ExpireDate,
                        IdStatoServizio = result.IdServiceState,
                        DescrizioneStato = result.ServiceStateDesc,
                        ConventionType = !string.IsNullOrWhiteSpace(order.CodiceConvenzione) ? convsData.First(c => c.ConventionCode.Equals(order.CodiceConvenzione)).ConventionTypeID : default(int?),
                        CodiceConvenzione = order.CodiceConvenzione,
                        IdItems = order.IDItems
                    }).ToList();

                    var vouchers = orders.Where(o => o.IDArticolo_Items.Equals(3258) || o.IDArticolo_Items.Equals(3151)).ToList();
                    if (vouchers.Any() && result.SpidIdentityTypes_Id.HasValue)
                    {
                        result.Orders.AddRange(vouchers.Select(v => new CustomerSpidOrder()
                        {
                            IdOrdine = v.IDOrdine,
                            IdMultiOrdine = String.IsNullOrEmpty(v.IdMultiOrdine) ? String.Empty : v.IdMultiOrdine.Trim(),
                            IdArticolo_Ordine = v.IDArticolo_Ordine,
                            IdArticoloItems = v.IDArticolo_Items,
                            DataOrdine = v.DataOrdine,
                            DataScadenzaOrdine = v.DataScadenzaOrdine,
                            Annullato = v.Annullato,
                            ServiceId = v.ServiceID,
                            Costo = v.Costo,
                            MaxDurata = v.MaxDurata,
                            FlagEvaso = v.FlagEvaso,
                            DataEvasione = v.DataEvasione,
                            Rinnovo = v.Rinnovo,
                            IdPagamento = v.IDPagamento,
                            IdTipoPagamenti = v.IDTipoPagamenti,
                            IdTipoConversione = v.IDTipoConversione,
                            IdTipoVendita = v.IDTipoVendita,
                            IdAnagrafica = v.IDAnagrafica,
                            DataScadenzaServizio = result.ExpireDate,
                            IdStatoServizio = result.IdServiceState,
                            DescrizioneStato = result.ServiceStateDesc,
                            CodiceConvenzione = v.CodiceConvenzione,
                            IdItems = v.IDItems
                        }));
                    }
                }

                serviceList.Add(result);
            }

            return serviceList;
        }

        public List<RegionITA> GetRegions()
        {
            List<RegionITA> regions = new List<RegionITA>();

            var errorDescription = new ObjectParameter("errorDesc", typeof(string));
            var returnValue = new ObjectParameter("returnValue", typeof(int));

            var regionsResults = _dal.ArubaTechnorailContext.GetRegions(errorDescription, returnValue);

            if (regionsResults != null)
            {
                regions = regionsResults.Select(x => new RegionITA()
                {
                    IDRegioni = x.IDRegioni,
                    CodiceRegione = x.CodiceRegione,
                    IDRipartizioni = x.IDRipartizioni,
                    Nome = x.Nome
                }).OrderBy(x => x.Nome).ToList();
            }

            if (returnValue.Value == null || returnValue.Value.ToInt() != 1)
                throw new Exception(errorDescription.Value.ToString());

            return regions;
        }

        public List<ProvinceITA> GetProvince(int? RegionID, bool includeCancelled)
        {
            List<ProvinceITA> provinces = new List<ProvinceITA>();

            var errorDescription = new ObjectParameter("errorDesc", typeof(string));
            var returnValue = new ObjectParameter("returnValue", typeof(int));

            var provincesResults = _dal.ArubaTechnorailContext.GetProvincesByRegion(RegionID, includeCancelled ? 1 : 0, errorDescription, returnValue);

            if (provincesResults != null)
            {
                provinces = provincesResults.Select(x => new ProvinceITA()
                {
                    IDProvince = x.IDProvince,
                    IDRegioni = x.IDRegioni,
                    Nome = x.Nome,
                    Sigla = x.Sigla,
                    Soppresso = x.Soppresso,
                    CodiceProvincia = x.CodiceProvincia
                }).OrderBy(x => x.Nome).ToList();
            }

            if (returnValue.Value == null || returnValue.Value.ToInt() != 1)
                throw new Exception(errorDescription.Value.ToString());

            return provinces;
        }

        public List<CityITA> GetCity(int? ProvinceID, bool includeCancelled)
        {
            List<CityITA> cities = new List<CityITA>();

            var errorDescription = new ObjectParameter("errorDesc", typeof(string));
            var returnValue = new ObjectParameter("returnValue", typeof(int));

            var citiesResults = _dal.ArubaTechnorailContext.GetCitiesByProvince(ProvinceID, includeCancelled ? 1 : 0, errorDescription, returnValue);

            if (citiesResults != null)
            {
                cities = citiesResults.Select(x => new CityITA()
                {
                    IDComuni = x.IDComuni,
                    IDProvince = x.IDProvince,
                    Nome = x.Nome,
                    CodiceIstat = x.CodiceIstat,
                    CodiceCatastale = x.CodiceCatastale,
                    CAP = x.CAP,
                    Prefisso = x.Prefisso,
                    Soppresso = x.Soppresso
                }).OrderBy(x => x.Nome).ToList();
            }

            if (returnValue.Value == null || returnValue.Value.ToInt() != 1)
                throw new Exception(errorDescription.Value.ToString());

            return cities;
        }

        public List<ESecurityPaymentReminder> GetSubConservationPaymentReminder(int daysFromOrder, int renew)
        {
            var results = new List<ESecurityPaymentReminder>();

            var errorDescription = new ObjectParameter("ErrorDesc", typeof(string));
            var returnValue = new ObjectParameter("ReturnValue", typeof(int));

            var reminders = _dal.ArubaTechnorailContext.USP_SubConservation_GetPaymentReminder(daysFromOrder, renew, errorDescription, returnValue);
            if (reminders != null)
            {
                results = reminders.Select(r => (ESecurityPaymentReminder)new SubConservationPaymentReminder()
                {
                    MultiOrderId = null,
                    OrderId = r.IDOrdine,
                    OrderArticleId = r.IDArticolo_Ordine,
                    AnagraficId = r.IDAnagrafica,
                    OrderDate = r.DataOrdine,
                    Cost = r.Costo,
                    CostVoucherOrder = r.CostoVoucherOrdine,
                    Renew = (r.Rinnovo == 1),
                    SalesTypeId = r.IDTipoVendita,
                    ServiceId = r.ServiceID,
                    ExpirationOrderDate = r.DataScadenzaOrdine,
                    Duration = r.Durata,
                    Email = r.Email,
                    DaysFromOrder = (r.GiorniDaOrdine ?? 0)
                }).ToList();
            }

            if (returnValue.Value == null || returnValue.Value.ToInt() != 1)
                throw new Exception(errorDescription.Value.ToString());

            return results;
        }

        public List<USP_Spid_GetPaymentReminder_Result> GetSpidPaymentReminder(int daysFromOrder, int renew)
        {
            var results = new List<USP_Spid_GetPaymentReminder_Result>();

            var errorDescription = new ObjectParameter("ErrorDesc", typeof(string));
            var returnValue = new ObjectParameter("ReturnValue", typeof(int));

            var reminders = _dal.ArubaTechnorailContext.USP_Spid_GetPaymentReminder(daysFromOrder, renew, errorDescription, returnValue).ToList();

            if (returnValue.Value == null || returnValue.Value.ToInt() != 1)
                throw new Exception(errorDescription.Value.ToString());

            return reminders;

        }

        public ESecurityCancellationMailDetails GetESecurityCancellationMailDetails(int orderId)
        {
            var errorDescription = new ObjectParameter("ErrorDesc", typeof(string));
            var returnValue = new ObjectParameter("ReturnValue", typeof(int));

            var details = _dal.ArubaTechnorailContext.USP_Order_Esecurity_GetDetailsForCancellationMail(orderId, errorDescription, returnValue);
            return details.Select(d => new ESecurityCancellationMailDetails()
            {
                OrderId = d.IDOrdine,
                MultiorderId = d.IdMultiOrdine,
                OrderDate = d.DataOrdine,
                ServiceId = d.ServiceID,
                Email = d.Email,
                ProductCategory = d.ProductCategory,
                CognomeRs = d.CognomeRs,
                Nome = d.Nome,
                Costo = d.Costo.Value,

            }).SingleOrDefault();
        }

        public List<SpidServiceDetails> GetSpidDetailsForCustomer(int? idCustomer)
        {
            if (!idCustomer.HasValue) return null;

            var deliveryDal = new ArubaDeliveryReadDAL();
            var scs = deliveryDal.Context.GetSpidDetailsForCustomer(idCustomer);

            var serviceList = new List<SpidServiceDetails>();

            foreach (var spidService in scs)
            {
                serviceList.Add(new SpidServiceDetails()
                {
                    ServiceID = spidService.ServiceID,
                    ActivatedOnUtc = spidService.ActivatedOnUtc,
                    ExpiresOnUtc = spidService.ExpiresOnUtc,
                    ParentServiceID = spidService.ParentServiceID,
                    ProductCode = spidService.ProductCode,
                    ServiceStatusID = spidService.ServiceStatusID
                });
            }

            return serviceList;
        }

        /// <summary>
        /// Recupera solo gli ordini non evasi e non annullati
        /// </summary>
        /// <param name="serviceID"></param>
        /// <returns></returns>
        public List<SpidServiceToProcess> GetSpidServiceToProcess(int serviceID)
        {
            var deliveryDal = new ArubaDeliveryReadDAL();
            //get the parent serviceID
            int? resServiceID = deliveryDal.Context.GetServiceParentId(serviceID).FirstOrDefault();
            //if resServiceID the service passed must be the root
            int parentServiceID = resServiceID != null ? resServiceID.Value : serviceID;

            //get all the child elements
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));
            List<String> allServiceIDs = deliveryDal.Context.GetSpidChildServices(parentServiceID, false, errorDescParam, returnValueParam).Select(srv => srv.ServiceID.ToString()).ToList();
            if (!allServiceIDs.Any())
            { allServiceIDs = new List<string>(); }
            allServiceIDs.Add(parentServiceID.ToString());

            string idsList = String.Join(",", allServiceIDs);
            List<SpidServiceToProcess> result = _dal.ArubaTechnorailContext.USP_SPID_GetSpidServiceToProcess(idsList).Select(s => new SpidServiceToProcess()
            {
                IDOrdine = s.IDOrdine,
                IdMultiOrdine = s.IdMultiOrdine,
                IDArticolo_Ordine = s.IDArticolo_Ordine,
                DataOrdine = s.DataOrdine,
                ServiceID = s.ServiceID,
                IDArticolo_Items = s.IDArticolo_Items,
                DescrizioneArt_Items = s.DescrizioneArt_Items,
                IDAreaVendita = s.IDAreaVendita,
                Quantita = s.Quantita,
                Durata = s.Durata,
                FlagEvaso = s.FlagEvaso,
                DataEvasione = s.DataEvasione,
                Rinnovo = s.Rinnovo,
                IDPagamento = s.IDPagamento,
                IDTipoPagamenti = s.IDTipoPagamenti,
                IDTipoConversione = s.IDTipoConversione,
                IDTipoVendita = s.IDTipoVendita
            }).ToList();

            return result;
        }

        public List<SpidServiceToProcess> GetSpidOrdersToProcess(List<int> serviceIds)
        {
            var deliveryDal = new ArubaDeliveryReadDAL();
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            string idsList = String.Join(",", serviceIds);

            List<SpidServiceToProcess> result = _dal.ArubaTechnorailContext.USP_SPID_GetSpidServiceToProcess(idsList)
                .Where(o => o.IDPagamento.HasValue && o.IDPagamento > 0)
                .Select(s => new SpidServiceToProcess()
                {
                    IDOrdine = s.IDOrdine,
                    IdMultiOrdine = s.IdMultiOrdine,
                    IDArticolo_Ordine = s.IDArticolo_Ordine,
                    DataOrdine = s.DataOrdine,
                    ServiceID = s.ServiceID,
                    IDArticolo_Items = s.IDArticolo_Items,
                    DescrizioneArt_Items = s.DescrizioneArt_Items,
                    IDAreaVendita = s.IDAreaVendita,
                    Quantita = s.Quantita,
                    Durata = s.Durata,
                    FlagEvaso = s.FlagEvaso,
                    DataEvasione = s.DataEvasione,
                    Rinnovo = s.Rinnovo,
                    IDPagamento = s.IDPagamento,
                    IDTipoPagamenti = s.IDTipoPagamenti,
                    IDTipoConversione = s.IDTipoConversione,
                    IDTipoVendita = s.IDTipoVendita
                }).ToList();

            return result;
        }

        public List<SpidOrder> GetSpidOrdersByServiceIDList(List<int> serviceIDs, bool includeDeleted)
        {
            var result = new List<SpidOrder>();

            if (serviceIDs == null || !serviceIDs.Any())
                return null;

            var errorDescription = new ObjectParameter("ErrorDesc", typeof(string));
            var returnValue = new ObjectParameter("ReturnValue", typeof(int));

            string serviceIdsString = string.Join(",", serviceIDs);

            var ords = _dal.ArubaTechnorailContext.USP_SPID_GetOrdiniByServiceIDs(serviceIdsString, includeDeleted, errorDescription, returnValue);

            if (returnValue.Value != null && returnValue.Value.ToInt() != 1)
                throw new Exception(errorDescription.Value.ToString());

            return ords.Select(from => new SpidOrder()
            {
                IDOrdine = from.IDOrdine,
                IdMultiOrdine = from.IdMultiOrdine,
                IDArticolo_Ordine = from.IDArticolo_Ordine,
                DataOrdine = from.DataOrdine,
                DataScadenzaOrdine = from.DataScadenzaOrdine,
                Annullato = from.Annullato,
                ServiceID = from.ServiceID,
                NomeTabCollegamento = from.NomeTabCollegamento,
                IDItems = from.IDItems,
                IDArticolo_Items = from.IDArticolo_Items,
                DescrizioneArt_Items = from.DescrizioneArt_Items,
                IDAreaVendita = from.IDAreaVendita,
                Costo = from.Costo,
                Quantita = from.Quantita,
                Durata = from.Durata,
                FlagEvaso = from.FlagEvaso,
                DataEvasione = from.DataEvasione,
                DataInizioCompetenza = from.DataInizioCompetenza,
                DataFineCompetenza = from.DataFineCompetenza,
                Rinnovo = from.Rinnovo,
                IDPagamento = from.IDPagamento,
                IDTipoPagamenti = from.IDTipoPagamenti,
                IDTipoConversione = from.IDTipoConversione,
                IDTipoVendita = from.IDTipoVendita,
                Nome = from.Nome,
                CognomeRs = from.CognomeRs,
                IDAnagrafica = from.IDAnagrafica,
                CodiceFiscale = from.CodiceFiscale,
                PartitaIva = from.PartitaIva,
                IDTipoUtenteAnagrafica = from.IDTipoUtenteAnagrafica,
                Indirizzo = from.Indirizzo,
                Cap = from.Cap,
                Comune = from.Comune,
                Pr = from.Pr,
                Stato = from.Stato,
                Email = from.Email,
                Tel = from.Tel,
                Fax = from.Fax,
                Cell = from.Cell
            }).ToList();

        }


        public int USP_Anagrafica_GeActivetAnagraficaByIVA(string vatNumber, out bool isActive)
        {

            var idAnagrafica = new ObjectParameter("IDAnagrafica", typeof(int));
            var isActiveAnagrafica = new ObjectParameter("ReturnIsActiveAnagrafica", typeof(int));
            var errorDescription = new ObjectParameter("DescErrore", typeof(string));


            _dal.ArubaTechnorailContext.USP_Anagrafica_GeActivetAnagraficaByIVA(vatNumber, idAnagrafica, isActiveAnagrafica, errorDescription);

            isActive = ((int)isActiveAnagrafica.Value == 1);



            return (int)idAnagrafica.Value;
        }

        public List<string> USP_Anagrafica_GetLoginByIdAnagrafica(int idAnagrafica)
        {
            return _dal.ArubaTechnorailContext.USP_Anagrafica_GetLoginByIdAnagrafica(idAnagrafica).ToList();
        }


        public List<int?> USP_SPID_GetServicesByMultiOrderID(string MultiOrderID)
        {
            var errorDescription = new ObjectParameter("errorDesc", typeof(string));
            var returnValue = new ObjectParameter("returnValue", typeof(int));


            List<int?> retVal = _dal.ArubaTechnorailContext.USP_SPID_GetServicesByMultiOrderID(MultiOrderID, errorDescription, returnValue).ToList();

            if (returnValue.Value == null || returnValue.Value.ToInt() != 1)
                throw new Exception(errorDescription.Value.ToString());

            return retVal;
        }

        public List<SubConservationIntranetSearchResult> USP_SubConservation_IntranetSearch(SubConservationIntranetSearchRequest request)
        {
            var oldTimeout = _dal.ArubaTechnorailContext.Database.CommandTimeout;
            _dal.ArubaTechnorailContext.Database.CommandTimeout = 10 * 60;

            List<SubConservationIntranetSearchResult> result = new List<SubConservationIntranetSearchResult>();
            var totaleEstrazione = new ObjectParameter("totaleEstrazione", typeof(int));

            var totaleSenzaLimiteAnagrafica = new ObjectParameter("totaleSenzaLimiteAnagrafica", typeof(int));

            var retVal = _dal.ArubaTechnorailContext.USP_SubConservation_IntranetSearch(
                request.OttieniTotale
                , request.Pagina
                , request.Dimensione
                , request.IsGetOrderDetails
                , request.Rinnovo
                , request.IDTipoVendita
                , request.Evaso
                , request.Pagato
                , request.IncludiAnnullati
                , request.IDStato
                , request.IDOrdine
                , request.Login
                , request.Nome
                , request.Cognome
                , request.CodiceFiscale
                , request.PartitaIva
                , request.Email
                , request.DataOrdineInizio
                , request.DataOrdineFine
                , request.DataScadenzaInizio
                , request.DataScadenzaFine
                , request.LimiteAnagraficaRisultati
                , totaleEstrazione
                , totaleSenzaLimiteAnagrafica
                );


            retVal.ToList().ForEach(r =>
            {
                var item = new SubConservationIntranetSearchResult();
                item.IDOrdine = r.IDOrdine;
                item.IDArticolo_Ordine = (int)r.IDArticolo_Ordine;
                item.DataOrdine = r.DataOrdine;
                item.DataScadenzaOrdine = r.DataScadenzaOrdine;
                item.Annullato = r.Annullato;
                item.ServiceID = r.ServiceID;
                item.ServiceStatusID = r.ServiceStatusID;
                item.NomeTabCollegamento = r.NomeTabCollegamento;
                item.IDArticolo_Items = r.IDArticolo_Items;
                item.DescrizioneArt = r.DescrizioneArt;
                item.IDAreaVendita = r.IDAreaVendita;
                item.Costo = r.Costo;
                item.Durata = r.Durata;
                item.Quantita = r.Quantita;
                item.FlagEvaso = r.FlagEvaso;
                item.DataEvasione = r.DataEvasione;
                item.Rinnovo = r.Rinnovo;
                item.IDPagamento = r.IDPagamento;
                item.DataPagamento = r.DataPagamento;
                item.IDTipoPagamenti = r.IDTipoPagamenti;
                item.IDTipoConversione = r.IDTipoConversione;
                item.IDTipoVendita = r.IDTipoVendita;
                item.Nome = r.Nome;
                item.CognomeRs = r.CognomeRs;
                item.IDAnagrafica = r.IDAnagrafica;
                item.CodiceFiscale = r.CodiceFiscale;
                item.PartitaIva = r.PartitaIva;
                item.IDTipoUtenteAnagrafica = r.IDTipoUtenteAnagrafica;
                item.DescrizioneUtente = r.DescrizioneUtente;
                item.Indirizzo = r.Indirizzo;
                item.Cap = r.Cap;
                item.Comune = r.Comune;
                item.Pr = r.Pr;
                item.Stato = r.Stato;
                item.Email = r.Email;
                item.LoginID = r.LoginID;
                item.Login = r.Login;
                item.Tel = r.Tel;
                item.Fax = r.Fax;
                item.Cell = r.Cell;
                item.TotaleEstrazione = Convert.ToInt32(totaleEstrazione.Value);
                item.TotaleEstrazioneSenzaLimiti = Convert.ToInt32(totaleSenzaLimiteAnagrafica.Value);
                result.Add(item);
            }
            );

            _dal.ArubaTechnorailContext.Database.CommandTimeout = oldTimeout;

            return result;
        }

        public List<SpidStatisticheResult> USP_SPID_Statistiche(DateTime? startDate, DateTime? endDate)
        {
            List<SpidStatisticheResult> result = new List<SpidStatisticheResult>();

            // setto il timeout per attendere che la usp termini senza andare in errore
            ((IObjectContextAdapter)_dal.ArubaTechnorailContext).ObjectContext.CommandTimeout = 0;
            var retVal = _dal.ArubaTechnorailContext.USP_SPID_Statistiche(startDate, endDate).ToList();

            if (retVal.Any())
            {
                //SWMP-2979 traccia modifica USP_SPID_STATISTICHE
                // così non funziona, non riesce a mappare correttamente
                // result = retVal.Select(x => new SpidStatisticheResult()).ToList();

                retVal.ToList().ForEach(r =>
                {
                    var item = new SpidStatisticheResult
                    {
                        Annullato = r.Annullato,
                        CodiceConvenzione = r.CodiceConvenzione,
                        DataOrdine = r.DataOrdine,
                        DescrizioneArt = r.DescrizioneArt,
                        FlagEvaso = r.FlagEvaso,
                        IdTipoUtenteAnagrafica = r.IDTipoUtenteAnagrafica,
                        IdTipoVendita = r.IDTipoVendita,
                        TipologiaOrdini = r.TipologiaOrdini,
                        GroupedCount = r.GroupedCount,
                        IdArticoloItem = r.IDArticolo_Items,
                        Payed = r.Payed,
                        IdTipoIdentita = r.IDTipoIdentita
                    };

                    result.Add(item);
                });
            }

            return result;
        }

        public List<SpidAidpOrderStat> USP_SPID_AidpOrdersStatistiche(DateTime? startDate, DateTime? endDate)
        {
            List<SpidAidpOrderStat> result = new List<SpidAidpOrderStat>();

            // setto il timeout per attendere che la usp termini senza andare in errore
            ((IObjectContextAdapter)_dal.ArubaTechnorailContext).ObjectContext.CommandTimeout = 0;
            List<USP_SPID_STAT_AIDP_order_extraction_Result> retVal = _dal.ArubaTechnorailContext.USP_SPID_STAT_AIDP_order_extraction(startDate, endDate).ToList();

            if (retVal.Any())
            {
                //SWMP-2979 traccia modifica USP_SPID_STATISTICHE
                // così non funziona, non riesce a mappare correttamente
                // result = retVal.Select(x => new SpidStatisticheResult()).ToList();

                retVal.ToList().ForEach(r =>
                {
                    var item = new SpidAidpOrderStat
                    {

                        DataOrdine = r.DataOrdine.Value,
                        DescrizioneArt = r.DescrizioneArt,
                        IdentityId = r.IdentityId,
                        IdOrdine = r.IDOrdine.Value

                    };

                    result.Add(item);
                });
            }

            return result;
        }

    }
}


