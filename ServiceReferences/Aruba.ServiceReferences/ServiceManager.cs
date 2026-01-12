using Aruba.Cloud.CustomServiceHeader.ServiceClient;
using Aruba.ServiceReferences.AccountVendorManagerService;
using Aruba.ServiceReferences.AddebitiService;
using Aruba.ServiceReferences.AdminService;
using Aruba.ServiceReferences.AnagraficaService;
using Aruba.ServiceReferences.AreaClientiArubapec;
using Aruba.ServiceReferences.CerberoSecService;
using Aruba.ServiceReferences.CerberoService;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.ServiceReferences.CommonService;
using Aruba.ServiceReferences.DedicatedServerService;
using Aruba.ServiceReferences.DnsManager;
using Aruba.ServiceReferences.DomainProvider;
using Aruba.ServiceReferences.DomainsService;
using Aruba.ServiceReferences.DominioManagerService;
using Aruba.ServiceReferences.GDPRService;
using Aruba.ServiceReferences.GeneraDocumentoService;
using Aruba.ServiceReferences.GestionePagamenti_ServiceReference;
using Aruba.ServiceReferences.LoginService;
using Aruba.ServiceReferences.OceanoTechnorailServiceReference;
using Aruba.ServiceReferences.PrivacyService;
using Aruba.ServiceReferences.VatService;
using Aruba.ServiceReferences.WsBundleHosting;
using Aruba.ServiceReferences.WsMailService;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Security;
using System.Text.RegularExpressions;

namespace Aruba.ServiceReferences
{
    public class ServiceManager
    {
        public static readonly string Aruba_ServerCertificateValidationCallback = typeof(ServiceManager).FullName + ".ServerCertificateValidationCallback";
        public static int CloudCompanyIdAruba = ConfigurationManager.AppSettings.Get("CloudCompanyIdAruba").ToInt(1);
        private static object _objLock_WsAdminCompanyAdministrators = new object();
        private static List<WsAdminCompanyAdministrator> WsAdminCompanyAdministrators = new List<WsAdminCompanyAdministrator>();
        private static bool WsAdminCompanyAdministrators_IsLoaded = false;

        public struct GetAreaClientiArubapecServiceResult
        {
            public CdrlManagerWSClient cdrlManagerWSClient;
            public AreaClientiArubapec.AuthHeader AuthHeader;
        }

        public static void SetApplicationTls()
        {
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
        }

        static ServiceManager()
        {
            SetApplicationTls();

            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => {
                if (ServiceManager.ServerCertificateValidationCallback_OperationContext)
                {
                    return true;
                }

                // If the certificate is a valid, signed certificate, return true.
                if (sslPolicyErrors != SslPolicyErrors.None)
                {
                    throw new InvalidOperationException(String.Format("X509Certificate [{0}] Policy Error: '{1}'", certificate.Subject, sslPolicyErrors));
                }

                return true;
            };

            LoadWsAdminCompanyAdministratorsUsers();
        }

        public static bool ServerCertificateValidationCallback_OperationContext
        {
            get
            {
                if (OperationContext.Current == null ||
                    !OperationContext.Current.OutgoingMessageProperties.ContainsKey(ServiceManager.Aruba_ServerCertificateValidationCallback))
                {
                    return false;
                }
                return Convert.ToBoolean(OperationContext.Current.OutgoingMessageProperties[ServiceManager.Aruba_ServerCertificateValidationCallback]);
            }
            set
            {
                OperationContext.Current.OutgoingMessageProperties[ServiceManager.Aruba_ServerCertificateValidationCallback] = value;
            }
        }

        public List<int> WsAdminAdministratorCompanyIds
        {
            get
            {
                return WsAdminCompanyAdministrators.Select(adm => adm.CompanyID).ToList();
            }
        }

        public SmsService.SmsSoapClient GetSmsService()
        {
            var smsService = new SmsService.SmsSoapClient();
            //smsService.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["SmsServiceUserName"];
            //smsService.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["SmsServiceUserPassword"];
            return smsService;
        }

        public GetAreaClientiArubapecServiceResult GetAreaClientiArubapecService()
        {
            CdrlManagerWSClient cdrlManagerWSClient = new CdrlManagerWSClient();

            GetAreaClientiArubapecServiceResult result = new GetAreaClientiArubapecServiceResult();
            result.cdrlManagerWSClient = cdrlManagerWSClient;
            result.AuthHeader = new AreaClientiArubapec.AuthHeader
            {
                username = ConfigurationManager.AppSettings["AreaClientiArubapecService_Username"],
                password = ConfigurationManager.AppSettings["AreaClientiArubapecService_Password"]
            };

            return result;
        }

        public OpenFiberActivationSetupService.PortTypeClient GetOpenFiberActivationSetupService()
        {
            return new OpenFiberActivationSetupService.PortTypeClient();
        }

        public OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamClient GetOpenFiberChangeSetupService()
        {
            return new OpenFiberChangeSetupService.OLO_ChangeSetup_OpenStreamClient();
        }

        public OpenFiberStatusUpdateService.OLO_StatusUpdateClient GetOpenFiberStatusUpdateService()
        {
            return new OpenFiberStatusUpdateService.OLO_StatusUpdateClient();
        }

        public OpenFiberRescheduleService.OLO_RescheduleClient GetOpenFiberRescheduleService()
        {
            return new OpenFiberRescheduleService.OLO_RescheduleClient();
        }

        public OpenFiberDeactivationOrderService.OLO_DeactivationOrderClient GetOpenFiberDeactivationOrderService()
        {
            return new OpenFiberDeactivationOrderService.OLO_DeactivationOrderClient();
        }

        public OpenFiberRecipientMigrationService.RecipientMigrationServiceClient GetOpenFiberRecipientMigrationService()
        {
            return new OpenFiberRecipientMigrationService.RecipientMigrationServiceClient();
        }

        public OpenFiberDonatingMigrationService.DonatingMigrationServiceClient GetOpenFiberDonatingMigrationService()
        {
            return new OpenFiberDonatingMigrationService.DonatingMigrationServiceClient();
        }

        public WSCerberoClient GetCerberoService()
        {
            var cerberoService = new WSCerberoClient();
            cerberoService.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CerberoUserName"];
            cerberoService.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["CerberoUserPassword"];
            return cerberoService;
        }

        public int GetCommercialContractMetadataServiceTypeID()
        {
            int serviceTypeID = ConfigurationManager.AppSettings["CommercialContractMetadataServiceTypeID"].ToInt();
            return serviceTypeID;
        }
        public CerberoAuthorization GetCommercialContractCerberoSecAuthorization()
        {
            string cerberoUsr = ConfigurationManager.AppSettings["CerberoSecUser"] ?? ConfigurationManager.AppSettings["CerberoSecUserName"];
            string cerberoKey = ConfigurationManager.AppSettings["CerberoSecKey"] ?? ConfigurationManager.AppSettings["CerberoSecUserPassword"];

            return new CerberoAuthorization
            {
                CerberoUsr = cerberoUsr,
                CerberoKey = cerberoKey
            };

        }

        public WSCerberoSecClient GetCerberoSecService()
        {
            var store = new X509Store(StoreLocation.LocalMachine);
            //TODO single certificate?
            var thumbprint = ConfigurationManager.AppSettings["Thumbprint"];

            store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
            var certCollection = store.Certificates;

            // pick a certificate from the store
            var certs = certCollection
                .Find(X509FindType.FindByThumbprint, Regex.Replace(thumbprint, "[^a-z0-9]", "").ToUpperInvariant(), false)
                .Find(X509FindType.FindByTimeValid, DateTime.Now, false);

            store.Close();

            if (certs.Count == 0)
            {
                throw new InvalidOperationException("No certificate inside location LocalMachine/My satisfies conditions Thumbprint and Validation date");
            }

            var cerberoSecService = new WSCerberoSecClient();
            cerberoSecService.ClientCredentials.ClientCertificate.Certificate = certs[0];

            return cerberoSecService;
        }

        public LoginSoapClient GetLoginService()
        {
            LoginSoapClient loginSoapClient = new LoginSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            loginSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            loginSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return loginSoapClient;
        }

        public AnagraficaSoapClient GetAnagraficaService()
        {
            AnagraficaSoapClient anagraficaSoapClient = new AnagraficaSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            anagraficaSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            anagraficaSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return anagraficaSoapClient;
        }

        public PEC_FWServiceReference.PecSoapClient GetPECService()
        {
            PEC_FWServiceReference.PecSoapClient pecSoapClient = new PEC_FWServiceReference.PecSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            pecSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            pecSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return pecSoapClient;
        }
        public WsAdminMaster.WsAdminMasterClient GetWsAdminMasterClient()
        {
            var wsAdminMasterClient = new WsAdminMaster.WsAdminMasterClient();

            var wsAdminCompanyAdministrator = GetWsAdminCompanyAdministrator(CloudCompanyIdAruba);

            if (wsAdminCompanyAdministrator == null)
            {
                throw new Exception(string.Format("WsAdminMaster Company Admin not found for company {0}", CloudCompanyIdAruba));
            }

            wsAdminMasterClient.ClientCredentials.UserName.UserName = wsAdminCompanyAdministrator.UserName;
            wsAdminMasterClient.ClientCredentials.UserName.Password = wsAdminCompanyAdministrator.GetPassword();

            if (wsAdminCompanyAdministrator.HasErrorLoadingPassword)
            {
                throw new Exception(string.Format("WsAdminMaster Company Admin error loading password for company {0}: {1}", CloudCompanyIdAruba, wsAdminCompanyAdministrator.ErrorLoadingPassword));
            }

            return wsAdminMasterClient;
        }

        public WsAdminService.WsAdminClient GetWsAdminService(int? cloudCompanyId = null)
        {
            //var wsAdminClient = new WsAdminService.WsAdminClient();
            //var isCrypted = ConfigurationManager.AppSettings["WsAdmin.PasswordIsCrypted"].ToBool(false);
            //var password = ConfigurationManager.AppSettings["WsAdmin.Password"];
            //if (isCrypted)
            //{
            //    password = password.Decrypt();
            //}

            //wsAdminClient.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["WsAdmin.Username"];
            //wsAdminClient.ClientCredentials.UserName.Password = password;

            //return wsAdminClient;

            if (cloudCompanyId == null)
                cloudCompanyId = CloudCompanyIdAruba;

            return GetWsAdminServiceByCompany(cloudCompanyId.Value);
        }

        public WsAdminService.WsAdminClient GetWsAdminServiceByCompany(int cloudCompanyId)
        {
            var wsAdminClient = new WsAdminService.WsAdminClient();

            var wsAdminCompanyAdministrator = GetWsAdminCompanyAdministrator(cloudCompanyId);

            if (wsAdminCompanyAdministrator == null)
            {
                throw new Exception(string.Format("WsAdmin Company Admin not found for company {0}", cloudCompanyId));
            }

            wsAdminClient.ClientCredentials.UserName.UserName = wsAdminCompanyAdministrator.UserName;
            wsAdminClient.ClientCredentials.UserName.Password = wsAdminCompanyAdministrator.GetPassword();

            if (wsAdminCompanyAdministrator.HasErrorLoadingPassword)
            {
                throw new Exception(string.Format("WsAdmin Company Admin error loading password for company {0}: {1}", cloudCompanyId, wsAdminCompanyAdministrator.ErrorLoadingPassword));
            }

            return wsAdminClient;
        }

        public WsAdminService.WsAdminClient GetWsAdminServiceByConfigSection(string configSection, bool getToken = false, string token = null)
        {
            var wsAdminClient = new WsAdminService.WsAdminClient();
            var isCrypted = ConfigurationManager.AppSettings[$"{configSection}.PasswordIsCrypted"].ToBool(false);
            var password = ConfigurationManager.AppSettings[$"{configSection}.Password"];
            if (isCrypted)
            {
                password = password.Decrypt();
            }

            var username = ConfigurationManager.AppSettings[$"{configSection}.Username"];

            if (getToken)
            {
                try {
                     password = GetWsAuthenticationToken(username, password, token);
                } catch {/*intentionally suppressed*/} 
            }

            wsAdminClient.ClientCredentials.UserName.UserName = username;
            wsAdminClient.ClientCredentials.UserName.Password = password;

            return wsAdminClient;
        }

        public CloudWsEndUser.WsEndUserClient GetWsEndUserService(string customerUsername, string customerToken, string ipAddress) {

            var wsEndUserClient = new CloudWsEndUser.WsEndUserClient();

            wsEndUserClient.ClientCredentials.UserName.UserName = customerUsername;
            wsEndUserClient.ClientCredentials.UserName.Password = customerToken;

            if (!string.IsNullOrEmpty(ipAddress)) {
                wsEndUserClient.InjectReferralServiceHeaderBehavior<CloudWsEndUser.WsEndUserClient, CloudWsEndUser.IWsEndUser>(ipAddress);
            }

            return wsEndUserClient;
        }

        /// <summary>
        /// Instance of the service that uses WsAdmin service to retrieve the customer authentication token
        /// </summary>
        /// <param name="wsAdminClient"></param>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="customerToken"></param>
        /// <param name="wsAdminConfigSection"></param>
        /// <param name="wsAdminToken"></param>
        /// <returns></returns>
        public CloudWsEndUser.WsEndUserClient GetWsEndUserServiceByWsAdmin(WsAdminService.WsAdminClient wsAdminClient, int customerUserId, string customerUsername = null, string customerToken = null, string wsAdminConfigSection = null, string wsAdminToken = null, bool validateWsAdminToken = false, string ipAddress = null)
        {
            if ((wsAdminClient == null && !string.IsNullOrEmpty(wsAdminConfigSection)) || (!string.IsNullOrEmpty(wsAdminConfigSection) && !string.IsNullOrEmpty(wsAdminToken) && validateWsAdminToken))
            {
                try
                {
                    wsAdminClient = GetWsAdminServiceByConfigSection(wsAdminConfigSection, true, wsAdminToken);
                }
                catch (Exception ex){
                    throw new Exception($"WsEndUser instance failed because: {ex.Message}", ex);
                }
            }
            
            if(string.IsNullOrEmpty(wsAdminClient?.ClientCredentials?.UserName?.Password)) {
                throw new Exception("WsEndUser instance failed because need a valid WsAdminService instance to work.");
            }

            //authenticate customer user by wsAdmin.GetUserAuthenticationToken
            customerToken = GetCustomerAuthenticationToken(wsAdminClient, customerUserId, customerUsername, customerToken, ipAddress);

            //create instance of CloudWsEndUser service
            return GetWsEndUserService(customerUsername, customerToken, ipAddress);
        }


        public WsOperator.WsOperatorClient GetWsOperatorClient()
        {
            var wsOperatorClient = new WsOperator.WsOperatorClient();

            var wsAdminCompanyAdministrator = GetWsAdminCompanyAdministrator(CloudCompanyIdAruba);

            if (wsAdminCompanyAdministrator == null)
            {
                throw new Exception(string.Format("WsAdminMaster Company Admin not found for company {0}", CloudCompanyIdAruba));
            }

            wsOperatorClient.ClientCredentials.UserName.UserName = wsAdminCompanyAdministrator.UserName;
            wsOperatorClient.ClientCredentials.UserName.Password = wsAdminCompanyAdministrator.GetPassword();

            if (wsAdminCompanyAdministrator.HasErrorLoadingPassword)
            {
                throw new Exception(string.Format("WsAdminMaster Company Admin error loading password for company {0}: {1}", CloudCompanyIdAruba, wsAdminCompanyAdministrator.ErrorLoadingPassword));
            }

            return wsOperatorClient;
        }

        public GestionePagamentiSoapClient GetGestionePagamentiService()
        {
            GestionePagamentiSoapClient gestionePagamentiSoapClient = new GestionePagamentiSoapClient();
            var webServiceSecCredential = GetWebServiceSecUserPassword();
            gestionePagamentiSoapClient.ClientCredentials.UserName.UserName = webServiceSecCredential.UserName;
            gestionePagamentiSoapClient.ClientCredentials.UserName.Password = webServiceSecCredential.Password;
            return gestionePagamentiSoapClient;
        }

        public PrivacySoapClient GetPrivacyService()
        {
            PrivacySoapClient privacySoapClient = new PrivacySoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            privacySoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            privacySoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return privacySoapClient;
        }

        public AddebitiSoapClient GetAddebitiService()
        {
            AddebitiSoapClient addebitiSoapClient = new AddebitiSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            addebitiSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            addebitiSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return addebitiSoapClient;
        }

        public GDPRSoapClient GetGDPRService()
        {
            GDPRSoapClient gDPRSoapClient = new GDPRSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            gDPRSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            gDPRSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return gDPRSoapClient;
        }

        public AdminSoapClient GetAdminService()
        {
            AdminSoapClient adminService = new AdminSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            adminService.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            adminService.ClientCredentials.UserName.Password = privateSecCredential.Password;

            return adminService;
        }

        public GeneraDocumentoSoapClient GetGeneraDocumentoService()
        {
            return new GeneraDocumentoSoapClient();
        }

        public CloudComputingSoapClient GetCloudComputingService()
        {
            CloudComputingSoapClient cloudComputingSoapClient = new CloudComputingSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            cloudComputingSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            cloudComputingSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return cloudComputingSoapClient;
        }

        public CheckVatService.checkVatPortTypeClient GetCheckVatService()
        {
            return new CheckVatService.checkVatPortTypeClient();
        }

        public OceanoTechnorailAnagraficaService.AnagraficaSoapClient GetOceanoTechnorailAnagraficaService()
        {
            return new OceanoTechnorailAnagraficaService.AnagraficaSoapClient();
        }

        public OceanoTechnorailDocumentiOfferteCommercialiService.DocumentiOfferteCommercialiClient GetOceanoTechnorailDocumentiOfferteCommercialiService()
        {
            return new OceanoTechnorailDocumentiOfferteCommercialiService.DocumentiOfferteCommercialiClient();
        }

        public WsDomainsClient GetDomainsClient()
        {
            var domainsService = new WsDomainsClient();

            domainsService.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["DomainsServiceUserName"];
            domainsService.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["DomainsServiceUserPassword"];

            return domainsService;
        }

        public DominioManagerPortTypeClient GetDominioManager()
        {
            var dominioManagerService = new DominioManagerPortTypeClient();

            dominioManagerService.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["DominioManagerServiceUserName"];
            dominioManagerService.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["DominioManagerServiceUserPassword"];

            return dominioManagerService;
        }

        public AccountVendorManagerPortTypeClient GetAccountVendorManager()
        {
            return new AccountVendorManagerPortTypeClient();
        }

        public ExentricaAdminService.AIdPAdminService GetExentricaAdminService()
        {
            if (!System.Net.ServicePointManager.SecurityProtocol.HasFlag(System.Net.SecurityProtocolType.Tls12))
                System.Net.ServicePointManager.SecurityProtocol = System.Net.ServicePointManager.SecurityProtocol | System.Net.SecurityProtocolType.Tls12;
            return new ExentricaAdminService.AIdPAdminService();
        }

        public ExentricaSignUpService.AIdPSignUpService GetExentricaSignUpService()
        {
            if (!System.Net.ServicePointManager.SecurityProtocol.HasFlag(System.Net.SecurityProtocolType.Tls12))
                System.Net.ServicePointManager.SecurityProtocol = System.Net.ServicePointManager.SecurityProtocol | System.Net.SecurityProtocolType.Tls12;
            return new ExentricaSignUpService.AIdPSignUpService();
        }

        public static CBA_ServiceReference.CBA_ServiceClient Get_CBA_ServiceClient()
        {
            var cba_ServiceClient = new ServiceReferences.CBA_ServiceReference.CBA_ServiceClient();
            cba_ServiceClient.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CBA_Username"];
            cba_ServiceClient.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["CBA_Password"];
            return cba_ServiceClient;
        }

        //public static SMSCConnection GetTrendooServiceAdminClient()
        //{
        //    return new SMSCHTTPConnection(ConfigurationManager.AppSettings["Trendoo_Host"], ConfigurationManager.AppSettings["Trendoo_Username"], ConfigurationManager.AppSettings["Trendoo_Password"]);
        //}

        //public static SMSCConnection GetTrendooServiceUserClient(string host, string username, string password)
        //{
        //    return new SMSCHTTPConnection(host, username, password);
        //}

        public static ISmsRestConnection GetTrendooRestClient()
        {
            return new SmsRestConnection(ConfigurationManager.AppSettings["Trendoo_Host"], ConfigurationManager.AppSettings["Trendoo_Username"], ConfigurationManager.AppSettings["Trendoo_Password"]);
        }

        public static ISmsRestConnection GetTrendooRestClient(string host, string username, string password)
        {
            return new SmsRestConnection(host, username, password);
        }


        public static CBASEC_ServiceReference.CBA_ServiceClient Get_CBASEC_ServiceClient()
        {
            var cba_ServiceClient = new CBASEC_ServiceReference.CBA_ServiceClient();
            cba_ServiceClient.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CBA_Username"];
            cba_ServiceClient.ClientCredentials.UserName.Password = ConfigurationManager.AppSettings["CBA_Password"];

            return cba_ServiceClient;
        }

        public static CBA_ServiceReference.Currency? Get_CBA_Currency_From_CurrencyCode(string currencyCode)
        {
            var cba_Currency = default(CBA_ServiceReference.Currency?);

            switch (currencyCode)
            {
                case null:
                case "":
                case "EUR":
                    cba_Currency = CBA_ServiceReference.Currency.EURO;
                    break;
                case "USD":
                    cba_Currency = CBA_ServiceReference.Currency.DOLLAR;
                    break;
                case "PND":
                    cba_Currency = CBA_ServiceReference.Currency.POUND;
                    break;
            }

            return cba_Currency;
        }

        public static string Get_CurrencyCode_From_CBA_Currency(CBASEC_ServiceReference.Currency cba_Currency)
        {
            string currencyCode;
            switch (cba_Currency)
            {
                case CBASEC_ServiceReference.Currency.EURO:
                    currencyCode = "EUR";
                    break;
                case CBASEC_ServiceReference.Currency.DOLLAR:
                    currencyCode = "USD";
                    break;
                default:
                    throw new NotImplementedException("CBA_NotImplemented_Currency: " + cba_Currency.ToString());
            }

            return currencyCode;
        }

        public static string Get_CurrencyCode_From_CBA_Currency(CBA_ServiceReference.Currency cba_Currency)
        {
            string currencyCode;
            switch (cba_Currency)
            {
                case CBA_ServiceReference.Currency.EURO:
                    currencyCode = "EUR";
                    break;
                case CBA_ServiceReference.Currency.DOLLAR:
                    currencyCode = "USD";
                    break;
                default:
                    throw new NotImplementedException("CBA_NotImplemented_Currency: " + cba_Currency.ToString());
            }

            return currencyCode;
        }

        public static VatClient GetVatService()
        {
            return new VatService.VatClient();
        }

        public IClientProxy_Factory<TChannel> Get_ClientProxy_Factory<TChannel>()
            where TChannel : ICommunicationObject
        {
            return new ClientProxy_Factory<TChannel>();
        }

        public static void LoadWsAdminCompanyAdministratorsUsers(bool force = false)
        {
            if (!force && WsAdminCompanyAdministrators_IsLoaded)
                return;

            lock (_objLock_WsAdminCompanyAdministrators)
            {
                if (!force && WsAdminCompanyAdministrators_IsLoaded)
                    return;

                var wsAdminCompanyAdministrators = new List<WsAdminCompanyAdministrator>();

                try
                {
                    var parRows = ConfigurationManager.AppSettings.Get("CloudCompanyUserAdmins").ToListString(';');
                    if (parRows != null && parRows.Count > 0)
                    {
                        foreach (var parRow in parRows)
                        {
                            var parCols = parRow.ToListString(':');
                            if (parCols.Count == 2)
                            {
                                parCols[0] = parCols[0].Trim();
                                parCols[1] = parCols[1].Trim();

                                var companyId = parCols[0].ToIntNull();
                                var userName = parCols[1].ToStringEx();

                                if (companyId.HasValue && !string.IsNullOrEmpty(userName))
                                {
                                    wsAdminCompanyAdministrators.Add(new WsAdminCompanyAdministrator(companyId.Value, userName));
                                }
                            }
                        }
                    }
                }
                catch
                { }

                WsAdminCompanyAdministrators = wsAdminCompanyAdministrators;
                WsAdminCompanyAdministrators_IsLoaded = true;
            }
        }

        public static void LoadWsAdminCompanyAdministratorsPasswords(bool force = false)
        {
            lock (_objLock_WsAdminCompanyAdministrators)
            {
                var wsAdminCompanyAdministrators = WsAdminCompanyAdministrators;
                foreach (var wsAdminCompanyAdministrator in wsAdminCompanyAdministrators)
                {
                    if (!force && wsAdminCompanyAdministrator.LoadedPassword)
                        continue;

                    wsAdminCompanyAdministrator.LoadPassword();
                }
            }
        }

        public static WsAdminCompanyAdministrator GetWsAdminCompanyAdministrator(int companyId)
        {
            var wsAdminCompanyAdministrators = WsAdminCompanyAdministrators;
            var wsAdminCompanyAdministrator = wsAdminCompanyAdministrators.Where(x => x.CompanyID == companyId).FirstOrDefault();
            return wsAdminCompanyAdministrator;
        }

        public DocumentiPubblicatiClient GetWsInvoicesService()
        {
            return new DocumentiPubblicatiClient();
        }

        public DomainProviderSoapClient GetDomainProviderService()
        {
            DomainProviderSoapClient domainProviderSoapClient = new DomainProviderSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            domainProviderSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            domainProviderSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return domainProviderSoapClient;
        }

        public DNSManagerSoapClient GetDnsManagerService()
        {
            DNSManagerSoapClient dNSManagerSoapClient = new DNSManagerSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            dNSManagerSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            dNSManagerSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return dNSManagerSoapClient;
        }

        public webservice2.aruba.it.DomainDNSResolve.DomainDNSResolveSoapClient GetDomainDnsResolveService()
        {
            return new webservice2.aruba.it.DomainDNSResolve.DomainDNSResolveSoapClient();
        }

        public ServerDedicatiSoapClient GetServerDedicatiService()
        {
            ServerDedicatiSoapClient serverDedicatiSoapClient = new ServerDedicatiSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            serverDedicatiSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            serverDedicatiSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return serverDedicatiSoapClient;
        }

        public static CloudWsBackup.WsBackupClient GetWsBackupService()
        {
            var client = new CloudWsBackup.WsBackupClient();

            SecureString cryptedPassword = new SecureString();
            cryptedPassword.IsCrypted = true;
            cryptedPassword.SetClearTextValue(ConfigurationManager.AppSettings["CloudWsBackup_Password"]);

            client.ClientCredentials.UserName.UserName = ConfigurationManager.AppSettings["CloudWsBackup_Username"];
            client.ClientCredentials.UserName.Password = cryptedPassword.GetClearTextValue();
            return client;
        }

        public string GetSpidAdminPanelLink(string urlToken, string adminUrl)
        {
            string urlComplete = string.Empty;

            if (string.IsNullOrEmpty(urlToken) || string.IsNullOrEmpty(adminUrl))
                throw new ArgumentException("inputs are null or empty");

            // ! IMPORTANT : to use this endpoint, set Tls1.2 because the .net framework is 4.5.1 !!!!
            if (!System.Net.ServicePointManager.SecurityProtocol.HasFlag(System.Net.SecurityProtocolType.Tls12))
                System.Net.ServicePointManager.SecurityProtocol = System.Net.ServicePointManager.SecurityProtocol | System.Net.SecurityProtocolType.Tls12;
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(urlToken);
            using (HttpWebResponse res = (HttpWebResponse)req.GetResponse())
            {
                if (res != null && res.StatusCode.Equals(HttpStatusCode.OK))
                {
                    using (System.IO.Stream content = res.GetResponseStream())
                    {
                        using (System.IO.StreamReader reader = new System.IO.StreamReader(content))
                        {
                            urlComplete = reader.ReadToEnd();
                            urlComplete = string.Concat(adminUrl, urlComplete);
                        }
                    }
                }
            }

            return urlComplete;
        }

        public FormContattiService.FormContattiSoapClient GetFormContattiService()
        {
            FormContattiService.FormContattiSoapClient formContattiSoapClient = new FormContattiService.FormContattiSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            formContattiSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            formContattiSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return formContattiSoapClient;
        }

        public CommonSoapClient GetCommonService()
        {
            CommonSoapClient commonSoapClient = new CommonSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            commonSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            commonSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return commonSoapClient;
        }

        public static MailSoapClient GetWsMailService()
        {
            return new MailSoapClient();
        }

        private UserNamePasswordClientCredential GetPrivateSecUserPassword()
        {
            ClientCredentials credential = new ClientCredentials();
            credential.UserName.UserName = ConfigurationManager.AppSettings["privatesec.ws.aruba.it.username"];
            credential.UserName.Password = ConfigurationManager.AppSettings["privatesec.ws.aruba.it.password"];

            bool isPasswordCrypted = ConfigurationManager.AppSettings["privatesec.ws.aruba.it.password.iscrypted"].ToBool();
            if (isPasswordCrypted)
            {
                credential.UserName.Password = credential.UserName.Password.Decrypt();
            }

            return credential.UserName;
        }

        private UserNamePasswordClientCredential GetWebServiceSecUserPassword()
        {
            ClientCredentials credential = new ClientCredentials();
            credential.UserName.UserName = ConfigurationManager.AppSettings["webservicesec.ws.aruba.it.username"];
            credential.UserName.Password = ConfigurationManager.AppSettings["webservicesec.ws.aruba.it.password"];

            bool isPasswordCrypted = ConfigurationManager.AppSettings["webservicesec.ws.aruba.it.password.iscrypted"].ToBool();
            if (isPasswordCrypted)
            {
                credential.UserName.Password = credential.UserName.Password.Decrypt();
            }

            return credential.UserName;
        }

        #region WsAuthentication for WsAdmin 
        private string GetWsAuthenticationToken(string username, string password, string token)
        {
            using (var wsAuth = new WsAuthentication.WsAuthenticationClient()) {

                if (ValidateWsAuthenticationToken(username, token)) {
                    password = token;
                } 
                else {
                    var requestResult = wsAuth.GetNewUserToken(new WsAuthentication.GetNewUserTokenRequest
                    {
                        UserName = username,
                        Password = password
                    });
                    if (requestResult.Success)
                    {
                        password = requestResult.Value.Token.Token;
                    }
                }
            }

            return password;
        }

        /// <summary>
        /// Returns current customer token if valid or get a new one by wsadmin service
        /// </summary>
        private string GetCustomerAuthenticationToken(WsAdminService.WsAdminClient wsAdminClient, int customerUserId, string customerUsername = null, string customerToken = null, string ipAddress = null)
        {
            if (!ValidateWsAuthenticationToken(customerUsername, customerToken))
            {
                var requestResult = wsAdminClient.GetUserAuthenticationToken(customerUserId, 0, ipAddress);
                if (requestResult.Success)
                {
                    customerToken = requestResult.Value;
                }
            }

            return customerToken;
        }


        private bool ValidateWsAuthenticationToken(string username, string token)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(token)) return false;

            using (var wsAuth = new WsAuthentication.WsAuthenticationClient()) {

                try
                {
                    var requestResult = wsAuth.ValidateUserToken(new WsAuthentication.ValidateUserTokenRequest
                    {
                        Username = username,
                        Token = token
                    });
                    if (requestResult.Success)
                    {
                        return requestResult.Value;
                    }
                } catch { /*intentionally suppressed */}
            }
            return false;
        }
        #endregion WsAuthentication for WsAdmin 

        public BundleHostingSoapClient GetBundleHostingService()
        {
            BundleHostingSoapClient bundleHostingSoapClient = new BundleHostingSoapClient();
            var privateSecCredential = GetPrivateSecUserPassword();
            bundleHostingSoapClient.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            bundleHostingSoapClient.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return bundleHostingSoapClient;
        }

        public TechnorailSec.TechnorailSoapClient GetTechnorailSecService()
        {
            var privateSecCredential = GetPrivateSecUserPassword();
            var client = new TechnorailSec.TechnorailSoapClient();
            client.ClientCredentials.UserName.UserName = privateSecCredential.UserName;
            client.ClientCredentials.UserName.Password = privateSecCredential.Password;
            return client;
        }
    }
    
}