using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.ProcedureInterne;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.MessageBrokerSystem.DAL;
using Aruba.Procedure_Interne.DAL;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Linq;



namespace Aruba.Interfaces.ReadModel
{
    public class ProcedureInterne_ReadModelInterface : ModelInterfaceBase
    {
        #region Private Member
        private ArubaProcedure_InterneDAL _dalpi;
        private System.Data.Entity.DbContextTransaction _piTransactionPi;
        #endregion Private Member

        public ProcedureInterne_ReadModelInterface(UserContext userContext) : base(userContext)
        {
            if (_dalpi == null)
                _dalpi = new ArubaProcedure_InterneDAL();
        }

        #region Private
        private void BeginTransaction()
        {
            this._piTransactionPi = _dalpi.ArubaProcedure_InterneContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        private void BeginTransaction(System.Data.IsolationLevel isolationLevel)
        {
            this._piTransactionPi = _dalpi.ArubaProcedure_InterneContext.Database.BeginTransaction(isolationLevel);
        }

        private void RollbackTransaction()
        {
            if (_piTransactionPi != null)
            {
                _piTransactionPi.Rollback();
                _piTransactionPi = null;
            }
        }

        private void CommitTransaction()
        {
            if (_piTransactionPi != null)
            {
                _piTransactionPi.Commit();
                _piTransactionPi = null;
            }
        }
        #endregion Private

        #region Public
        //  List<SpedizioniOrdiniDetail>
        public List<SpedizioniOrdiniDetail> GetSpedizioniOrdini(FilterSpedizioniOrdini filtri)
        {
            List<SpedizioniOrdiniDetail> finded = null;
            //List<SpedizioniOrdiniDetail> result = null;
            ObjectParameter descError = new ObjectParameter("DescError", typeof(string));

            ObjectResult<USP_SearchSpedizioneOrdini_Result> temp = _dalpi.ArubaProcedure_InterneContext.USP_SearchSpedizioneOrdini(
                   filtri.IDSpedizioni
                 , filtri.IDSpedizioniOrdini
                 , filtri.IDOrdine
                 , filtri.IDMultiOrdine
                 , filtri.IDStato
                 , filtri.Annullato
                 , filtri.Operatore
                 , filtri.NumeroSpedizione
                 , filtri.DataInserimentoStart
                 , filtri.DataAggiornamentoStart
                 , filtri.DataGenerazioneStart
                 , filtri.DataElaborazioneStart
                 , filtri.DataInserimentoFinish
                 , filtri.DataAggiornamentoFinish
                 , filtri.DataGenerazioneFinish
                 , filtri.DataElaborazioneFinish
                 , descError
                );

            if (temp != null)
            {
                finded = new List<SpedizioniOrdiniDetail>();
                List<USP_SearchSpedizioneOrdini_Result> list = temp.ToList<USP_SearchSpedizioneOrdini_Result>();
                foreach (USP_SearchSpedizioneOrdini_Result item in list)
                {
                    finded.Add(new SpedizioniOrdiniDetail()
                    {
                        Annullato = item.Annullato,
                        DataAggiornamento = item.DataAggiornamento,
                        DataElaborazione = item.DataElaborazione,
                        DataGenerazione = item.DataGenerazione,
                        DataInserimento = item.DataInserimento,
                        DescrizioneStato = item.DescrizioneStato,
                        IdMultiOrdine = item.IdMultiOrdine,
                        IdOrdine = item.IdOrdine,
                        IdSpedizioni = item.IdSpedizioni,
                        IdSpedizioniOrdini = item.IdSpedizioniOrdini,
                        IdStato = item.IdStato,
                        Note = item.Note,
                        NumeroSpedizione = item.NumeroSpedizione,
                        Operatore = item.Operatore
                    });
                }
            }

            return finded;
        }
        #endregion Public


        public Business.ReadModel.RequestChangeDataNoAuthAttachment RequestChangeDataNoAuth_GetRequestAttachment(Guid requestId, string name)
        {
            return _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachment(
                idRichiesta: requestId,
                nome: name
                ).Select(a => new Business.ReadModel.RequestChangeDataNoAuthAttachment()
                {
                    IdAttachment = a.IdAllegato,
                    Name = a.Nome,
                    Uri = a.Uri,
                    PathShare = a.PathShare,
                    DocNodeRef = a.DocNodeRef,
                    PdaId = a.PdaId,
                    DateIns = a.DataIns,
                    Size = a.Dimensione,
                    IdObjectStorage = a.IDObjectStorage
                }).FirstOrDefault();
        }

        public PaginatedResult<RequestChangeDataNoAuth> RequestChangeDataNoAuth_GetRequests(
            RequestChangeDataNoAuthState? state = null,
            bool? escalationFlag = null,
            RequestChangeDataNoAuthUserType? userType = null,
            DateTime? dateInsFrom = null,
            DateTime? dateInsTo = null,
            DateTime? dateModFrom = null,
            DateTime? dateModTo = null,
            string login = null,
            string fiscalCode = null,
            string vatNumber = null,
            string firstName = null,
            string lastName = null,
            string businessName = null,
            string email = null,
            string mobilePhoneNumber = null,
            string notes = null,
            string operatorMod = null,
            string operatorModCompany = null,
            string includeOnlyStates = null,
            string excludeOnlyStates = null,
            string requestTypes = null,
            string practiceId = null,
            string pec = null,
            string sortBy = null,
            string sortType = null,
            int? pageSize = null,
            int? pageNum = null,
            string userName = null
            )
        {
            ObjectParameter totRecRet = new ObjectParameter("TotRec", typeof(int));

            var lstBase = _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequests(
                stato: (byte?)state,
                flagEscalation: escalationFlag,
                tipoUtente: (byte?)userType,
                dataInsFrom: dateInsFrom,
                dataInsTo: dateInsTo,
                dataModFrom: dateModFrom,
                dataModTo: dateModTo,
                login: login,
                codiceFiscale: fiscalCode,
                partitaIva: vatNumber,
                nome: firstName,
                cognome: lastName,
                ragioneSociale: businessName,
                email: email,
                cellulare: mobilePhoneNumber,
                note: notes,
                operatoreMod: operatorMod,
                operatoreModSocieta: operatorModCompany,
                ordinamentoCol: sortBy,
                ordinamentoTipo: sortType,
                includiStati: includeOnlyStates,
                escludiStati: excludeOnlyStates,
                tipiRichiesta: requestTypes,
                idPratica: practiceId,
                pec: pec,
                pageSize: pageSize,
                pageNum: pageNum,
                userName: userName,
                totRec: totRecRet
                ).ToList();

            var requests = lstBase.Select(r => new RequestChangeDataNoAuth()
            {
                RequestId = r.IdRichiesta.Value,
                PracticeId = r.IdPratica,
                RequestType = (RequestChangeDataNoAuthType)r.TipoRichiesta,
                DateIns = r.DataIns,
                WorkingTimeMinutes = r.TempoLavorazioneMinuti,
                VatNumber = r.PartitaIVA,
                FiscalCode = r.CodiceFiscale,
                BusinessName = r.RagioneSociale,
                FirstName = r.Nome,
                LastName = r.Cognome,
                UserType = (RequestChangeDataNoAuthUserType?)r.TipoUtente,
                MobilePhoneNumber = r.Cellulare,
                PEC = r.PEC,
                Email = r.Email,
                UserName = r.UserName,
                State = (RequestChangeDataNoAuthState)r.Stato,
                EscalationFlag = r.FlagEscalation,
                OperatorMod = r.OperatoreMod,
                OperatorModDate = r.OperatoreModData,
                OperatorModCompany = r.OperatoreModSocieta,
                OTPDisplaySerialNumber = r.OTPDisplaySerialNumber
            })
            .GroupBy(x => x.RequestId)
            .Select(x => x.First()).ToList();

            requests.ForEach(m => m.Notes =
                lstBase.Where(c => c.IdRichiesta == m.RequestId && c.Note_IdNota.HasValue)
                .Select(note => new Business.ReadModel.RequestChangeDataNoAuthNote()
                {
                    Text = note.Note_Testo,
                    DateIns = note.Note_DataIns ?? DateTime.MinValue,
                    IdNote = note.Note_IdNota ?? 0,
                    Operator = note.Note_Operatore
                })
                .GroupBy(x => x.IdNote)
                .Select(x => x.First())
                .ToList()
            );

            requests.ForEach(m => m.Customers =
                lstBase.Where(c => c.IdRichiesta == m.RequestId && c.Anagrafiche_IdAnagrafica.HasValue)
                .Select(cust => new RequestChangeDataNoAuthCustomer()
                {
                    CustomerId = cust.Anagrafiche_IdAnagrafica ?? 0,
                    Logins = lstBase.Where(c => c.IdRichiesta == m.RequestId && c.Anagrafiche_IdAnagrafica == cust.Anagrafiche_IdAnagrafica && c.Login_IdLogin.HasValue)
                    .Select(logi => new RequestChangeDataNoAuthCustomerLogin()
                    {
                        IdLogin = logi.Login_IdLogin ?? 0,
                        Login = logi.Login_Login
                    })
                    .GroupBy(x => x.IdLogin)
                    .Select(x => x.First())
                    .ToList()
                })
                .GroupBy(x => x.CustomerId)
                .Select(x => x.First())
                .ToList()
            );

            return new PaginatedResult<RequestChangeDataNoAuth>()
            {
                Items = requests,
                PageNum = pageNum ?? 1,
                TotalItems = totRecRet.Value.ToInt()
            };
        }

        public string RequestChangeDataNoAuth_GetIdSharedObjet(Guid requestId)
        {
            // return _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachment(requestId).FirstOrDefault().IDSharedObject;
            return "123";
        }
        public RequestChangeDataNoAuthDetail RequestChangeDataNoAuth_GetRequestDetail(Guid requestId)
        {
            //requestId = new Guid("2FA8B9DD-9F54-4BFA-9351-AAB83441042F");
            var lstBase = _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestDetail(requestId).ToList();

            if (!lstBase.Any())
            {
                return null;
            }

            var request = lstBase.Where(r => r.IdRichiesta.HasValue).Select(r => new RequestChangeDataNoAuthDetail()
            {
                RequestId = r.IdRichiesta.Value,
                PracticeId = r.IdPratica,
                RequestType = (RequestChangeDataNoAuthType)r.TipoRichiesta,
                DateIns = r.DataIns,
                WorkingTimeMinutes = r.TempoLavorazioneMinuti,
                VatNumber = r.PartitaIVA,
                FiscalCode = r.CodiceFiscale,
                BusinessName = r.RagioneSociale,
                FirstName = r.Nome,
                LastName = r.Cognome,
                UserType = (RequestChangeDataNoAuthUserType?)r.TipoUtente,
                Address = r.Indirizzo,
                City = r.Comune,
                CityCode = r.CodiceComune,
                Country = r.Nazione,
                CountryCode = r.CodiceNazione,
                Province = r.Provincia,
                ProvinceCode = r.CodiceProvincia,
                ZipCode = r.CAP,
                MobilePhoneNumber = r.Cellulare,
                PEC = r.PEC,
                Email = r.Email,
                State = (RequestChangeDataNoAuthState)r.Stato,
                EscalationFlag = r.FlagEscalation,
                OperatorMod = r.OperatoreMod,
                OperatorModDate = r.OperatoreModData,
                OperatorModCompany = r.OperatoreModSocieta,
                ClientIPAddress = r.IPClient,
                ClientUserAgent = r.UserAgentClient,
                ReasonRefusal = r.RagioneRifiuto,
                ValidOTPEmailInsDate = r.DataInsOTPEmailValido,
                ValidOTPEmailInsIP = r.IpInsOTPEmailValido,
                ValidOTPSMSInsDate = r.DataInsOTPSMSValido,
                ValidOTPSMSInsIP = r.IpInsOTPSMSValido,
                UserName = r.UserName,
                ValidOTPDisplayInsIP = r.ValidOTPDisplayInsIP,
                ValidOTPDisplayInsDate = r.ValidOTPDisplayInsDate,
                OTPDisplaySerialNumber = r.OTPDisplaySerialNumber
            })
            .GroupBy(x => x.RequestId)
            .Select(x => x.First()).FirstOrDefault();

            request.Notes =
                lstBase.Where(c => c.Note_IdNota.HasValue)
                .Select(note => new Business.ReadModel.RequestChangeDataNoAuthNote()
                {
                    Text = note.Note_Testo,
                    DateIns = note.Note_DataIns ?? DateTime.MinValue,
                    IdNote = note.Note_IdNota ?? 0,
                    Operator = note.Note_Operatore
                })
                .GroupBy(x => x.IdNote)
                .Select(x => x.First())
                .ToList();

            request.Attachments =
                lstBase.Where(c => c.Allegati_IdAllegato.HasValue)
                .Select(att => new Business.ReadModel.RequestChangeDataNoAuthAttachment()
                {
                    IdAttachment = att.Allegati_IdAllegato.Value,
                    DateIns = att.Allegati_DataIns ?? DateTime.MinValue,
                    Name = att.Allegati_Nome,
                    Size = att.Allegati_Dimensione ?? 0,
                    Uri = att.Allegati_Uri,
                    PathShare = att.Allegati_PathShare,
                    PdaId = att.Allegati_PdaId,
                    IdObjectStorage = att.IDObjectStorage
                })
                .GroupBy(x => x.IdAttachment)
                .Select(x => x.First())
                .ToList();

            request.Customers =
                lstBase.Where(c => c.Anagrafiche_IdAnagrafica.HasValue)
                .Select(cust => new RequestChangeDataNoAuthCustomer()
                {
                    CustomerId = cust.Anagrafiche_IdAnagrafica ?? 0,
                    Logins = lstBase.Where(c => c.Anagrafiche_IdAnagrafica == cust.Anagrafiche_IdAnagrafica && c.Login_IdLogin.HasValue)
                    .Select(logi => new RequestChangeDataNoAuthCustomerLogin()
                    {
                        IdLogin = logi.Login_IdLogin ?? 0,
                        Login = logi.Login_Login
                    })
                    .GroupBy(x => x.IdLogin)
                    .Select(x => x.First())
                    .ToList()
                })
                .GroupBy(x => x.CustomerId)
                .Select(x => x.First())
                .ToList();

            if (request.RequestType != RequestChangeDataNoAuthType.ArubaLogin && !string.IsNullOrWhiteSpace(request.PEC))
            {
                #region PEC Core GetContact
                try
                {
                    var pecCoreInterface = GetPecCoreInterface();
                    if (pecCoreInterface != null)
                    {
                        var resultGetContact = pecCoreInterface.GetContact(request.PEC);
                        if (resultGetContact != null && resultGetContact.data != null)
                        {
                            request.PECContactActualEmail = resultGetContact.data.mail;
                            request.PECContactActualMobilePhoneNumber = resultGetContact.data.mobile;
                        }
                    }
                }
                catch { }

                #endregion GetContact

                #region PEC Provisioning GetAccountData
                try
                {
                    var pecProvisioningInterface = GetPecProvisioningInterface();

                    var login = request.PEC.Split('@')?[0];
                    var domain = request.PEC.Split('@')?[1];
                    var ipAddr = ArubaMessageBrokerDal.GetLocalIPAddress();

                    var resultGetAccountData = pecProvisioningInterface.GetAccountData(login, domain, ipAddr);
                    request.IsPecPlus = (resultGetAccountData?.data?.certificationType ?? "") == "PECPLUS" ? true : false;
                }
                catch { }

                #endregion GetAccountData
            }
            else if (request.RequestType == RequestChangeDataNoAuthType.Supervisore360Consumer || request.RequestType == RequestChangeDataNoAuthType.Supervisore360Partner)
            {
                var supervisore360CoreInterface = GetSupervisore360Interface();
                if (supervisore360CoreInterface != null)
                {
                    var getResult = supervisore360CoreInterface.GetContact(request.UserName);
                    if (getResult != null && getResult.userId != 0)
                    {
                        request.SupervisorContactActualEmail = getResult.email;
                        request.SupervisorContactActualMobilePhoneNumber = getResult.mobile;
                    }
                }
            }

            return request;
        }

        public List<RequestChangeDataNoAuthCheckAndReloadDocument> RequestChangeDataNoAuth_CheckAndReloadDocuments(DateTime? dataIns, string listIdPratiche)
        {
            var lstBase = _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_CheckAndReloadDocuments(dataIns, listIdPratiche).ToList();
            if (!lstBase.Any())
            {
                return new List<RequestChangeDataNoAuthCheckAndReloadDocument>();
            }

            var requests = lstBase.Where(r => r.IdRichiesta.HasValue).Select(r => new RequestChangeDataNoAuthCheckAndReloadDocument()
            {
                RequestId = r.IdRichiesta.Value,
                PracticeId = r.IdPratica,
                RequestType = (RequestChangeDataNoAuthType)r.TipoRichiesta,
                DateIns = r.DataIns,
                VatNumber = r.PartitaIVA,
                FiscalCode = r.CodiceFiscale,
                BusinessName = r.RagioneSociale,
                FirstName = r.Nome,
                LastName = r.Cognome,
                UserType = (RequestChangeDataNoAuthUserType?)r.TipoUtente,
                Address = r.Indirizzo,
                City = r.Comune,
                CityCode = r.CodiceComune,
                Country = r.Nazione,
                CountryCode = r.CodiceNazione,
                Province = r.Provincia,
                ProvinceCode = r.CodiceProvincia,
                ZipCode = r.CAP,
                MobilePhoneNumber = r.Cellulare,
                PEC = r.PEC,
                Email = r.Email,
                State = (RequestChangeDataNoAuthState)r.Stato,
                EscalationFlag = r.FlagEscalation,
                OperatorMod = r.OperatoreMod,
                OperatorModDate = r.OperatoreModData.HasValue ? r.OperatoreModData.Value : (DateTime?)null,
                OperatorModCompany = r.OperatoreModSocieta,
                ClientIPAddress = r.IPClient,
                ClientUserAgent = r.UserAgentClient,
                ReasonRefusal = r.RagioneRifiuto,
                ValidOTPEmailInsDate = r.DataInsOTPEmailValido,
                ValidOTPSMSInsDate = r.DataInsOTPSMSValido,
                UserName = r.UserName,
                ValidOTPDisplayInsIP = r.ValidOTPDisplayInsIP,
                ValidOTPDisplayInsDate = r.ValidOTPDisplayInsDate,
                OTPDisplaySerialNumber = r.OTPDisplaySerialNumber,
                PdaId = r.Allegati_PdaId,
                PdvId = r.OperatoreModData.HasValue ? $"PDV_{r.OperatoreModData.Value.ToString("dd_MM_yyyy_HH_mm_ss")}_{r.Allegati_PdaId}" : $"PDV_{DateTime.Now.ToString("dd_MM_yyyy_HH_mm_ss")}_{r.Allegati_PdaId}"
            })
            .GroupBy(x => x.PracticeId).Select(x => x.FirstOrDefault()).ToList();

            foreach (var request in requests)
            {
                request.Attachments = lstBase
                    .Where(c => c.Allegati_IdAllegato.HasValue)
                    .Select(att => new Business.ReadModel.RequestChangeDataNoAuthAttachment()
                    {
                        IdAttachment = att.Allegati_IdAllegato.Value,
                        DateIns = att.Allegati_DataIns ?? DateTime.MinValue,
                        Name = att.Allegati_Nome,
                        Size = att.Allegati_Dimensione ?? 0,
                        Uri = att.Allegati_Uri,
                        PathShare = att.Allegati_PathShare,
                        PdaId = att.Allegati_PdaId
                    })
                    .GroupBy(x => x.IdAttachment)
                    .Select(x => x.First())
                    .ToList();
            }

            return requests;
        }

        private PECCoreInterface GetPecCoreInterface()
        {
            PECCoreInterface pecCoreInterface = null;
            var access_token = GetKeyKloakAccessToken();
            if (access_token != null)
            {
                var pecCoreApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.PECCore.ApiBaseUrl"];
                pecCoreInterface = new PECCoreInterface(pecCoreApiUrlBase, access_token);
            }
            return pecCoreInterface;
        }

        private PECProvisioningInterface GetPecProvisioningInterface()
        {
            var pecProvisioningApiProxyUrl = ConfigurationManager.AppSettings["RequestDataNoAuth.PECProvisioning.ApiProxyUrl"];
            var pecProvisioningAdminUser = ConfigurationManager.AppSettings["RequestDataNoAuth.PECProvisioning.AdminUser"];
            var pecProvisioningAdminPswr = ConfigurationManager.AppSettings["RequestDataNoAuth.PECProvisioning.AdminPswd"];

            var pecProvisioningInterface = new PECProvisioningInterface(pecProvisioningApiProxyUrl, pecProvisioningAdminUser, pecProvisioningAdminPswr);
            return pecProvisioningInterface;
        }

        private Supervisore360Interface GetSupervisore360Interface()
        {
            Supervisore360Interface supervisore360Interface = null;
            var access_token = GetKeyKloakAccessTokenSupervisore();
            if (access_token != null)
            {
                var supervisore360CoreApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.ApiBaseUrl"];
                supervisore360Interface = new Supervisore360Interface(supervisore360CoreApiUrlBase, access_token);
            }
            return supervisore360Interface;
        }

        private string GetKeyKloakAccessToken()
        {
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ApiBaseUrl"];
            string keyCloakClientId = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ClientId"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings["RequestDataNoAuth.KeyCloak.ClientSecret"];
            var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

            return keykloakInterface.GetAccessToken();
        }

        private string GetKeyKloakAccessTokenSupervisore()
        {
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.KeyCloak.ApiBaseUrl"];
            string keyCloakClientId = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.KeyCloak.ClientId"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings["RequestDataNoAuth.Supervisore360.KeyCloak.ClientSecret"];
            var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

            return keykloakInterface.GetAccessToken();
        }

        public List<RequestAttachmentToProcessDocFly> RequestChangeDataNoAuth_GetRequestAttachmentToProcessDocFly()
        {
            var dbResults = _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachmentToProcessDocFly().ToList();

            return MapToRequestAttachments(dbResults);
        }

        private List<RequestAttachmentToProcessDocFly> MapToRequestAttachments(IEnumerable<USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachmentToProcessDocFly_Result> dbResults)
        {
            var requests = dbResults
                .Where(r => r.IdRichiesta.HasValue)
                .Select(MapToRequest)
                .GroupBy(x => x.RequestId)
                .Select(x => x.First())
                .ToList();

            foreach (var request in requests)
            {
                request.Attachments = GetAttachmentsForRequest(dbResults, request.RequestId);
            }

            return requests;
        }

        private RequestAttachmentToProcessDocFly MapToRequest(USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachmentToProcessDocFly_Result result)
        {
            var request = new RequestAttachmentToProcessDocFly
            {
                RequestId = result.IdRichiesta.Value,
                PracticeId = result.IdPratica,
                RequestType = (RequestChangeDataNoAuthType)result.TipoRichiesta
            };
            return request;
        }

        private List<RequestAttachmentToProcessDocFlyAttachment> GetAttachmentsForRequest(
            IEnumerable<USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachmentToProcessDocFly_Result> dbResults,
            Guid requestId)
        {
            return dbResults
                .Where(c => c.IdRichiesta == requestId && c.Nome != null)
                .Select(MapToAttachment)
                .GroupBy(x => x.Name)
                .Select(x => x.First())
                .ToList();
        }

        private RequestAttachmentToProcessDocFlyAttachment MapToAttachment(USP_RichiesteCambioDatiNonAutenticate_GetRequestAttachmentToProcessDocFly_Result file)
        {
            var attachment =  new RequestAttachmentToProcessDocFlyAttachment
            {
                Name = file.Nome,
                PathShare = file.PathShare,
                PdaId = file.PdaId,
                IdObjectStorage = file.IdObjectStorage
            };
            return attachment;
        }

        public List<Guid> RequestChangeDataNoAuth_GetRequestsDraftToDelete(int maxHoursDuration)
        {
            return _dalpi.ArubaProcedure_InterneContext.USP_RichiesteCambioDatiNonAutenticate_GetRequestsDraftToDelete(maxHoursDuration)
                .Select(r => r.Value)
                .ToList();
        }

        public Aruba.Business.DTO.ResponseGetDossier RequestChangeDataNoAuthOnline_GetDossier(Aruba.Business.DTO.RequestGetDossier request)
        {

            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_GetDossier(request.DossierGuid,
                                                                                                        request.Pec,
                                                                                                        request.Status,
                                                                                                        request.StatusId,
                                                                                                        request.IdsTransactionId,
                                                                                                        request.DossierType,
                                                                                                        request.IdsStatus).ToList();
            var response = new Aruba.Business.DTO.ResponseGetDossier();
            response.Dossiers = dbResponse.Select(d => new Aruba.Business.DTO.ResponseChangeDataNoAuthOnline
            {
                DossierGuid = d.DossierGuid,
                CreationUtcDate = d.CreationUtcDate,
                EditUtcDate = d.EditUtcDate,
                DossierType = d.DossierType,
                Email = d.Email,
                MobilePhone = d.MobilePhone,
                NewEmail = d.NewEmail,
                NewEmailValidationUtcDate = d.NewEmailValidationUtcDate,
                NewMobilePhone = d.NewMobilePhone,
                NewMobilePhoneValidationUtcDate = d.NewMobilePhoneValidationUtcDate,
                NewOtpSerialNumber = d.NewOtpSerialNumber,
                NewOtpValidationUtcDate = d.NewOtpValidationUtcDate,
                Pec = d.Pec,
                PecHolderIdentified = d.PecHolderIdentified,
                SalesChannel = d.SalesChannel,
                Subject = new Aruba.Business.DTO.RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = d.BusinessName,
                    FirstName = d.FirstName,
                    FiscalCode = d.FiscalCode,
                    LastName = d.LastName,
                    SubjectType = d.SubjectType,
                    VatCode = d.VatCode
                },
                Status = d.Status,
                IdsIdentificationUrl = d.IdsIdentificationUrl
            }).ToList();
            return response;
        }

        public List<Aruba.Business.DTO.ResponseJobCommunications> RequestChangeDataNoAuthOnline_GetAllDossiers_for_Communications(string dossierType, string statusCod, int? idsStatusElapsedHours, int? lastSentCommunicationElapsedDays)
        {
            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_GetDossiersToSendCommunications(dossierType, statusCod, idsStatusElapsedHours, lastSentCommunicationElapsedDays);
            var response = new List<Business.DTO.ResponseJobCommunications>();
            response = dbResponse.Select(d => new Aruba.Business.DTO.ResponseJobCommunications
            {
                DossierGuid = d.DossierGuid,
                CreationUtcDate = d.CreationUtcDate,
                EditUtcDate = d.EditUtcDate,
                DossierType = d.DossierType,
                Email = d.Email,
                MobilePhone = d.MobilePhone,
                NewEmail = d.NewEmail,
                NewEmailValidationUtcDate = d.NewEmailValidationUtcDate,
                NewMobilePhone = d.NewMobilePhone,
                NewMobilePhoneValidationUtcDate = d.NewMobilePhoneValidationUtcDate,
                Pec = d.Pec,
                IdsStatus = d.IdsStatus,
                PecHolderIdentified = d.PecHolderIdentified,
                SalesChannel = d.SalesChannel,
                Subject = new Aruba.Business.DTO.RequestChangeDataNoAuthOnlineSubject
                {
                    BusinessName = d.BusinessName,
                    FirstName = d.FirstName,
                    FiscalCode = d.FiscalCode,
                    LastName = d.LastName,
                    SubjectType = d.SubjectType,
                    VatCode = d.VatCode
                },
                Status = d.Status,
                IdsIdentificationUrl = d.IdsIdentificationUrl
            }).ToList();
            return response;
        }

        public Aruba.Business.DTO.RespTransactionIds RequestChangeDataNoAuthOnline_GetTransactionId(Aruba.Business.DTO.RequestChangeDataNoAuthOnlineDelete request)
        {
            ObjectParameter _dossierGuidRet = new ObjectParameter("DossierGuidRet", typeof(bool));
            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_GetTransactionIdByDossierId(request.DossierGuid).FirstOrDefault();
            var respTransactionIds = new Aruba.Business.DTO.RespTransactionIds();
            if (dbResponse != null)
            {
                respTransactionIds.IdsTransactionId = dbResponse.IdsTransactionId;
                respTransactionIds.IdsStatus = dbResponse.IdsStatus;
            }
            return respTransactionIds;
        }
        public Aruba.Business.DTO.RespTransactionIds USP_ChangeDataNoAuthOnline_GetTransactionIdsStatus(int? idsTransactionId)
        {
            ObjectParameter SuccessRet = new ObjectParameter("SuccessRet", typeof(bool));
            var dbResponse = _dalpi.ArubaProcedure_InterneContext.USP_ChangeDataNoAuthOnline_GetTransactionIdsStatus(idsTransactionId, SuccessRet).FirstOrDefault();

            return new Business.DTO.RespTransactionIds
            {
                IdsTransactionId = dbResponse?.IdsTransactionId,
                IdsStatus = dbResponse?.IdsStatus
            };

        }
    }
}
