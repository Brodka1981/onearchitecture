using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Technorail.DAL;
using Aruba.Business.ReadModel;
using Enums = Aruba.Business.ReadModel.Enums;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;

namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_PLESK_ReadModelInterface : ModelInterfaceBase
    {
        private ArubaTechnorailDAL dal;

        public TECHNO_PLESK_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
            this.dal = new ArubaTechnorailDAL();
        }

        public TECHNO_PLESK_ReadModelInterface(UserContext userContext, ArubaTechnorailDAL dal)
            : base(userContext)
        {
            this.dal = dal;
        }


        public List<ProcessiLicenzePleskData> GetProcessiLicenzePlesk(int? IDPleskLicense = null, int? IDMetodoPlesk = null, int? IDLicenza = null, string IDStatiProcessoPlesk = null, int? Limit = null)
        {
            // 
            var result = new List<ProcessiLicenzePleskData>();
            var processiLicenzePleskItems = dal.ArubaTechnorailContext.USP_PleskLicenses_GetProcessiLicenzePlesk(IDPleskLicense, IDMetodoPlesk, IDLicenza, IDStatiProcessoPlesk, Limit);
            if (processiLicenzePleskItems != null)
            {
                result = processiLicenzePleskItems.Select(item => new ProcessiLicenzePleskData
                {
                    IDPleskLicense = item.IDPleskLicense,
                    IDMetodoPlesk = item.IDMetodoPlesk,
                    IDLicenza = item.IDLicenza.HasValue ? item.IDLicenza.Value : 0,
                    ServizioChiamante = item.ServizioChiamante,
                    IDStatoProcesso = item.IDStatoProcesso,
                    ProcessBrokerRequest = item.ProcessBrokerRequest,
                    Metodo = item.Metodo,
                    TotaleFasi = item.TotaleFasi,
                    NumeroTentativi = item.NumeroTentativi,
                    StatoProcesso = item.StatoProcesso,
                    NumeroFase = item.NumeroFase,
                    DataInserimento = item.DataInserimento,
                    Evaso = item.Evaso,
                    DataElaborazione = item.DataElaborazione,
                    MessaggioElaborazione = item.MessaggioElaborazione,
                    NumeroTentativiEseguiti = item.NumeroTentativiEseguiti,
                    NumeroTentativiRestanti = item.NumeroTentativiRestanti.HasValue ? item.NumeroTentativiRestanti.Value : 0
                }).ToList();
            }

            return result;
        }
        public PleskLicenseDetails GetInfoPleskLicense(string codiceLicenza, int? iDLicenza)
        {

            PleskLicenseDetails result = null;
            var licenza= dal.ArubaTechnorailContext.USP_PleskLicenses_GetInfoPleskLicense(codiceLicenza, iDLicenza).SingleOrDefault();
            if (licenza != null)
            {
                result = new PleskLicenseDetails
                {
                    IDLicenza =licenza.IDLicenza,
                    CodiceLicenza =licenza.CodiceLicenza,
                    DataInizioLicenza =licenza.DataInizioLicenza,
                    DataScadenzaLicenza =licenza.DataScadenzaLicenza,
                    DataCessazioneLicenza = licenza.DataCessazioneLicenza,
                    CodiceAttivazione = licenza.CodiceAttivazione,
                    IDLicenzaMadre = licenza.IDLicenzaMadre,
                    NomeTabServizio = licenza.NomeTabServizio,
                    ServiceID = licenza.ServiceID,
                    DataAssegnazione = licenza.DataAssegnazione,
                    OperatoreAssegnazione = licenza.OperatoreAssegnazione,
                    DataRevoca = licenza.DataRevoca,
                    OperatoreRevoca = licenza.OperatoreRevoca,
                    AssignedTo = licenza.AssignedTo,
                    IPServer = licenza.IPServer,
                    DescrizioneLicenza = licenza.DescrizioneLicenza,
                    DescrizioneCategoria = licenza.DescrizioneCategoria,
                    IsLease = licenza.IsLease
                };
            }

            return result;
        }
        public PleskLicenseKeyInfo GetKeyInfo(int IDPleskLicense)
        {

            var result = new PleskLicenseKeyInfo();

            var infoStatoProcesso = GetProcessiLicenzePlesk(IDPleskLicense: IDPleskLicense).FirstOrDefault();
            var infoPleskLicense = new PleskLicenseDetails();
            if (infoStatoProcesso != null)
            {
                result.PleskMethods = (Enums.PleskMethods)infoStatoProcesso.IDMetodoPlesk;

                switch ((Enums.PleskMethods)infoStatoProcesso.IDMetodoPlesk)
                {
                    case Enums.PleskMethods.CreateKey:
                        switch (infoStatoProcesso.IDStatoProcesso)
                        {
                            case (int)Enums.PleskProcessStatus.Chiuso:
                                infoPleskLicense = GetInfoPleskLicense(null, infoStatoProcesso.IDLicenza);
                                result.Licenza = infoPleskLicense;
                                result.Success = infoPleskLicense != null ? true : false;
                                result.ErrorMessage = infoPleskLicense != null ? null : MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST;
                                break;
                            case (int)Enums.PleskProcessStatus.Errore:
                                result.Success = false;
                                result.ErrorMessage = MessageCodesLicensePlesk.ERR_LICENSEPLESK_GENERIC_PROCESSING_MESSAGE;
                                result.ErrorMessage.Message = infoStatoProcesso.MessaggioElaborazione;
                                break;
                            case (int)Enums.PleskProcessStatus.Aperto:
                            default: // lo stato non può mai essere nullo
                                result.Success = false;
                                result.ErrorMessage = MessageCodesLicensePlesk.ERR_LICENSEPLESK_GETKEYINFO_PROCESS_OPEN;
                                break;
                        }
                        break;
                    case Enums.PleskMethods.TerminateKey:
                        switch ((Enums.PleskProcessStatus)infoStatoProcesso.IDStatoProcesso)
                        {                            
                            case Enums.PleskProcessStatus.Errore:
                                result.Success = false;
                                result.ErrorMessage = MessageCodesLicensePlesk.ERR_LICENSEPLESK_GENERIC_PROCESSING_MESSAGE;
                                result.ErrorMessage.Message = infoStatoProcesso.MessaggioElaborazione;
                                break;
                            case Enums.PleskProcessStatus.Chiuso:
                                result.Success = true;
                                result.ErrorMessage = MessageCodesLicensePlesk.INF_LICENSEPLESK_GETKEYINFO_PROCESS_CLOSE;
                                break;
                            case Enums.PleskProcessStatus.Aperto:
                            default:
                                result.Success = false;
                                result.ErrorMessage = MessageCodesLicensePlesk.ERR_LICENSEPLESK_GETKEYINFO_PROCESS_OPEN;
                                break;
                        }
                        break;
                    default:
                        break;
                }

                           
            }
            else
            {
                ///licenza non trovata
                result = new PleskLicenseKeyInfo
                {
                    Success = false,
                    ErrorMessage = MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST
                };
            }
            return result;
        }

        public bool CheckCategoriaPleskLicense(int idTipoLicenza)
        {
            var outCategoria = new ObjectParameter("OutCategoria", typeof(bool));
            dal.ArubaTechnorailContext.USP_PleskLicenses_CheckCategoria(idTipoLicenza, outCategoria);

            bool ret = Convert.ToBoolean(outCategoria.Value);

            return ret;
        }

        public TypePleskLicenseDetail GetTypePleskLicenseDetail(int IDTypeLicense)
        {
            TypePleskLicenseDetail result = null;

            var typeLicense = dal.ArubaTechnorailContext.USP_PleskLicenses_TypeLicenseDetails(IDTypeLicense).SingleOrDefault();

            if (typeLicense != null)
            {
                result = new TypePleskLicenseDetail
                {
                    IdTypeLicense = typeLicense.IDTipoLicenza,
                    Description = typeLicense.Descrizione,
                    LicenseDescription = typeLicense.DescrizioneLicenza,
                    ExsclusiveGroup = typeLicense.GruppoEsclusivo,
                    IdLicenseCategory = typeLicense.IDCategoriaLicenza,
                    CategoryDescription = typeLicense.DescrizioneCategoria,
                    IsLease = typeLicense.IsLease,
                    Supplier = typeLicense.Fornitore,
                    KeyType = typeLicense.KeyType,
                    KeyLicense = typeLicense.KeyLicenza
                };
            }

            return result;

        }

        public LicensePhase GetLicensePhase(int idPleskLicense, int PhaseNumber)
        {
            LicensePhase result = null;

            var phase = dal.ArubaTechnorailContext.USP_PleskLicenses_GetFaseLicenza(idPleskLicense, PhaseNumber).SingleOrDefault();

            if (phase != null)
            {
                result = new LicensePhase
                {
                    IdPleskLicense = phase.IDPleskLicense,
                    PhaseNumber = phase.NumeroFase,
                    ModelBrokerRequest = phase.ModelBrokerRequest,
                    DateInsert = phase.DataInserimento,
                    Done = phase.Evaso,
                    ProcessingDate = phase.DataElaborazione,
                    ProcessingMessage = phase.MessaggioElaborazione,
                    NumberAttempts = phase.NumeroTentativi
                };
            }

            return result;
        }

    
        public PleskLicensesServerDedicatiRichiesteInfoResult GetServerDedicatiRichiesteLicenzePlesk(int? IDRichiesta=null, int? IDServizio=null,string TabServizio=null,int?IDPleskLicense=null,int?IDOrdine=null,bool?StatoRichiesta=null)
    {
        PleskLicensesServerDedicatiRichiesteInfoResult result = new PleskLicensesServerDedicatiRichiesteInfoResult();


            var richieste = dal.ArubaTechnorailContext.USP_PleskLicenses_GetServerDedicatiRichieste(IDRichiesta, IDServizio, TabServizio, IDPleskLicense, IDOrdine, StatoRichiesta).ToList();
            result.ServerDedicatiRichieste = richieste.Select(richiesta => new PleskLicensesServerDedicatiRichiesteInfo
            {
                IDRichiesta = richiesta.IDRichiesta,
                IDServizio = richiesta.IDServizio,
                TabServizio = richiesta.TabServizio,
                IDPleskLicense = richiesta.IDPleskLicense,
                IDOrdine = richiesta.IDOrdine,
                InvioEMail = richiesta.InvioEMail,
                EmailCliente = richiesta.EmailCliente,
                StatoRichiesta = richiesta.StatoRichiesta,
                ErroreRichiesta = richiesta.ErroreRichiesta,
                StatoInvioEmail =richiesta.StatoRichiesta,
                ErroreInvioEmail=richiesta.ErroreInvioEmail
            }).ToList();
            return result;
    }
        public List<PleskLicensesComposizioneLicenza> GetComposizioneLicenzaLicenzePlesk(int? IDOrdine = null, int? IDTipoLicenzaMadre = null)
        {
           
            List<PleskLicensesComposizioneLicenza> result = new List<PleskLicensesComposizioneLicenza>();


            var composizione = dal.ArubaTechnorailContext.USP_PleskLicenses_GetComposizioneLicenza(IDOrdine, IDTipoLicenzaMadre).ToList();
            result = composizione.Select(c => new PleskLicensesComposizioneLicenza
            {
                IDOrdine = c.IDOrdine.GetValueOrDefault(0),
                IDAnagrafica = c.IDAnagrafica ,
                IDArticoloOrdine = c.IDArticoloOrdine,
                DataOrdine = c.DataOrdine,
                DataAttivazione = c.DataAttivazione,
                DataScadenza = c.DataScadenza,
                IDItems = c.IDItems,
                IDArticolo = c.IDArticolo,
                IDCollegamento = c.IDCollegamento,
                NomeTabCollegamento = c.NomeTabCollegamento,
                DataEvasione = c.DataEvasione,
                Quantita = c.Quantita,
                FlagEvaso = c.FlagEvaso,
                FlagDisdetto = c.FlagDisdetto,
                IDTipoLicenza = c.IDTipoLicenza,
                InUsoServerDedicati = c.InUsoServerDedicati,
                DescrizioneLicenza = c.DescrizioneLicenza,
                IDCategoriaLicenza = c.IDCategoriaLicenza,
                IsLease = c.IsLease,
                IDCategoria = c.IDCategoria,
                IDSottocategoria = c.IDSottocategoria,
                DescrizioneArt = c.DescrizioneArt,
                DescrizioneFullArt = c.DescrizioneFullArt
            }).ToList();
            return result;
        }

        public List<PleskLicenseDetails> GetInfoChildPleskLicense(string codiceLicenza, int? iDLicenza, string language = "it")
        {

            List<PleskLicenseDetails> result = null;
            var licenze = dal.ArubaTechnorailContext.USP_PleskLicenses_GetInfoChildPleskLicense(codiceLicenza, iDLicenza, language);
            if (licenze != null)
            {
                result = licenze.Select(licenza => new PleskLicenseDetails
                {
                    IDLicenza = licenza.IDLicenza,
                    CodiceLicenza = licenza.CodiceLicenza,
                    DataInizioLicenza = licenza.DataInizioLicenza,
                    DataScadenzaLicenza = licenza.DataScadenzaLicenza,
                    DataCessazioneLicenza = licenza.DataCessazioneLicenza,
                    CodiceAttivazione = String.IsNullOrWhiteSpace(licenza.CodiceAttivazione)? string.Empty : licenza.CodiceAttivazione,
                    IDLicenzaMadre = licenza.IDLicenzaMadre,
                    NomeTabServizio = licenza.NomeTabServizio,
                    ServiceID = licenza.ServiceID,
                    DataAssegnazione = licenza.DataAssegnazione,
                    OperatoreAssegnazione = licenza.OperatoreAssegnazione,
                    DataRevoca = licenza.DataRevoca,
                    OperatoreRevoca = licenza.OperatoreRevoca,
                    AssignedTo = licenza.AssignedTo,
                    IPServer = licenza.IPServer,
                    DescrizioneLicenza = licenza.DescrizioneLicenza,
                    DescrizioneCategoria = licenza.DescrizioneCategoria,
                    IsLease = licenza.IsLease
                }).ToList();
            }

            return result;
        }
        
        public List<PleskLicenseDataPreview> GetCodAndDescrByIDServer(int serverId)
        {
            return dal.ArubaTechnorailContext.USP_PleskLicenses_GetCodAndDescrByIDServer(serverId)
                .Select(license => new PleskLicenseDataPreview
                {
                    CodiceLicenza = license.CodiceLicenza,
                    //le descrizioni di STD_TipiLicenze contengono caratteri superflui per questa chiamata separati da un pipe
                    DescrizioneLicenza = license.DescrizioneLicenza.Split('|')[0] //prendo solo i caratteri prima del pipe
                }).ToList();            
        }

        public List<PleskLicenseChildInfo> GetPleskLicenseInfoWithAddsOn(string licenseCode, int? licenseId = null, string language = "it")
        {
            List<PleskLicenseChildInfo> licenseAddOnList = null;

            var InfoChildPleskLicense = dal.ArubaTechnorailContext.USP_PleskLicenses_GetInfoChildPleskLicense(licenseCode, licenseId, language);

            if (InfoChildPleskLicense != null)
            {
                licenseAddOnList = InfoChildPleskLicense.Select(c => new PleskLicenseChildInfo()
                {
                    AssignedTo = c.AssignedTo,
                    CodiceAttivazione = c.CodiceAttivazione,
                    CodiceLicenza = c.CodiceLicenza,
                    DataAssegnazione = c.DataAssegnazione,
                    DataCessazioneLicenza = c.DataCessazioneLicenza,
                    DataInizioLicenza = c.DataInizioLicenza,
                    DataRevoca = c.DataRevoca,
                    DataScadenzaLicenza = c.DataScadenzaLicenza,
                    DescrizioneCategoria = c.DescrizioneCategoria,
                    DescrizioneLicenza = c.DescrizioneLicenza,
                    IDLicenza = c.IDLicenza,
                    IDLicenzaMadre = c.IDLicenzaMadre,
                    IPServer = c.IPServer,
                    IsLease = c.IsLease,
                    NomeTabServizio = c.NomeTabServizio,
                    OperatoreAssegnazione = c.OperatoreAssegnazione,
                    OperatoreRevoca = c.OperatoreRevoca,
                    ServiceID = c.ServiceID
                }).ToList();
            }

            return licenseAddOnList;
        }        
        public PleskLicensesComunicazioniLicenzeInfoResult GetComunicazioniLicenze(int? iDComunicazione = null, int? iDServizio = null, string tabServizio = null, int? iDLicenza = null, int? iDOrdine = null, bool? statoInvio = null)
        {
            PleskLicensesComunicazioniLicenzeInfoResult result = new PleskLicensesComunicazioniLicenzeInfoResult();

            var comunicazioni = dal.ArubaTechnorailContext.USP_PleskLicenses_GetComunicazioniLicenze(iDComunicazione, iDServizio, tabServizio, iDLicenza, iDOrdine, statoInvio).ToList();
            result.ComunicazioniLicenze = comunicazioni.Select(comunicazione => new PleskLicensesComunicazioniLicenzeInfo
            {
                IDComunicazione = comunicazione.IDComunicazione,
                IDServizio = comunicazione.IDServizio,
                TabServizio = comunicazione.TabServizio,
                IDLicenza = comunicazione.IDLicenza,
                IDOrdine = comunicazione.IDOrdine,
                EmailCliente = comunicazione.EmailCliente,
                LanguageISOCode = comunicazione.LanguageISOCode,
                ServiceTypeCode = comunicazione.ServiceTypeCode,
                NotificationTypeCode = comunicazione.NotificationTypeCode,
                Oggetto = comunicazione.Oggetto,
                Contenuto = comunicazione.Contenuto,
                DataInvioOnUtc = comunicazione.DataInvioOnUtc,
                UniqueContextCode = comunicazione.UniqueContextCode,
                StatoInvio = comunicazione.StatoInvio,
                ErroreInvio = comunicazione.ErroreInvio               
            }).ToList();
            return result;
        }


        public PleskLicensesComunicazioniLicenzeInfoResult GetComunicazioniLicenzeUndelivered(int? limit = null, DateTime? minDate = null, DateTime? maxDate = null)
        {
            var result = new PleskLicensesComunicazioniLicenzeInfoResult();

            var comunicazioni = dal.ArubaTechnorailContext.USP_PleskLicenses_GetComunicazioniLicenzeUndelivered(limit, minDate, maxDate);
            if (comunicazioni != null)
            {
                result.ComunicazioniLicenze = comunicazioni.Select(comunicazione => new PleskLicensesComunicazioniLicenzeInfo
                {
                    IDComunicazione = comunicazione.IDComunicazione,
                    IDServizio = comunicazione.IDServizio,
                    TabServizio = comunicazione.TabServizio,
                    IDLicenza = comunicazione.IDLicenza,
                    IDOrdine = comunicazione.IDOrdine,
                    EmailCliente = comunicazione.EmailCliente,
                    LanguageISOCode = comunicazione.LanguageISOCode,
                    ServiceTypeCode = comunicazione.ServiceTypeCode,
                    NotificationTypeCode = comunicazione.NotificationTypeCode,
                    Oggetto = comunicazione.Oggetto,
                    Contenuto = comunicazione.Contenuto,
                    DataInvioOnUtc = comunicazione.DataInvioOnUtc,
                    UniqueContextCode = comunicazione.UniqueContextCode,
                    StatoInvio = comunicazione.StatoInvio,
                    ErroreInvio = comunicazione.ErroreInvio
                }).ToList();
            }
             
            return result;
        }

        public List<PleskLicLicense> GetPleskLicenses()
        {
            //Get all licenses from table
            return dal.ArubaTechnorailContext.Database.SqlQuery<PleskLicLicense>(
               @"SELECT *
              FROM [Technorail].[dbo].[Lic_Licenze]
              WHERE IDLicenzaMadre IS null")
           .ToList() ;
        }

        public PleskTuxCareChildLicense GetPleskLicenseStatus(int idLicenza)
        {
            return dal.ArubaTechnorailContext.Database.SqlQuery<PleskTuxCareChildLicense>(
            @"SELECT CAST(
            CASE WHEN EXISTS (
                SELECT 1 
                FROM [dbo].[Lic_Licenze] child
                INNER JOIN [dbo].[LicenzeTuxCareMapping] tm 
                    ON child.IDTipoLicenza = tm.idTipoLicenzaTuxCare
                WHERE child.IDLicenzaMadre = @idLicenza
                AND child.DataRichiestaCessazione IS NULL
                AND child.DataCessazioneLicenza IS NULL
            ) 
            THEN 0 
            ELSE 1 
            END AS BIT) AS HasActiveTuxCareChildLicense;",
                new SqlParameter("@idLicenza", idLicenza)).FirstOrDefault()
           ;
        }
       
        public bool UpdatePleskLicenseKey(int idLicenza, string chiaveLicenza)
        {
            var result = true;
            try
            {
                var rowcount = dal.ArubaTechnorailContext.Database.ExecuteSqlCommand(
                   @"UPDATE [dbo].[Lic_Licenze]
                         SET [ChiaveLicenza] = @chiaveLicenza
                         WHERE IDLicenza = @idLicenza
                        SELECT @@ROWCOUNT;",
                      new SqlParameter("@idLicenza", idLicenza),
                      new SqlParameter("@chiaveLicenza", chiaveLicenza)).ToInt();
              
                if (rowcount != 1)
                {
                    result = false;
                }
                //else
                //{
                //    dal.ArubaTechnorailContext.SaveChanges();
                //}
            }
            catch
            {
                result = false;
            }
            return result;
        }


        public bool UpdateELSPleskLicense(int idLicenza, DateTime dataScadenzaLicenza)
        {
            var result = true;
            try
            {
                dal.ArubaTechnorailContext.USP_PleskLicenses_UpdateELSPleskLicense(idLicenza, dataScadenzaLicenza);
                
                dal.ArubaTechnorailContext.USP_LicenzeTuxCareCoda_Insert(idLicenza, (int)Enums.PleskElsTipoCoda.AGGIUNTA);
            }
#pragma warning disable CS0168 // La variabile è dichiarata, ma non viene mai usata
            catch (Exception ex)
#pragma warning restore CS0168 // La variabile è dichiarata, ma non viene mai usata
            {
                result = false;
            }
            return result;
        }

        public bool USP_PleskLicenses_CloseELSPleskLicense(int idLicenza, DateTime dataRichiestaCessazione, DateTime dataCessazioneLicenza)
        {
            var result = true;
            try
            {
                dal.ArubaTechnorailContext.USP_PleskLicenses_CloseELSPleskLicense(idLicenza, dataRichiestaCessazione, dataCessazioneLicenza);

                dal.ArubaTechnorailContext.USP_LicenzeTuxCareCoda_Insert(idLicenza, (int)Enums.PleskElsTipoCoda.DISATTIVAZIONE);
            }
            catch
            {
                result = false;
            }
            return result;
        }
    }
}
   