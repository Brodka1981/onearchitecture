using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.ServiceReferences.CBASEC_ServiceReference;


namespace Aruba.Workflow.ArubaWF.DcServices
{
    public class OPSendEmailPleskLicenses : OperationBase<DTO.PleskLicensesServerDedicatiSendEmailRequest, ReadModel.PleskLicensesNullWorkflowResult, SendEmaiPleskLicensesValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSendEmailPleskLicenses(DTO.PleskLicensesServerDedicatiSendEmailRequest parameter) : base(parameter) { }

 
        public override void Run()
        {
            Result = new ReadModel.PleskLicensesNullWorkflowResult();

            DTO.PleskLicensesServerDedicatiSendEmailRequest sendEmailData = Parameter;
            DTO.PleskLicensesComunicazioniLicenze comunicazione = new DTO.PleskLicensesComunicazioniLicenze();
            
            var modelInterface = new TECHNO_PLESK_ModelInterface(UserContext);
            var readModelInterface = new TECHNO_PLESK_ReadModelInterface(UserContext);
            var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext); //needed to retrieve customer details
           
            List<ReadModel.PleskLicenseDetails> licenseDetail = new List<ReadModel.PleskLicenseDetails>();
            string languageIsoCode = "it";

            ReadModel.LanguageType languageType = ReadModel.LanguageType.it;

            string login = "";
            string nomeCognomeOragioneSociale = "";

            try
            {
                var serverDetails = technoServReadModelInterface.GetDedicatedServerDetails(Parameter.IDServizio);

                if (serverDetails != null)
                {

                    int loginID = (int)serverDetails.IdLogin;
                    login = technoCustReadModelInterface.GetLoginByLoginId(loginID).Login;

                    //Get Customer Data
                    var customerInfo = technoCustReadModelInterface.GetAnagraficaByLoginId((int)loginID);

                    if (customerInfo != null)
                    {
                        //dati cliente
                        if (customerInfo.FirstName != "") { nomeCognomeOragioneSociale = customerInfo.FirstName + " " + customerInfo.BusinessName; }
                        else { nomeCognomeOragioneSociale = customerInfo.BusinessName; }

                        if(customerInfo.CommLanguage != null) //If CommLanguage is not null, assigning to languageIsoCode
                        {
                            languageIsoCode = customerInfo.CommLanguage;
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_IDLOGIN_NOT_VALID.AddPar(loginID));
                    }
                }

                var serverName = technoServReadModelInterface.GetDedicatedServerName(Parameter.IDServizio);

                /* cerco i dati della licenza */
                licenseDetail = readModelInterface.GetInfoChildPleskLicense(Parameter.CodiceLicenza,Parameter.IDLicenzaMadre, languageIsoCode);
                
                if (licenseDetail!=null)
                {
                    /* parametri per NotificationV2 */
                    NTF.ServiceTypes serviceType = NTF.ServiceTypes.DCSERVICE;
                    NTF.NotificationTypes notificationType = NTF.NotificationTypes.AttivaLicenzePleskSD;
                    List<NTF.Parameter> ntfParameters = new List<NTF.Parameter>();   /* Parametri della notifica */
                    NTF.AdditionalInfo additionalInfo = new NTF.AdditionalInfo();  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                    List<NTF.Recipient> recipients = new List<NTF.Recipient>(); /* indirizzo email, numero di telefono o utente notifica push */
                    List<string> parametersList = LicensePlesktUtilities.GetNotificationParameters(serviceType.ToString(), notificationType.ToString());

                    string uniqueContextCode = string.Format("{0}-{1}-{2}-{3}", Parameter.TabServizio, Parameter.IDServizio, notificationType.ToString(),Guid.NewGuid().ToString());
                    DateTime dataSendUtc = DateTime.UtcNow;
                    string customerRecipient = Parameter.EmailCliente;

                    recipients.Add(new NTF.Recipient(customerRecipient.Trim(), NTF.AddressTypes.Mail));

                // SET PARAMETER FOR NOTIFICATION
                    additionalInfo.CustomerID = 0;
                    additionalInfo.CompanyID = 1;
                    additionalInfo.OrderID = Parameter.IDOrdine.ToString();
                    additionalInfo.ServiceID = Parameter.IDServizio;
                    additionalInfo.ContractCode = "";
                    additionalInfo.UniqueContextCode = uniqueContextCode;
                    List<DetailLicense> listAddon = new List<DetailLicense>();

                    comunicazione.IDServizio = Parameter.IDServizio;
                    comunicazione.TabServizio = Parameter.TabServizio;
                    comunicazione.IDLicenza = Parameter.IDLicenzaMadre;
                    comunicazione.IDOrdine = Parameter.IDOrdine;
                    comunicazione.EmailCliente = customerRecipient;
                    comunicazione.LanguageISOCode = languageIsoCode;
                    comunicazione.ServiceTypeCode = serviceType.ToString();
                    comunicazione.NotificationTypeCode = notificationType.ToString();
                    comunicazione.DataInvioOnUtc = dataSendUtc;
                    comunicazione.UniqueContextCode = uniqueContextCode;
                    
                    foreach (var license in licenseDetail)
                    {

                        if (license.IDLicenzaMadre.GetValueOrDefault(0) > 0)
                        {
                            DetailLicense AddOn = new DetailLicense();
                            AddOn.IDLicenza = license.IDLicenza;
                            AddOn.CodiceLicenza = license.CodiceLicenza;
                            AddOn.CodiceAttivazione = license.CodiceAttivazione;
                            AddOn.IDLicenzaMadre = license.IDLicenzaMadre;
                            AddOn.DescrizioneLicenza = license.DescrizioneLicenza;

                            listAddon.Add(AddOn);
                        }
                        else
                        {
                            ntfParameters.Add(new NTF.Parameter("CODICEATTIVAZIONEPLESK", license.CodiceAttivazione));
                            ntfParameters.Add(new NTF.Parameter("DESCRIZIONEPLESK", license.DescrizioneLicenza));
                            ntfParameters.Add(new NTF.Parameter("IDORDINE", Parameter.IDOrdine));
                            ntfParameters.Add(new NTF.Parameter("NUMLICENZAPLESK", license.CodiceLicenza));
                            ntfParameters.Add(new NTF.Parameter("SERVERNAME", serverName));
                        }
                    }

                                            
                    ntfParameters.Add(new NTF.Parameter("EXISTADDON", (listAddon.Count > 0 ? 1 : 0)));
                    ntfParameters.Add(new NTF.Parameter("NOMECOGNOMEORAGIONESOCIALE", nomeCognomeOragioneSociale));
                    ntfParameters.Add(new NTF.Parameter("P:LOGIN", login));

                    if (listAddon.Count > 0)
                    {
                        
                       ntfParameters.Add(
                        new NTF.Parameter("ADDON", listAddon.Select(x => new
                           {
                               NOMEADDON = x.DescrizioneLicenza,
                               LICENZAADDON = x.CodiceLicenza,
                               CODICEATTIVAZIONEADDON = x.CodiceAttivazione
                           }).ToList()));
                    }
                    else
                    {
                       
                        List<DetailLicense> emptyAddon = new List<DetailLicense>();
                        emptyAddon.Add(new DetailLicense() {
                             IDLicenza=0,
                            CodiceLicenza = string.Empty,
                            CodiceAttivazione = string.Empty,
                            IDLicenzaMadre =0,
                            DescrizioneLicenza =string.Empty
                        });
                        ntfParameters.Add(
                      new NTF.Parameter("ADDON", emptyAddon.Select(x => new
                      {
                          NOMEADDON = x.DescrizioneLicenza,
                          LICENZAADDON = x.CodiceLicenza,
                          CODICEATTIVAZIONEADDON = x.CodiceAttivazione
                      }).ToList()));

                        //DetailLicense
                    }
                    var parToNotify = LicensePlesktUtilities.normalizeNotificationParameters(ntfParameters, parametersList);
                    NTF.NotificationsCaller.SendNotification(
                        serviceType,
                        notificationType,
                        recipients: recipients,
                        parameters: parToNotify,  /* Parametri della notifica */
                        languageIsoCode: languageIsoCode,  /* lingua del template */
                        additionalInfo: additionalInfo,  /* informazioni aggiuntive a fini di ricerca (opzionali) */
                        customInfo: null    /* oggetto generico con info non previste negli AdditionalInfo (opzionale) */
                        );
                    //Registro la Comunicazione inviata

                    int idComunicazione = modelInterface.InsertComunicazioniLicenze(comunicazione.IDServizio, comunicazione.TabServizio, comunicazione.IDLicenza, comunicazione.IDOrdine, comunicazione.EmailCliente, comunicazione.LanguageISOCode, comunicazione.ServiceTypeCode, comunicazione.NotificationTypeCode, comunicazione.Oggetto, comunicazione.Contenuto, comunicazione.DataInvioOnUtc, comunicazione.UniqueContextCode);

                }
                else
            {
                // non ho trovato la licenza
                throw new WorkflowOperationException(MessageCodesLicensePlesk.ERR_LICENSEPLESK_PLESKLICENSE_DOES_NOT_EXIST);
            }
              


                }
                catch (WorkflowOperationException)
                {
                    throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SENDEMAIL_EXCEPTION, e))
                {
                    SystemException = e
                };
            }
        }
        class DetailLicense
        {
            public int IDLicenza { get; set; }
            public string CodiceLicenza { get; set; }
            public string CodiceAttivazione { get; set; } = string.Empty;
            public int? IDLicenzaMadre { get; set; }
            public string DescrizioneLicenza { get; set; }
          
        }
        public override void Reverse()
        {
        }
     }
}