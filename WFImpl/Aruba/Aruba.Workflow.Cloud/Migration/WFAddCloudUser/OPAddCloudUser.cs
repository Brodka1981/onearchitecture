using Aruba.Interfaces.ReadModel;
using System.Linq;
using DTO = Aruba.Business.DTO;
using Aruba.ServiceReferences;
using RM = Aruba.Business.ReadModel;
using Aruba.ServiceReferences.WsAdminService;
using System;
using Aruba.ServiceReferences.WsAdminMaster;
using Aruba.Interfaces.Model;
using Aruba.Workflow.Cloud.Common;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;

namespace Aruba.Workflow.Cloud
{
    public class OPAddCloudUser : OperationBase<DTO.AddCloudUserRequest, RM.AddCloudUserResult, NullWorkflowOperationValidator<DTO.AddCloudUserRequest>>
    {
        private class CompanyInfo
        {
            public int CompanyId { get; set; }
            public string CompanyPrefixCode { get; set; }
            public int? ParentCompanyId { get; set; }
            public string ParentCompanyPrefixCode { get; set; }
        }

        private const string ServiceType_OpenStackPro = "CloudServer.OpenStackPro";
        private const string ServiceType_Backup = "CloudBackup";

        private const string ServiceStatus_Deleted = "Deleted";

        private const int InvalidUserCompanyErrorCode = 149;

        public OPAddCloudUser(DTO.AddCloudUserRequest parameter) : base(parameter) { }

        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public override void Reverse() { /*Nothing to do*/ }

        private static bool IsFrEsCom(TECHNO_CLOUD_ReadModelInterface rmi, int companyId)
        {
            return rmi.GetCloudCompaniesSettings().Any(cs => cs.CompanyID == companyId);
        }

        private static CompanyInfo GetCompanyInfo(WsAdminClient wsAdminClient, int companyId)
        {
            var getCompanyResult = wsAdminClient.GetCompany(companyId);
            if (!getCompanyResult.Success)
                throw new Exception($"Error getting company {companyId}: {getCompanyResult.ResultMessage}");

            var company = getCompanyResult.Value;
            WsResultOfCompany getParentCompanyResult = null;
            if (company.ParentCompanyID != null)
            {
                getParentCompanyResult = wsAdminClient.GetCompany(company.ParentCompanyID.Value);
                if (!getParentCompanyResult.Success)
                    throw new Exception($"Error getting company {company.ParentCompanyID}: {getParentCompanyResult.ResultMessage}");
            }

            return new CompanyInfo
            {
                CompanyId = companyId,
                CompanyPrefixCode = company.PrefixCode,
                ParentCompanyId = company.ParentCompanyID,
                ParentCompanyPrefixCode = getParentCompanyResult?.Value?.PrefixCode
            };
        }

        private static Language? MapLanguage(string commLanguage)
        {
            if (string.IsNullOrWhiteSpace(commLanguage))
                return null;

            Language lang;
            if (!Enum.TryParse(commLanguage.ToLowerInvariant(), out lang)) 
            {
                lang = Language.en;
            }

            return lang;
        }

        public override void Run()
        {
            var technoCustRMI = new TECHNO_CUST_ReadModelInterface(UserContext);
            var technoCloudRMI = new TECHNO_CLOUD_ReadModelInterface(UserContext);
            var technoMI = new TECHNO_CLOUD_ModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var serviceManager = new ServiceManager();

            using (var wsAdminClient = serviceManager.GetWsAdminService())
            using (var wsAdminMasterClient = serviceManager.GetWsAdminMasterClient())
            {

                //Verifica se esiste già un utente Cloud associato alla IDLogin specificata e, se di company ARUBA SPA (ARU-FRESCOM (domanda)  ) lo restituisce
                var activeCC = technoCloudRMI.GetActiveCloudComputing(Parameter.IDLogin);
                if (activeCC != null && (activeCC.UserID == null || activeCC.CompanyID == null))
                {
                    activeCC = null;
                }

                if (activeCC != null && IsFrEsCom(technoCloudRMI, activeCC.CompanyID.Value))
                {
                    var ccCompanyInfo = GetCompanyInfo(wsAdminClient, activeCC.CompanyID.Value);
                    Result = new RM.AddCloudUserResult
                    {
                        UserID = activeCC.UserID.Value,
                        Username = activeCC.Username,
                        CompanyID = ccCompanyInfo.CompanyId,
                        CompanyPrefixCode = ccCompanyInfo.CompanyPrefixCode,
                        ParentCompanyID = ccCompanyInfo.ParentCompanyId,
                        ParentCompanyPrefixCode = ccCompanyInfo.ParentCompanyPrefixCode
                    };
                    return;
                }

                // Recupero solo IDAnagrafica in quanto USP non aggiornata
                var getAnagraficaResult = technoCustRMI.GetAnagraficaByLoginId(Parameter.IDLogin);

                // USP più aggiornata con Cell e Tel separati
                var anagrafica = technoCustRMI.GetAnagraficaDetails(getAnagraficaResult.IDAnagrafica);



                //1 - Verifica che i servizi specificati in input.CloudServices siano validi, tramite chiamata a metodo WsAdminMaster::GetServices
                var services = Parameter.CloudServices.Select(s => new ServiceIdentity 
                {
                    DataCenterID = s.DataCenterID,
                    ServiceID = s.ServiceID,
                    ServiceType = s.ServiceType
                }).ToArray();
                var getServicesResult = wsAdminMasterClient.GetServices(services);
                if (!getServicesResult.Success)
                    throw new Exception($"WsAdminMaster::GetServices Error {getServicesResult.ResultMessage}");

                //verifica che siano tutti in stato diverso da cancellato e che gli eventuali "CloudServer.OpenStackPro" appartengano allo stesso UserID
                var cloudServices = getServicesResult.Value;
                if (cloudServices.Length != services.Length)
                {
                    throw new Exception($"Numero di servizi cloud diverso dal numero di servizi in input: {cloudServices.Length} vs {services.Length}");
                }
                if (cloudServices.Any(s => ServiceStatus_Deleted.Equals(s.Status, StringComparison.InvariantCultureIgnoreCase)))
                {
                    throw new Exception($"Ci sono servizi in stato cancellato");
                }

                var openStackProServices = cloudServices.Where(s => s.ServiceType == ServiceType_OpenStackPro).ToArray();
                if (openStackProServices.GroupBy(s => s.UserID).Count() > 1)
                {
                    throw new Exception($"Ci sono servizi CloudServer.OpenStackPro di utenti diversi");
                }

                int companyId;

                //se esiste un record nella CloudComputing con IDLogin = input.IDLogin, uso quello
                if (activeCC != null)
                {
                    companyId = activeCC.CompanyID.Value;
                }
                //altrimenti se input.CompanyID != NULL, uso quello
                else if (Parameter.CompanyID != null)
                {
                    companyId = Parameter.CompanyID.Value;
                }
                //altrimenti 1(ARU)
                else
                {
                    companyId = Common.CloudConfig.ArubaCompanyId;
                }

                var externalId = technoCustRMI.GetLoginByLoginId(Parameter.IDLogin)?.Login;
                int userId;
                string userName;
                //2 - se input.CloudServices contiene almeno una VDS ("CloudServer.OpenStackPro"), associa l'utente ARUSD risultante alla Company dell'utente (ARUBA o Reseller)
                var hasVDS = Parameter.CloudServices.Any(s => s.ServiceType == ServiceType_OpenStackPro);
                if (hasVDS)
                {
                    //Associo l'utente ARUSD alla Company tramite chiamata al metodo WsAdminMaster::ChangeUserCompany
                    //(ignoro l'eventuale eccezione "Invalid User Company" perchè significa che è già stata eseguita in giro precedente)
                    var arusdUser = getServicesResult.Value.Where(s => s.ServiceType == ServiceType_OpenStackPro).First();
                    var arusdUserId = arusdUser.UserID;
                    var changeUserCompanyResult = wsAdminMasterClient.ChangeUserCompany(new ChangeUserCompanyRequest
                    {
                        NewCompanyID = companyId,
                        UserID = arusdUserId, 
                        NewUserExternalID = externalId
                    });
                    if (!changeUserCompanyResult.Success)
                    {
                        if (changeUserCompanyResult.ResultCode != InvalidUserCompanyErrorCode)
                        {
                            throw new Exception($"WsAdminMaster::ChangeUserCompany Error {changeUserCompanyResult.ResultMessage}");
                        }
                    }
                    userId = arusdUserId;
                    userName = arusdUser.Username;
                }
                else //3 - se input.CloudServices NON contiene VDS ("CloudServer.OpenStackPro"), crea nuovo utente per la Company (ARUBA o Reseller)
                {
                    var createUserResult = wsAdminClient.CreateUser(new NewUser
                    {
                        ToNotify = false,
                        CompanyCode = companyId,
                        CurrencyCode = "EUR",
                        Language = MapLanguage(anagrafica.CommLanguage),
                        OverdraftLimit = null,
                        PricelistId = null,
                        ProfileId = null,
                        Role = Roles.User,
                        ThresholdCredit = null,
                        UserExternalId = externalId
                    });
                    if (!createUserResult.Success)
                    {
                        throw new Exception($"WsAdmin::CreateUser Error {createUserResult.ResultMessage}");
                    }
                    userId = createUserResult.Value.UserId;
                    userName = createUserResult.Value.Username;
                }

                //4 - se il CompanyID utilizzato è di ARUBA SPA (ARU-FRESCOM), lo associa alla input.IDLogin (aggiunge un record nella CloudComputing)
                if (IsFrEsCom(technoCloudRMI, companyId))
                {
                    var cloudComputingId = technoMI.InsertCloudComputing(new DTO.CloudComputing
                    {
                        CompanyID = companyId,
                        UserType = DTO.Enums.CloudComputingUserType.User,
                        ActivationDate = DateTime.Now,
                        IDLogin = Parameter.IDLogin,
                        UserID = userId,
                        ServiceState = DTO.Enums.CloudServiceState.Active,
                        LanguageCode = anagrafica.CommLanguage,
                        ThresholdAlertSMS = Convert.ToDecimal(System.Configuration.ConfigurationManager.AppSettings.Get("Cloud.TresholdCredit")),
                        SMSAlert = false
                    });

                    //serve per impostare lo Username
                    technoMI.SetCloudServiceStatus(cloudComputingId,
                        (int)DTO.Enums.CloudServiceState.Active,
                        userId,
                        companyId,
                        userName);

                    // 2025-06-26 -- inserimento dati in tabelle STD_DatiFatturazioneServizi, STD_DatiIntestatarioServizi, STD_CorrelazioneDatiServizio
                    var anagraphicData = custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(getAnagraficaResult.IDAnagrafica);
                    if (anagraphicData == null || anagraphicData.Anagrafica == null)
                    {
                        throw new Exception($"anagrapicData not found IDAnagrafica={getAnagraficaResult.IDAnagrafica}");
                    }
                    //Insert Invoice data
                    var billingDataId = 0;
                    DTO.ServiceBillingData billingData = CloudHelper.ConvertAnagraphicDataToBillingData(anagraphicData);
                    var retBillingData = technoCommModelInterface.InsertServiceBillingData(billingData);
                    if (retBillingData.ReturnValue > 0)
                    {
                        billingDataId = retBillingData.ReturnValue;
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_BILLING_DATA_INSERT_FAILED.AddPar(retBillingData.DescErrore));
                    }
                    //Insert Owner data
                    var ownerDataId = 0;
                    DTO.ServiceOwnerData ownerData = null;
                    ownerData = CloudHelper.ConvertAnagraphicDataToOwnerData(anagraphicData);
                    var retOwnerData = technoCommModelInterface.InsertServiceOwnerData(ownerData);
                    if (retOwnerData.ReturnValue > 0)
                    {
                        ownerDataId = retOwnerData.ReturnValue;
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_OWNER_DATA_INSERT_FAILED.AddPar(retOwnerData.DescErrore));
                    }
                    //Insert correlation
                    var correlationServiceData = new DTO.CorrelationServiceData()
                    {
                        ServiceBillingDataId = billingDataId,
                        ServiceOwnerDataId = ownerDataId,
                        ServiceTabId = cloudComputingId,
                        ServiceTabName = ConfigurationManager.AppSettings["Cloud.TableNameLink"]//  "CloudComputing";            
                    };
                    var retCorrelationServiceData = technoCommModelInterface.InsertCorrelationServiceData(correlationServiceData);
                    if (retCorrelationServiceData.ReturnValue <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CORRELATION_SERVICE_DATA_INSERT_FAILED.AddPar(retCorrelationServiceData.DescErrore));
                    }

                }


                // l'inserimento Mail e PhoneNumber è best effort
                try
                {
                    if (!string.IsNullOrEmpty(anagrafica.Email))
                    {
                        var userContact = new UserNewContact()
                        {
                            ContactType = AdminContactType.Email,
                            UserID = userId,
                            Value = anagrafica.Email
                        };
                        wsAdminClient.InsertUserContact(userContact);
                    }
                }
                catch { }

                try
                {
                    if (!string.IsNullOrEmpty(anagrafica.MobilePhoneNumber.ToString()))
                    {
                        var userContact = new UserNewContact()
                        {
                            ContactType = AdminContactType.MobileNumber,
                            UserID = userId,
                            Value = anagrafica.MobilePhoneNumber.ToString()
                        };
                        wsAdminClient.InsertUserContact(userContact);
                    }
                }
                catch { }


                //5 - Restituisce le informazioni dell'utente cloud
                var companyInfo = GetCompanyInfo(wsAdminClient, companyId);
                Result = new RM.AddCloudUserResult
                {
                    UserID = userId,
                    Username = userName,
                    CompanyID = companyInfo.CompanyId,
                    CompanyPrefixCode = companyInfo.CompanyPrefixCode,
                    ParentCompanyID = companyInfo.ParentCompanyId,
                    ParentCompanyPrefixCode = companyInfo.ParentCompanyPrefixCode
                };
            }
        }
    }
}
