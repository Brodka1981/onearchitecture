using Aruba.Business.DTO.COMM;
using Aruba.Business.DTO.TECHNORAIL;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.PecAccountData;
using Aruba.Business.ReadModel.TECHNORAIL.DedicatedServers;
using Aruba.Business.ReadModel.TECHNORAIL.Sms;
using Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers;
using Aruba.Common.Extensions.DTO;
using Aruba.Common.Extensions.Helpers;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.MessageBrokerSystem.DAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Procedure_Interne.DAL;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Technorail.DAL;
using Newtonsoft.Json;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using CerberoSec = Aruba.ServiceReferences.CerberoSecService;
using Credit = Aruba.Common.Extensions.SmsHelpers.Credit;
using DcServiceType = Aruba.Business.ReadModel.Enums.DcServiceType;
using DeviceType = Aruba.Business.ReadModel.Enums.DeviceType;
using DTOEnums = Aruba.Business.DTO.Enums;
using FiberServiceOrderType = Aruba.Business.ReadModel.Enums.FiberServiceOrderType;
using OrderStatus = Aruba.Business.ReadModel.Enums.OrderStatus;
using PriceListElement = Aruba.Business.ReadModel.PriceListElement;
using ServiceTypes = Aruba.Business.ReadModel.Enums.ServiceTypes;
using SubjectLegalType = Aruba.Business.ReadModel.Enums.SubjectLegalType;
using Aruba.Interfaces.Cloud;
using ReadModels = Aruba.Business.ReadModel;
using VDSOS_CDM = Aruba.Interfaces.Helpers.VDSOpenStackConfigManager;
using WsEndUserClient = Aruba.ServiceReferences.CloudWsEndUser.WsEndUserClient;
using WsAdminClient = Aruba.ServiceReferences.WsAdminService.WsAdminClient;
using System.Data.SqlTypes;

namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_SERV_ReadModelInterface : ModelInterfaceBase
    {
        private readonly ArubaTechnorailDAL dal = new ArubaTechnorailDAL();
        private ArubaProcedure_InterneDAL dalpi;
        private System.Data.Entity.DbContextTransaction _technorailTransaction;

        private Cloud.WsAdminReadInterface wsAdminInterface = new Cloud.WsAdminReadInterface();
        private Cloud.WsAdminModelInterface wsAdminModelInterface = new Cloud.WsAdminModelInterface();

        public TECHNO_SERV_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {
        }

        public TECHNO_SERV_ReadModelInterface(UserContext userContext, ArubaTechnorailDAL dal)
    : base(userContext)
        {
            this.dal = dal;
        }

        public void BeginTransaction()
        {
            this._technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        }

        public void BeginTransaction(System.Data.IsolationLevel isolationLevel)
        {
            this._technorailTransaction = dal.ArubaTechnorailContext.Database.BeginTransaction(isolationLevel);
        }

        public void RollbackTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Rollback();
                _technorailTransaction = null;
            }
        }

        public void CommitTransaction()
        {
            if (_technorailTransaction != null)
            {
                _technorailTransaction.Commit();
                _technorailTransaction = null;
            }
        }

        public Business.DTO.COMM.ServiziAddebitiAutomaticiConfig GetAutomaticConfig(int idConfig)
        {
            var serializer = new System.Xml.Serialization.XmlSerializer(typeof(DaysAndMails));

            return dal.ArubaTechnorailContext.USP_GetServiziAddebitiAutomaticiConfig(idConfig).Select(p => new Business.DTO.COMM.ServiziAddebitiAutomaticiConfig()
            {
                IDServizioAddebitoAutomaticoConfig = p.IDServizioAddebitoAutomaticoConfig,
                LastDateAllCompleteExecution = p.LastDateAllCompleteExecution,
                DayToRenewOrderPaymentRetry = p.DayToRenewOrderPaymentRetry,
                PercentageIVA = p.PercentageIVA,
                Software = p.Software,
                Description = p.Description,
                NumberOfAttemptsToSetTicketFailed = p.NumberOfAttemptsToSetTicketFailed,
                DaysToServiceExpiredAndMailsToSend = serializer.Deserialize(new StringReader(p.DaysToServiceExpiredAndMailsToSend)) as DaysAndMails
            }).FirstOrDefault();
        }

        public DedicatedServerInfoResult GetListDedicatedServer(string login, string serverName, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var result = new DedicatedServerInfoResult
            {
                DedicatedServerInfoList = new List<DedicatedServerInfo>()
            };

            decimal? vatRate;
            try
            {
                vatRate = ConfigurationManager.AppSettings["order.vatrate"].ToDecimal() / 100;
            }
            catch { vatRate = null; }

            var totRec = 0;
            var serverList = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerList(login, serverName, sortBy, sortMode, currentPage, pageSize).ToList();

            if (serverList.Count > 0)
            {
                totRec = serverList.First().ServerCount.Value;
            }

            var serverArticleIDs = serverList
                .Select(server => new { ServerID = server.IDServer, ArticleIDs = server.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)) })
                .ToLookup(serverArticleID => serverArticleID.ServerID, serverArticleID => serverArticleID.ArticleIDs)
                .ToDictionary(serverArticleID => serverArticleID.Key, serverArticleID => serverArticleID.SelectMany(articleID => articleID));

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var mappings = new Dictionary<int, List<ProductTechnorailMapping>>();
            foreach (var serverArticleID in serverArticleIDs)
            {
                mappings[serverArticleID.Key] = readModelInterface.MapTechnorailArticlesToCatalogProducts(serverArticleID.Value.ToList()).Mappings.Values.ToList();
            }

            var maxOrderIDsXML = string.Join(",", serverList
                .Select(server => server.MaxIDOrdine)
                .Distinct());

            var tmpOrders = dal.ArubaTechnorailContext.USP_DedicatedServers_GetOrdersByOrderIDs(maxOrderIDsXML).ToList();
            var orders = tmpOrders
                .Where(o => o.IsPartOfMultiOrder == false)
                .ToDictionary(order => new KeyValuePair<int, int>(order.IDOrdine, order.IDServerDedicato.Value).ToString(), order =>
                {
                    OrderStatus status;
                    if (!Enum.TryParse(order.Status.ToString(), out status))
                    {
                        throw new InvalidOperationException(String.Format("Invalid OrderStatus provided: {0}, for OrderID {1}.", order.Status, order.IDOrdine));
                    }

                    var hardwareElement = readModelInterface.MapTechnorailArticlesToCatalogProducts(order.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)).ToList()).Mappings.Values
                        .FirstOrDefault(item => item.ElementType == OrderElementType.Class);

                    return new OrderInfo
                    {
                        InsertedOnUtc = order.DataOrdine,
                        OrderCode = order.IDOrdine.ToString(),
                        Status = status,
                        TotalPriceBeforeVat = order.TotalCosto.Value,
                        TotalPriceWithVat = order.TotalCosto.Value + order.TotalCosto.Value * Int32.Parse(ConfigurationManager.AppSettings["order.vatrate"]) / 100,
                        CurrencyCode = "EUR",
                        Description = hardwareElement != null ? hardwareElement.Product.ProductName : null,
                        OrderPaymentStatusID = order.IDPagamento.HasValue ? (int)DTOEnums.OrderPaymentStatus.Paid : (int)DTOEnums.OrderPaymentStatus.NotPaid
                    };
                });

            foreach (var server in serverList)
            {
                var serverMappings = mappings[server.IDServer];
                var classArticle = serverMappings.FirstOrDefault(article => article.ElementType == OrderElementType.Class);
                var managedArticle = serverMappings.FirstOrDefault(article => article.ElementType == OrderElementType.Managed || article.ElementType == OrderElementType.WebMatrix);
                var serverType = managedArticle != null ? managedArticle.ElementType : OrderElementType.Server;
                var orderKey = new KeyValuePair<int, int>(server.MaxIDOrdine, server.IDServer).ToString();
                var associatedOrder = orders.ContainsKey(orderKey) ? orders[orderKey] : null;


                var serverItems = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerDetails(server.IDServer).Select(item => new ServerDetailsInfoElement
                {
                    ArticleId = item.IDArticolo,
                    Price = item.Costo,
                    FuturePrice = item.CostoFuturo,
                    Quantity = item.Quantita,
                    SumQuantity = item.SumQuantity ?? 0,
                    Duration = item.Durata,
                    DescriptionArt = item.DescrizioneArt,
                    DescriptionFullArt = item.DescrizioneFullArt,
                    ServerExpiration = item.DataScadenza,
                    UnitPrice = item.CostoUnitario ?? 0,
                    IsUpgrade = item.IsUpgrade == 1,
                    IsRenew = item.IsRenew == 1,
                    VatRate = vatRate,
                    RealArticleId = item.IDArticoloReale,
                    ArticleType = item.ArticleType,
                    OrderId = item.IdOrdine,
                    ProductCategoryId = item.IDCategoria ?? 0,
                    ProductSubCategoryId = item.IDSottoCategoria ?? 0
                }).ToList();

                FixDedicatedServerEvasion(serverItems);

                var serverDetailElementsMappings = MapServerDetailElements(serverItems).Mappings.Values.ToList();
                var serverArticles = serverItems.ToDictionary(item => item.ArticleId);

                var dedicatedServerArticleMapping = serverDetailElementsMappings.FirstOrDefault(sdemapping => sdemapping.ElementType == OrderElementType.Server);
                var hardwareArticleMapping = serverDetailElementsMappings.FirstOrDefault(sdemapping => sdemapping.ElementType == OrderElementType.Class);
                var dedicatedServerArticle = dedicatedServerArticleMapping != null && serverArticles.ContainsKey(dedicatedServerArticleMapping.ArticleID)
                            ? serverArticles[dedicatedServerArticleMapping.ArticleID]
                            : null;
                var hardwareArticle = hardwareArticleMapping != null && serverArticles.ContainsKey(hardwareArticleMapping.ArticleID)
                            ? serverArticles[hardwareArticleMapping.ArticleID]
                            : null;
                if (dedicatedServerArticle != null)
                {
                    if (serverType == OrderElementType.Server)
                    {
                        dedicatedServerArticle.Duration = hardwareArticle != null ? hardwareArticle.Duration : -1;
                        dedicatedServerArticle.ServerExpiration = server.DataScadenza;
                        dedicatedServerArticle.Price = 0;
                        dedicatedServerArticle.FuturePrice = 0;
                        dedicatedServerArticle.UnitPrice = 0;
                        dedicatedServerArticle.Quantity = 1;
                    }
                    else
                    {
                        serverArticles.Remove(dedicatedServerArticle.ArticleId);
                    }
                }


                var dedicatedServer = new DedicatedServerInfo
                {
                    Attributes = serverArticles.Values.ToList(),

                    LinkID = server.IDServer,
                    Name = server.NomeServer,
                    Label = server.NomeServer,
                    ServiceTypeID = (int)Business.ReadModel.Enums.ServiceTypes.DedicatedServer,
                    ProductCode = classArticle != null ? classArticle.Product.ProductCode : null,
                    ProductDescription = classArticle != null ? classArticle.Product.ProductName : null,
                    IPAddress = server.IPAddress,
                    ActivatedOnUTC = server.DataAttivazione,
                    ExpiringOnUTC = server.DataScadenza,
                    Renewable = server.Renewable == 1,
                    StatusTypeID = server.Status,
                    IsManaged = serverType == OrderElementType.Managed,
                    IsWebMatrix = serverType == OrderElementType.WebMatrix,
                    GroupID = server.IDOfferta,
                    CommercialContractID = server.CommContractsID,
                    IsDummyContract = server.IsDummyContract ?? false,
                    DateFirstOrder = server.DataPrimoOrdine,
                    ServerPosition = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerPosition(server.IDServer).FirstOrDefault()
                };

                // Only if the server is a new unpaid server, else return null
                if (associatedOrder != null && associatedOrder.Status == OrderStatus.Inserted)
                    dedicatedServer.AssociatedOrders.Add(associatedOrder);

                if (classArticle != null)
                {
                    dedicatedServer.OfferDetails = GetOfferDetails(classArticle.Product.ProductCode);
                }

                dedicatedServer.UpgradeDetails = GetUpgradeDetails(serverMappings);


                if (dedicatedServer.OfferDetails == null && (dedicatedServer.UpgradeDetails == null || !dedicatedServer.UpgradeDetails.ContainsKey("CPU")))
                {
                    //Adding to UpgradeDetails info about CPU in case that base server configuration contains more than one CPU, each one available in other price lists.
                    //Calculated only if server isn't  upgraded or sell as offer
                    var priceList = readModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", dedicatedServer.DateFirstOrder.Value);
                    if (priceList != null)
                    {
                        // Get baseConfiguration CPU name.
                        var cpuDisplayName = GetBaseConfigurationCpuName(dedicatedServer.ProductCode, priceList.PriceListCode);
                        if (!string.IsNullOrWhiteSpace(cpuDisplayName))
                        {
                            if (dedicatedServer.UpgradeDetails == null)
                            {
                                dedicatedServer.UpgradeDetails = new Dictionary<string, string>();
                            }
                            dedicatedServer.UpgradeDetails.Add("CPU", cpuDisplayName);
                        }
                    }
                }

                result.DedicatedServerInfoList.Add(dedicatedServer);
            }

            result.CurrentPage = currentPage;
            result.TotRec = totRec;

            return result;
        }

        public bool UpdatePasswordOnCerbero(int idSmsMobyt, string newPassword)
        {
            bool esitoCerbero;
            try
            {
                var oldPassword = GetServicePasswordCerbero(idSmsMobyt);
                esitoCerbero = UpdateServicePasswordCerbero(idSmsMobyt, oldPassword, newPassword);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("List ServicePassword is empty"))
                {
                    esitoCerbero = CreateServicePasswordCerbero(idSmsMobyt, newPassword);
                }
                else
                {
                    throw ex;
                }
            }
            return esitoCerbero;
        }

        public bool UpdatePasswordOnCerbero(CerberoServiceType serviceType, int externalServiceid, string newPassword)
        {
            bool esitoCerbero;
            try
            {
                var oldPassword = GetServicePasswordCerbero(serviceType, externalServiceid);
                if (oldPassword != null)
                {
                    esitoCerbero = UpdateServicePasswordCerbero(serviceType, externalServiceid, oldPassword, newPassword);
                }
                else
                {
                    esitoCerbero = CreateServicePasswordCerbero(serviceType, externalServiceid, newPassword);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return esitoCerbero;
        }

        public bool UpdatePasswordOnCerbero(CerberoServiceType serviceType, int externalServiceid, string[] newPasswords)
        {
            bool esitoCerbero;
            try
            {
                var oldPasswords = GetServicePasswordsCerbero(serviceType, externalServiceid);
                if (oldPasswords != null)
                {
                    foreach (var pwd in oldPasswords)
                    {
                        DeleteServicePasswordCerbero(serviceType, externalServiceid, pwd.Item1);
                    }
                }
                esitoCerbero = CreateServicePasswordCerbero(serviceType, externalServiceid, newPasswords);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return esitoCerbero;
        }

        public List<RaidConfiguration> GetDedicatedServerRaidConfigs(int serverId)
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetConfigurazioniRaid(serverId).Select(x => new RaidConfiguration
            {
                HddArticleId = x.IDArticoloHdd,
                DescArticoloHdd = x.DescArticoloHdd,
                Quantity = x.Quantita,
                RaidType = (RaidConfigurationType)x.TipoRaid,
                ProductCode = x.codice
            }).ToList();
        }

        public Tuple<string, string> GetServerNameAndOwner(int serverId, DcServiceType serviceType)
        {
            var serverDetails = GetServerNameAndOwnerFn(serverId, serviceType);

            return new Tuple<string, string>(serverDetails.ServerName, serverDetails.Login);
        }

        public string GetHousingName(int housingId)
        {
            return dal.ArubaTechnorailContext.USP_Housing_GetHousing(housingId).FirstOrDefault()?.NomeServer;
        }

        public string GetDedicatedServerName(int dedicatedServerId)
        {
            return dal.ArubaTechnorailContext.USP_GetServerDetailsLite(dedicatedServerId, 1).FirstOrDefault()?.ServerName;
        }

        public Tuple<string, string> GetServerNameAndOwner(int serverId, DcServiceType serviceType, DateTime from, DateTime to)
        {
            var serverDetails = GetServerNameAndOwnerFn(serverId, serviceType);

            if (from < serverDetails.ActivationDate)
            {
                throw new WorkflowOperationException(MessageCodesNetworkUsage.VLD_NETWORKUSAGE_INVALID_SWITCH_DATES_RANGE);
            }

            return new Tuple<string, string>(serverDetails.ServerName, serverDetails.Login);
        }

        private USP_GetServerDetailsLite_Result GetServerNameAndOwnerFn(int serverId, DcServiceType serviceType)
        {
            var serverDetails = dal.ArubaTechnorailContext.USP_GetServerDetailsLite(serverId, (int)serviceType).FirstOrDefault();
            if (serverDetails == null)
                throw new WorkflowOperationException(MessageCodesNetworkUsage.VLD_NETWORKUSAGE_SERVER_NOT_EXISTS);
            return serverDetails;
        }

        public List<int?> GetPhysicalPersonWithAutoRecharge()
        {
            var locTechnorailDal = new ArubaTechnorailDAL();
            return locTechnorailDal.ArubaTechnorailContext.USP_SMS_GetPhysicalPersonWithAutoRecharge().ToList();
        }

        public CustomerSmsProfileDetails GetCustomerSmsProfileDetails(string trendooHost, string trendooAdminUser, string trendooAdminPassword, string userName, int idSmsProfile, string ipAddress)
        {
            CustomerPaymentDevice paymentDevice = null;
            var packages = GetSmsAutoRenewPackage();
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var locTechnorailDal = new ArubaTechnorailDAL();

            bool isPersonaFisica = false;

            ObjectResult<int?> idAnagraficaR = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDAnagraficaByLogin(userName);
            int? idAnagrafica = idAnagraficaR.FirstOrDefault();
            if (idAnagrafica.HasValue)
            {
                int idAnagraficaUtente = idAnagrafica.Value;
                var anagraficaUtente = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(idAnagraficaUtente);
                USP_Anagrafica_GetAnagraficaByIDAnagrafica_Result anagraficaUtenteResult = anagraficaUtente.FirstOrDefault();
                if (anagraficaUtenteResult != null)
                {
                    if (anagraficaUtenteResult.IDTipoUtenteAnagrafica == 1)
                        isPersonaFisica = true;
                }
            }
            //retrieve alias list
            ObjectResult<int?> idALoginUtenteRes = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(userName);
            int? idALoginUtente = idALoginUtenteRes.FirstOrDefault();
            List<Aliases> CustomerAliases = new List<Aliases>();
            if (idALoginUtente.HasValue)
            {
                int idLoginUtente = idALoginUtente.Value;
                int TotalRecords = 0;

                var AliasAssociatedResponse = dal.ArubaTechnorailContext.USP_Sms_GetCustomerAliases(idLoginUtente, string.Empty, null, string.Empty, string.Empty, null, null, new ObjectParameter("TotalRecord", TotalRecords));
                CustomerAliases = AliasAssociatedResponse.Select(alias =>
                {
                    return new Aliases
                    {
                        AliasName = alias.AliasName,
                        IdAlias = alias.IdAlias,
                        IdSmsMobyt = alias.IdSmsMobyt,
                        ProfilName = alias.ProfilName,
                        State = alias.State
                    };
                }).ToList();
            }
            var list = dal.ArubaTechnorailContext.USP_Customer_Sms_GetSmsProfiles(userName, idSmsProfile, null, null, null, null, null, totRec).ToList();
            var result = list
                .Select(profile =>
                {
                    Dictionary<SmsCreditType, int?> remainingSms = null;

                    if (profile.IdSubaccount.HasValue)
                    {
                        remainingSms = GetRemainingSms(trendooHost, trendooAdminUser, trendooAdminPassword,
                            new Subaccount()
                            {
                                IdSubaccount = profile.IdSubaccount.Value
                            }, (SmsProviderType)profile.ProviderType == SmsProviderType.Trendoo);
                    }

                    if (profile.DeviceId != null && profile.DeviceType != null && UserContext != null)
                    {
                        paymentDevice = GetCustomerPaymentDevice(UserContext.CompanyID, userName, ipAddress, profile.DeviceId.Value, (DeviceType)profile.DeviceType.Value);
                    }

                    return new CustomerSmsProfileDetails
                    {
                        IDSmsProfile = (int)profile.IDSmsProfile,
                        SmsProfileName = profile.SmsProfileName,
                        MailDiRegistrazione = profile.MailDiRegistrazione,
                        Status = (SmsProfileStatus)profile.Status,
                        ExpirationDate = profile.ExpirationDate,
                        ProfileType = (SmsProfileType)profile.ProfileType,
                        ProviderType = (SmsProviderType)profile.ProviderType,
                        UnpaidOrder = MapUnpaidOrderForSmsProfile(profile),
                        RemainingSms = remainingSms,
                        DomainName = profile.DomainName,
                        IsActivationCodeAllowed = profile.IsActivationCodeAllowed,
                        IsResendActivationCodeAllowed = profile.IsResendActivationCodeAllowed,
                        AutoRenewPackage = packages != null && profile.ArticleVariantId != null ? packages.SingleOrDefault(p => p.ArticleVariantId == profile.ArticleVariantId) : null,
                        AutoRenewEnabled = profile.AutoRenewEnable ?? false,
                        AutoRenewLimit = profile.AutoRenewLimit,
                        PaymentDevice = paymentDevice,
                        isPersonaFisica = isPersonaFisica,
                        AliasesAssociated = CustomerAliases.Where(x => x.IdSmsMobyt == profile.IDSmsProfile && x.State == 4).ToList()
                    };
                }).SingleOrDefault();

            return result;
        }

        //public CustomerSmsProfileDetails GetCustomerSmsProfileDetails(string hostTrendoo, string userName, int idSmsProfile, string ipAddress)
        //{
        //    CustomerPaymentDevice paymentDevice = null;
        //    var packages = GetSmsAutoRenewPackage();
        //    var totRec = new ObjectParameter("TotRec", typeof(int));
        //    var result = dal.ArubaTechnorailContext.USP_Customer_Sms_GetSmsProfiles(userName, idSmsProfile, null, null, null, null, totRec)
        //        .Select(profile =>
        //        {
        //            Dictionary<SmsCreditType, int?> remainingSms = null;

        //            try
        //            {
        //                string password;
        //                if (profile.IsPwdCerbero)
        //                {
        //                    profile.PasswordMobyt = GetServicePasswordCerbero(profile.IDSmsProfile);
        //                    password = profile.PasswordMobyt;
        //                }
        //                else if (profile.ProviderType == (int)SmsProviderType.Trendoo && profile.IsPasswordEncrypted)
        //                {
        //                    // password verification
        //                    Convert.FromBase64String(profile.PasswordMobyt);

        //                    SecureString securePassword = new SecureString { IsCrypted = true };
        //                    securePassword.SecureData = profile.PasswordMobyt;
        //                    password = securePassword.GetClearTextValue();

        //                }
        //                else
        //                {
        //                    password = profile.PasswordMobyt;
        //                }

        //                remainingSms = GetRemainingSms(hostTrendoo, profile.UsernameMobyt, password, (SmsProviderType)profile.ProviderType == SmsProviderType.Trendoo);
        //            }
        //            catch
        //            {
        //                remainingSms = GetRemainingSms(hostTrendoo, profile.UsernameMobyt, profile.PasswordMobyt, (SmsProviderType)profile.ProviderType == SmsProviderType.Trendoo);
        //            }
        //            if (profile.DeviceId != null && profile.DeviceType != null)
        //            {
        //                paymentDevice = GetCustomerPaymentDevice(UserContext.CompanyID, userName, ipAddress, profile.DeviceId.Value, (DeviceType)profile.DeviceType.Value);
        //            }

        //            return new CustomerSmsProfileDetails
        //            {
        //                IDSmsProfile = profile.IDSmsProfile,
        //                SmsProfileName = profile.SmsProfileName,
        //                Status = (SmsProfileStatus)profile.Status,
        //                ExpirationDate = profile.ExpirationDate,
        //                ProfileType = (SmsProfileType)profile.ProfileType,
        //                ProviderType = (SmsProviderType)profile.ProviderType,
        //                UnpaidOrder = MapUnpaidOrderForSmsProfile(profile),
        //                RemainingSms = remainingSms,
        //                DomainName = profile.DomainName,
        //                IsActivationCodeAllowed = profile.IsActivationCodeAllowed,
        //                IsResendActivationCodeAllowed = profile.IsResendActivationCodeAllowed,
        //                AutoRenewPackage = packages != null && profile.ArticleVariantId != null ? packages.SingleOrDefault(p => p.ArticleVariantId == profile.ArticleVariantId) : null,
        //                AutoRenewEnabled = profile.AutoRenewEnable ?? false,
        //                AutoRenewLimit = profile.AutoRenewLimit,
        //                PaymentDevice = paymentDevice
        //            };
        //        }).SingleOrDefault();

        //    return result;
        //}

        public CustomerSmsProfileList GetCustomerSmsProfileList(string trendooHost, string trendooAdminUser, string trendooAdminPassword, string userName, int? currentPage, int? pageSize, string sortBy, string sortMode)
        {
            var result = new CustomerSmsProfileList
            {
                Items = new List<CustomerSmsProfile>()
            };

            var locTechnorailDal = new ArubaTechnorailDAL();

            bool isPersonaFisica = false;

            ObjectResult<int?> idAnagrafica = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDAnagraficaByLogin(userName);
            int idAnagraficaUtente = idAnagrafica.FirstOrDefault().Value;
            var anagraficaUtente = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(idAnagraficaUtente);
            USP_Anagrafica_GetAnagraficaByIDAnagrafica_Result anagraficaUtenteResult = anagraficaUtente.FirstOrDefault();

            if (anagraficaUtenteResult != null)
            {
                if (anagraficaUtenteResult.IDTipoUtenteAnagrafica == 1)
                    isPersonaFisica = true;
            }

            //retrieve alias list
            ObjectResult<int?> idALoginUtenteRes = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(userName);
            int idLoginUtente = idALoginUtenteRes.FirstOrDefault().Value;
            int TotalRecords = 0;

            var AliasAssociatedResponse = dal.ArubaTechnorailContext.USP_Sms_GetCustomerAliases(idLoginUtente, string.Empty, null, string.Empty, string.Empty, null, null, new ObjectParameter("totalRecord", TotalRecords));

            List<Aliases> CustomerAliases = AliasAssociatedResponse.Select(alias =>
            {
                return new Aliases
                {
                    AliasName = alias.AliasName,
                    IdAlias = alias.IdAlias,
                    IdSmsMobyt = alias.IdSmsMobyt,
                    ProfilName = alias.ProfilName,
                    State = alias.State
                };
            }).ToList();

            result.isPersonaFisica = isPersonaFisica;

            var totRec = new ObjectParameter("TotRec", typeof(int));
            result.Items = dal.ArubaTechnorailContext.USP_Customer_Sms_GetSmsProfiles(userName, null, null, currentPage, pageSize, sortBy, sortMode, totRec)
                .Select(profile =>
                {
                    Dictionary<SmsCreditType, int?> remainingSms = null;

                    if (profile.IdSubaccount.HasValue)
                    {
                        remainingSms = GetRemainingSms(trendooHost, trendooAdminUser, trendooAdminPassword,
                             new Subaccount()
                             {
                                 IdSubaccount = profile.IdSubaccount.Value
                             }, (SmsProviderType)profile.ProviderType == SmsProviderType.Trendoo);
                    }

                    return new CustomerSmsProfile
                    {
                        IDSmsProfile = (int)profile.IDSmsProfile,
                        MailDiRegistrazione = profile.MailDiRegistrazione,
                        SmsProfileName = profile.SmsProfileName,
                        Status = (SmsProfileStatus)profile.Status,
                        ExpirationDate = profile.ExpirationDate,
                        ProfileType = (SmsProfileType)profile.ProfileType,
                        ProviderType = (SmsProviderType)profile.ProviderType,
                        RemainingSms = remainingSms,
                        UnpaidOrder = MapUnpaidOrderForSmsProfile(profile),
                        isPersonaFisica = isPersonaFisica,
                        AliasesAssociated = CustomerAliases.Where(x => x.IdSmsMobyt == profile.IDSmsProfile && x.State == 4).ToList()
                    };
                }).ToList();

            result.TotalRecords = (int)totRec.Value;
            return result;
        }

        //public CustomerSmsProfileList GetCustomerSmsProfileList(string hostTrendoo, string userName, int? currentPage, int? pageSize, string sortBy, string sortMode)
        //{
        //    var result = new CustomerSmsProfileList
        //    {
        //        Items = new List<CustomerSmsProfile>()
        //    };

        //    var totRec = new ObjectParameter("TotRec", typeof(int));
        //    result.Items = dal.ArubaTechnorailContext.USP_Customer_Sms_GetSmsProfiles(userName, null, currentPage, pageSize, sortBy, sortMode, totRec)
        //        .Select(profile =>
        //        {
        //            Dictionary<SmsCreditType, int?> remainingSms = null;

        //            try
        //            {
        //                string password;
        //                if (profile.IsPwdCerbero)
        //                {
        //                    profile.PasswordMobyt = GetServicePasswordCerbero(profile.IDSmsProfile);
        //                    password = profile.PasswordMobyt;
        //                }
        //                else if (profile.ProviderType == (int)SmsProviderType.Trendoo && profile.IsPasswordEncrypted)
        //                {
        //                    // password verification
        //                    Convert.FromBase64String(profile.PasswordMobyt);

        //                    SecureString securePassword = new SecureString { IsCrypted = true };
        //                    securePassword.SecureData = profile.PasswordMobyt;

        //                    password = securePassword.GetClearTextValue();
        //                }
        //                else
        //                {
        //                    password = profile.PasswordMobyt;
        //                }

        //                remainingSms = GetRemainingSms(hostTrendoo, profile.UsernameMobyt, password, (SmsProviderType)profile.ProviderType == SmsProviderType.Trendoo);
        //            }
        //            catch
        //            {
        //                remainingSms = GetRemainingSms(hostTrendoo, profile.UsernameMobyt, profile.PasswordMobyt, (SmsProviderType)profile.ProviderType == SmsProviderType.Trendoo);
        //            }

        //            return new CustomerSmsProfile
        //            {
        //                IDSmsProfile = profile.IDSmsProfile,
        //                SmsProfileName = profile.SmsProfileName,
        //                Status = (SmsProfileStatus)profile.Status,
        //                ExpirationDate = profile.ExpirationDate,
        //                ProfileType = (SmsProfileType)profile.ProfileType,
        //                ProviderType = (SmsProviderType)profile.ProviderType,
        //                RemainingSms = remainingSms,
        //                UnpaidOrder = MapUnpaidOrderForSmsProfile(profile),
        //            };
        //        }).ToList();

        //    result.TotalRecords = (int)totRec.Value;
        //    return result;
        //}

        private OrderInfo MapUnpaidOrderForSmsProfile(USP_Customer_Sms_GetSmsProfiles_Result profile)
        {
            OrderInfo order = null;

            if (profile.UnpaidOrderId.HasValue)
            {
                order = new OrderInfo
                {
                    InsertedOnUtc = profile.UnpaidOrderDate,
                    OrderCode = profile.UnpaidOrderId.ToString(),
                    Status = (OrderStatus)profile.UnpaidOrderStatus,
                    ServiceType = (int)ServiceTypes.Sms,
                    TotalPriceWithVat = profile.UnpaidOrderCost.Value,
                    CurrencyCode = "EUR"
                };
            }

            return order;
        }

        public int? GetBundleIdOfOfArticle(int articleId)
        {
            return dal.ArubaTechnorailContext.USP_Articoli_GetBundleID(articleId).FirstOrDefault();
        }

        public ServerRenewableResult IsRenewable(int serverId, Aruba.Business.ReadModel.Enums.ServiceTypes serviceTypeEnum)
        {
            var result = new ServerRenewableResult();

            if (serviceTypeEnum == Aruba.Business.ReadModel.Enums.ServiceTypes.ServerGroup)
                return IsServerGroupRenewable(serverId);

            var dbResult = dal.ArubaTechnorailContext.USP_Server_IsRenewable(serverId, (int)serviceTypeEnum).SingleOrDefault();
            if (dbResult != null)
            {
                result.ServerID = serverId;
                result.CustomerID = dbResult.IDAnagrafica;
                result.HasUnpaidOrders = dbResult.HasUnpaidOrders.HasValue && dbResult.HasUnpaidOrders.Value;
                result.IsActive = dbResult.IsActive.HasValue && dbResult.IsActive.Value;
                result.IsInGroup = dbResult.IsInGroup.HasValue && dbResult.IsInGroup.Value;
            }

            return result;
        }

        public ServerRenewableResult IsServerGroupRenewable(int groupId)
        {
            var result = new ServerRenewableResult();

            var groupInfo = dal.ArubaTechnorailContext.USP_ServerGroup_GetGroupInfo(groupId, null, null, null, null, null, null).SingleOrDefault();

            if (groupInfo != null)
            {
                var isRenewableResult = dal.ArubaTechnorailContext.USP_ServerGroup_IsRenewable(groupId).SingleOrDefault();

                result.ServerID = groupId;
                result.CustomerID = groupInfo.IDAnagrafica;
                result.HasUnpaidOrders = isRenewableResult != null && isRenewableResult.HasUnpaidOrders.HasValue && isRenewableResult.HasUnpaidOrders.Value;
                result.IsActive = groupInfo.IsActive == 1;
                result.IsInGroup = false;
            }

            return result;
        }

        public int?[] GetItemsIdByOrderId(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_Items_GetItemsIdByOrderId(orderId).ToArray();
        }

        public ServerRenewableInfo TranslateIsRenewableResult(ServerRenewableResult renewableData)
        {
            var info = new ServerRenewableInfo();

            if (!renewableData.IsActive)
            {
                info.ReasonCode = MessageCodesDedicatedServer.VLD_DC_SERVICES_IS_RENEWABLE_SERVER_INACTIVE.Code;
            }
            else if (renewableData.IsInGroup)
            {
                info.ReasonCode = MessageCodesDedicatedServer.VLD_DC_SERVICES_IS_RENEWABLE_SERVER_INGROUP.Code;
            }
            else if (renewableData.HasUnpaidOrders)
            {
                info.ReasonCode = MessageCodesDedicatedServer.VLD_DC_SERVICES_IS_RENEWABLE_SERVER_UNPAID_ORDERS.Code;
            }
            else
            {
                info.IsRenewable = true;
            }

            return info;
        }

        public HousingInfoResult GetListHousing(string login, string serverName, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var result = new HousingInfoResult
            {
                HousingServersInfoList = new List<HousingInfo>()
            };

            var totRec = 0;
            var serverList = dal.ArubaTechnorailContext.USP_Housing_GetServerList(login, serverName, sortBy, sortMode, currentPage, pageSize).ToList();

            if (serverList.Count > 0)
            {
                totRec = serverList.First().ServerCount.Value;
            }

            var serverArticleIDs = serverList
                .Select(server => new { ServerID = server.IDServer, ArticleIDs = server.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)) })
                .ToLookup(serverArticleID => serverArticleID.ServerID, serverArticleID => serverArticleID.ArticleIDs)
                .ToDictionary(serverArticleID => serverArticleID.Key, serverArticleID => serverArticleID.SelectMany(articleID => articleID));

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var mappings = new Dictionary<int, List<ProductTechnorailMapping>>();
            foreach (var serverArticleID in serverArticleIDs)
            {
                mappings[serverArticleID.Key] = readModelInterface.MapTechnorailArticlesToCatalogProducts(serverArticleID.Value.ToList()).Mappings.Values.ToList();
            }

            var maxOrderIDsXML = string.Join(",", serverList
                .Select(server => server.MaxIDOrdine)
                .Distinct());

            var orders = dal.ArubaTechnorailContext.USP_Housing_GetOrdersByOrderIDs(maxOrderIDsXML)
                .ToDictionary(order => new KeyValuePair<int, int>(order.IDOrdine, order.IDHousing.Value).ToString(), order =>
                {
                    OrderStatus status;
                    if (!Enum.TryParse(order.Status.ToString(), out status))
                    {
                        throw new InvalidOperationException(String.Format("Invalid OrderStatus provided: {0}, for OrderID {1}.", order.Status, order.IDOrdine));
                    }

                    return new OrderInfo
                    {
                        InsertedOnUtc = order.DataOrdine,
                        OrderCode = order.IDOrdine.ToString(),
                        Status = status,
                        TotalPriceBeforeVat = order.TotalCosto.Value,
                        TotalPriceWithVat = order.TotalCosto.Value + order.TotalCosto.Value * Int32.Parse(ConfigurationManager.AppSettings["order.vatrate"]) / 100,
                        CurrencyCode = "EUR",
                        Description = string.Format("Housing {0}", order.IDHousing),
                        OrderPaymentStatusID = order.IDPagamento.HasValue ? (int)DTOEnums.OrderPaymentStatus.Paid : (int)DTOEnums.OrderPaymentStatus.NotPaid
                    };
                });

            foreach (var server in serverList)
            {
                var bandaArticle = mappings[server.IDServer]
                    .FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Banda || mapping.ElementType == OrderElementType.DefaultBanda);
                var powerArticle = mappings[server.IDServer].FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Power);
                var orderKey = new KeyValuePair<int, int>(server.MaxIDOrdine, server.IDServer).ToString();
                var associatedOrder = orders.ContainsKey(orderKey) ? orders[orderKey] : null;

                var housing = new HousingInfo
                {
                    LinkID = server.IDServer,
                    Name = server.NomeServer,
                    Label = server.NomeServer,
                    ServiceTypeID = (int)ServiceTypes.Housing,
                    BandwidthCode = bandaArticle != null ? bandaArticle.Product.ProductCode : null,
                    BandwidthDescription = bandaArticle != null ? bandaArticle.Product.ProductName : null,
                    PowerCode = powerArticle != null ? powerArticle.Product.ProductCode : null,
                    PowerDescription = powerArticle != null ? powerArticle.Product.ProductName : null,
                    IPAddress = server.IPAddress,
                    ActivatedOnUTC = server.DataAttivazione,
                    ExpiringOnUTC = server.DataScadenza,
                    Renewable = server.Renewable == 1,
                    StatusTypeID = server.Status,
                    GroupID = server.IdOfferta
                };

                // Only if the server is a new unpaid server, else return null
                if (associatedOrder != null && associatedOrder.Status == OrderStatus.Inserted)
                    housing.AssociatedOrders.Add(associatedOrder);

                result.HousingServersInfoList.Add(housing);
            }

            result.CurrentPage = currentPage;
            result.TotRec = totRec;

            return result;
        }

        public ServerGroupInfoResult GetListServerGroup(int? customerCode, string serverName, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var result = new ServerGroupInfoResult
            {
                ServerGroupInfoList = new List<ServerGroupInfo>()
            };

            var groupList = dal.ArubaTechnorailContext.USP_ServerGroup_GetGroupInfo(null, UserContext.UserName, serverName, sortBy, sortMode, currentPage, pageSize).ToList();
            var totRec = dal.ArubaTechnorailContext.USP_ServerGroup_GetGroupCount(UserContext.UserName);

            var maxOrderOfDedicatedServerIDsXML = new XElement("ids", groupList
                .Where(server => !string.IsNullOrWhiteSpace(server.UnpaidDedicatedServerOrderIDs))
                .SelectMany(server => server.UnpaidDedicatedServerOrderIDs.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries).Distinct())
                .Select(server => new XElement("id", server))).ToString();

            var maxOrderOfHousingIDsXML = new XElement("ids", groupList
                .Where(server => !string.IsNullOrWhiteSpace(server.UnpaidHousingOrderIDs))
                .SelectMany(server => server.UnpaidHousingOrderIDs.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries).Distinct())
                .Select(server => new XElement("id", server))).ToString();

            var readModelInterface = new COMM_ReadModelInterface(null);

            var serverGroupOrders = dal.ArubaTechnorailContext.USP_ServerGroup_GetOrdersByOrderIDs(maxOrderOfDedicatedServerIDsXML, maxOrderOfHousingIDsXML)
                .GroupBy(serverGroupOrder => serverGroupOrder.IDOfferta)
                .ToDictionary(orders => orders.Key, orders =>
                {
                    var ordersInfo = new List<OrderInfo>();

                    foreach (var order in orders)
                    {
                        if (ordersInfo.Any(x => x.OrderCode.ToUpperInvariant() == order.IDOrdine.ToString().ToUpperInvariant()))
                            continue;

                        OrderStatus status;
                        if (!Enum.TryParse(order.Status.ToString(), out status))
                        {
                            throw new InvalidOperationException(string.Format("Invalid OrderStatus provided: {0}, for OrderID {1}.", order.Status, order.IDOrdine));
                        }

                        ProductTechnorailMapping hardwareElement = null;
                        if (order.ServiceType == (int)ServiceTypes.DedicatedServer)
                        {
                            hardwareElement = readModelInterface.MapTechnorailArticlesToCatalogProducts(
                                order.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)).ToList()).Mappings.Values
                                .FirstOrDefault(item => item.ElementType == OrderElementType.Class);
                        }

                        ordersInfo.Add(new OrderInfo
                        {
                            InsertedOnUtc = order.DataOrdine,
                            OrderCode = order.IDOrdine.ToString(),
                            Status = status,
                            TotalPriceBeforeVat = order.TotalCosto.Value,
                            TotalPriceWithVat = order.TotalCosto.Value + order.TotalCosto.Value * Int32.Parse(ConfigurationManager.AppSettings["order.vatrate"]) / 100,
                            CurrencyCode = "EUR",
                            Description = order.ServiceType == (int)ServiceTypes.DedicatedServer
                                ? hardwareElement != null ? hardwareElement.Product.ProductName : null
                                : string.Format("Housing {0}", order.IDService),
                            OrderPaymentStatusID = order.IDPagamento.HasValue ? (int)DTOEnums.OrderPaymentStatus.Paid : (int)DTOEnums.OrderPaymentStatus.NotPaid
                        });
                    }

                    return ordersInfo;
                });

            foreach (var group in groupList)
            {
                result.ServerGroupInfoList.Add(new ServerGroupInfo
                {
                    LinkID = group.GroupID.Value,
                    Name = group.NomeServer,
                    Label = group.NomeServer,
                    IPAddress = group.IPAddress,
                    ActivatedOnUTC = group.DataAttivazione,
                    ExpiringOnUTC = group.DataScadenza,
                    ServersCount = group.ServersCount.Value,
                    StatusTypeID = group.Status.Value,
                    ServiceTypeID = (int)ServiceTypes.ServerGroup,
                    Renewable = group.ServersCount.Value > 0,
                    // Only if the server is a new unpaid server, else return null
                    AssociatedOrder = serverGroupOrders.ContainsKey(group.GroupID)
                        ? serverGroupOrders[group.GroupID]
                            .Where(order => order.Status == OrderStatus.Inserted)
                            .ToList()
                        : null
                });
            }

            result.CurrentPage = currentPage;
            result.TotRec = totRec.Single().Value;

            return result;
        }

        public ServerInfoResult GetListServer(int serverGroupID, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var result = new ServerInfoResult
            {
                ServerInfoList = new List<GenericServerInfo>()
            };

            var totRec = new ObjectParameter("TotRec", typeof(int));
            var serverList = dal.ArubaTechnorailContext.USP_ServerGroup_GetServerList(serverGroupID, sortBy, sortMode, currentPage, pageSize, totRec).ToList();

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            foreach (var server in serverList)
            {
                var serverMappings =
                    readModelInterface.MapTechnorailArticlesToCatalogProducts(
                        server.ArticleIDs.Split(',').Select(int.Parse).ToList()).Mappings.Values.ToList();

                var mappedServer = new GenericServerInfo
                {
                    LinkID = server.ServerID.Value,
                    Name = server.ServerName,
                    Label = server.ServerName,
                    IPAddress = server.IPAddress,
                    ActivatedOnUTC = server.DataAttivazione,
                    ExpiringOnUTC = server.DataScadenza,
                    StatusTypeID = server.Status.Value,
                    Renewable = server.Renewable == 1
                };
                switch ((ServiceTypes)server.ServiceType)
                {
                    case ServiceTypes.DedicatedServer:
                        var classArticle = serverMappings.FirstOrDefault(article => article.ElementType == OrderElementType.Class);
                        var managedArticle = serverMappings.FirstOrDefault(article => article.ElementType == OrderElementType.Managed || article.ElementType == OrderElementType.WebMatrix);
                        var serverType = managedArticle != null ? managedArticle.ElementType : OrderElementType.Server;

                        mappedServer.ServiceTypeID = (int)ServiceTypes.DedicatedServer;
                        mappedServer.ProductCode = classArticle != null ? classArticle.Product.ProductCode : null;
                        mappedServer.ProductDescription = classArticle != null ? classArticle.Product.ProductName : null;
                        mappedServer.IsManaged = serverType == OrderElementType.Managed;

                        if (classArticle != null)
                        {
                            mappedServer.OfferDetails = GetOfferDetails(classArticle.Product.ProductCode);
                        }

                        mappedServer.UpgradeDetails = GetUpgradeDetails(serverMappings);

                        break;

                    case ServiceTypes.Housing:
                        var bandaArticle =
                            serverMappings.FirstOrDefault(
                                mapping =>
                                    mapping.ElementType == OrderElementType.Banda ||
                                    mapping.ElementType == OrderElementType.DefaultBanda);
                        var powerArticle = serverMappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Power);

                        mappedServer.ServiceTypeID = (int)ServiceTypes.Housing;
                        mappedServer.BandwidthCode = bandaArticle != null ? bandaArticle.Product.ProductCode : null;
                        mappedServer.BandwidthDescription = bandaArticle != null ? bandaArticle.Product.ProductName : null;
                        mappedServer.PowerCode = powerArticle != null ? powerArticle.Product.ProductCode : null;
                        mappedServer.PowerDescription = powerArticle != null ? powerArticle.Product.ProductName : null;

                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
                result.ServerInfoList.Add(mappedServer);
            }

            result.CurrentPage = currentPage;
            result.TotRec = (int)totRec.Value;

            return result;
        }

        public OrderInfoResult GetOrders(int? serverID, int? serverGroupID, int? customerCode, Aruba.Business.ReadModel.Enums.ServiceTypes? serviceType, int? statusID, string sortBy, string sortMode, int? currentPage, int? pageSize, int? ownerID = null)
        {
            if (!serverGroupID.HasValue && serviceType == Aruba.Business.ReadModel.Enums.ServiceTypes.ServerGroup)
            {
                throw new ArgumentException(string.Format("Requested ServiceTypeID is invalid: {0}", (int)serviceType));
            }

            var result = new OrderInfoResult
            {
                CurrentPage = currentPage,
                TotRec = 0,
                OrderInfoList = new List<OrderInfo>()
            };

            if (serverGroupID.HasValue)
            {
                result = GetOrders(GetServerGroupOrders(serverGroupID.Value, customerCode, (int?)serviceType, statusID, sortBy, sortMode, currentPage, pageSize), ownerID);
            }
            else
            {
                result = GetOrders(GetServerOrders(serverID, customerCode, (int?)serviceType, statusID, sortBy, sortMode, currentPage, pageSize), ownerID);
            }

            return result;
        }

        public DedicatedServerDetailsInfo GetDedicatedServerDetails(int serverID, int? ownerID = null, string ipAddress = null)
        {
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            decimal? vatRate;
            try
            {
                vatRate = ConfigurationManager.AppSettings["order.vatrate"].ToDecimal() / 100;
            }
            catch { vatRate = null; }

            var serverInfo = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerInfo(serverID).FirstOrDefault();
            if (serverInfo == null || ownerID.HasValue && serverInfo.IDAnagrafica != ownerID || (serverInfo.ServerAttivo.HasValue && !serverInfo.ServerAttivo.Value))
            {
                return null;
            }

            VDSOpenStackServerResult vdsOpenStackResult = null;
            try
            {
                vdsOpenStackResult = GetVDSOpenStackServerResult(serverID, true, ipAddress);
            }
            catch (WorkflowOperationException wex)
            {
                if (wex.MessageCode.Code == MessageCodesVDSOpenStack.ERR_CLOUD_GET_SERVER_DETAILS__VM_ALREADY_CANCELLED.Code)
                {
                    return null;
                }
                throw;
            }

            var hasUnpaidOrder =
                dal.ArubaTechnorailContext.USP_ExistsUnpaidOrderForServer(serverID, (int)ServiceTypes.DedicatedServer, ownerID)
                                          .SingleOrDefault();
            var hasProcessingSddPaymentOrder = dal.ArubaTechnorailContext.USP_ExistsProcessingSddPaymentForServer(serverID, (int)ServiceTypes.DedicatedServer, ownerID)
                                                .SingleOrDefault();
            var srvPosition = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerPosition(serverID).FirstOrDefault();


            var result = new DedicatedServerDetailsInfo
            {
                Attributes = new List<ServerDetailsInfoElement>(),
                LinkID = serverInfo.IDCollegamento,
                Name = serverInfo.NomeServer,
                Label = serverInfo.NomeServer,
                CustomName = serverInfo.NomeServerCustom,
                ServiceTypeID = (int)ServiceTypes.DedicatedServer,
                ProductCode = null,
                ProductDescription = null,
                IPAddress = vdsOpenStackResult?.CloudServerIPAddress ?? serverInfo.IPAddress,
                ActivatedOnUTC = serverInfo.DataAttivazione,
                ExpiringOnUTC = serverInfo.DataScadenza,
                Renewable = serverInfo.Renewable == 1,
                StatusTypeID = serverInfo.Status.Value,
                IsAutomaticallyRenewed = false,
                GroupID = serverInfo.IdOfferta,
                HasUnpaidOrder = hasUnpaidOrder ?? false,
                HasProcessingSddPaymentOrder = hasProcessingSddPaymentOrder ?? false,
                OwnerIDAnagrafica = serverInfo.IDAnagrafica,
                DateFirstOrder = serverInfo.DataPrimoOrdine,
                CommercialContractID = serverInfo.CommContractsID,
                ContractCode = serverInfo.ContractCode,
                IsDummyContract = serverInfo.IsDummyContract ?? false,
                IdLogin = serverInfo.IdLogin,
                EnableAutoRenew = serverInfo.EnableAutoRinnovo ?? false,
                AutoRenewFrequencyDuration = serverInfo.FrequenzaAutoRinnovo,
                DeviceID = (serverInfo.EnableAutoRinnovo ?? false) == true ? serverInfo.DeviceID : null,
                DeviceType = (serverInfo.EnableAutoRinnovo ?? false) == true ? serverInfo.DeviceType : null,
                NextRenewDate = serverInfo.NextRenewDate,
                LastOrderPrice = serverInfo.LastOrderPrice,
                LastOrderDuration = serverInfo.DurataUltimoOrdine,
                IsActive1MonthOffer = serverInfo.Offerta1MeseAttiva > 0 ? true : false,
                SwitchIp = serverInfo.SwitchIp,
                SwitchPort = serverInfo.SwitchPort,
                MaxOrderId = serverInfo.MaxIDOrdine,
                DateOffLine = serverInfo.DataOffLine,
                CloudBackupAccountId = serverInfo.CloudBackupAccountId,
                CloudBackupArticleId = serverInfo.CloudBackupArticleId,
                CloudBackupUsername = serverInfo.CloudBackupUsername,
                HasPleskLicense = serverInfo.HasPleskLicense ?? false,
                HasUnEvadedItems = serverInfo.HasUnEvadedItems ?? false,
                IsPleskLicenseActive = serverInfo.IsPleskLicenseActive ?? false,
                HddSoInstallArticleId = serverInfo.HddSoInstallArticleId,
                HddSoInstallArticleDesc = serverInfo.HddSoInstallArticleDesc,
                ServerPosition = srvPosition,

                VDSOpenStackDetailsInfo = vdsOpenStackResult
            };

            result.IncludedInDataCenters = GetServiceDatacenters(serverID, MyDatacenterModuleType.Server);

            //set custom pricelist code if linked to the service or try to retrieve the right pricelist of this service
            var customPriceListInfo = GetCustomPriceListInfoFromServiceDetails(serverID, ServiceType.DedicatedServer, commReadModelInterface);
            result.PriceListCode = customPriceListInfo?.PriceListCode ?? commReadModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", result.DateFirstOrder.Value)?.PriceListCode;

            result.CustomPriceListInfo = customPriceListInfo != null && customPriceListInfo.IsConfigurationExpired ? null : customPriceListInfo;

            var serverItems = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerDetails(serverID).Select(item => new ServerDetailsInfoElement
            {
                ArticleId = item.IDArticolo,
                Price = item.Costo,
                FuturePrice = item.CostoFuturo,
                Quantity = item.Quantita,
                SumQuantity = item.SumQuantity ?? 0,
                Duration = item.Durata,
                DescriptionArt = item.DescrizioneArt,
                DescriptionFullArt = item.DescrizioneFullArt,
                ServerExpiration = item.DataScadenza,
                UnitPrice = item.CostoUnitario ?? 0,
                IsUpgrade = item.IsUpgrade == 1,
                IsRenew = item.IsRenew == 1,
                VatRate = vatRate,
                RealArticleId = item.IDArticoloReale,
                ArticleType = item.ArticleType,
                OrderId = item.IdOrdine,
                ProductCategoryId = item.IDCategoria ?? 0,
                ProductSubCategoryId = item.IDSottoCategoria ?? 0,
                UpgradeBlocked = item.BlockUpgrade > 0 ? true : false
            }).ToList();


            var serverItemsMigrations = dal.ArubaTechnorailContext.USP_DedicatedServers_GetMigrationArticles(serverID).Select(item => new DedicatedServerAutoMigrateProduct
            {
                NewServerDetailsInfoElement = new ServerDetailsInfoElement()
                {
                    ArticleId = item.IDArticolo,
                    Price = item.Costo,
                    FuturePrice = item.CostoFuturo,
                    Quantity = item.Quantita,
                    Duration = item.Durata,
                    DescriptionArt = item.DescrizioneArt,
                    DescriptionFullArt = item.DescrizioneFullArt,
                    ServerExpiration = null,
                    UnitPrice = item.CostoUnitario ?? 0,
                    IsUpgrade = item.IsUpgrade == 1,
                    IsRenew = item.IsRenew == 1,
                    VatRate = vatRate,
                    RealArticleId = item.IDArticoloReale,
                    ArticleType = null,
                    OrderId = item.IdOrdine,
                    ProductCategoryId = item.IDCategoria ?? 0,
                    ProductSubCategoryId = item.IDSottoCategoria ?? 0
                },
                IdServerScheda = item.IdServerScheda,
                OldArticleIdToMigrate = item.VecchioIdArticoloDaMigrare.Value
            }).ToList();

            FixDedicatedServerEvasion(serverItems);

            result.CanBeBought = serverItems.Find(item => item.ArticleId == 35) != null;

            if (serverItems.Count == 0)
            {
                return result;
            }

            var mappings = MapServerDetailElements(serverItems).Mappings.Values.ToList();

            //TODO 20 ciro: GetDedicatedServerDetails - non è chiara la funzione di serverItemsMigrationsElements forse un errore o un refuso dovuto a modifiche successive...
            var serverItemsMigrationsElements = serverItemsMigrations.Select(sm => sm.NewServerDetailsInfoElement).ToList();

            if (serverItemsMigrationsElements != null && serverItemsMigrationsElements.Any())
            {
                MapServerDetailElements(serverItemsMigrationsElements);
                foreach (var serverItemsMigration in serverItemsMigrations)
                {
                    var oldProd = serverItems.FirstOrDefault(si => si.ArticleId == serverItemsMigration.OldArticleIdToMigrate);
                    if (oldProd != null)
                    {
                        serverItemsMigration.OldProductCodeToMigrate = oldProd.ProductCode;
                    }
                }
                result.AutoMigrateProducts = serverItemsMigrations;
            }


            var serverArticles = serverItems.ToDictionary(item => item.ArticleId);

            var dedicatedServerArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Server);
            var bandtwidthMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Banda || mapping.ElementType == OrderElementType.DefaultBanda);
            var managedOrWebMatrixArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Managed || mapping.ElementType == OrderElementType.WebMatrix);
            var hardwareArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Class);
            var dedicatedServerArticle = dedicatedServerArticleMapping != null && serverArticles.ContainsKey(dedicatedServerArticleMapping.ArticleID)
                ? serverArticles[dedicatedServerArticleMapping.ArticleID]
                : null;
            var hardwareArticle = hardwareArticleMapping != null && serverArticles.ContainsKey(hardwareArticleMapping.ArticleID)
                ? serverArticles[hardwareArticleMapping.ArticleID]
                : null;
            var serverType = managedOrWebMatrixArticleMapping != null
                ? managedOrWebMatrixArticleMapping.ElementType
                : OrderElementType.Server;

            if (dedicatedServerArticle != null)
            {
                if (serverType == OrderElementType.Server)
                {
                    dedicatedServerArticle.Duration = hardwareArticle != null ? hardwareArticle.Duration : -1;
                    dedicatedServerArticle.ServerExpiration = serverInfo.DataScadenza;
                    dedicatedServerArticle.Price = 0;
                    dedicatedServerArticle.FuturePrice = 0;
                    dedicatedServerArticle.UnitPrice = 0;
                    dedicatedServerArticle.Quantity = 1;
                }
                else
                {
                    serverArticles.Remove(dedicatedServerArticle.ArticleId);
                }
            }

            if (bandtwidthMapping != null)
            {
                if (bandtwidthMapping.Product?.ProductCategory?.ProductCategoryCode == ProductCodes.CategoryBC && bandtwidthMapping.Product.ProductFeatures != null)
                {
                    var bandwidthLimit = bandtwidthMapping.Product.ProductFeatures.FirstOrDefault(p => p.ProductFeatureCode == ProductCodes.ProductFeatureBandtwidthLimit);
                    var bandwidthMax = bandtwidthMapping.Product.ProductFeatures.FirstOrDefault(p => p.ProductFeatureCode == ProductCodes.ProductFeatureBandtwidthMax);

                    if (bandwidthLimit != null || bandwidthMax != null)
                    {
                        result.BandwidthConsumption = new BandwidthConsumption();

                        if (bandwidthLimit != null)
                        {
                            result.BandwidthConsumption.BandwidthLimit = new BandwidthItem
                            {
                                Value = Convert.ToInt32(bandwidthLimit.Value),
                                UnitCode = bandwidthLimit.UnitAbbreviation
                            };
                        }

                        if (bandwidthMax != null)
                        {
                            result.BandwidthConsumption.BandwidthMax = new BandwidthItem
                            {
                                Value = Convert.ToInt32(bandwidthMax.Value),
                                UnitCode = bandwidthMax.UnitAbbreviation
                            };
                        }
                    }
                }
                else if (bandtwidthMapping.Product?.ProductCategory?.ProductCategoryCode == ProductCodes.CategoryBF && bandtwidthMapping.Product.ProductFeatures != null)
                {
                    var bandwidthMax = bandtwidthMapping.Product.ProductFeatures.FirstOrDefault(p => p.ProductFeatureCode == ProductCodes.ProductFeatureBandtwidthMax);

                    if (bandwidthMax != null)
                    {
                        result.BandwidthFlat = new BandwidthItem
                        {
                            Value = Convert.ToInt32(bandwidthMax.Value),
                            UnitCode = bandwidthMax.UnitAbbreviation
                        };
                    }
                }
            }

            result.Attributes = serverArticles.Values.ToList();

            result.AutoMigrateProducts = serverItemsMigrations;

            if (hardwareArticleMapping != null)
            {
                result.ProductCode = hardwareArticleMapping.Product.ProductCode;
                result.ProductDescription = hardwareArticleMapping.Product.ProductName;
            }

            result.IsManaged = serverType == OrderElementType.Managed;
            result.IsWebMatrix = serverType == OrderElementType.WebMatrix;

            if (hardwareArticle != null)
            {
                result.OfferDetails = GetOfferDetails(hardwareArticle.ProductCode);
            }

            result.UpgradeDetails = GetUpgradeDetails(mappings);


            if (result.OfferDetails == null && (result.UpgradeDetails == null || !result.UpgradeDetails.ContainsKey("CPU")))
            {
                //Adding to UpgradeDetails info about CPU in case that base server configuration contains more than one CPU, each one available in other price lists.
                //Calculated only if server isn't  upgraded or sell as offer
                var cpuDisplayName = GetBaseConfigurationCpuName(result.ProductCode, result.PriceListCode);
                if (!string.IsNullOrWhiteSpace(cpuDisplayName))
                {
                    if (result.UpgradeDetails == null)
                    {
                        result.UpgradeDetails = new Dictionary<string, string>();
                    }
                    result.UpgradeDetails.Add("CPU", cpuDisplayName);
                }
            }

            AdjustUpgradedProductsPrices(result.Attributes);

            return result;
        }

        private string GetCustomPriceListConfigurationCodeFromServiceDetails(int serviceId, ServiceType serviceType)
        {
            #region query
            string sql;
            switch (serviceType)
            {
                case ServiceType.DedicatedServer:
                    sql = @"SELECT CustomPriceListConfigurationCode FROM ServerDedicati WHERE IdServerDedicato = @serviceId";
                    break;
                case ServiceType.ServerDedicatiSwitch:
                    sql = @"SELECT CustomPriceListConfigurationCode FROM ServerDedicatiSwitch WHERE IdServerDedicatiSwitch = @serviceId";
                    break;
                case ServiceType.ServerDedicatiFirewall:
                    sql = @"SELECT CustomPriceListConfigurationCode FROM ServerDedicatiFirewall WHERE IdServerDedicatiFirewall = @serviceId";
                    break;
                case ServiceType.ServerDedicatiCloudBackup:
                    sql = @"SELECT CustomPriceListConfigurationCode FROM ServerDedicatiCloudBackup WHERE IdServerDedicatiCloudBackup = @serviceId";
                    break;
                case ServiceType.ServerDedicatiBoxStorage:
                    sql = @"SELECT CustomPriceListConfigurationCode FROM ServerDedicatiBoxStorage WHERE IdServerDedicatiBoxStorage = @serviceId";
                    break;
                default:
                    throw new ArgumentException($"Invalid serviceType argument: {serviceType}");
            }
            #endregion query

            #region parameters
            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@serviceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)serviceId ?? SqlString.Null
                },

            };
            #endregion parameters

            var customPriceListConfigurationCode = dal.ArubaTechnorailContext.Database.SqlQuery<string>(sql, parameters.ToArray()).FirstOrDefault();

            return customPriceListConfigurationCode;
        }

        public CustomPriceListInfo GetCustomPriceListInfoFromServiceDetails(int serviceId, ServiceType serviceType, COMM_ReadModelInterface commReadModelInterface)
        {

            var customPriceListConfigurationCode = GetCustomPriceListConfigurationCodeFromServiceDetails(serviceId, serviceType);

            if (string.IsNullOrEmpty(customPriceListConfigurationCode)) {
                return null;
            }

            return commReadModelInterface.GetCustomPriceListByConfigurationCode(customPriceListConfigurationCode);
        }

        private void FixDedicatedServerEvasion(List<ServerDetailsInfoElement> elements)
        {
            //Get Hardware item
            var elHardware = elements.FirstOrDefault(e => e.ArticleType == "PACKAGE_ARTICLE");
            if (elHardware != null && elHardware.OrderId.HasValue)
            {
                int lastOrderId = elHardware.OrderId.Value;
                int orderDuration = elHardware.Duration;
                // Take all elements of type HD (11-75) and IP (15-29)
                // 11 = HardWare            75 = Hard Disk in Upgrade
                // 15 = Accessori Server    29 = IP
                foreach (var item in elements.Where(e => (e.ProductCategoryId == 11 && e.ProductSubCategoryId == 75) || (e.ProductCategoryId == 15 && e.ProductSubCategoryId == 29)))
                {
                    if (item.OrderId < lastOrderId)
                    {
                        var rightArticle = elements.FirstOrDefault(e => e.ArticleId == item.ArticleId && e.OrderId == lastOrderId);
                        if (rightArticle != null && rightArticle.Price.HasValue)
                        {
                            item.Duration = rightArticle.Duration;
                            item.Price = rightArticle.Price;
                            item.OrderId = rightArticle.OrderId;
                            item.FuturePrice = rightArticle.FuturePrice;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Fix for GetDedicatedServerDetails articles:
        /// When we call GetDedicatedServerDetails on a server that have been UPGRADED we need to fix the prices of the articles that have been balanced
        /// </summary>
        private void AdjustUpgradedProductsPrices(List<ServerDetailsInfoElement> serverElements)
        {
            if (serverElements != null)
            {
                //TODO 09 ciro: AdjustUpgradedProductsPrices - verificare perché nel calcolo del conguaglio per i server mancano gli ADVANCED, STORAGE, VDS...
                string[] serverCategoryCodes = new string[]
                {
                    "PROFESSIONAL",
                    "STANDARD",
                    "BASIC",
                    "OFFERTE",
                    "HOUSING"
                };

                string defaultArticleCategoryCode = "TSSD";

                //Search article of the server Ex:(PRO 2.4, STANDARD 1.7 etc..)
                var serverElement = serverElements.FirstOrDefault(se => serverCategoryCodes.Contains(se.ProductCategoryCode));

                if (serverElement != null)
                {
                    //Search articles relative to upgrade orders
                    //The condition (se.OrderId != serverElement.OrderId) is added because we need to filter the articles that have upgrade==true but have been
                    //added in an renew + upgrad order, in that case the article order id will be the same of the server article so it will be excluded.
                    var upgradeOrderElements = serverElements
                        .Where(se =>
                            //se.IsUpgrade &&
                            !se.IsRenew &&
                            se.OrderId > serverElement.OrderId &&
                            se.Quantity > 0 &&
                            se.Duration > 0 &&
                            se.Price.HasValue &&
                            se.ProductCategoryCode != defaultArticleCategoryCode);

                    if (upgradeOrderElements.Any())
                    {
                        //Search all the items relative to the server element order (last renew, renew+upgrade or first purchase oreder evaded)
                        var serverOrderItems = dal
                            .ArubaTechnorailContext
                            .USP_Items_GetItemsByOrderId(serverElement.OrderId.Value)
                            .ToList();

                        foreach (var upgradeOrderElement in upgradeOrderElements)
                        {
                            //Check if the current product is multy product (ip or backup)
                            if (!string.IsNullOrWhiteSpace(upgradeOrderElement.ProductCode))
                            {
                                var multiProdQty = DedicatedServerHelpers.GetFixedQuantityByProductCode(upgradeOrderElement.ProductCode.ToUpperInvariant());

                                //Ignore price adjustment for multi products
                                //This will not adjust price for an evenutal price change of a multiproduct
                                if (multiProdQty.HasValue)
                                {
                                    continue;
                                }
                            }

                            //Check if i find an element with the same ArticleID in the last server order
                            var previousOrderItem = serverOrderItems.FirstOrDefault(i =>
                                i.IDArticolo == upgradeOrderElement.ArticleId &&
                                i.Durata > 0 &&
                                i.Quantita > 0 &&
                                i.Costo.HasValue);

                            if (previousOrderItem != null)
                            {
                                //Unitary price of the article in the last server order
                                var previousOrderUnitPrice = previousOrderItem.Costo.Value / previousOrderItem.Quantita / previousOrderItem.Durata;
                                //Unitary price of the article in the upgrade order
                                var upgradeOrderUnitPrice = upgradeOrderElement.Price.Value / upgradeOrderElement.Quantity / upgradeOrderElement.Duration;

                                //If the unit price of the article in the upgrad order is different from the unit price of the same article in the
                                //last renew, renew + upgrade or first purchase oreder, it means that upgradeOrderUnitPrice is a balance cost
                                //if (upgradeOrderUnitPrice != previousOrderUnitPrice)
                                //{
                                //We need to correct the price for that article: we need to add the balance cost to the initial unit price.
                                upgradeOrderElement.Price = (previousOrderUnitPrice + upgradeOrderUnitPrice) * upgradeOrderElement.Quantity * upgradeOrderElement.Duration;
                                //}
                            }
                            else
                            {
                                //Check if the upgradeOrderElement have a price lower than his unit price:
                                //We need to do this check because in an upgrade order we can change the connection type:
                                //If the customer made a connection upgrade, the price of the connection article in the upgrade order is:
                                //(new connection price - old connection price) * months to expiration
                                var upgradeOrderUnitPrice = upgradeOrderElement.Price.Value / upgradeOrderElement.Quantity / upgradeOrderElement.Duration;
                                if (upgradeOrderUnitPrice < upgradeOrderElement.UnitPrice)
                                {
                                    //We need to correct the price for that article: we use the upgradeOrderElement UnitPrice as the new price.
                                    upgradeOrderElement.Price = upgradeOrderElement.UnitPrice * upgradeOrderElement.Quantity * upgradeOrderElement.Duration;
                                }
                            }
                        }
                    }
                }
            }
        }

        public List<ServerRenewInfo> GetServerRenewInfo(List<ServerRenewInfo> serverList)
        {
            serverList.ForEach(server =>
            {
                switch (server.ServiceType)
                {
                    case ServiceTypes.DedicatedServer:
                        server.IsRenewAllowed = GetDedicatedServerRenewInfo(server.ServerId);
                        break;

                    case ServiceTypes.ServerGroup:
                        server.IsRenewAllowed = GetGroupRenewInfo(server.ServerId);
                        break;
                    default:
                        server.IsRenewAllowed = true;
                        break;
                }
            });

            return serverList;
        }

        private bool GetGroupRenewInfo(int serverId)
        {
            if (ConfigurationManager.AppSettings["NotAllowedArticleIdsForRenew"] == null)
                return true;

            var notAllowedArticleIds = ConfigurationManager.AppSettings["NotAllowedArticleIdsForRenew"].Split(',').Select(Int32.Parse).ToList();
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var serverList = dal.ArubaTechnorailContext.USP_ServerGroup_GetServerList(serverId, null, null, null, null, totRec)
                .Where(s => s.ServiceType == 1)
                .ToList();
            var result = serverList.FirstOrDefault(item => item.ArticleIDs.Split(',').Select(int.Parse).ToList().Intersect(notAllowedArticleIds).Any()
                || item.RealArticleIDs.Split(',').Select(int.Parse).ToList().Intersect(notAllowedArticleIds).Any());
            return result == null ? true : false;
        }

        private bool GetDedicatedServerRenewInfo(int serverId)
        {
            if (ConfigurationManager.AppSettings["NotAllowedArticleIdsForRenew"] == null)
                return true;

            var notAllowedArticleIds = ConfigurationManager.AppSettings["NotAllowedArticleIdsForRenew"].Split(',').Select(Int32.Parse).ToList();
            var result = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerDetails(serverId).FirstOrDefault(item => notAllowedArticleIds.Contains(item.IDArticolo) || (item.IDArticoloReale.HasValue && notAllowedArticleIds.Contains(item.IDArticoloReale.Value)));
            return result == null ? true : false;
        }

        public Dictionary<string, string> GetOfferDetails(string offerProductCode)
        {
            Dictionary<string, string> offerDetails = null;

            if (!string.IsNullOrWhiteSpace(offerProductCode) && offerProductCode.ToUpperInvariantSmart().StartsWith("OF-") && offerProductCode.ToUpperInvariantSmart().EndsWith("-SRV"))
            {
                offerDetails = new Dictionary<string, string>();

                var baseProductCode = offerProductCode.Substring(0, offerProductCode.Length - 3);
                var cpuProduct = COMM_ReadModelInterface.ProductsCache.Values.FirstOrDefault(product => product.ProductCodeCI == baseProductCode + "CPU");
                var ramProduct = COMM_ReadModelInterface.ProductsCache.Values.FirstOrDefault(product => product.ProductCodeCI == baseProductCode + "RAM");
                var hddProduct = COMM_ReadModelInterface.ProductsCache.Values.FirstOrDefault(product => product.ProductCodeCI == baseProductCode + "HDD");
                var powerProduct = COMM_ReadModelInterface.ProductsCache.Values.FirstOrDefault(product => product.ProductCodeCI == baseProductCode + "POW");
                var raidProduct = COMM_ReadModelInterface.ProductsCache.Values.FirstOrDefault(product => product.ProductCodeCI == baseProductCode + "RAID");

                offerDetails["CPU"] = cpuProduct != null ? cpuProduct.DisplayName : null;
                offerDetails["RAM"] = ramProduct != null ? ramProduct.DisplayName : null;
                offerDetails["HDD"] = hddProduct != null ? hddProduct.DisplayName : null;
                offerDetails["POW"] = powerProduct != null ? powerProduct.DisplayName : null;
                offerDetails["RAID"] = raidProduct != null ? raidProduct.DisplayName : null;
            }

            return offerDetails;
        }

        public Dictionary<string, string> GetUpgradeDetails(List<ProductTechnorailMapping> serverArticles)
        {
            var upgradeCategoryCodes = new List<string> { "CPU", "RAM-UPD", "HDD-UPG" };
            var upgradeDetails = new Dictionary<string, string>();

            foreach (var article in serverArticles)
            {
                var articleCategoryCode = article.Product.ProductCategory.ProductCategoryCodeCI;
                if (upgradeCategoryCodes.Contains(articleCategoryCode))
                {
                    upgradeDetails[articleCategoryCode.Substring(0, 3)] = article.Product.DisplayName;
                }
            }

            return upgradeDetails.Keys.Count > 0
                ? upgradeDetails
                : null;
        }

        public string GetBaseConfigurationCpuName(string productCode, string priceListCode)
        {
            //Get CPU name in the case that base server configuration contains more than one CPU, each one available in other price lists.
            //https://jira.aruba.it/browse/SWALSD-1032

            var result = string.Empty;

            if (!string.IsNullOrWhiteSpace(productCode) && !string.IsNullOrWhiteSpace(priceListCode))
            {
                var cpuProductCategoryName = "CPUNV";
                var commReadModel = new COMM_ReadModelInterface(UserContext);
                var allAvailableCpuProducts = commReadModel.GetCatalogProductInfos(cpuProductCategoryName);

                //Get catalog to find Root product
                var catalog = commReadModel.GetCatalog(null, "Aruba", "DED-SRV", false, null, priceListCode);

                var productBaseConfiguration = catalog.BaseConfigurations.FirstOrDefault(c => c.MainProductCode == productCode);
                if (productBaseConfiguration != null)
                {

                    //Check that in the base configuration is available more than one CPU
                    var cpuCountInProductBaseConfiguration = allAvailableCpuProducts.FindAll(p => productBaseConfiguration.Products.Any(bp => bp.ProductCode == p.ProductCode)).Count;

                    if (cpuCountInProductBaseConfiguration > 1)
                    {
                        //Get CPU product linked with price list
                        BaseCatalogProduct cpuForPriceList = catalog.Products.FirstOrDefault(p => p.CategoryCode == cpuProductCategoryName && productBaseConfiguration.Products.Any(bp => bp.ProductCode == p.ProductCode));

                        if (cpuForPriceList != null)
                        {
                            result = cpuForPriceList.ProductDisplayName;
                        }
                    }
                }
            }

            return result;
        }

        public HousingDetailsInfo GetHousingDetails(int serverID, int? ownerID = null)
        {
            var modelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var serverInfo = dal.ArubaTechnorailContext.USP_Housing_GetServerInfo(serverID).SingleOrDefault();
            if (serverInfo == null || ownerID.HasValue && serverInfo.IDAnagrafica.HasValue && serverInfo.IDAnagrafica.Value != ownerID || (serverInfo.ServerAttivo.HasValue && !serverInfo.ServerAttivo.Value))
            {
                return null;
            }

            var hasUnpaidOrder =
                dal.ArubaTechnorailContext.USP_ExistsUnpaidOrderForServer(serverID, (int)ServiceTypes.Housing, ownerID)
                                          .SingleOrDefault();

            var hasProcessingSddPaymentOrder = dal.ArubaTechnorailContext.USP_ExistsProcessingSddPaymentForServer(serverID, (int)ServiceTypes.Housing, ownerID)
                                               .SingleOrDefault();

            var result = new HousingDetailsInfo
            {
                Attributes = new List<ServerDetailsInfoElement>(),
                LinkID = serverInfo.IDCollegamento,
                Name = serverInfo.NomeServer,
                Label = serverInfo.NomeServer,
                ServiceTypeID = (int)ServiceTypes.Housing,
                IPAddress = serverInfo.IPAddress,
                ActivatedOnUTC = serverInfo.DataAttivazione,
                ExpiringOnUTC = serverInfo.DataScadenza,
                Renewable = serverInfo.Renewable == 1,
                StatusTypeID = serverInfo.Status.Value,
                IsAutomaticallyRenewed = false,
                GroupID = serverInfo.IdOfferta,
                HasUnpaidOrder = hasUnpaidOrder ?? false,
                HasProcessingSddPaymentOrder = hasProcessingSddPaymentOrder ?? false,
                OwnerIDAnagrafica = serverInfo.IDAnagrafica,
                DateFirstOrder = serverInfo.DataPrimoOrdine,
                IdLogin = serverInfo.IdLogin,
                EnableAutoRenew = serverInfo.EnableAutoRinnovo ?? false,
                AutoRenewFrequencyDuration = serverInfo.FrequenzaAutoRinnovo,
                DeviceID = (serverInfo.EnableAutoRinnovo ?? false) == true ? serverInfo.DeviceID : null,
                DeviceType = (serverInfo.EnableAutoRinnovo ?? false) == true ? serverInfo.DeviceType : null,
                NextRenewDate = serverInfo.NextRenewDate,
                LastOrderPrice = serverInfo.LastOrderPrice,
                LastOrderDuration = serverInfo.DurataUltimoOrdine,
                SwitchIp = serverInfo.SwitchIp,
                SwitchPort = serverInfo.SwitchPort,
                DateOffLine = serverInfo.DataOffLine,
                HasUnevadedItems = serverInfo.HasUnEvadedItems ?? false

            };

            var priceListToUse = modelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", result.DateFirstOrder.Value);

            if (priceListToUse != null)
            {
                result.PriceListCode = priceListToUse.PriceListCode;
            }

            var serverItems = dal.ArubaTechnorailContext.USP_Housing_GetServerDetails(serverID).Select(item => new ServerDetailsInfoElement
            {
                ArticleId = item.IDArticolo,
                Price = item.Costo,
                FuturePrice = item.CostoFuturo,
                Quantity = item.Quantita,
                Duration = item.Durata,
                DescriptionArt = item.DescrizioneArt,
                DescriptionFullArt = item.DescrizioneFullArt,
                ServerExpiration = item.DataScadenza,
                UnitPrice = item.CostoUnitario,
                IsUpgrade = item.IsUpgrade == 1,
                IsRenew = item.IsRenew == 1,
                RealArticleId = item.IDArticoloReale,
                ArticleType = item.ArticleType,
                OrderId = item.IdOrdine
            }).ToList();

            if (serverItems.Count == 0)
            {
                return result;
            }

            var mappings = MapServerDetailElements(serverItems).Mappings.Values.ToList();
            result.Attributes = serverItems;

            var bandwidthArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Banda || mapping.ElementType == OrderElementType.DefaultBanda);
            var powerArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Power);
            var serverArticleMapping = mappings.FirstOrDefault(mapping => mapping.ElementType == OrderElementType.Server);

            if (serverArticleMapping != null)
            {
                var serverItem = serverItems.FirstOrDefault(item => item.ArticleId == serverArticleMapping.ArticleID);
                if (serverItem != null)
                {
                    serverItems.Remove(serverItem);
                }
            }

            if (bandwidthArticleMapping != null)
            {
                result.BandwidthCode = bandwidthArticleMapping.Product.ProductCode;
                result.BandwidthDescription = bandwidthArticleMapping.Product.ProductName;

                if (bandwidthArticleMapping.Product?.ProductCategory?.ProductCategoryCode == ProductCodes.CategoryBC && bandwidthArticleMapping.Product.ProductFeatures != null)
                {
                    var bandwidthLimit = bandwidthArticleMapping.Product.ProductFeatures.FirstOrDefault(p => p.ProductFeatureCode == ProductCodes.ProductFeatureBandtwidthLimit);
                    var bandwidthMax = bandwidthArticleMapping.Product.ProductFeatures.FirstOrDefault(p => p.ProductFeatureCode == ProductCodes.ProductFeatureBandtwidthMax);

                    if (bandwidthLimit != null || bandwidthMax != null)
                    {
                        result.BandwidthConsumption = new BandwidthConsumption();

                        if (bandwidthLimit != null)
                        {
                            result.BandwidthConsumption.BandwidthLimit = new BandwidthItem
                            {
                                Value = Convert.ToInt32(bandwidthLimit.Value),
                                UnitCode = bandwidthLimit.UnitAbbreviation
                            };
                        }

                        if (bandwidthMax != null)
                        {
                            result.BandwidthConsumption.BandwidthMax = new BandwidthItem
                            {
                                Value = Convert.ToInt32(bandwidthMax.Value),
                                UnitCode = bandwidthMax.UnitAbbreviation
                            };
                        }
                    }
                }
                else if (bandwidthArticleMapping.Product?.ProductCategory?.ProductCategoryCode == ProductCodes.CategoryBF && bandwidthArticleMapping.Product.ProductFeatures != null)
                {
                    var bandwidthMax = bandwidthArticleMapping.Product.ProductFeatures.FirstOrDefault(p => p.ProductFeatureCode == ProductCodes.ProductFeatureBandtwidthMax);

                    if (bandwidthMax != null)
                    {
                        result.BandwidthFlat = new BandwidthItem
                        {
                            Value = Convert.ToInt32(bandwidthMax.Value),
                            UnitCode = bandwidthMax.UnitAbbreviation
                        };
                    }
                }
            }

            if (powerArticleMapping != null)
            {
                result.PowerCode = powerArticleMapping.Product.ProductCode;
                result.PowerDescription = powerArticleMapping.Product.ProductName;
            }

            AdjustUpgradedProductsPrices(result.Attributes);

            return result;
        }

        public ServerGroupDetailsInfo GetServerGroupDetails(int serverGroupID, int? ownerID = null)
        {
            var groupInfo = dal.ArubaTechnorailContext.USP_ServerGroup_GetGroupInfo(serverGroupID, null, null, null, null, null, null).SingleOrDefault();
            if (groupInfo == null || ownerID.HasValue && groupInfo.IDAnagrafica.HasValue && groupInfo.IDAnagrafica.Value != ownerID || groupInfo.IsActive == 0)
            {
                return null;
            }

            return new ServerGroupDetailsInfo
            {
                LinkID = groupInfo.GroupID.Value,
                Name = groupInfo.NomeServer,
                Label = groupInfo.NomeServer,
                IPAddress = groupInfo.IPAddress,
                ActivatedOnUTC = groupInfo.DataAttivazione,
                ExpiringOnUTC = groupInfo.DataScadenza,
                ServerCount = groupInfo.ServersCount.Value,
                StatusTypeID = groupInfo.Status.Value,
                AutomaticRenew = false,
                IsAutomaticallyRenewed = false,
                Renewable = groupInfo.ServersCount.Value > 0,
                ServiceTypeID = (int)ServiceTypes.ServerGroup,
                HasUnpaidOrder = groupInfo.UnpaidDedicatedServerOrderIDs != null || groupInfo.UnpaidHousingOrderIDs != null,
            };
        }

        public GetOffice365UnprocessedOrdersResult GetOffice365UnprocessedOrders()
        {
            GetOffice365UnprocessedOrdersResult result = new GetOffice365UnprocessedOrdersResult();
            result.Orders = dal.ArubaTechnorailContext.USP_GetOffice365UnprocessedOrders()
                .Select(x => new OrderToProcess() { IdItems = x.Value }
                ).ToList();
            return result;
        }

        public Office365UnprocessedOrder GetOffice365UnprocessedOrder(int idService)
        {
            Office365UnprocessedOrder result = dal.ArubaTechnorailContext.USP_GetOffice365UnprocessedOrder(idService)
                .Select(x => new Office365UnprocessedOrder()
                {
                    OrderID = x.OrderID,
                    Duration = x.Duration,
                    IsRenew = x.IsRenew,
                    Quantity = x.Quantity,
                    ServiceID = x.ServiceID,
                    IsCancelled = x.IsCancelled ?? false,
                    RenewDurationInThisOrder = x.RenewDurationInThisOrder ?? 0
                }).FirstOrDefault();
            return result;
        }

        public SetOffice365ExpiredDateResult SetOffice365ServiceAsExpired(int idService, DateTime expiredDate)
        {
            return new SetOffice365ExpiredDateResult() { Success = true };
        }

        public int? GetIdAnagraficaByFiscalCode(string fiscalCode)
        {
            var resultParameter = new ObjectParameter("RETURN", typeof(string));

            var dbResult = dal.ArubaTechnorailContext.USP_SearchIDAnagrafica_by_CodiceFiscale(fiscalCode, resultParameter);
            if (dbResult != 0 && resultParameter.Value != null && int.Parse(resultParameter.Value.ToString()) != 0)
                return int.Parse(resultParameter.Value.ToString());
            else
            {
                dbResult = dal.ArubaTechnorailContext.USP_SearchIDAnagrafica_by_PartitaIva(fiscalCode, resultParameter);
                if (dbResult != 0 && resultParameter.Value != null && int.Parse(resultParameter.Value.ToString()) != 0)
                    return int.Parse(resultParameter.Value.ToString());
            }

            return null;
        }

        public List<int?> GetOffice365ServiceIdByOrderId(int orderId)
        {
            var orderIdlist = new List<int>() { orderId };

            var dbResult = GetOffice365ServiceIdByOrderId(orderIdlist);

            return dbResult;
        }

        public List<int?> GetOffice365ServiceIdByOrderId(List<int> orderIdlist)
        {
            var dbResult = dal.ArubaTechnorailContext.USP_Office365_GetServiceIdByOrderId(string.Join(",", orderIdlist)).ToList();

            return dbResult;
        }

        public List<int?> GetOffice365UnprovisionedUpgrade()
        {
            var dbResult = dal.ArubaTechnorailContext.USP_GetUnprovisionedUpgradeServices("ArubaDelivery.Office365Services").ToList();

            return dbResult;
        }

        public List<int?> GetOffice365OrderIdsFromDate(DateTime? dFrom, DateTime? dTo)
        {
            var dbResult = dal.ArubaTechnorailContext.USP_Office365_GetOrderIdFromDate(dFrom, dTo).ToList();

            return dbResult;
        }

        public List<GetOffice365OrdersByServiceIDResult> GetOffice365OrdersByServiceID(int serviceId)
        {
            var dbResult = dal.ArubaTechnorailContext.USP_Office365_GetOrdersFromServiceId(serviceId)
                .Select(x => new GetOffice365OrdersByServiceIDResult()
                {
                    IDOrdine = x.IDOrdine,
                    IdMultiOrdine = x.IdMultiOrdine,
                    Importo = x.Importo,
                    Annullato = x.Annullato,
                    DataOrdine = x.DataOrdine,
                    DataEvasione = x.DataEvasione,
                    DataInizioCompetenza = x.DataInizioCompetenza,
                    DataFineCompetenza = x.DataFineCompetenza,
                    DataAttivazione = x.DataAttivazione,
                    DataScadenza = x.DataScadenza,
                    IDPagamento = x.IDPagamento,
                    DataPagamento = x.DataPagamento,
                    PagamentoFatturato = x.PagamentoFatturato,
                    ImportoPagato = x.ImportoPagato,
                    IDTipoPagamenti = x.IDTipoPagamenti,
                    TipoPagamento = x.TipoPagamento,
                }).ToList();

            return dbResult;
        }

        public List<int> GetIdAnagraficaFromCustDetails(string companyName, string firstName, string lastName, string fiscalCode, string emailAddress)
        {
            var dbResultNull = dal.ArubaTechnorailContext.USP_Get_AnagraficaId_FromDetails(companyName, fiscalCode, firstName, lastName, fiscalCode, null, null, null, null, null, null, null, emailAddress).ToList();

            var dbResult = dbResultNull.Select(r => r.Value).ToList();

            return dbResult;
        }

        public List<USP_Get_Anag_And_Email_ByUsername_Result> GetIdAnagraficaAndEmailByUsername(string username)
        {
            var dbList = dal.ArubaTechnorailContext.USP_Get_Anag_And_Email_ByUsername(username);

            //var dbResult = dbList.Select(x => new USP_Get_Anag_And_Email_ByUsername_Result()
            //{
            //    IDAnagrafica = x.IDAnagrafica,
            //    Email = x.Email
            //}).ToList();

            return dbList.ToList();
        }

        public SetOffice365OrderProcessedResult SetOffice365OrderAsProcessed(int idItems, DateTime expireDate)
        {
            dal.ArubaTechnorailContext.USP_SetOffice365ItemsAsProcessed(idItems, expireDate);
            return new SetOffice365OrderProcessedResult() { Success = true };
        }

        public GetOrdersToRenewResult GetOrdersToRenew(DateTime? expirationDateMin, DateTime? expirationDataMax)
        {
            var result = new GetOrdersToRenewResult();

            var dbResults = dal.ArubaTechnorailContext.USP_Office365_GetAutoRenewServices(null).ToList();

            result.ServiceAutoRenewItems.AddRange(dbResults.Select(x => new ServiceAutoRenewItem()
            {
                Duration = x.Durata,
                IDService = x.IDCollegamento ?? 0,
                IDCollegamento = x.IDCollegamento ?? 0,
                IDOrdine = x.IDOrdine,
                Quantity = x.Quantita,
                IDAnagrafica = x.IDAnagrafica.Value.ToInt(),
            }));

            return result;
        }

        public List<GetLogimnNameByIdItem> GetLoginNameByLoginIds(List<int> loginIds)
        {
            var result = new List<GetLogimnNameByIdItem>();

            result.AddRange(dal.ArubaTechnorailContext.USP_Login_GetLoginByLoginIDs(string.Join(",", loginIds)).Select(x =>
                new GetLogimnNameByIdItem()
                {
                    Login = x.Login,
                    LoginId = x.IDLogin,
                    IdAnagrafica = x.IDAnagrafica.Value
                }).ToList());

            return result;
        }

        public Domini GetDomainByDomainName(string domainName)
        {
            var query = @"
                SELECT *
                FROM Domini 
                WHERE NomeDominio = @DomainName OR RegionalName = @DomainName";
            return dal.ArubaTechnorailContext.Database.SqlQuery<Domini>(query, new SqlParameter("@DomainName", domainName)).FirstOrDefault();
        }

        public decimal GetOffice365OrderTotalPrice(int idOrder)
        {
            var totalCost = new ObjectParameter("TotalCost", typeof(decimal));
            dal.ArubaTechnorailContext.USP_CalculateOfficeOrderCost(idOrder, totalCost);

            return (decimal)totalCost.Value;
        }

        public List<USP_GetUnprovisionedOrdersByIDServices_Result> GetUnprovisionedOrdersByIDServices(string nomeTabCollegamento, string idServices)
        {
            return dal.ArubaTechnorailContext.USP_GetUnprovisionedOrdersByIDServices(nomeTabCollegamento, idServices).ToList();
        }

        public List<USP_GetUnprovisionedOrdersByIDArtAndIDServices_Result> GetUnprovisionedOrdersByIDArtAndIDServices(string idServices, int IDArticoloOrdine)
        {
            return dal.ArubaTechnorailContext.USP_GetUnprovisionedOrdersByIDArtAndIDServices(idServices, IDArticoloOrdine).ToList();
        }

        public List<ServizioAddebitoAutomatico> GetServizioAddebitoAutomaticoByIDServices(int idServiceType, string idServices)
        {
            var USPServicesResults = dal.ArubaTechnorailContext.USP_GetServiziAddebitiAutomaticiByIDServices(idServiceType, idServices).ToList();

            var services = new List<ServizioAddebitoAutomatico>();

            foreach (var item in USPServicesResults)
            {
                var service = new ServizioAddebitoAutomatico()
                {
                    Company = item.Company,
                    DeviceID = item.DeviceID,
                    DeviceType = item.DeviceType,
                    ServiceID = item.ServiceID,
                    ProductType = item.ProductType,
                    ServiceType = item.ServiceType,
                    IDServizioAddebitoAutomatico = item.IDServizioAddebitoAutomatico,
                    Blocked = item.Blocked,
                    Enabled = item.Enabled,
                    RenewMessage = "",
                    Ticket = null
                };

                if (item.IDServizioAddebitoAutomaticoTicket.HasValue)
                {
                    service.Ticket = new ServizioAddebitoAutomaticoTicket()
                    {
                        IDServizioAddebitoAutomaticoTicket = item.IDServizioAddebitoAutomaticoTicket.Value,
                        IDServizioAddebitoAutomatico = item.IDServizioAddebitoAutomatico,
                        RenewOrderAndPayQueueStatus = item.RenewOrderAndPayQueueStatus,
                        RenewOrderAndPayQueueMessage = item.RenewOrderAndPayQueueMessage,
                        TicketStatus = item.TicketStatus,
                        LastRenewedDate = item.LastRenewedDate,
                        NextDateToRenewRetry = item.NextDateToRenewRetry,
                        PaidSuccess = item.PaidSuccess.Value,
                        SetAutoPayCBAMessage = item.SetAutoPayCBAMessage,
                        CreationDate = item.CreationDate.Value,
                        EditDate = item.EditDate.Value,
                        AttemptsToAutoRenew = item.AttemptsToAutoRenew.Value,
                        MailToSendPayOK = item.MailToSendPayOK,
                        MailToSendPayKO = item.MailToSendPayKO
                    };
                }

                services.Add(service);
            }

            return services;
        }

        public ServizioAddebitoAutomatico GetServizioAddebitoAutomatico(int idServiceType, int idService)
        {
            var services = dal.ArubaTechnorailContext.USP_GetServiziAddebitiAutomatici(idServiceType, idService)
                    .Select(p => new ServizioAddebitoAutomatico()
                    {
                        Company = p.Company,
                        DeviceID = p.DeviceID,
                        DeviceType = p.DeviceType,
                        ServiceID = p.ServiceID,
                        ProductType = p.ProductType,
                        ServiceType = p.ServiceType,
                        IDServizioAddebitoAutomatico = p.IDServizioAddebitoAutomatico,
                        Blocked = p.Blocked,
                        Enabled = p.Enabled,
                        RenewMessage = ""
                    }).FirstOrDefault();

            if (services != null)
            {
                services.Ticket = GetServizioAddebitoAutomaticoTicket(services.IDServizioAddebitoAutomatico);
            }

            return services;
        }

        private ServizioAddebitoAutomaticoTicket GetServizioAddebitoAutomaticoTicket(int idAutomaticService)
        {
            return
                dal.ArubaTechnorailContext.USP_GetServizioAddebitoAutomaticoTicket(idAutomaticService)
                    .Select(p => new ServizioAddebitoAutomaticoTicket()
                    {
                        IDServizioAddebitoAutomaticoTicket = p.IDServizioAddebitoAutomaticoTicket,
                        IDServizioAddebitoAutomatico = p.IDServizioAddebitoAutomatico,
                        RenewOrderAndPayQueueStatus = p.RenewOrderAndPayQueueStatus,
                        RenewOrderAndPayQueueMessage = p.RenewOrderAndPayQueueMessage,
                        TicketStatus = p.TicketStatus,
                        LastRenewedDate = p.LastRenewedDate,
                        NextDateToRenewRetry = p.NextDateToRenewRetry,
                        PaidSuccess = p.PaidSuccess,
                        SetAutoPayCBAMessage = p.SetAutoPayCBAMessage,
                        CreationDate = p.CreationDate,
                        EditDate = p.EditDate,
                        AttemptsToAutoRenew = p.AttemptsToAutoRenew,
                        MailToSendPayOK = p.MailToSendPayOK,
                        MailToSendPayKO = p.MailToSendPayKO
                    }).FirstOrDefault();
        }

        public void SetOffice365AutoRenewFaild(int serviceId)
        {
            dal.ArubaTechnorailContext.USP_Office365_AutoRenewFailed(serviceId);
        }

        [Obsolete]
        private StatusTypes CalculateServerStatusType(int? paymentID, bool escapeeFlag, bool? activeServer)
        {
            StatusTypes statusType = 0;

            // LOGIC:
            //If idpagamento = null -> 0-Waiting
            //if idpagamento != null != 0 and flagevaso = 0 -> 1-Activating
            //if idpagamento != null != 0 and flagevaso = 1 and ServerAttivo = 1 -> 2-Active
            //if idpagamento != null != 0 and flagevaso = 1 and ServerAttivo = 0 -> 99-Deleted

            if (!paymentID.HasValue)
            {
                statusType = StatusTypes.Waiting;
            }
            else if (paymentID.Value != 0)
            {
                if (!escapeeFlag)
                {
                    statusType = StatusTypes.Activating;
                }
                else
                {
                    if (activeServer.HasValue && activeServer.Value)
                        statusType = StatusTypes.Active;
                    else
                        statusType = StatusTypes.Deleted;
                }
            }

            return statusType;
        }

        private ProductTechnorailMappingResult MapServerDetailElements(List<ServerDetailsInfoElement> serverItems)
        {
            const string IP_PREFIX = "IP_";
            //const string BACKUP_PREFIX = "BK_";

            Dictionary<int, ServerDetailsInfoElement> serverArticles = null;
            var distinctServerArticleIDs = serverItems.Select(item => item.ArticleId).Distinct().ToList();
            if (serverItems.Count > distinctServerArticleIDs.Count)
            {
                serverArticles = new Dictionary<int, ServerDetailsInfoElement>();
                var serverItemsByArticleID = serverItems.GroupBy(item => item.ArticleId);
                foreach (var articleGroup in serverItemsByArticleID)
                {
                    var article = articleGroup.OrderByDescending(a => a.OrderId).First();
                    if (articleGroup.Count() > 1 && article.Price.HasValue)
                    {
                        article.Quantity = articleGroup.Count();
                        article.Price = article.Price * articleGroup.Count();
                    }
                    serverArticles.Add(articleGroup.Key, article);
                }
            }
            else
            {
                serverArticles = serverItems.ToDictionary(item => item.ArticleId);
            }

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var mappings = readModelInterface.MapTechnorailArticlesToCatalogProducts(serverArticles.Keys.ToList());
            foreach (var mapping in mappings.Mappings.Values.ToList())
            {
                var serverArticle = serverArticles[mapping.ArticleID];
                var mappedProduct = mapping.Product;
                serverArticle.ProductCode = mappedProduct.ProductCode;
                serverArticle.ProductId = mappedProduct.ProductID;
                serverArticle.ProductCategoryCode = mappedProduct.ProductCategory.ProductCategoryCode;
                serverArticle.ProductCategoryId = mappedProduct.ProductCategory.ProductCategoryID;
                serverArticle.ParentCategoryCode = mappedProduct.ProductCategory.ParentCategoryID.ToString();
                serverArticle.ProductFeatures = mappedProduct.ProductFeatures.Select(feature => new ProductFeature
                {
                    Name = feature.Name,
                    ProductFeatureCode = feature.ProductFeatureCode,
                    UnitAbbreviation = feature.UnitAbbreviation,
                    UnitName = feature.UnitName,
                    Value = feature.Value
                }).ToList();
            }

            foreach (var serverArticle in serverArticles.Values)
            {
                if (serverArticle.ProductCode != null && serverArticle.ProductCode.StartsWith(IP_PREFIX))
                {
                    //Per gli indirizzi ip abbiamo la necessità di mappare gli articoli technorail ai corretti articoli commsys mediante una convenzione basata sui nomi.
                    //In technorail abbiamo infatti, a scopo di fatturazione, solo 2 articoli legati agli indirizzi ip, uno che riguarda il secondo indirizzo ip e l'altro che riguarda il pacchetto da 5 indirizzi.
                    //Mentre il primo articolo è mappato ad un solo prodotto CommSys, il secondo viene mappato a molti più prodotti, conseguentemente la mappatura, che avviene via tabella CommSys.ProductTechnorailSingleMappings,
                    //funziona solo da FE verso BE, permettendo di recuperare il giusto articolo technorail da usare per l'ordine, ma non permette di recuperare il corretto id-prodotto commsys partendo dall'id-articolo technorail.
                    //Per mappare correttamente da articolo technorail a prodotto commsys occorre un artificio basato su di una regola che metta nel nome del codice prodotto commsys la quantità di item di ordine generati associati
                    //a quel prodotto CommSys. Per gli indirizzi ip si contano gli item di articolo da 5 indirizzi e il totale degli item corrisponderà al suffisso numerico riportato nel ProductCode CommSys.
                    //Da questa mappatura si escluderà l'articolo relativo al "secondo indirizzo ip".
                    var multiProductCode = serverArticle.ProductCode;
                    if (multiProductCode.Split('_').Last() == "1")
                    {
                        var prefixProductCode = multiProductCode.Substring(0, multiProductCode.LastIndexOf('_'));
                        multiProductCode = string.Format("{0}_{1}", prefixProductCode, serverArticle.Quantity);
                    }
                    var multiProduct = COMM_ReadModelInterface.ProductsCache.Values.FirstOrDefault(product => product.ProductCodeCI == multiProductCode);
                    if (multiProduct == null)
                    {
                        throw new InvalidOperationException(string.Format("Cannot find product '{0}' in catalog cache.", multiProductCode));
                    }

                    serverArticle.ProductCode = multiProductCode;
                    serverArticle.ProductId = multiProduct.ProductID;
                    serverArticle.DescriptionArt = multiProduct.DisplayName;
                    serverArticle.DescriptionFullArt = multiProduct.DisplayName;
                    serverArticle.UnitPrice = serverArticle.UnitPrice * serverArticle.Quantity;
                    serverArticle.FuturePrice = serverArticle.FuturePrice * serverArticle.Quantity;
                    serverArticle.Quantity = 1;
                }
            }

            serverItems.Clear();
            serverItems.AddRange(serverArticles.Values.ToList());

            return mappings;
        }

        public bool IsOwnerOfDedicatedServer(int serverId, int ownerId)
        {
            var serverInfo = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerInfo(serverId).SingleOrDefault();
            if (serverInfo == null || (serverInfo.ServerAttivo.HasValue && !serverInfo.ServerAttivo.Value))
                return false;
            else if (serverInfo.IDAnagrafica == ownerId)
                return true;
            else
                return false;
        }

        public bool IsOwnerOfHousing(int serverId, int ownerId)
        {
            var serverInfo = dal.ArubaTechnorailContext.USP_Housing_GetServerInfo(serverId).SingleOrDefault();
            if (serverInfo == null || (serverInfo.ServerAttivo.HasValue && !serverInfo.ServerAttivo.Value))
                return false;
            else if (serverInfo.IDAnagrafica == ownerId)
                return true;
            else
                return false;
        }

        public bool IsDedicatedServerOnline(int serverId)
        {
            if (dal.ArubaTechnorailContext.USP_IsDedicatedServerOnline(serverId) == 0)
                return false;
            else
                return true;
        }

        public bool IsHousingServerOnline(int serverId)
        {
            if (dal.ArubaTechnorailContext.USP_IsHousingServerOnline(serverId) == 0)
                return false;
            else
                return true;
        }

        public List<int> GetDedicatedServerArticles(int serverId)
        {
            return dal.ArubaTechnorailContext.USP_DedicatetServerGetBudleArticleIDs(serverId).Where(a => a.HasValue).Select(a => a.Value).ToList();
        }

        public List<int> GetHousingServerArticles(int serverId)
        {
            return dal.ArubaTechnorailContext.USP_HousingServerGetBudleArticleIDs(serverId).Where(a => a.HasValue).Select(a => a.Value).ToList();
        }

        public void AddRestartRequest(int serverId, int serverType, string clientIP, string arubaLogin)
        {
            if (dalpi == null)
            {
                dalpi = new ArubaProcedure_InterneDAL();
            }
            dalpi.ArubaProcedure_InterneContext.USP_SD_AddRestartRequest(serverId, serverType, clientIP, arubaLogin);
        }

        public bool IsServerRestarting(int serverId, int serverType)
        {
            if (dalpi == null)
            {
                dalpi = new ArubaProcedure_InterneDAL();
            }

            var restart = dalpi.ArubaProcedure_InterneContext.USP_SD_GetRestartOperationsCount(serverId, serverType).Single();
            if (restart.HasValue && restart.Value > 0)
                return true;
            else
                return false;
        }

        public OrderInfoForCancellation GetOrderDetailsForCancellation(int orderId)
        {
            var order = dal.ArubaTechnorailContext.USP_Order_GetOrderDetailsForCancellation(orderId).FirstOrDefault();
            if (order != null)
            {
                return new OrderInfoForCancellation()
                {
                    RegisterId = (int)order.IDAnagrafica,
                    PaymentId = order.IDPagamento,
                    ActivationDate = order.DataAttivazione,
                    Cancelled = order.Annullato.Value
                };
            }
            else
                return null;
        }

        public int? CancelOrder(int orderId, int? idOrdiniServiziAggiuntivi = null, bool mantainMultiOrder = false)
        {
            ObjectParameter description = new ObjectParameter("DescErrore", typeof(string));
            ObjectParameter errorcode = new ObjectParameter("Return", typeof(int?));
            dal.ArubaTechnorailContext.USP_AnnullaRipristinaOrdine(orderId, 0, UserContext.UserName, description, errorcode, idOrdiniServiziAggiuntivi, mantainMultiOrder);
            return (int?)errorcode.Value;
        }

        public int? CancelOrderOperator(int orderId)
        {
            string username = UserContext.UserName;
            int separatorIndex = username.IndexOf('@');
            if (separatorIndex > -1)
            {
                username = UserContext.CompanyCode.ToUpperInvariantSmart() + @"\" + username.Substring(0, separatorIndex);
            }

            ObjectParameter description = new ObjectParameter("DescErrore", typeof(string));
            ObjectParameter errorcode = new ObjectParameter("Return", typeof(int?));
            dal.ArubaTechnorailContext.USP_AnnullaRipristinaOrdine(orderId, 0, username, description, errorcode, null, null);
            return (int?)errorcode.Value;
        }

        public ExpiringServicesInfoResult GetExpiringServices(string login, int? daysBeforeExpire, string licenseIds, string serviceTypes, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            dal.ArubaTechnorailContext.Database.CommandTimeout = 60;
            var serviceList = dal.ArubaTechnorailContext.USP_GetExpiringServices(login, daysBeforeExpire, licenseIds, serviceTypes, sortBy, sortMode, currentPage, pageSize, totRec).ToList();

            var serverArticleIDs = serviceList
                .Where(server => (ServiceTypes)server.ServiceType == ServiceTypes.DedicatedServer)
                .Select(server => new { ServerID = server.ServiceID, ArticleIDs = server.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)) })
                .ToLookup(serverArticleID => serverArticleID.ServerID, serverArticleID => serverArticleID.ArticleIDs)
                .ToDictionary(serverArticleID => serverArticleID.Key, serverArticleID => serverArticleID.SelectMany(articleID => articleID));

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);

            var mappings = new Dictionary<int, List<ProductTechnorailMapping>>();
            foreach (var serverArticleID in serverArticleIDs)
            {
                mappings[serverArticleID.Key] = readModelInterface.MapTechnorailArticlesToCatalogProducts(serverArticleID.Value.ToList()).Mappings.Values.ToList();
            }

            var result = new List<ExpiringServicesInfo>();
            var locTechnorailDal = new ArubaTechnorailDAL();
            foreach (var service in serviceList)
            {
                var description = service.Description;
                if ((ServiceTypes)service.ServiceType == ServiceTypes.DedicatedServer)
                {
                    var serverMappings = mappings[service.ServiceID];
                    var classArticle = serverMappings.FirstOrDefault(article => article.ElementType == OrderElementType.Class);
                    description = classArticle != null ? classArticle.Product.ProductName : service.Description;
                }
                bool canRenew = true;
                if ((ServiceTypes)service.ServiceType == ServiceTypes.Sms)
                {

                    ObjectResult<int?> idAnagrafica = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDAnagraficaByLogin(login);
                    int idAnagraficaUtente = idAnagrafica.FirstOrDefault().Value;
                    var anagraficaUtente = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(idAnagraficaUtente);
                    USP_Anagrafica_GetAnagraficaByIDAnagrafica_Result anagraficaUtenteResult = anagraficaUtente.FirstOrDefault();
                    if (anagraficaUtenteResult != null)
                    {
                        if (anagraficaUtenteResult.IDTipoUtenteAnagrafica == 1)
                            canRenew = false;
                    }
                }
                result.Add(
                new ExpiringServicesInfo
                {
                    ServerName = service.Description,
                    Description = description,
                    ExpireDateOnUTC = service.ExpireDateOnUTC,
                    MainCategoryCode = service.MainCategoryCode,
                    ServiceID = service.ServiceID,
                    ServiceType = (ServiceTypes)service.ServiceType,
                    SubCategoryCode = service.SubCategoryCode,
                    IsAutoRenewActive = Convert.ToBoolean(service.IsAutoRenewActive),
                    CanBeRenewed = canRenew
                });
            }

            return new ExpiringServicesInfoResult
            {
                CurrentPage = currentPage,
                ExpiringServicesInfoList = result,
                TotRec = (int)totRec.Value,
            };
        }

        public int? GetServiceIdByName(string serviceName)
        {
            return dal.ArubaTechnorailContext.USP_GetIdSTD_NomeServizio(serviceName).FirstOrDefault();
        }

        #region GetOrders

        private OrderInfoResult GetOrders(OrderInfoResultInternal orderInfo, int? ownerID = null)
        {
            var result = new OrderInfoResult
            {
                CurrentPage = orderInfo.CurrentPage,
                TotRec = orderInfo.TotRec,
                OrderInfoList = new List<OrderInfo>()
            };

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            COMM_ReadModelInterface.InitializeProductTechnorailMappings(UserContext);
            foreach (var order in orderInfo.OrderInfoList)
            {
                if (ownerID.HasValue && order.IDAnagrafica != ownerID)
                {
                    return result; // this server doesn't belong to specified user - done this way to avoid another call to DB
                }

                OrderStatus status;
                if (!Enum.TryParse(order.Status.ToString(), out status))
                {
                    throw new InvalidOperationException(string.Format("Invalid OrderStatus provided: {0}, for OrderID {1}.", order.Status,
                        order.IDOrdine));
                }

                ProductTechnorailMapping hardwareElement = null;
                if (order.ServiceType == (int)ServiceTypes.DedicatedServer)
                {
                    hardwareElement = readModelInterface.MapTechnorailArticlesToCatalogProducts(
                        order.ArticleIDs.Split(',').Select(articleID => Int32.Parse(articleID)).ToList()).Mappings.Values
                        .FirstOrDefault(item => item.ElementType == OrderElementType.Class);
                }

                result.OrderInfoList.Add(new OrderInfo
                {
                    CustomerCode = "ARUBA",
                    InsertedOnUtc = order.DataOrdine,
                    OrderCode = order.IDOrdine.ToString(),
                    Status = status,
                    TotalPriceBeforeVat = order.TotalCosto.Value,
                    TotalPriceWithVat = order.TotalCosto.Value + order.TotalCosto.Value * Int32.Parse(ConfigurationManager.AppSettings["order.vatrate"] ?? "22") / 100,
                    CurrencyCode = "EUR",
                    Description = GetOrderDescription(order, hardwareElement),
                    OrderPaymentStatusID = order.IDPagamento.HasValue ? (int)DTOEnums.OrderPaymentStatus.Paid : (int)DTOEnums.OrderPaymentStatus.NotPaid,
                    OrderDescription = order.OrderDescription
                });
            }

            return result;
        }

        private static string GetOrderDescription(OrderInfoInternal order, ProductTechnorailMapping hardwareElement)
        {
            var description = "";
            if (order.ServiceType != null)
            {
                var orderServiceType = (ServiceTypes)order.ServiceType;
                switch (orderServiceType)
                {
                    case ServiceTypes.DedicatedServer:
                        if (hardwareElement != null)
                            description = hardwareElement.Product.ProductName;
                        break;

                    case ServiceTypes.Housing:
                        description = string.Format("Housing {0}", order.ServerID);
                        break;

                    case ServiceTypes.ServerGroup:
                        description = string.Format("Server group {0}", order.ServerGroupID);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return description;
        }

        private OrderInfoResultInternal GetServerOrders(int? serverID, int? customerCode, int? serviceType, int? statusID, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var orders = dal.ArubaTechnorailContext.USP_Server_GetOrders(serverID, customerCode, serviceType, statusID, sortBy, sortMode, currentPage, pageSize, totRec).ToList();

            return new OrderInfoResultInternal
            {
                CurrentPage = currentPage,
                TotRec = (int)totRec.Value,
                OrderInfoList = orders.Select(order => new OrderInfoInternal
                {
                    ArticleIDs = order.ArticleIDs,
                    DataOrdine = order.DataOrdine,
                    IDAnagrafica = order.IDAnagrafica,
                    //ServerID = order.IDServer,
                    IDOrdine = order.IDOrdine,
                    IDPagamento = order.IDPagamento,
                    ServiceType = order.ServiceType,
                    Status = order.Status,
                    TotalCosto = order.TotalCosto,
                    OrderDescription = order.OrderDescription
                }).ToList()
            };
        }

        private OrderInfoResultInternal GetServerGroupOrders(int serverGroupID, int? customerCode, int? serviceType, int? statusID, string sortBy, string sortMode, int? currentPage, int? pageSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var orders = dal.ArubaTechnorailContext.USP_ServerGroup_GetOrders(serverGroupID, serviceType, customerCode, statusID, sortBy, sortMode, currentPage, pageSize, totRec).ToList();

            return new OrderInfoResultInternal
            {
                CurrentPage = currentPage,
                TotRec = (int)totRec.Value,
                OrderInfoList = orders.Select(order => new OrderInfoInternal
                {
                    ArticleIDs = null,
                    DataOrdine = order.DataOrdine,
                    IDAnagrafica = order.IDAnagrafica,
                    ServerID = order.IDServer,
                    IDOrdine = order.IDOrdine,
                    IDPagamento = order.IDPagamento,
                    ServiceType = order.ServiceType,
                    Status = order.Status,
                    TotalCosto = order.TotalCosto,
                    ServerGroupID = order.IDServerGroup
                }).ToList()
            };
        }

        #endregion GetOrders

        public List<DedicatedServerByNameInfo> GetDedicatedServerByName(string serverName)
        {
            return dal.ArubaTechnorailContext.USP_GetServerDedicatiByName(serverName)
                .Select(s => new DedicatedServerByNameInfo()
                {
                    DedicatedServerId = s.IDServerDedicato,
                    DedicatedServerName = s.NomeServer
                })
                .ToList();
        }

        public List<SmsProfile> GetProfileList(string hostTrendoo, string trendooAdminUser, string trendooAdminPassword, string profileName, string login, int? orderId = null)
        {
            var profilesData = dal.ArubaTechnorailContext.USP_SmsCart_GetExistingProfiles(profileName, login, orderId).ToList();

            var profiles = profilesData
                .Select(profile => new SmsProfile
                {
                    IDSmsProfile = profile.IDSmsMobyt,
                    Username = profile.UsernameMobyt,
                    IsActive = profile.IsActive.Value,
                    IsPaid = profile.IsPaid.Value,
                    IsRetailer = profile.IsRetailer,
                    IsProfileUseTrendoo = profile.IsProfileUseTrendoo,
                    RemainingCredits = new List<SmsProfileRemainingCredit>(),
                    IsAutoRenewEnabled = profile.IsAutoRenewEnabled ?? false
                })
                .ToList();

            var tasks = new List<Task>();

            foreach (var profile in profiles)
            {
                var profileData = profilesData.Where(x => x.IDSmsMobyt == profile.IDSmsProfile).FirstOrDefault();
                if (profileData.IsActive.Value)
                {
                    var task = Task.Factory.StartNew(() =>
                    {
                        try
                        {
                            var internalProfile = profile;
                            var internalProfileData = profileData;

                            internalProfile.RemainingCredits = GetRemainingSms(hostTrendoo, trendooAdminUser, trendooAdminPassword, new Subaccount()
                            {
                                IdSubaccount = internalProfileData.IDSubAccount.Value
                            }, internalProfileData.IsProfileUseTrendoo)
                                    .Select(credit => new SmsProfileRemainingCredit
                                    {
                                        CreditType = credit.Key,
                                        RemainingCredit = credit.Value
                                    }).ToList();
                        }
                        catch { }
                    }
                    );
                    tasks.Add(task);
                }
            }

            Task.WaitAll(tasks.ToArray());

            return profiles;
        }

        //public List<SmsProfile> GetProfileList(string hostTrendoo, string profileName, string login, int? orderId = null)
        //{
        //    var profilesData = dal.ArubaTechnorailContext.USP_SmsCart_GetExistingProfiles(profileName, login, orderId).ToList();

        //    var profiles = profilesData
        //        .Select(profile => new SmsProfile
        //        {
        //            IDSmsProfile = profile.IDSmsMobyt,
        //            Username = profile.UsernameMobyt,
        //            IsActive = profile.IsActive.Value,
        //            IsPaid = profile.IsPaid.Value,
        //            IsRetailer = profile.IsRetailer,
        //            IsProfileUseTrendoo = profile.IsProfileUseTrendoo,
        //            RemainingCredits = new List<SmsProfileRemainingCredit>(),
        //            IsAutoRenewEnabled = profile.IsAutoRenewEnabled ?? false
        //        })
        //        .ToList();

        //    var tasks = new List<Task>();

        //    foreach (var profile in profiles)
        //    {
        //        var profileData = profilesData.Where(x => x.IDSmsMobyt == profile.IDSmsProfile).FirstOrDefault();
        //        if (profileData.IsActive.Value)
        //        {
        //            var task = Task.Factory.StartNew(() =>
        //                {
        //                    try
        //                    {
        //                        var internalProfile = profile;
        //                        var internalProfileData = profileData;

        //                        string password;
        //                        if (internalProfileData.IsPwdCerbero)
        //                        {
        //                            internalProfileData.PasswordMobyt = GetServicePasswordCerbero(internalProfileData.IDSmsMobyt);
        //                            password = internalProfileData.PasswordMobyt;
        //                        }
        //                        else if (internalProfileData.IsProfileUseTrendoo && internalProfileData.IsPasswordEncrypted)
        //                        {
        //                            SecureString securePassword = new SecureString { IsCrypted = true };
        //                            securePassword.SecureData = internalProfileData.PasswordMobyt;
        //                            password = securePassword.GetClearTextValue();
        //                        }
        //                        else
        //                        {
        //                            password = internalProfileData.PasswordMobyt;
        //                        }

        //                        internalProfile.RemainingCredits = GetRemainingSms(hostTrendoo, internalProfileData.UsernameMobyt, password, internalProfileData.IsProfileUseTrendoo)
        //                            .Select(credit => new SmsProfileRemainingCredit
        //                            {
        //                                CreditType = credit.Key,
        //                                RemainingCredit = credit.Value
        //                            }).ToList();
        //                    }
        //                    catch { }
        //                }
        //            );
        //            tasks.Add(task);
        //        }
        //    }

        //    Task.WaitAll(tasks.ToArray());

        //    return profiles;
        //}

        public SmsProfileBasicInfo GetSmsProfileBasicInfo(int profileId)
        {
            return dal.ArubaTechnorailContext.USP_SmsCart_GetProfileBasicInfo(profileId).Select(profile => new SmsProfileBasicInfo
            {
                SmsProfileName = profile.UsernameMobyt,
                OwnerLogin = profile.Login
            }).SingleOrDefault();
        }

        private Dictionary<SmsCreditType, int?> GetRemainingSms(string hostTrendoo, string trendooAdminUser, string trendooAdminPassword, Subaccount subaccount, bool isProfileUseTrendoo)
        {
            var result = new Dictionary<SmsCreditType, int?>();
            List<Credit> credits = new List<Credit>();

            if (isProfileUseTrendoo)
            {
                try
                {
                    SmsRestConnection smsRestConnection = new SmsRestConnection(hostTrendoo, trendooAdminUser, trendooAdminPassword);
                    List<RS.Credit> crdts = smsRestConnection.GetSubaccountCredits(subaccount);
                    credits = crdts.Select(c => new Credit(new Aruba.Common.Extensions.SmsHelpers.CreditType(c.CreditType.Code, c.CreditType.Description),
                        new Aruba.Common.Extensions.SmsHelpers.Nation(c.Nation.Iso3166, c.Nation.Prefix),
                        c.Count)).ToList();
                }
                catch
                {
                    credits = null;
                }

                if (credits != null)
                {
                    result[SmsCreditType.Standard] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.STANDARD.Code).Sum(credit => credit.Count);
                    result[SmsCreditType.Premium] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.ALTA.Code).Sum(credit => credit.Count);
                    result[SmsCreditType.Low] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.LOW.Code).Sum(credit => credit.Count);
                    result[SmsCreditType.Medium] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.MEDIUM.Code).Sum(credit => credit.Count);
                    result[SmsCreditType.High] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.HIGH.Code).Max(credit => credit.Count);
                    //result[SmsCreditType.High] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.HIGH.Code).Sum(credit => credit.Count);
                    result[SmsCreditType.Foreign] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.OTHER.Code).Sum(credit => credit.Count);
                    result[SmsCreditType.Special] = credits.Where(credit => credit.CreditType.Code == Aruba.Common.Extensions.SmsHelpers.CreditType.HIGH.Code).Sum(credit => credit.Count) - result[SmsCreditType.High].Value;

                }
                else
                {
                    result[SmsCreditType.Standard] = null;
                    result[SmsCreditType.Premium] = null;
                    result[SmsCreditType.Low] = null;
                    result[SmsCreditType.Medium] = null;
                    result[SmsCreditType.High] = null;
                    result[SmsCreditType.Foreign] = null;
                    result[SmsCreditType.Special] = null;
                }
            }
            else
            {
                result[SmsCreditType.Standard] = GetRemainingMobytSms(subaccount.Login, subaccount.Password, SmsCreditType.Standard);
                result[SmsCreditType.Premium] = GetRemainingMobytSms(subaccount.Login, subaccount.Password, SmsCreditType.Premium);
            }

            return result;
        }

        //private Dictionary<SmsCreditType, int?> GetRemainingSms(string hostTrendoo, string username, string password, bool isProfileUseTrendoo)
        //{
        //    var result = new Dictionary<SmsCreditType, int?>();
        //    List<Credit> credits = new List<Credit>();

        //    if (isProfileUseTrendoo)
        //    {
        //        try
        //        {
        //            credits = SecureSmsHttpWrapper.GetCredits(hostTrendoo, username, password);
        //        }
        //        catch
        //        {
        //            credits = null;
        //        }

        //        if (credits != null)
        //        {
        //            result[SmsCreditType.Standard] = credits.Where(credit => credit.CreditType == Aruba.Common.Extensions.SmsHelpers.CreditType.STANDARD).Sum(credit => credit.Count);
        //            result[SmsCreditType.Premium] = credits.Where(credit => credit.CreditType == Aruba.Common.Extensions.SmsHelpers.CreditType.ALTA).Sum(credit => credit.Count);
        //            result[SmsCreditType.Low] = credits.Where(credit => credit.CreditType == Aruba.Common.Extensions.SmsHelpers.CreditType.LOW).Sum(credit => credit.Count);
        //            result[SmsCreditType.Medium] = credits.Where(credit => credit.CreditType == Aruba.Common.Extensions.SmsHelpers.CreditType.MEDIUM).Sum(credit => credit.Count);
        //            result[SmsCreditType.High] = credits.Where(credit => credit.CreditType == Aruba.Common.Extensions.SmsHelpers.CreditType.HIGH).Sum(credit => credit.Count);
        //            result[SmsCreditType.Foreign] = credits.Where(credit => credit.CreditType == Aruba.Common.Extensions.SmsHelpers.CreditType.OTHER).Sum(credit => credit.Count);
        //        }
        //        else
        //        {
        //            result[SmsCreditType.Standard] = null;
        //            result[SmsCreditType.Premium] = null;
        //            result[SmsCreditType.Low] = null;
        //            result[SmsCreditType.Medium] = null;
        //            result[SmsCreditType.High] = null;
        //            result[SmsCreditType.Foreign] = null;
        //        }
        //    }
        //    else
        //    {
        //        result[SmsCreditType.Standard] = GetRemainingMobytSms(username, password, SmsCreditType.Standard);
        //        result[SmsCreditType.Premium] = GetRemainingMobytSms(username, password, SmsCreditType.Premium);
        //    }

        //    return result;
        //}

        private int? GetRemainingMobytSms(string username, string password, SmsCreditType smsType)
        {
            int? result = null;

            try
            {
                string configKey = string.Format("Sms.GetProfile.Mobyt.{0}", smsType == SmsCreditType.Standard ? "StandardCreditUrl" : "PremiumCreditUrl");
                string url = string.Format(ConfigurationManager.AppSettings[configKey], username, password);
                WebRequest request = WebRequest.Create(url);

                using (var response = request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseText = reader.ReadToEnd();

                    var responseData = responseText.Split(' ');
                    if (responseData.Length > 1)
                    {
                        if (responseData[0] == "OK")
                        {
                            result = Convert.ToInt32(responseData[1]);
                        }
                    }
                }
            }
            catch
            {
                result = null;
            }

            return result;
        }

        public string GerUserLoginBySmsProviderCredentials(string username, string trendooPasswordSHA1)
        {
            string result = null;

            var userData = dal.ArubaTechnorailContext.USP_SmsCart_GerUserDataByTrendooProfileName(username).SingleOrDefault();
            if (userData != null)
            {
                SHA1 shaCryptoProvider = new SHA1CryptoServiceProvider();

                userData.PasswordMobyt = userData.IsPwdCerbero ? GetServicePasswordCerbero(userData.IDSmsMobyt) : userData.PasswordMobyt;
                string password = userData.IsPwdCerbero ? userData.PasswordMobyt : GetDecryptedPasswordMobyt(userData.PasswordMobyt, userData.IsPasswordEncrypted);
                string passwordSHA1 = BitConverter.ToString(shaCryptoProvider.ComputeHash(Encoding.UTF8.GetBytes(password))).Replace("-", "");
                if (!string.IsNullOrWhiteSpace(trendooPasswordSHA1) && passwordSHA1 == trendooPasswordSHA1.ToUpperInvariant())
                {
                    result = userData.Login;
                }
            }

            return result;
        }

        public SecureString GetSecurePassword(string profileName)
        {
            var passwordData = dal.ArubaTechnorailContext.USP_SMS_GetPasswordMobytByUsernameMobyt(profileName).SingleOrDefault();
            if ((passwordData.IsPwdCerbero) || (passwordData.IsTokenCerbero))
            {
                passwordData.PasswordMobyt = GetServicePasswordCerbero(passwordData.IDSmsMobyt);
                passwordData.IsPasswordEncrypted = false;
            }
            return GetEncryptedPasswordMobyt(passwordData.PasswordMobyt, passwordData.IsPasswordEncrypted);
        }

        public string GetLoginByUsernameMobyt(string usernameSMS)
        {
            return dal.ArubaTechnorailContext.USP_SMS_GetLoginByUsernameMobyt(usernameSMS).SingleOrDefault();
        }

        public List<SmsTrendooProfile> GetTrendooProfilesForTrendooSync()
        {
            return dal.ArubaTechnorailContext.USP_SmsCart_GetTrendooProfilesForTrendooSync().Select(profile => new SmsTrendooProfile
            {
                IDSmsMobyt = profile.IDSmsMobyt,
                LastUseDate = profile.LastUseDate,
                Password = GetEncryptedPasswordMobyt(profile.Password, profile.IsPasswordEncrypted),
                ProfileName = profile.ProfileName,
                CreditoResiduo = profile.CreditoResiduo,
                FlagRivenditore = profile.FlagRivenditore,
                IDSubAccount = profile.IDSubAccount,
                MailDiRegistrazione = profile.MailDiRegistrazione,
                IsPwdCerbero = profile.IsPwdCerbero,
                IsTokenCerbero = profile.IsTokenCerbero,
                IDAnagrafica = profile.IDAnagrafica
            }).ToList();

        }

        public List<SmsTrendooProfile> GetTrendooProfilesWithoutIDSubAccount()
        {
            return dal.ArubaTechnorailContext.USP_SmsMobyt_ActiveWithoutIDSubAccount().Select(smsAccount => new SmsTrendooProfile
            {
                IDSmsMobyt = smsAccount.IDSmsMobyt,
                IDSubAccount = smsAccount.IDSubAccount,
                ProfileName = smsAccount.UsernameMobyt
            }).ToList();
        }

        public Business.DTO.TransationResult UpdateSmsMobytIDSubAccount(string keyValueDictionary)
        {
            ObjectParameter description = new ObjectParameter("DescErrore", typeof(string));
            ObjectParameter returnValue = new ObjectParameter("Return", typeof(int?));

            dal.ArubaTechnorailContext.USP_UpdateSmsMobyt_SubaccountId(keyValueDictionary, description, returnValue);
            return new Business.DTO.TransationResult { ReturnValue = (int)returnValue.Value, DescErrore = description.Value.ToString() };

        }

        public RS.Subaccount GetSubaccountData(int idSmsMobyt)
        {
            RS.Subaccount subAccount = null;

            var result = dal.ArubaTechnorailContext.USP_SmsMobyt_GetSubaccountData(idSmsMobyt).FirstOrDefault();
            if (result != null && result.IDSubAccount.HasValue)
            {
                subAccount = new RS.Subaccount
                {
                    Address = result.Indirizzo,
                    Mobile = string.IsNullOrEmpty(result.Cell) ? result.Tel : result.Cell,
                    City = result.Comune,
                    Fiscal_code = result.CodiceFiscale,
                    Company_name = string.IsNullOrWhiteSpace(result.CognomeRs) ? "--" : result.CognomeRs,
                    Credit_mode = RS.Subaccount.USE_BOTH_CREDITS,
                    Email = result.Email,
                    Login = result.UsernameMobyt,
                    IdSubaccount = result.IDSubAccount.Value,
                    Name = String.IsNullOrWhiteSpace(result.Nome) ? "--" : result.Nome,
                    Password = result.IsPwdCerbero ? GetServicePasswordCerbero(result.IDSmsMobyt) : result.PasswordMobyt,
                    IsPasswordEncrypted = result.IsPwdCerbero ? false : result.IsPasswordEncrypted,
                    Vat_number = result.PartitaIva,
                    Province = result.Pr,
                    Surname = result.CognomeRs,
                    Zip = result.Cap,
                    Fax = result.Fax
                };
            }

            return subAccount;
        }

        public List<GetTrendooProfilesForExpirationAlertResult> GetTrendooProfilesForExpirationAlert(int? months, int? days)
        {
            return dal.ArubaTechnorailContext.USP_SmsCart_GetTrendooProfilesForExpirationAlert(months, days).Select(profile => new GetTrendooProfilesForExpirationAlertResult
            {
                Email = profile.Email,
                FlagAlertSendingDeadline = profile.FlagAlertSendingDeadline,
                IDSmsMobyt = profile.IDSmsMobyt,
                LastUseDate = profile.LastUseDate,
                Password = GetEncryptedPasswordMobyt(profile.Password, profile.IsPasswordEncrypted),
                ProfileName = profile.ProfileName,
                IDOrdine = profile.IDOrdine
            }).ToList();
        }

        public List<SmsTrendooProfile> GetTrendooProfilesForActivationReminder(int maxDaysFromPayment, int daysFromLastMail)
        {
            return dal.ArubaTechnorailContext.USP_SmsCart_GetTrendooProfilesForActivationReminder(maxDaysFromPayment, daysFromLastMail).Select(profile => new SmsTrendooProfile
            {
                IDSmsMobyt = profile.IDSmsMobyt,
                ProfileName = profile.ProfileName,
                Email = profile.Email,
                IDOrdine = profile.IDOrdine,
                DataOrdine = profile.DataOrdine,
                DataPagamento = profile.DataPagamento,
                DataUltimoReminderActivationCode = profile.DataUltimoReminderActivationCode
            }).ToList();
        }

        public SmsActivationTrendooProfileData GetTrendooProfileActivationData(string profileName, string activationCode)
        {
            SmsActivationTrendooProfileData result = null;

            var profileActivationData = dal.ArubaTechnorailContext.USP_SmsCart_GetTrendooProfileActivationData(profileName, activationCode).FirstOrDefault();
            if (profileActivationData != null)
            {
                result = new SmsActivationTrendooProfileData
                {
                    ItemId = profileActivationData.IDItems,
                    OrderId = profileActivationData.IDOrdine,
                    IsActivationCodeCorrect = profileActivationData.IsActivationCodeCorrect.Value // it has got always value
                };
            }

            return result;
        }

        public List<SmsTrendooProfile> GetTrendooProfilesToSendActivationCode(int maxTentativiInvioSms)
        {
            var profilesData = dal.ArubaTechnorailContext.USP_SMS_GetSmsMobyt(true, true, false, maxTentativiInvioSms).ToList();

            var profiles = profilesData
                .Select(profile => new SmsTrendooProfile
                {
                    IDSmsMobyt = profile.IDSmsMobyt,
                    ProfileName = profile.UsernameMobyt,
                    Password = GetEncryptedPasswordMobyt(profile.IsPwdCerbero ? GetServicePasswordCerbero(profile.IDSmsMobyt) : profile.PasswordMobyt, profile.IsPwdCerbero ? false : profile.IsPasswordEncrypted),
                    IDLogin = profile.IDLogin.Value,
                    ActivationCode = profile.ActivationCode,
                    IDAnagrafica = profile.IDAnagInt
                }).ToList();

            return profiles;
        }

        public int UpdateSmsMobySmsMobytIsPwdCerbero(int keyValueDictionary)
        {
            return dal.ArubaTechnorailContext.USP_SMS_UpdateSmsMobyt_IsPwdCerbero(keyValueDictionary);
        }
        public List<SmsPassword> GetSmsMobyt_IsNotPwdCerbero()
        {
            return dal.ArubaTechnorailContext.USP_SMS_GetSmsMobyt_IsNotPwdCerbero()
                .Select(item => new SmsPassword
                {
                    SmsMobytId = item.IDSmsMobyt,
                    Password = item.PasswordMobyt,
                    IsPasswordEncrypted = item.IsPasswordEncrypted
                }).ToList();
        }

        public void UpdateSmsActivationCodes(int iDSmsMobyt, string newActivationCodes)
        {
            // ex if iDSmsMobyt not exists
            dal.ArubaTechnorailContext.USP_SmsCart_SetActivationCode(iDSmsMobyt, newActivationCodes);
        }

        public void UpdateFlagsActivationCodes(int iDSmsMobyt, bool sendingSuccess)
        {
            // ex if iDSmsMobyt not exists
            dal.ArubaTechnorailContext.USP_SmsCart_SetActivationCodeSentBySms(iDSmsMobyt, sendingSuccess);
        }

        public List<SmsPassword> GetTrendooUnencryptedPasswords()
        {
            return dal.ArubaTechnorailContext.USP_SmsMobyt_GetTrendooUnencryptedPasswords()
                .Select(item => new SmsPassword
                {
                    SmsMobytId = item.IDSmsMobyt,
                    Password = item.IsPwdCerbero ? GetServicePasswordCerbero(item.IDSmsMobyt) : item.PasswordMobyt
                }).ToList();
        }

        public OrderInfoFromIdPagamentoResult GetOrderInfoFromIdPagamento(int paymentID)
        {
            //if count<>1 ex
            //USP_GetOrderInfoFromIdPagamento
            var TechOrders = dal.ArubaTechnorailContext.USP_GetOrderInfoFromIdPagamento(paymentID).ToList();

            if (TechOrders.Count > 1)
                throw new InvalidOperationException("GetOrderInfoFromIdPagamento cannot select more of 1 row");
            if (TechOrders.Count == 0)
                throw new InvalidOperationException("GetOrderInfoFromIdPagamento cannot select 0 row");

            var p = TechOrders.FirstOrDefault();
            var Order = new OrderInfoFromIdPagamentoResult
            {
                IDOrdine = p.idordine,
                IDArticolo = p.idarticolo,
                IDTipoPagamenti = p.IDTipoPagamenti,
                Costo = p.costo,
                Annullato = p.annullato,
            };

            return Order;
        }

        private SecureString GetEncryptedPasswordMobyt(string passwordMobyt, bool isPasswordEncrypted)
        {
            SecureString securePassword;
            if (isPasswordEncrypted)
            {
                securePassword = new SecureString { IsCrypted = true };
                securePassword.SecureData = passwordMobyt;
            }
            else
            {
                securePassword = new SecureString(passwordMobyt);
            }

            return securePassword;
        }

        private string GetDecryptedPasswordMobyt(string passwordMobyt, bool isPasswordEncrypted)
        {
            return GetEncryptedPasswordMobyt(passwordMobyt, isPasswordEncrypted).GetClearTextValue();
        }

        public ArubaProductFamily GetProductFamilyByOrderId(string orderId)
        {
            return dal.ArubaTechnorailContext.USP_GetProductFamilyForOrder(orderId)
                .Select(s => new ArubaProductFamily()
                {
                    ServiceFamilyId = s.ServiceFamilyId,
                    ServiceFamilyName = s.ServiceFamilyName
                }).FirstOrDefault();
        }

        public int GetServiceRenewNotPaid(int serviceId, string nomeTabCollegamento, int serviceTypeId)
        {
            dal.ArubaTechnorailContext.Database.CommandTimeout = 60 * 5;
            var order = dal.ArubaTechnorailContext.USP_RinnoviAutomatici_GetOrdineNonPagato(serviceId, nomeTabCollegamento, serviceTypeId).FirstOrDefault();

            var result = order != null ? order.IdOrdine : -1;

            return result;
        }

        public List<USP_RinnoviAutomatici_GetOrdineNonPagatoByIDServices_Result> GetNotPayedServiceRenewOrdersByIDServices(string nomeTabCollegamento, int serviceTypeId, string idServices)
        {
            return dal.ArubaTechnorailContext.USP_RinnoviAutomatici_GetOrdineNonPagatoByIDServices(nomeTabCollegamento, serviceTypeId, idServices).ToList();
        }

        public List<USP_AutoRenew_GetUnpayedOrderByIDArtAndIDServices_Result> GetUnpayedOrderByIDArtAndIDServices(int serviceType, string servicesIDs, int IDArticoloOrder)
        {
            return dal.ArubaTechnorailContext.USP_AutoRenew_GetUnpayedOrderByIDArtAndIDServices(serviceType, IDArticoloOrder, servicesIDs).ToList();
        }

        public List<USP_Spid_GetServicesOrderDuration_Result> GetSpidServicesOrderDuration(string idServices)
        {
            return dal.ArubaTechnorailContext.USP_Spid_GetServicesOrderDuration(idServices).ToList();
        }

        public List<USP_SubConservation_GetOrdersByIDServices_Result> GetOrdersByIDServices(string idServices)
        {
            return dal.ArubaTechnorailContext.USP_SubConservation_GetOrdersByIDServices(idServices).ToList();
        }

        public bool IsAutomaticRenewalOrder(int orderId)
        {
            var ssao = dal.ArubaTechnorailContext.USP_Get_ServiziAddebitiAutomaticiOrdini(orderId);

            return (ssao != null);
        }

        public bool ExistsSentCommunicationByNote(string note)
        {
            var result = dal.ArubaTechnorailContext.USP_ComunicazioniInviate_ExistsNote(note)
                .Select(item => item.HasValue && item.Value > 0).SingleOrDefault();

            return result;
        }

        public List<Office365GetUnpaidOrdersReminderResult> Office365GetUnpaidOrdersReminder(int sendFrequencyDays, int startDate, int endDate)
        {
            var result = dal.ArubaTechnorailContext.USP_Office365_GetUnpaidOrdersReminder(sendFrequencyDays, startDate, endDate)
                .Select(x => new Office365GetUnpaidOrdersReminderResult()
                {
                    OrderDate = x.DataOrdine.Value,
                    OrderID = x.IdOrdine,
                    ServiceID = x.IDCollegamento.Value
                }).ToList();

            return result;
        }

        public bool ExistsUnprovisionedRenewOrder(int serviceId, string nomeTabCollegamento)
        {
            var orders = dal.ArubaTechnorailContext.USP_GetUnprovisionedOrders(nomeTabCollegamento, serviceId);

            var result = orders.Select(o => o.HasValue).Count() > 0;

            return result;
        }

        public List<int?> UnprovisionedRenewOrderList(int serviceId, string nomeTabCollegamento)
        {
            var orders = dal.ArubaTechnorailContext.USP_GetUnprovisionedOrders(nomeTabCollegamento, serviceId);

            return orders.Select(o => o).ToList();
        }

        public bool CheckDomainLoginMatch(string domainName, string login)
        {
            var result = dal.ArubaTechnorailContext.USP_Hosting_DomainLoginMatch(domainName, login).FirstOrDefault();

            return result.HasValue && result.Value > 0;
        }

        public List<SmsOrderToProvision> GetSmsFirstOrderToProvision(DateTime minDate)
        {
            return dal.ArubaTechnorailContext.USP_GetSmsFirstOrderToProvision(minDate)
                .Select(e => new SmsOrderToProvision
                {
                    IDOrdine = e.IDOrdine,
                    UsernameMobyt = e.UsernameMobyt,
                    IDAnagrafica = e.IDAnagrafica,
                    Login = e.Login,
                    IDArticolo = e.IDArticolo,
                    IDItems = e.IDItems
                })
                .ToList();
        }

        public bool IsThirdLevelDomain(string trimmedHostedName)
        {
            var result = dal.ArubaTechnorailContext.USP_IsTerziLivelli(trimmedHostedName);
            return result.First().Value.ToBool();
        }

        public List<SmsOrderToProvision> GetSmsRenewOrderToProvision(DateTime minDate)
        {
            return dal.ArubaTechnorailContext.USP_GetSmsRenewOrderToProvision(minDate)
                .Select(e => new SmsOrderToProvision
                {
                    IDOrdine = e.IDOrdine,
                    UsernameMobyt = e.UsernameMobyt,
                    IDAnagrafica = e.IDAnagrafica,
                    Login = e.Login,
                    IDArticolo = e.IDArticolo,
                    IDItems = e.IDItems
                })
                .ToList();
        }

        public List<GetMobytProfilesForStatusCheck> GetMobytProfilesForStatusCheck()
        {
            var profiles = dal.ArubaTechnorailContext.USP_SmsMobyt_GetMobytProfilesForStatusCheck()
                .Select(x => new GetMobytProfilesForStatusCheck()
                {
                    IDSmsMobyt = x.IDSmsMobyt,
                    ProfileName = x.ProfileName,
                    IdentificativoMobyt = x.IdentificativoMobyt
                })
#if DEBUG
                .Where(p => p.IDSmsMobyt == 149)
#endif
                .ToList();

            return profiles;
        }

        public List<USP_SSLGetBasekitDomainsResult> SSLGetBasekitDomains(string domainName, bool? active = null)
        {
            var result = dal.ArubaTechnorailContext.USP_SSLGetBasekitDomains(domainName, active);

            return result.ToList();
        }

        public List<USP_SSLGetFlazioDomainsResult> SSLGetFlazioDomains(string domainName, bool? active = null)
        {
            var result = dal.ArubaTechnorailContext.USP_SSLGetFlazioDomains(domainName, active);

            return result.ToList();
        }

        public List<USP_SSLGetDomainToRevokeResult> SSLGetDomainToRevoke()
        {
            var commandTimeout = dal.ArubaTechnorailContext.Database.CommandTimeout;
            dal.ArubaTechnorailContext.Database.CommandTimeout = 300;

            var result = dal.ArubaTechnorailContext.USP_SSLGetDomainToRevoke().ToList();

            dal.ArubaTechnorailContext.Database.CommandTimeout = commandTimeout;
            return result;
        }

        public Aruba.Common.Extensions.DTO.ServerRenewOrderModifierOutput PostOrderPriceModifier(Business.DTO.CustomerOrderInternal internalOrder,
                                                                      COMM_ReadModelInterface readModelInterface, Business.DTO.OrderToDedicatedServerOrderMappingResult orderMapping,
                                                                      List<ServerDetailsInfoElement> serverDetails,
                                                                      string priceListCode)
        {
            Aruba.Common.Extensions.DTO.PriceModifierInput priceModifierInput = new Aruba.Common.Extensions.DTO.PriceModifierInput();

            bool isRenew = serverDetails != null;

            var brandCode = internalOrder.Order.BrandCode.ToUpperInvariant();

            readModelInterface.InitializeCatalogData(brandCode, null);

            var brandData = readModelInterface.GetBrandDetails(brandCode);
            if (brandData == null)
                throw new InvalidOperationException("Can't load brand details.");

            if (string.IsNullOrEmpty(priceListCode))
                priceListCode = brandData.PriceListCode;

            var priceList = readModelInterface.GetPriceList(priceListCode, brandCode);
            priceModifierInput.PriceList = priceList;

            var priceModifiers = readModelInterface.GetPriceModifierRules(priceListCode, brandCode).PriceModifierRules;

            priceModifierInput.ModifierRules.AddRange(priceModifiers.Select(pm => new PriceModifierRule()
            {
                CustomModifier = pm.CustomModifier,
                ProductCode = pm.ProductCode,
                CategoryCode = pm.CategoryCode,
                ParentProductCode = pm.ParentProductCode,
                ParentCategoryCode = pm.ParentCategoryCode,
                Price = pm.Price
            }));

            var orderProductCodes = internalOrder.Order.OrderElements.Select(element => element.ProductCodeCI).ToList();
            var orderProducts = readModelInterface.UserProducts.Values.Where(product => orderProductCodes.Contains(product.ProductCodeCI)).ToDictionary(product => product.ProductCodeCI);
            var orderProductIDs = orderProducts.Values.Select(product => product.ProductID).ToList();

            var orderProductVariants = COMM_ReadModelInterface.ProductVariantsCache.Values.Where(variant => orderProductIDs.Contains(variant.ProductID))
                                                               .ToDictionary(variant => variant.ProductVariantID);
            var orderProductFeatures = COMM_ReadModelInterface.ProductFeaturesCache.Values.Where(feature => feature.ProductID.HasValue && orderProductIDs.Contains(feature.ProductID.Value) ||
                                                                                                 feature.ProductVariantID.HasValue &&
                                                                                                 orderProductVariants.ContainsKey(feature.ProductVariantID.Value))
                .ToLookup(feature => feature.ProductID.HasValue ? feature.ProductID.Value : orderProductVariants[feature.ProductVariantID.Value].ProductID,
                                        feature => new ProductFeature
                                        {
                                            Name = feature.Name,
                                            ProductFeatureCode = feature.ProductFeatureCode,
                                            UnitAbbreviation = feature.UnitAbbreviation,
                                            UnitName = feature.UnitName,
                                            Value = feature.Value
                                        });

            var products = new List<Aruba.Common.Extensions.DTO.Product>();

            foreach (var element in internalOrder.Order.OrderElements)
            {
                ProductInternal product;
                if (!orderProducts.TryGetValue(element.ProductCodeCI, out product))
                {
                    throw new InvalidOperationException(string.Format("Invalid ProductCode: {0}.", element.ProductCode));
                }

                var parentCategoryCodes = new List<string>();
                parentCategoryCodes.Add(readModelInterface.UserProductCategories[product.ProductCategoryID].ProductCategoryCode);
                var parentCategoryOneLevel = string.Empty;
                foreach (var categoryID in readModelInterface.UserSupCategories[product.ProductCategoryID])
                {
                    parentCategoryCodes.Add(readModelInterface.UserProductCategories[categoryID].ProductCategoryCode);
                    var parentCategoryiId = readModelInterface.UserProductCategories[categoryID].ParentCategoryID;

                    while (parentCategoryiId.HasValue && parentCategoryiId.Value > 0)
                    {
                        parentCategoryCodes.Add(readModelInterface.UserProductCategories[parentCategoryiId.Value].ProductCategoryCode);
                        parentCategoryiId = readModelInterface.UserProductCategories[parentCategoryiId.Value].ParentCategoryID;
                    }
                }

                int? quantity = DedicatedServerHelpers.GetFixedQuantityByProductCode(element.ProductCode);
                if (quantity.HasValue)
                    element.Quantity = quantity.Value;

                products.Add(new Aruba.Common.Extensions.DTO.Product
                {
                    Quantity = element.Quantity,
                    ProductCode = element.ProductCode,
                    ProductCategoryCode = product.ProductCategory.ProductCategoryCode,
                    ParentCategoryCode = parentCategoryOneLevel,
                    ProductFeatures = orderProductFeatures[product.ProductID].ToList(),
                    ProductParentCategoryCodes = parentCategoryCodes.ToList()
                });
            }

            if (isRenew)
            {
                foreach (ServerDetailsInfoElement detail in serverDetails)
                {
                    int? quantity = DedicatedServerHelpers.GetFixedQuantityByProductCode(detail.ProductCode);
                    if (quantity.HasValue)
                        detail.Quantity = quantity.Value;

                    if (readModelInterface.UserProductCategories.ContainsKey(detail.ProductCategoryId))
                    {
                        var parentCategoryCodes = new List<string>();
                        parentCategoryCodes.Add(readModelInterface.UserProductCategories[detail.ProductCategoryId].ProductCategoryCode);

                        foreach (var categoryID in readModelInterface.UserSupCategories[detail.ProductCategoryId])
                        {
                            parentCategoryCodes.Add(readModelInterface.UserProductCategories[categoryID].ProductCategoryCode);
                            if (readModelInterface.UserProductCategories[categoryID].ParentCategoryID > 0 && string.IsNullOrEmpty(detail.ParentCategoryCode))
                            {
                                detail.ParentCategoryCode = readModelInterface.UserProductCategories[categoryID].ProductCategoryCode;
                            }
                        }

                        detail.ParentCategoryCodes.AddRange(parentCategoryCodes);
                    }
                }
            }

            foreach (Aruba.Business.DTO.ProductInfo productInfo in orderMapping.DedicatedServerOrder.ListOfProducts)
            {
                foreach (var articleInfo in productInfo.Articles.ListOfArticles)
                {
                    var priceElement = new PriceListElement();
                    if (orderMapping.ArticleIDToProductCodeMappings.ContainsKey(articleInfo.ProductID))
                    {
                        priceElement.ProductCode = orderMapping.ArticleIDToProductCodeMappings[articleInfo.ProductID];

                        foreach (Aruba.Business.DTO.PriceInfo priceInfo in articleInfo.Prices)
                        {
                            priceElement.ProductPricings.Add(new ProductPricing()
                            {
                                Price = priceInfo.Value,
                                PriceListCode = priceListCode,
                                PricingTypeID = priceInfo.Type
                            });
                        }

                        priceModifierInput.PriceListElements.Add(priceElement);
                    }
                }
            }

            priceModifierInput.OrderedProducts.AddRange(products);

            CustomPriceModifierManager manager = new CustomPriceModifierManager();
            var modifierResults = manager.ApplyModifiers(priceModifierInput);

            if (isRenew)
            {
                manager.ApplyServerDetailsModifiers(new Aruba.Common.Extensions.DTO.ServerDetailsPriceModifierInput()
                {
                    ServerDetails = serverDetails,
                    ModifierRules = priceModifierInput.ModifierRules
                });
            }

            var serverRenewOrderModifierOutput = ApplyPriceModifications(orderMapping, serverDetails, isRenew,
                                                                         modifierResults, priceListCode, priceModifierInput.OrderedProducts);

            return serverRenewOrderModifierOutput;
        }

        private Aruba.Common.Extensions.DTO.ServerRenewOrderModifierOutput ApplyPriceModifications(Business.DTO.OrderToDedicatedServerOrderMappingResult orderMapping, List<ServerDetailsInfoElement> serverDetails,
                                                                       bool isRenew, Aruba.Common.Extensions.DTO.PriceModifierOutput modifierResults, string priceListCode, List<Aruba.Common.Extensions.DTO.Product> orderedProducts)
        {
            var listOfNewProduct = new List<int>();

            var renewDedicatedServerExpirationDayDelay = Convert.ToInt32(ConfigurationManager.AppSettings["ArubaDedicatedServerExpirationDelay"] ?? "1");

            var serverRenewOrderModifierInput = new Aruba.Common.Extensions.DTO.ServerRenewOrderModifierInput()
            {
                NumberOfSkipDaysBeforeEndOfMonth = renewDedicatedServerExpirationDayDelay,
                OldServerDetail = serverDetails,
                OrderedProducts = orderedProducts
            };

            foreach (Aruba.Business.DTO.ProductInfo productInfo in orderMapping.DedicatedServerOrder.ListOfProducts)
            {
                foreach (var articleInfo in productInfo.Articles.ListOfArticles)
                {
                    var priceElement = new PriceListElement();
                    if (orderMapping.ArticleIDToProductCodeMappings.ContainsKey(articleInfo.ProductID))
                    {
                        priceElement.ProductCode = orderMapping.ArticleIDToProductCodeMappings[articleInfo.ProductID];

                        var productCode = orderMapping.ArticleIDToProductCodeMappings[articleInfo.ProductID];

                        //check for prices from modifier.
                        var modifierItem = modifierResults.CustomModifierResults.FirstOrDefault(cmr => cmr.RootProductCode == productCode);
                        PriceListElement modifierPriceListElement = null;
                        if (modifierItem != null)
                        {
                            modifierPriceListElement = modifierItem.PriceListElements[productCode];
                        }

                        foreach (Aruba.Business.DTO.PriceInfo priceInfo in articleInfo.Prices)
                        {
                            decimal newPrice = priceInfo.Value;
                            if (modifierPriceListElement != null)
                            {
                                var productPriceAfterModifier = modifierPriceListElement.ProductPricings.FirstOrDefault(pp => pp.PricingTypeID == priceInfo.Type);
                                if (productPriceAfterModifier != null)
                                {
                                    newPrice = productPriceAfterModifier.Price;
                                }
                            }

                            priceElement.ProductPricings.Add(new ProductPricing()
                            {
                                Price = newPrice,
                                PriceListCode = priceListCode,
                                PricingTypeID = priceInfo.Type
                            });

                            if (priceInfo.PaymentType == Aruba.Business.DTO.PaymentTypes.Monthly)
                                serverRenewOrderModifierInput.PriceListElements.Add(priceElement);

                            priceInfo.Value = newPrice;
                        }
                    }
                }
            }

            if (isRenew)
            {
                var manager = new Aruba.Common.Extensions.DedicatedServerRenewOrderModifiers.DedicatedServerRenewOrderModifier();
                return manager.ApplyModifier(serverRenewOrderModifierInput);
            }
            else
                return null;
        }

        public List<DcServiceToAutoRenew> GetDcServicesToAutoRenew(int dayBeforeExpire, List<Aruba.Business.ReadModel.Enums.DeviceType> deviceTypeIds)
        {
            var deviceTypeIdsStr = string.Join(",", deviceTypeIds.Select(i => (int)i));
            return dal.ArubaTechnorailContext.USP_DcService_GetServicesToAutoRenew(dayBeforeExpire, deviceTypeIdsStr)
                .Select(s => new DcServiceToAutoRenew()
                {
                    ExpireDate = s.ExpireDate.Value,
                    FrequencyDuration = s.AutoRenewFrequencyDuration.Value,
                    ServiceId = s.ServiceId,
                    ServiceType = (DcServiceType)s.ServiceType,
                    OrderIdNotPaid = s.OrderIdNotPaid,
                    CustomerId = s.CustomerId ?? 0,
                    ServiceName = s.ServiceName,
                    UserName = s.UserName,
                    DeviceType = (DeviceType)s.DeviceType
                })
                .ToList();
        }

        public DcServiceOwnerInfo GetDcServiceOwnerInfo(DcServiceType serviceType, int serviceId)
        {
            var ownerInfo = dal.ArubaTechnorailContext.USP_DcService_GetServiceOwnerInfo((int)serviceType, serviceId).FirstOrDefault();

            if (ownerInfo != null)
            {
                return new DcServiceOwnerInfo()
                {
                    IdAnagrafica = ownerInfo.IDAnagrafica.Value,
                    IdLogin = ownerInfo.IdLogin.Value,
                    Login = ownerInfo.Login,
                    ServiceName = ownerInfo.NomeServer
                };
            }

            return null;
        }

        public List<SpidServiceAutoRenewItem<ServizioAddebitoAutomatico>> GetSPIDAutoRenewExpiringServices(int DaysFrom, int DaysTo)
        {
            ObjectParameter errorDescParam = new ObjectParameter("errorDesc", typeof(string));
            ObjectParameter returnValueParam = new ObjectParameter("returnValue", typeof(int));

            var xServices = dal.ArubaTechnorailContext.USP_SPID_ExpiringAutoRenewService(DaysFrom, DaysTo, errorDescParam, returnValueParam);

            IEnumerable<SpidServiceAutoRenewItem<ServizioAddebitoAutomatico>> result = null;
            if (xServices != null)
            {
                result = xServices.Select(x => new SpidServiceAutoRenewItem<ServizioAddebitoAutomatico>()
                {
                    IDService = x.ServiceID,
                    ParentServiceId = x.ParentServiceID,
                    CompanyId = x.CompanyID,
                    IDAnagrafica = x.CustomerID,
                    ExpirationDate = x.ExpiresOnUtc,
                    Quantity = x.Quantity,
                    ServiceStatusId = x.ServiceStatusID,
                    Login = x.Login,
                    OTPTypeCode = x.otpType,
                    DeviceID = x.DeviceID,
                    DeviceType = x.DeviceType,
                    IDCollegamento = x.ServiceID,
                    IsIdentity = x.ServiceID == x.ParentServiceID,
                    UserId = x.LoginID.GetValueOrDefault(0),
                    AutomaticServiceCharge = new ServizioAddebitoAutomatico()
                    {
                        IDServizioAddebitoAutomatico = x.IDServizioAddebitoAutomatico,
                        Company = x.Company,
                        ProductType = x.ProductType,
                        ServiceType = x.ServiceType,
                        ServiceID = x.ServiceID,
                        Blocked = x.Blocked,
                        Enabled = x.Enabled,
                        DeviceID = x.DeviceID,
                        DeviceType = x.DeviceType
                    },
                });
            }
            else
            {
                throw new InvalidOperationException("An error occurred while retrieving SPID AutoRenew expiring services.");
            }

            return result?.ToList();
        }

        public ADSLService GetADSLService(int serviceId)
        {
            return dal.ArubaTechnorailContext.USP_Adsl_GetServiceDetail(serviceId).Select(s => new ADSLService()
            {
                IDAdsl = s.IDAdsl,
                ServiceArticleId = s.IDArticoloServizio,
                ServiceArticleDescription = s.DescrizioneArticoloServizio,
                ServiceArticleCode = s.CodiceArticoloServizio,
                FirstNameActivation = s.NomeLinea,
                LastNameActivation = s.CognomeLinea,
                FiscalCode = s.CodFiscale,
                VatNumber = s.PartIva,
                DistrictActivation = s.DistrettoLinea,
                NumberActivation = s.NumeroLinea,
                CityActivation = s.ComuneLinea,
                IstatCodeActivation = s.CodiceIstat,
                DistrictDeliveryClient = s.DistrettoRecapitoCli,
                NumberDeliveryClient = s.NumeroRecapitoCli,
                DistrictFaxDeliveryClient = s.DistrettoRecapitoFaxCli,
                NumberFaxDeliveryClient = s.NumeroRecapitoFaxCli,
                AddressTypeDeliveryClient = s.TipoIndirizzoRecapitoCli,
                AddressDeliveryClient = s.IndirizzoRecapitoCli,
                AddressNumberDeliveryClient = s.NumeroCivicoRecapitoCli,
                EmailDeliveryClient = s.EmailRecapitoCli,
                FlagWithoutPhony = s.FlagSenzaFonia,
                Notes = s.Note,
                Cancelled = s.Disdetto ?? false,
                ActivedTelecom = s.AttivazioneTelecom ?? false,
                Month = s.Mesi,
                ContractConfirm = s.ConfermaContratto ?? false,
                FirstAccess = s.FirstAccess,
                IPClientLan = s.IPClienteLan,
                SubnetMask = s.SubnetMask,
                BaseIPNetLan = s.BaseIPNetLan,
                SubnetMaskNetLan = s.SubnetMaskNetLan,
                RidActived = s.RidAttivo,
                IdLogin = s.IdLogin,
                IdLoginTemp = s.IdLoginTemp,
                ActivationDate = s.DataAttivazione,
                ExpireDate = s.DataScadenza,
                CancellationDate = s.DataDisdetta,
                AutoRenewFrequency = s.FrequenzaAutoRinnovo,
                AutoRenewEnabled = s.AutoRinnovoAttivo > 0 ? true : false,
                CustomerId = s.IDAnagrafica.Value,
                Login = s.Login,
                FirstOrderDate = s.FirstOrderDate,
                FirstOrderId = s.FirstOrderId,
                LastOrderDate = s.LastOrderDate,
                LastOrderId = s.LastOrderId,
                ActivationBuildingId = s.ActivationBuildingId,
                ActivationCity = s.CittaAttivazione,
                ActivationAddress = s.IndirizzoAttivazione,
                ActivationAddressNumber = s.CivicoAttivazione,
                MigrationCode = s.CodiceMigrazione
            }).FirstOrDefault();
        }

        public List<ADSLToAutoRenew> GetADSLToAutoRenew(int dayBeforeExpire)
        {
            return dal.ArubaTechnorailContext.USP_Adsl_GetServicesToAutoRenew(dayBeforeExpire)
                .Select(s => new ADSLToAutoRenew()
                {
                    ExpireDate = s.ExpireDate.Value,
                    FrequencyDuration = s.AutoRenewFrequencyDuration.Value,
                    ServiceId = s.ServiceId,
                    OrderIdNotPaid = s.OrderIdNotPaid,
                    CustomerId = s.CustomerId ?? 0,
                    UserName = s.UserName
                })
                .ToList();
        }

        public FiberAutoRenewInfo GetFiberInfoAutoRenew(int serviceId)
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetInfoAutoRenew(serviceId)
                .Select(s => new FiberAutoRenewInfo()
                {
                    DeviceId = s.DeviceID,
                    DeviceType = (DeviceType)s.DeviceType,
                    Blocked = s.Blocked,
                    Enabled = s.Enabled,
                    OrderIdNotPaid = s.OrderIdNotPaid,
                })
                .FirstOrDefault();
        }

        public List<SPIDOrderNotDelivered> GetSpidOrderNotDelivered()
        {
            List<SPIDOrderNotDelivered> res = new List<SPIDOrderNotDelivered>();

            List<USP_SPID_GetOrderNotDelivered_Result> orderNotDelivered = dal.ArubaTechnorailContext.USP_SPID_GetOrderNotDelivered().ToList();

            if (orderNotDelivered == null)
            {
                throw new Exception("GetSpidOrderNotDelivered - Error retrieving orderNotDelivered list");
            }

            orderNotDelivered.ForEach(item =>
            {
                res.Add(new SPIDOrderNotDelivered()
                {
                    IDOrdine = item.IDOrdine
                    ,
                    IdMultiOrdine = item.IdMultiOrdine
                    ,
                    IDArticolo = item.IDArticolo
                    ,
                    IDAnagrafica = item.IDAnagrafica
                    ,
                    Quantita = item.Quantita
                    ,
                    Nome = item.Nome
                    ,
                    CognomeRs = item.CognomeRs
                    ,
                    DescrizioneArt = item.DescrizioneArt
                    ,
                    DataOrdine = item.DataOrdine
                    ,
                    CapSped = item.CapSped
                    ,
                    CodFisPi = item.CodFisPi
                    ,
                    CodiceFiscale = item.CodiceFiscale
                    ,
                    ComuneSped = item.ComuneSped
                    ,
                    DataSpedizione = item.DataSpedizione
                    ,
                    Email = item.Email
                    ,
                    EmailPuntoConsegna = item.EmailPuntoConsegna
                    ,
                    IDTipoUtenteAnagrafica = item.IDTipoUtenteAnagrafica
                    ,
                    IndirizzoSped = item.IndirizzoSped
                    ,
                    NominativoSped = item.NominativoSped
                    ,
                    NumeroColli = item.NumeroColli
                    ,
                    PartitaIva = item.PartitaIva
                    ,
                    Peso = item.Peso
                    ,
                    Presso = item.Presso
                    ,
                    PrSped = item.PrSped
                    ,
                    TelPuntoConsegna = item.TelPuntoConsegna
                });
            });

            return res;
        }

        public List<SpidShipmentOrderDetails> GetListOfSpidShipmentDetails()
        {

            List<SpidShipmentOrderDetails> result = null;
            List<USP_SPID_GetShipmentDetails_Result> list = dal.ArubaTechnorailContext.USP_SPID_GetShipmentDetails().ToList();

            if (list == null)
                throw new Exception("GetListSpidShipmentDetails - Error retrieving list");

            if (list.Any())
            {
                result = new List<SpidShipmentOrderDetails>();

                list.ToList().ForEach(item =>
                {
                    result.Add(new SpidShipmentOrderDetails()
                    {
                        CapSped = item.CapSped,
                        CodFisPi = item.CodFisPi,
                        CodiceFiscale = item.CodiceFiscale,
                        CognomeRs = item.CognomeRs,
                        ComuneSped = item.ComuneSped,
                        DataOrdine = item.DataOrdine ?? item.DataOrdine.Value,
                        DataSpedizione = item.DataSpedizione,
                        DataElaborazione = item.DataElaborazione,
                        DataGenerazione = item.DataGenerazione,
                        DescrizioneArt = item.DescrizioneArt,
                        DescrizioneStatoSpedizione = item.DescrizioneStatoSpedizione,
                        Email = item.Email,
                        EmailPuntoConsegna = item.EmailPuntoConsegna,
                        IDAnagrafica = item.IDAnagrafica,
                        IDArticolo = item.IDArticolo,
                        IdMultiOrdine = item.IdMultiOrdine,
                        IDOrdine = item.IDOrdine,
                        IDSpedizione = item.IDSpedizione,
                        IDSpedizioneOrdine = item.IDSpedizioneOrdine,
                        IDStatoSpedizione = item.StatoSpedizione,
                        IDTipoUtenteAnagrafica = item.IDTipoUtenteAnagrafica,
                        IndirizzoSped = item.IndirizzoSped,
                        Nome = item.Nome,
                        NominativoSped = item.NominativoSped,
                        NumeroColli = item.NumeroColli,
                        PartitaIva = item.PartitaIva,
                        Peso = item.Peso,
                        Presso = item.Presso,
                        PrSped = item.PrSped,
                        Quantita = item.Quantita,
                        TelPuntoConsegna = item.TelPuntoConsegna,
                        Annullato = item.Annullato,
                        DataInserimento = item.DataInserimento,
                        NumeroSpedizione = item.NumeroSpedizione
                    });
                });
            }

            return result;
        }

        public List<SmsAutoRenewPackage> GetSmsAutoRenewPackage()
        {
            return dal.ArubaTechnorailContext.USP_GetSmsPackagesForAutoRenew()
                .Select(e => new SmsAutoRenewPackage
                {
                    ArticleVariantId = e.IDVarianteArticolo,
                    Cost = e.Costo,
                    Quantity = e.Quantita
                })
                .ToList();
        }

        public CustomerPaymentDevice GetCustomerPaymentDevice(int companyId, string userName, string ipAddress, int deviceId, DeviceType deviceType)
        {
            var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
            var request = new ServiceReferences.CBASEC_ServiceReference.GetDevices_Request
            {
                Company_ID = companyId,
                Correlation_ID = Guid.NewGuid(),
                UserType_ID = 0,
                User_IPAddress = ipAddress,
                User_Login = userName,
            };
            var devices = cba.GetDevices(request);

            if (!devices.Result_Data.Success)
                return null;

            if (devices.Cards != null && deviceType == DeviceType.CreditCard)
                return devices.Cards
                    .Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = DeviceType.CreditCard,
                        Name = string.Format("{0} {1}", c.Description, c.TokenMasked),
                        ExpireDate = c.TokenExpiryDate,
                        TokenMasked = c.TokenMasked,
                        ProviderName = c.Description,
                        Status = GetPaymentDeviceStatus(c.State)
                    })
                    .SingleOrDefault(c => c.ID == deviceId);

            if (devices.PayPalAgreements != null && deviceType == DeviceType.PayPal)
                return devices.PayPalAgreements
                    .Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.PayPal,
                        Name = string.Format("PAYPAL {0}", c.Login),
                        ExpireDate = null,
                        TokenMasked = c.Login,
                        ProviderName = "PAYPAL",
                        Status = GetPaymentDeviceStatus(c.State)
                    })
                    .SingleOrDefault(c => c.ID == deviceId);

            if (devices.IngenicoTokens != null && deviceType == DeviceType.Ingenico)
                return devices.IngenicoTokens
                    .Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.Ingenico,
                        Name = string.Format("{0}", c.Description),
                        ExpireDate = c.ExpiryDate,
                        TokenMasked = c.Description,
                        ProviderName = c.Description,
                        Status = GetPaymentDeviceStatus(c.State)
                    })
                    .SingleOrDefault(c => c.ID == deviceId);

            if (devices.Mandates != null && deviceType == DeviceType.Sdd)
                return devices.Mandates
                    .Select(c => new CustomerPaymentDevice
                    {
                        ID = c.ID,
                        DeviceType = Business.ReadModel.Enums.DeviceType.Sdd,
                        Name = string.Format("{0}", c.IBANMasked),
                        ExpireDate = null,
                        TokenMasked = c.IBANMasked,
                        ProviderName = c.Description,
                        AccountHolder = c.DebitorName,
                        Status = GetPaymentDeviceStatus(c.State)
                    })
                    .SingleOrDefault(c => c.ID == deviceId);


            return null;
        }

        public static PaymentDeviceStatus GetPaymentDeviceStatus(ServiceReferences.CBASEC_ServiceReference.DeviceState status)
        {
            switch (status)
            {
                case ServiceReferences.CBASEC_ServiceReference.DeviceState.Active:
                    return PaymentDeviceStatus.Active;
                case ServiceReferences.CBASEC_ServiceReference.DeviceState.NotActive:
                    return PaymentDeviceStatus.NotActive;

                case ServiceReferences.CBASEC_ServiceReference.DeviceState.Expired:
                    return PaymentDeviceStatus.Expired;

                case ServiceReferences.CBASEC_ServiceReference.DeviceState.Deleted:
                    return PaymentDeviceStatus.Deleted;

                default:
                    throw new System.ComponentModel.InvalidEnumArgumentException(nameof(status), (int)status, typeof(ServiceReferences.CBASEC_ServiceReference.DeviceState));
            }
        }

        public static PaymentDeviceStatus GetPaymentDeviceStatus(ServiceReferences.CBASEC_ServiceReference.CardState status)
        {
            switch (status)
            {
                case ServiceReferences.CBASEC_ServiceReference.CardState.Active:
                    return PaymentDeviceStatus.Active;
                case ServiceReferences.CBASEC_ServiceReference.CardState.NotActive:
                    return PaymentDeviceStatus.NotActive;

                case ServiceReferences.CBASEC_ServiceReference.CardState.Expired:
                    return PaymentDeviceStatus.Expired;

                case ServiceReferences.CBASEC_ServiceReference.CardState.Deleted:
                    return PaymentDeviceStatus.Deleted;

                default:
                    throw new System.ComponentModel.InvalidEnumArgumentException(nameof(status), (int)status, typeof(ServiceReferences.CBASEC_ServiceReference.CardState));
            }
        }

        public List<SmsAutoRenewService> GetSmsAutoRenewByCredit()
        {
            var services = dal.ArubaTechnorailContext.USP_GetSmsAutoRenewByCredit()
                .Select(x => new SmsAutoRenewService()
                {
                    IDServizioAddebitoAutomatico = x.IDServizioAddebitoAutomatico,
                    AutoRenewIDVarianteArticolo = x.AutoRenewIDVarianteArticolo,
                    AutoRenewLimit = x.AutoRenewLimit,
                    Blocked = x.Blocked,
                    CompanyId = x.Company,
                    CreationDate = x.CreationDate,
                    DeviceID = x.DeviceID,
                    DeviceType = x.DeviceType,
                    Enabled = x.Enabled,
                    LastEnabledOrDisabledDate = x.LastEnabledOrDisabledDate,
                    LastPayDate = x.LastPayDate,
                    IDOrdine = !string.IsNullOrEmpty(x.OrderID) ? int.Parse(x.OrderID) : 0,
                    IDCollegamento = x.IDSmsMobyt,
                    ProductType = x.ProductType,
                    Quantity = x.Quantity,
                    ServiceID = x.ServiceID,
                    ServiceType = x.ServiceType,
                    IDAnagrafica = x.IDAnagrafica.ToInt(),
                    UserId = x.IDLogin.Value,
                    IDSmsMobyt = x.IDSmsMobyt,
                    UsernameMobyt = x.UsernameMobyt,
                    Login = x.Login,
                    IDSubaccount = x.IDSubaccount
                }).ToList();

            return services;
        }

        public string GetLoginByDomainName(string domainName)
        {
            return dal.ArubaTechnorailContext.Database.SqlQuery<string>("select top 1 Login from Swite where NomeDominio = @domain order by IdSwite desc", new SqlParameter("@domain", domainName)).FirstOrDefault();
        }

        public FiberOrderBasicInfoResult GetFiberOrders(int? orderId = null, string login = null, string serviceIds = null, string customerIds = null, DTOEnums.FiberServiceOrderType? orderType = null,
            bool? isPaid = null, bool? isPaymentInProgress = null, bool? isDelivered = null, bool? isCanceled = null, string paymentTypeIds = null, DateTime? dateOrderFrom = null, DateTime? dateOrderTo = null, DTOEnums.FiberServiceOrderCustomerType? customerType = null,
            string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null, int? queryTimeoutSec = null)
        {
            int? originalTimeout = null;
            if (queryTimeoutSec.HasValue)
            {
                originalTimeout = dal.ArubaTechnorailContext.Database.CommandTimeout;
                dal.ArubaTechnorailContext.Database.CommandTimeout = queryTimeoutSec;
            }

            var result = new FiberOrderBasicInfoResult();
            var totalRecord = new ObjectParameter("TotalRecord", typeof(int));

            try
            {
                var orders = dal.ArubaTechnorailContext.USP_Fiber_GetOrders(orderId, login, serviceIds, customerIds, (int?)orderType, isPaid, isPaymentInProgress, isDelivered, isCanceled, paymentTypeIds, dateOrderFrom, dateOrderTo, sortBy, sortMode, currentPage, pageSize, totalRecord);

                result.Orders = orders.Select(order => new FiberOrderBasicInfo
                {
                    OrderId = order.IDOrdine.Value,
                    OrderDate = order.DataOrdine.Value,
                    ServiceId = order.IDCollegamento.Value,
                    OrderType = (FiberServiceOrderType)order.OrderType.Value,
                    Active = order.Attivo.Value,
                    Paid = order.Pagato.Value,
                    PaymentType = order.IDTipoPagamenti,
                    Canceled = order.Annullato ?? false,
                    DescrAnagrafica = order.DescrAnagrafica,
                    CustomerType = order.IDTipoUtenteAnagrafica == null ? SubjectLegalType.Unknown : (SubjectLegalType)order.IDTipoUtenteAnagrafica
                }).ToList();
            }
            finally
            {
                if (queryTimeoutSec.HasValue)
                {
                    dal.ArubaTechnorailContext.Database.CommandTimeout = originalTimeout;
                }
            }

            result.CurrentPage = currentPage;
            result.TotalRecord = (int)totalRecord.Value;

            return result;
        }

        public List<ServiceToNotify> GetServicesForWindow(string storedProcedure, int threshold, int duration)
        {
            var cmdText = string.Format("EXEC {0} @threshold = @threshold_param, @duration = @duration_param", storedProcedure);
            var @params = new[]{
               new SqlParameter("threshold_param", threshold),
               new SqlParameter("duration_param", duration)
            };

            var result = ((IObjectContextAdapter)dal.ArubaTechnorailContext).ObjectContext.ExecuteStoreQuery<GetServicesForWindowResult>(cmdText, @params).ToList();


            return result.Select(s => new ServiceToNotify()
            {
                ServiceID = s.ServiceId,
                ServiceType = s.ServiceType,
                ExpireDate = s.DataScadenza.Value,
                ServiceName = s.ServiceName,
                IDAnagrafica = s.IDAnagrafica,
                Login = s.Login,
                NomeTabServizio=s.NomeTabServizio
            }).ToList();
        }

        public ServiceExpiryContactInfos GetContactsInfoByLoginAndService(string storedProcedure, int idAnagrafica, int serviceId, string nomeTabServizio)
        { 
            object _nomeTabServizio= nomeTabServizio;
            if (string.IsNullOrWhiteSpace(nomeTabServizio))
            {
                _nomeTabServizio = (object)DBNull.Value;

            } 
            var cmdText = string.Format("EXEC {0} @idAnagrafica = @idAnagrafica_param, @serviceId = @serviceId_param, @nomeTabServizio = @nomeTabServizio_param", storedProcedure);
            var @params = new[]{
               new SqlParameter("idAnagrafica_param", idAnagrafica),
               new SqlParameter("serviceId_param", serviceId),
               new SqlParameter("nomeTabServizio_param",_nomeTabServizio)
            };

            var result = ((IObjectContextAdapter)dal.ArubaTechnorailContext).ObjectContext.ExecuteStoreQuery<ServiceExpiryContactInfos>(cmdText, @params);

            return result.FirstOrDefault();
        }

        public List<FiberServiceOrder> GetFiberServiceOrders(int serviceId, int? queryTimeoutSec = null)
        {
            int? originalTimeout = null;
            if (queryTimeoutSec.HasValue)
            {
                originalTimeout = dal.ArubaTechnorailContext.Database.CommandTimeout;
                dal.ArubaTechnorailContext.Database.CommandTimeout = queryTimeoutSec;
            }

            var result = new List<FiberServiceOrder>();

            try
            {
                result = dal.ArubaTechnorailContext.USP_Fiber_GetServiceOrders(serviceId).Select(order => new FiberServiceOrder
                {
                    Description = order.Description,
                    InsertedOnUtc = order.OrderDate,
                    OrderCode = order.OrderId.Value.ToString(),
                    Status = (OrderStatus)order.Status.Value,
                    TotalPriceWithVat = order.TotalWithVat ?? 0
                }).ToList();
            }
            finally
            {
                if (queryTimeoutSec.HasValue)
                {
                    dal.ArubaTechnorailContext.Database.CommandTimeout = originalTimeout;
                }
            }

            return result;
        }

        public List<OrderInfoInternal> GetFiberServiceOrders(int serviceId, string login, string orderIds = null, string serviceIds = null, int? lastOrderId = null)
        {
            var orderList = dal.ArubaTechnorailContext.USP_GetOrdersForFiber(serviceId, login, orderIds, serviceIds, lastOrderId)
                .Select(order => new OrderInfoInternal
                {
                    ArticleIDs = order.ArticleIDs,
                    DataOrdine = order.DataOrdine,
                    IDAnagrafica = order.IDAnagrafica,
                    IDOrdine = order.IDOrdine,
                    IDPagamento = order.IDPagamento,
                    ServiceType = order.ServiceType,
                    Status = order.Status,
                    TotalCosto = order.TotalCosto,
                    TotalCostWithVat = order.TotalCostWithVat,
                    MainCategoryCode = order.MainCategoryCode,
                    ServiceId = order.IDService,
                    OrderDescription = order.OrderDescription,
                    DiscountAmount = order.TotalDiscounts ?? decimal.Zero,
                    IsAutoRecharged = order.IsAutoRecharged ?? false,
                    MandateId = order.IDMandato
                })
                .ToList();
            return orderList;
        }
        public BackupAccount GetBackupAccount(int serverId)
        {
            var backupAccountId = GetBackupAccountId(serverId);
            if (backupAccountId == null)
                return null;

            using (var backupService = ServiceManager.GetWsBackupService())
            {
                var backupAccount = backupService.GetBackupAccount(backupAccountId.Value);
                if (!backupAccount.Success)
                    throw new Exception(string.Format("GetBackupAccount failed - Code:{0} - Message:{1} - Error:{2}", backupAccount.ResultCode, backupAccount.ResultMessage, backupAccount.ExceptionInfo != null ? backupAccount.ExceptionInfo._fullString : ""));

                var backupAccountCOMMVault = backupService.GetBackupAccountCOMMVault(backupAccountId.Value);
                if (!backupAccountCOMMVault.Success)
                    throw new Exception(string.Format("GetBackupAccount failed - Code:{0} - Message:{1} - Error:{2}", backupAccountCOMMVault.ResultCode, backupAccountCOMMVault.ResultMessage, backupAccountCOMMVault.ExceptionInfo != null ? backupAccountCOMMVault.ExceptionInfo._fullString : ""));

                return new BackupAccount
                {
                    BackupAccountId = backupAccount.Value.BackupAccountID,
                    Status = (Business.ReadModel.Enums.BackupAccountStatus)backupAccount.Value.BackupAccountStatus,
                    TotalStorage = backupAccount.Value.TotalStorage,
                    UsedStorage = backupAccount.Value.UsedStorage,
                    AgentsNumber = backupAccount.Value.ServerAgentsNumber,
                    RenewalDate = backupAccount.Value.RenewalDate,
                    CreatingDate = backupAccount.Value.CreatingDate,
                    UpdateDate = backupAccount.Value.UpdatedAt,
                    DeletionDate = backupAccount.Value.DeletionDate,
                    URLPublicPortal = backupAccount.Value.WebCCUrl,
                    LastStatusDate = backupAccountCOMMVault.Value.LastStatusDateTime,
                    BackupResources = (backupAccount.Value.BackupResources == null || backupAccount.Value.BackupResources.Length == 0) ?
                        null : backupAccount.Value.BackupResources.Select(br => new BackupResource
                        {
                            Limit = br.Limit,
                            RateQuantity = br.RateQuantity,
                            ResourceType = br.ResourceType,
                            ResourceTypeId = br.ResourceTypeId,
                            Unit = br.Unit,
                            UsedLimitQuantity = br.UsedLimitQuantity
                        }).ToList(),
                    BackupServers = (backupAccountCOMMVault == null || backupAccountCOMMVault.Value == null || backupAccountCOMMVault.Value.Server == null) ?
                        null : backupAccountCOMMVault.Value.Server.Select(bas => new BackupServer
                        {
                            ServerName = bas.ServerName,
                            UsedSpace = bas.UsedSpace
                        }).ToList()
                };
            }
        }

        public BackupAccount GetBackupAccountById(int serviceID)
        {
            var cloudBackupAccount = GetDedicatedServerCloudBackupDetails(serviceID);
            if (cloudBackupAccount == null)
                return null;

            using (var backupService = ServiceManager.GetWsBackupService())
            {
                var backupAccount = backupService.GetBackupAccount(cloudBackupAccount.AccountId.Value);

                if (!backupAccount.Success)
                    throw new Exception(string.Format("GetBackupAccount failed - Code:{0} - Message:{1} - Error:{2}", backupAccount.ResultCode, backupAccount.ResultMessage, backupAccount.ExceptionInfo != null ? backupAccount.ExceptionInfo._fullString : ""));

                var backupAccountCOMMVault = backupService.GetBackupAccountCOMMVault(cloudBackupAccount.AccountId.Value);
                if (!backupAccountCOMMVault.Success)
                    throw new Exception(string.Format("GetBackupAccount failed - Code:{0} - Message:{1} - Error:{2}", backupAccountCOMMVault.ResultCode, backupAccountCOMMVault.ResultMessage, backupAccountCOMMVault.ExceptionInfo != null ? backupAccountCOMMVault.ExceptionInfo._fullString : ""));

                return new BackupAccount
                {
                    BackupAccountId = backupAccount.Value.BackupAccountID,
                    Status = (BackupAccountStatus)backupAccount.Value.BackupAccountStatus,
                    TotalStorage = backupAccount.Value.TotalStorage,
                    UsedStorage = backupAccount.Value.UsedStorage,
                    AgentsNumber = backupAccount.Value.ServerAgentsNumber,
                    RenewalDate = backupAccount.Value.RenewalDate,
                    CreatingDate = backupAccount.Value.CreatingDate,
                    UpdateDate = backupAccount.Value.UpdatedAt,
                    DeletionDate = backupAccount.Value.DeletionDate,
                    URLPublicPortal = backupAccount.Value.WebCCUrl,
                    LastStatusDate = backupAccountCOMMVault.Value.LastStatusDateTime,
                    BackupResources = (backupAccount.Value.BackupResources == null || backupAccount.Value.BackupResources.Length == 0) ?
                        null : backupAccount.Value.BackupResources.Select(br => new BackupResource
                        {
                            Limit = br.Limit,
                            RateQuantity = br.RateQuantity,
                            ResourceType = br.ResourceType,
                            ResourceTypeId = br.ResourceTypeId,
                            Unit = br.Unit,
                            UsedLimitQuantity = br.UsedLimitQuantity
                        }).ToList(),
                    BackupServers = (backupAccountCOMMVault == null || backupAccountCOMMVault.Value == null || backupAccountCOMMVault.Value.Server == null) ?
                        null : backupAccountCOMMVault.Value.Server.Select(bas => new BackupServer
                        {
                            ServerName = bas.ServerName,
                            UsedSpace = bas.UsedSpace
                        }).ToList()
                };
            }
        }

        public IEnumerable<UsedSpaceData> GetStatistics(int serverId, DateTime startDate, DateTime? endDate)
        {
            var backupAccountId = GetBackupAccountId(serverId);
            if (backupAccountId == null)
                return null;

            using (var client = ServiceManager.GetWsBackupService())
            {
                //Changed
                //var result = client.GetBackupAccountStatistics(backupAccountId.Value, startDate, Aruba.ServiceReferences.CloudWsBackup.EnumsBackupResourceType.BackupSize);
                var result = client.GetBackupAccountStatistics(new ServiceReferences.CloudWsBackup.GetBackupAccountStatisticsRequest()
                {
                    BackupAccountID = backupAccountId.Value,
                    BeginDate = startDate,
                    EndDate = endDate,
                    ResourceType = Aruba.ServiceReferences.CloudWsBackup.EnumsBackupResourceType.BackupSize
                });

                if (!result.Success)
                {
                    throw new InvalidOperationException(string.Format(
                        "Error while trying to retrieve statistic data from WsBackup.svc: {0} - {1}",
                        result.ResultCode,
                        result.ResultMessage));
                }

                return result.Value.Select(data =>
                    new UsedSpaceData
                    {
                        Limit = data.Limit,
                        Time = data.DateHistory,
                        TotalQuantity = data.TotalQuantity
                    })
                    .ToArray();
            }
        }

        public IEnumerable<UsedSpaceData> GetStatisticsForBackupModule(int backupId, DateTime startDate, DateTime? endDate)
        {
            var cloudBackupAccount = GetDedicatedServerCloudBackupDetails(backupId);
            if (cloudBackupAccount == null)
                return null;

            using (var client = ServiceManager.GetWsBackupService())
            {
                var result = client.GetBackupAccountStatistics(new ServiceReferences.CloudWsBackup.GetBackupAccountStatisticsRequest()
                {
                    BackupAccountID = cloudBackupAccount.Id,
                    BeginDate = startDate,
                    EndDate = endDate,
                    ResourceType = Aruba.ServiceReferences.CloudWsBackup.EnumsBackupResourceType.BackupSize
                });

                if (!result.Success)
                {
                    throw new InvalidOperationException(string.Format(
                        "Error while trying to retrieve statistic data from WsBackup.svc: {0} - {1}",
                        result.ResultCode,
                        result.ResultMessage));
                }

                return result.Value.Select(data => new UsedSpaceData
                {
                    Limit = data.Limit,
                    Time = data.DateHistory,
                    TotalQuantity = data.TotalQuantity
                }).ToArray();
            }
        }

        public int? GetBackupAccountId(int serverId)
        {
            var serverInfo = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerInfo(serverId).FirstOrDefault();
            if (serverInfo == null || serverInfo.IDAnagrafica != this.UserContext.IDAnagraficaTechnorail)
            {

                throw new WorkflowOperationException(MessageCodesCloudBackup.VLD_CLOUDBACKUP_ACCESS_DENIED);
            }
            return serverInfo.CloudBackupAccountId;
        }

        public string GetDedicatedServicePasswordAruba(int serviceId)
        {

            var serviceManager = new ServiceManager();
            var cerberoSecClient = serviceManager.GetCerberoSecService();

            var result = cerberoSecClient.GetServicePasswordAruba(new ServiceReferences.CerberoSecService.GetServicePasswordRequest
            {
                Authorization = new ServiceReferences.CerberoSecService.CerberoAuthorization
                {
                    CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUserName"],
                    CerberoKey = ConfigurationManager.AppSettings["CerberoSecUserPassword"]
                },
                Data = new ServiceReferences.CerberoSecService.GetServicePasswordRequestData
                {
                    externalServiceID = serviceId,
                    ServiceTypeID = (int)CerberoServiceType.DedicatedServer
                },
                IPRequest = "127.0.0.1"
            });

            if (result.ResponseResult.Success == true)
            {
                string password = "";

                var servicePasswords = result.ResponseData.ServicePassword;
                // we get item from index=1, according to get SD (for SD and VPS index=1, for Housing index=0)
                if (servicePasswords.Length > 1)
                {
                    password = !string.IsNullOrWhiteSpace(servicePasswords[1].passwordValue)
                        ? servicePasswords[1].passwordValue
                        : servicePasswords[0].passwordValue;
                }
                else if (servicePasswords.Length == 1)
                {
                    password = servicePasswords[0].passwordValue;
                }


                return password;
            }

            return null;

        }

        public FiberOrderInfo GetFiberOrderInfo(int orderId, out bool? isEmptyOrder)
        {
            var isEmpty = new ObjectParameter("IsEmpty", typeof(bool?));

            FiberOrderInfo order = dal.ArubaTechnorailContext.USP_Fiber_GetOrder(orderId, isEmpty)
                .Where(orderInfo => orderInfo.ServiceId.HasValue)
                .Select(orderInfo => new FiberOrderInfo
                {
                    OrderId = orderId,
                    ServiceId = orderInfo.ServiceId.Value,
                    PaymentId = orderInfo.PaymentId,
                    IsCanceled = orderInfo.IsCanceled.Value,
                    IsDelivered = orderInfo.IsDelivered.Value,
                    IsRenew = orderInfo.IsRenew.Value,
                    IsPaid = orderInfo.IsPaid.Value,
                    IsPaymentSet = orderInfo.PaymentId.HasValue,
                    IsSddPaymentInProgress = orderInfo.IsSddPaymentInProgress.Value,
                    IsAnySddPaymentIssued = orderInfo.IsAnySddPaymentIssued.Value,
                    OrderDate = orderInfo.OrderDate.Value
                }).SingleOrDefault();

            isEmptyOrder = isEmpty.Value is DBNull ? null : (bool?)isEmpty.Value;

            return order;
        }

        public FiberOrderInfo GetFiberOrderInfo(int orderId)
        {
            bool? isEmpty;

            return GetFiberOrderInfo(orderId, out isEmpty);
        }

        public FiberPaymentInfo GetFiberPaymentInfo(int paymentId)
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetPayment(paymentId).Select(paymentDate => new FiberPaymentInfo
            {
                PaymentDate = paymentDate
            }).SingleOrDefault();
        }

        public int GetFiberLastOrderId(int serviceId)
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetLastOrderId(serviceId).Single().Value;
        }

        public List<DedicatedServersExpiredMultiOrder> GetDedicatedServersExpiredMultiOrders(int numDaysBefore, int? numRec = null, string mainArticleIDs = "")
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetExpiredMultiOrders(numDaysBefore, numRec, mainArticleIDs)
                .Select(i => new DedicatedServersExpiredMultiOrder()
                {
                    MultiOrderId = i.IDOrdine.TrimEnd(),
                    DateOrder = i.DataOrdine,
                    Email = i.Email
                }).ToList();
        }

        public List<DedicatedServersExpiredOrder> GetDedicatedServersExpiredOrders(int numDaysBefore, int? numRec = null, string mainArticleIDs = "")
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetExpiredOrders(numDaysBefore, numRec, mainArticleIDs)
                .Select(i => new DedicatedServersExpiredOrder()
                {
                    OrderId = i.IDOrdine,
                    DateOrder = i.DataOrdine,
                    Email = i.Email
                }).ToList();
        }

        public decimal? GetCostOrderByOrderId(int serviceId)
        {
            var orderCost = dal.ArubaTechnorailContext.GetCostOrderByOrderId(serviceId).FirstOrDefault();

            if (orderCost != null)
            {
                return dal.ArubaTechnorailContext.GetCostOrderByOrderId(serviceId).FirstOrDefault().Value;
            }
            else
            {
                return null;
            }
            ;

        }

        public List<FiberServiceSddPaymentFailNotificationToProcess> GetFiberSddPaymentFailNotificationsToProcess(DateTime paymentEnqueuedBefore, DateTime? paymentEnqueuedAfter)
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetSddPaymentFailNotificationsToProcess(paymentEnqueuedBefore, paymentEnqueuedAfter).Select(notification => new FiberServiceSddPaymentFailNotificationToProcess
            {
                SddPaymentId = notification.IDPagamentoSDD,
                ServiceId = notification.IDCollegamento.Value,
                OrderId = notification.IDOrdine.Value
            }).ToList();
        }

        public DcServiceCustomerStateInfo GetDcServiceCustomerStateByOrderId(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_DcService_GetCustomerStateByOrderId(orderId).Select(customerState => new DcServiceCustomerStateInfo
            {
                CustomerState = customerState
            }).FirstOrDefault();
        }

        public CloudCustomerStateInfo GetCloudCustomerStateByOrderId(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetCustomerStateByOrderId(orderId).Select(customerState => new CloudCustomerStateInfo
            {
                CustomerState = customerState
            }).FirstOrDefault();
        }

        #region Cerbero
        public string GetServicePasswordCerbero(int IDSmsMobyt)
        {
            string pwd = null;
            var serviceManager = new ServiceManager();
            var ipAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            var cerberoSecClient = serviceManager.GetCerberoSecService();
            CerberoSec.ResponseOfGetServicePasswordResponse response = new CerberoSec.ResponseOfGetServicePasswordResponse();
            CerberoSec.GetServicePasswordRequest servicePar = new CerberoSec.GetServicePasswordRequest();
            servicePar.Authorization = serviceManager.GetCommercialContractCerberoSecAuthorization();

            servicePar.IPRequest = ipAddress;
            servicePar.Data = new CerberoSec.GetServicePasswordRequestData
            {
                ServiceTypeID = (int)CerberoServiceType.Sms,
                externalServiceID = IDSmsMobyt
            };

            response = cerberoSecClient.GetServicePasswordAsync(servicePar, ConfigurationManager.AppSettings.Get("SmsCerberoCompanyId").ToInt()).Result;

            if (response.ResponseResult.Success == true)
            {
                string password = "";

                var servicePasswords = response.ResponseData.ServicePassword;
                if (servicePasswords.Length > 1)
                {
                    password = !string.IsNullOrWhiteSpace(servicePasswords[1].passwordValue)
                        ? servicePasswords[1].passwordValue
                        : servicePasswords[0].passwordValue;
                }
                else if (servicePasswords.Length == 1)
                {
                    password = servicePasswords[0].passwordValue;
                }

                pwd = password;
            }
            else
            {
                throw new InvalidOperationException(string.Format("Error while trying to get customer password from CerberoSec: {0} - {1}",
                    response.ResponseResult.Result, response.ResponseResult.Message));
            }
            return pwd;
        }
        public string GetServicePasswordCerbero(CerberoServiceType serviceType, int serviceId)
        {
            string pwd = null;
            var serviceManager = new ServiceManager();
            var ipAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            var cerberoSecClient = serviceManager.GetCerberoSecService();
            CerberoSec.ResponseOfGetServicePasswordResponse response = new CerberoSec.ResponseOfGetServicePasswordResponse();
            CerberoSec.GetServicePasswordRequest servicePar = new CerberoSec.GetServicePasswordRequest();
            servicePar.Authorization = serviceManager.GetCommercialContractCerberoSecAuthorization();

            servicePar.IPRequest = ipAddress;
            servicePar.Data = new CerberoSec.GetServicePasswordRequestData
            {
                ServiceTypeID = (int)serviceType,
                externalServiceID = serviceId
            };

            response = cerberoSecClient.GetServicePasswordAsync(servicePar, ConfigurationManager.AppSettings.Get("SmsCerberoCompanyId").ToInt()).Result;

            if (response.ResponseResult.Success == true)
            {
                string password = "";

                var servicePasswords = response.ResponseData.ServicePassword;
                if (servicePasswords.Length > 1)
                {
                    password = !string.IsNullOrWhiteSpace(servicePasswords[1].passwordValue)
                        ? servicePasswords[1].passwordValue
                        : servicePasswords[0].passwordValue;
                }
                else if (servicePasswords.Length == 1)
                {
                    password = servicePasswords[0].passwordValue;
                }

                pwd = password;
            }
            else if (response.ResponseResult.Code != 1001) //1001 = Not Found
            {
                throw new InvalidOperationException(string.Format("Error while trying to get customer password from CerberoSec: {0} - {1}",
                    response.ResponseResult.Result, response.ResponseResult.Message));
            }
            return pwd;
        }

        public string GetServicePasswordCerberoConcatenation(CerberoServiceType serviceType, int serviceId)
        {
            string pwd = null;
            var serviceManager = new ServiceManager();
            var ipAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            var cerberoSecClient = serviceManager.GetCerberoSecService();
            CerberoSec.ResponseOfGetServicePasswordResponse response = new CerberoSec.ResponseOfGetServicePasswordResponse();
            CerberoSec.GetServicePasswordRequest servicePar = new CerberoSec.GetServicePasswordRequest();
            servicePar.Authorization = serviceManager.GetCommercialContractCerberoSecAuthorization();

            servicePar.IPRequest = ipAddress;
            servicePar.Data = new CerberoSec.GetServicePasswordRequestData
            {
                ServiceTypeID = (int)serviceType,
                externalServiceID = serviceId
            };

            response = cerberoSecClient.GetServicePasswordAsync(servicePar, ConfigurationManager.AppSettings.Get("SmsCerberoCompanyId").ToInt()).Result;

            if (response.ResponseResult.Success == true)
            {
                string password = "";

                var servicePasswords = response.ResponseData.ServicePassword;
                for (int i = 0; i < servicePasswords.Length; i++)
                {
                    password += servicePasswords[i].passwordValue;
                }

                pwd = password;
            }
            else if (response.ResponseResult.Code != 1001) //1001 = Not Found
            {
                throw new InvalidOperationException(string.Format("Error while trying to get customer password from CerberoSec: {0} - {1}",
                    response.ResponseResult.Result, response.ResponseResult.Message));
            }
            return pwd;
        }

        public List<Tuple<int, string>> GetServicePasswordsCerbero(CerberoServiceType serviceType, int serviceId)
        {
            List<Tuple<int, string>> pwds = null;
            var serviceManager = new ServiceManager();
            var ipAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            var cerberoSecClient = serviceManager.GetCerberoSecService();
            CerberoSec.ResponseOfGetServicePasswordResponse response = new CerberoSec.ResponseOfGetServicePasswordResponse();
            CerberoSec.GetServicePasswordRequest servicePar = new CerberoSec.GetServicePasswordRequest();
            servicePar.Authorization = serviceManager.GetCommercialContractCerberoSecAuthorization();

            servicePar.IPRequest = ipAddress;
            servicePar.Data = new CerberoSec.GetServicePasswordRequestData
            {
                ServiceTypeID = (int)serviceType,
                externalServiceID = serviceId
            };

            response = cerberoSecClient.GetServicePasswordAsync(servicePar, ConfigurationManager.AppSettings.Get("SmsCerberoCompanyId").ToInt()).Result;

            if (response.ResponseResult.Success == true)
            {
                pwds = new List<Tuple<int, string>>();
                var servicePasswords = response.ResponseData.ServicePassword;

                foreach (var pwd in servicePasswords)
                {
                    pwds.Add(new Tuple<int, string>(pwd.passwordType, pwd.passwordValue));
                }
            }
            else if (response.ResponseResult.Code != 1001) //1001 = Not Found
            {
                throw new InvalidOperationException(string.Format("Error while trying to get customer password from CerberoSec: {0} - {1}",
                    response.ResponseResult.Result, response.ResponseResult.Message));
            }
            return pwds;
        }

        private bool CreateServicePasswordCerbero(int externalServiceID, string pwd)
        {
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();
            CreateServiceRequest servicePar = new CreateServiceRequest();
            servicePar.IPRequest = GetLocalIPAddress();
            servicePar.serviceTypeID = ConfigurationManager.AppSettings.Get("SmsCerberoServiceTypeID").ToInt();
            servicePar.externalServiceID = externalServiceID;
            ServicePassword[] servicePasswords = new ServicePassword[1];
            servicePasswords[0] = new ServicePassword();
            servicePasswords[0].passwordType = ConfigurationManager.AppSettings.Get("SmsCerberoPasswordTypeID").ToInt();
            servicePasswords[0].passwordValue = pwd;
            servicePar.passwords = servicePasswords;
            var userPasswordResult = cerberoService.CreateServiceArubaAsync(servicePar).Result;

            if (userPasswordResult.ResponseResult.Success)
                return true;
            else
            {
                throw new Exception(string.Format("Cerbero method: PrepareRequestCerbero  faild: Code: {0}, Msg:{1}", userPasswordResult.ResponseResult.Code, userPasswordResult.ResponseResult.Message));
            }
        }

        public bool CreateServicePasswordCerbero(CerberoServiceType serviceType, int externalServiceID, string pwd)
        {
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();
            CreateServiceRequest servicePar = new CreateServiceRequest();
            servicePar.IPRequest = GetLocalIPAddress();
            servicePar.serviceTypeID = (int)serviceType;
            servicePar.externalServiceID = externalServiceID;
            ServicePassword[] servicePasswords = new ServicePassword[1];
            servicePasswords[0] = new ServicePassword();
            servicePasswords[0].passwordType = ConfigurationManager.AppSettings.Get("SmsCerberoPasswordTypeID").ToInt();
            servicePasswords[0].passwordValue = pwd;
            servicePar.passwords = servicePasswords;
            var userPasswordResult = cerberoService.CreateServiceArubaAsync(servicePar).Result;

            if (userPasswordResult.ResponseResult.Success)
                return true;
            else
            {
                throw new Exception(string.Format("Cerbero method: PrepareRequestCerbero  faild: Code: {0}, Msg:{1}", userPasswordResult.ResponseResult.Code, userPasswordResult.ResponseResult.Message));
            }
        }

        public bool CreateServicePasswordCerbero(CerberoServiceType serviceType, int externalServiceID, string[] pwds)
        {
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();
            CreateServiceRequest servicePar = new CreateServiceRequest();
            servicePar.IPRequest = GetLocalIPAddress();
            servicePar.serviceTypeID = (int)serviceType;
            servicePar.externalServiceID = externalServiceID;
            ServicePassword[] servicePasswords = new ServicePassword[pwds.Length];
            for (int i = 0; i < pwds.Length; i++)
            {
                servicePasswords[i] = new ServicePassword();
                servicePasswords[i].passwordType = i + 1;
                servicePasswords[i].passwordValue = pwds[i];
            }
            servicePar.passwords = servicePasswords;
            var userPasswordResult = cerberoService.CreateServiceArubaAsync(servicePar).Result;

            if (userPasswordResult.ResponseResult.Success)
                return true;
            else
            {
                throw new Exception(string.Format("Cerbero method: PrepareRequestCerbero  faild: Code: {0}, Msg:{1}", userPasswordResult.ResponseResult.Code, userPasswordResult.ResponseResult.Message));
            }
        }

        public bool DeleteServicePasswordCerbero(CerberoServiceType serviceType, int externalServiceId, int passwordType)
        {
            var serviceManager = new ServiceManager();
            var ipAddress = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName()).AddressList[0].ToString();
            var cerberoSecClient = serviceManager.GetCerberoSecService();
            CerberoSec.ResponseOfDeleteServiceResponse response = new CerberoSec.ResponseOfDeleteServiceResponse();
            CerberoSec.DeleteServiceRequest servicePar = new CerberoSec.DeleteServiceRequest();
            servicePar.Authorization = serviceManager.GetCommercialContractCerberoSecAuthorization();

            servicePar.IPRequest = ipAddress;
            servicePar.ExternalServiceID = externalServiceId;
            servicePar.ServiceTypeID = (int)serviceType;
            servicePar.PasswordTypeID = passwordType;
            servicePar.deletionType = CerberoSec.DeletionType.Physical;
            servicePar.CompanyId = 1;

            response = cerberoSecClient.DeleteServiceAsync(servicePar).Result;

            if (response.ResponseResult.Success == true)
            {
                return true;
            }
            else if (response.ResponseResult.Code != 1001) //1001 = Not Found
            {
                throw new InvalidOperationException($"Error while trying to delete password from CerberoSec: {response.ResponseResult.Result} - {response.ResponseResult.Message}");
            }
            return false;
        }

        private bool UpdateServicePasswordCerbero(int externalServiceID, string oldPwd, string newPwd)
        {
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();
            ResponseOfChangeServicePasswordResponse response = new ResponseOfChangeServicePasswordResponse();
            ChangeServicePasswordRequest servicePar = new ChangeServicePasswordRequest();
            servicePar.IPRequest = GetLocalIPAddress();

            servicePar.Data = new ChangeServicePasswordRequestData
            {
                ServiceTypeID = ConfigurationManager.AppSettings.Get("SmsCerberoServiceTypeID").ToInt(),
                ExternalServiceID = externalServiceID,
                PasswordNew = newPwd,
                PasswordOld = new ServicePassword
                {
                    passwordType = 1,
                    passwordValue = oldPwd
                }
            };
            if (!oldPwd.Equals(newPwd))
            {
                response = cerberoService.ChangeServicePasswordAsync(servicePar, ConfigurationManager.AppSettings.Get("SmsCerberoCompanyId").ToInt()).Result;
                if (response.ResponseResult.Success)
                {
                    return true;
                }
                else
                {
                    throw new Exception(string.Format("Cerbero method: PrepareRequestCerbero  faild: Code: {0}, Msg:{1}", response.ResponseResult.Code, response.ResponseResult.Message));
                }

            }
            else
            {
                return true;
            }

        }

        public bool UpdateServicePasswordCerbero(CerberoServiceType serviceType, int externalServiceID, string oldPwd, string newPwd)
        {
            var serviceManager = new ServiceManager();
            var cerberoService = serviceManager.GetCerberoService();
            ResponseOfChangeServicePasswordResponse response = new ResponseOfChangeServicePasswordResponse();
            ChangeServicePasswordRequest servicePar = new ChangeServicePasswordRequest();
            servicePar.IPRequest = GetLocalIPAddress();

            servicePar.Data = new ChangeServicePasswordRequestData
            {
                ServiceTypeID = (int)serviceType,
                ExternalServiceID = externalServiceID,
                PasswordNew = newPwd,
                PasswordOld = new ServicePassword
                {
                    passwordType = 1,
                    passwordValue = oldPwd
                }
            };
            if (!oldPwd.Equals(newPwd))
            {
                response = cerberoService.ChangeServicePasswordAsync(servicePar, ConfigurationManager.AppSettings.Get("SmsCerberoCompanyId").ToInt()).Result;
                if (response.ResponseResult.Success)
                {
                    return true;
                }
                else
                {
                    throw new Exception(string.Format("Cerbero method: PrepareRequestCerbero  faild: Code: {0}, Msg:{1}", response.ResponseResult.Code, response.ResponseResult.Message));
                }

            }
            else
            {
                return true;
            }

        }

        private static string GetLocalIPAddress()
        {
            try
            {
                IPHostEntry host;
                string localIP = "";
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        localIP = ip.ToString();
                        break;
                    }
                }
                return localIP;
            }
            catch
            {
                return "127.0.0.1";
            }
        }
        #endregion

        public int? GetIDSubAccountByUsernameMobyt(string usernameMobyt)
        {
            return dal.ArubaTechnorailContext.USP_SMS_GetIDSubAccountByUsernameMobyt(usernameMobyt).SingleOrDefault();
        }

        public List<Business.ReadModel.PAYMENT.PagamentiSDD> GetPagamentiSDD(int? iDPagamentoSDD = null, string endToEndSDDPaymentId = null, int? iDMandato = null, int? iDMultiordine = null, int? iDOrdine = null, int? iDPagamento = null, string state = null)
        {
            return dal.ArubaTechnorailContext.USP_GetPagamentiSDD(iDPagamentoSDD, endToEndSDDPaymentId, iDMandato, iDMultiordine, iDOrdine, iDPagamento, state)
                .Select(pagSdd => new Business.ReadModel.PAYMENT.PagamentiSDD
                {
                    IDPagamentoSDD = pagSdd.IDPagamentoSDD,
                    EndToEndSDDPaymentId = pagSdd.EndToEndSDDPaymentId,
                    IDMandato = pagSdd.IDMandato,
                    IDMultiordine = pagSdd.IDMultiordine,
                    IDOrdine = pagSdd.IDOrdine,
                    IDPagamento = pagSdd.IDPagamento,
                    State = pagSdd.State,
                    DueDate = pagSdd.DueDate,
                    ReceivedDate = pagSdd.ReceivedDate,
                    SubmittedDate = pagSdd.SubmittedDate,
                    PaidDate = pagSdd.PaidDate,
                    RejectedDate = pagSdd.RejectedDate,
                    CancelledDate = pagSdd.CancelledDate,
                    ErrorCode = pagSdd.ErrorCode,
                    ErrorMessage = pagSdd.ErrorMessage,
                }).ToList();

        }

        public List<AllineaSMSTrendooResult> PutSmsSubAccountUserData(string trendooHost, string trendooAdminUserName, string trendooAdminPassword, int idAnagrafica)
        {
            var listOfAllineaSMSTrendooResult = new List<AllineaSMSTrendooResult>();

            try
            {
                List<SMSServiceUser> ListOfSMSServicetoBeSend = dal.ArubaTechnorailContext.USP_SmsMobyt_GetSmsServicesByIdAnagrafica(idAnagrafica)
                .Select(pagSdd => new SMSServiceUser()
                {
                    IDAnagrafica = pagSdd.IDAnagrafica,
                    Email = pagSdd.Email,
                    Nome = pagSdd.Nome,
                    CognomeRS = pagSdd.CognomeRs,
                    CodiceFiscale = pagSdd.CodiceFiscale,
                    PartitaIVA = pagSdd.PartitaIva,
                    Indirizzo = pagSdd.Indirizzo,
                    Comune = pagSdd.Comune,
                    Cap = pagSdd.Cap,
                    Provincia = pagSdd.Pr,
                    Tel = pagSdd.Tel,
                    Cell = pagSdd.Cell,
                    IDSmsMobyt = pagSdd.IDSmsMobyt,
                    IDSubAccount = pagSdd.IDSubAccount,
                    LoginID = pagSdd.IDLogin,
                    UsernameMobyt = pagSdd.UsernameMobyt,
                    MailDiRegistrazione = pagSdd.MailDiRegistrazione,
                    Login = pagSdd.Login
                }).ToList();


                if (ListOfSMSServicetoBeSend == null || !ListOfSMSServicetoBeSend.Any())
                {
                    listOfAllineaSMSTrendooResult.Add(new AllineaSMSTrendooResult(success: true, hasUpdated: false, message: $"[PutSmsSubAccountUserData].[0] AllineaSMSTrendoo - IDAnagrafica={idAnagrafica} there is no data to align."));
                    return listOfAllineaSMSTrendooResult;
                }

                SmsRestConnection smsRestConnection = new SmsRestConnection(trendooHost, trendooAdminUserName, trendooAdminPassword);

                foreach (var smsService in ListOfSMSServicetoBeSend)
                {
                    try
                    {
                        Subaccount subaccount = null;

                        try
                        {
                            subaccount = smsRestConnection.GetSubaccount(smsService.IDSubAccount.Value);
                        }
                        catch (Exception ex)
                        {
                            throw new Exception($"[PutSmsSubAccountUserData].[10] Error. Something went wrong during the call to the GetSubaccount API. " +
                                $"IDAnagrafica={idAnagrafica} IDSmsMobyt={smsService.IDSmsMobyt} UsernameMobyt={smsService.UsernameMobyt} MailDiRegistrazione={smsService.MailDiRegistrazione} IDSubAccount={smsService.IDSubAccount} - Exception message ={ex?.Message}", ex);
                        }


                        Subaccount subaccountEdited = null;
                        bool isChanged = CheckChanges(subaccount, smsService, out subaccountEdited);
                        if (isChanged)
                        {
                            subaccountEdited.RegistrationEmail = null;

                            try
                            {
                                smsRestConnection.EditSubaccount(subaccountEdited);

                                listOfAllineaSMSTrendooResult.Add(new AllineaSMSTrendooResult(success: true, hasUpdated: true, message: $"[PutSmsSubAccountUserData].[20] AllineaSMSTrendoo Success - IDSmsMobyt={smsService.IDSmsMobyt} UsernameMobyt={smsService.UsernameMobyt} MailDiRegistrazione={smsService.MailDiRegistrazione} IDSubAccount={smsService.IDSubAccount}."));
                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"[PutSmsSubAccountUserData].[30] Error. Something went wrong during the call to the EditSubaccount API. " +
                                    $"IDAnagrafica={idAnagrafica} IDSmsMobyt={smsService.IDSmsMobyt} UsernameMobyt={smsService.UsernameMobyt} MailDiRegistrazione={smsService.MailDiRegistrazione} IDSubAccount={smsService.IDSubAccount} - Exception message ={ex?.Message}", ex);

                            }
                        }
                        else
                        {
                            listOfAllineaSMSTrendooResult.Add(new AllineaSMSTrendooResult(success: true, hasUpdated: false, message: $"[PutSmsSubAccountUserData].[40] AllineaSMSTrendoo - IDSmsMobyt={smsService.IDSmsMobyt} UsernameMobyt={smsService.UsernameMobyt} MailDiRegistrazione={smsService.MailDiRegistrazione} IDSubAccount={smsService.IDSubAccount} No changes detected."));
                        }
                    }
                    catch (Exception ex)
                    {
                        listOfAllineaSMSTrendooResult.Add(new AllineaSMSTrendooResult(success: false, hasUpdated: false, message: $"[PutSmsSubAccountUserData].[50] Error. {ex?.Message}"));
                    }
                }

                return listOfAllineaSMSTrendooResult;

            }
            catch (Exception ex)
            {
                listOfAllineaSMSTrendooResult.Add(new AllineaSMSTrendooResult(success: false, hasUpdated: false, message: $"[PutSmsSubAccountUserData].[60] Errore nell'allineamento dell'anagrafica verso Trendoo " + ex.ToString()));

                return listOfAllineaSMSTrendooResult;
            }
        }

        private bool CheckChanges(Subaccount subaccount, SMSServiceUser smsService, out Subaccount subaccountEdited)
        {
            subaccountEdited = new Subaccount();
            var subaccountStr = JsonConvert.SerializeObject(subaccount);
            subaccountEdited = JsonConvert.DeserializeObject<Subaccount>(subaccountStr);

            var Company_name = String.IsNullOrWhiteSpace(smsService.CognomeRS) ? "--" : smsService.CognomeRS;
            var Name = String.IsNullOrWhiteSpace(smsService.Nome) ? "--" : smsService.Nome;
            var Surname = String.IsNullOrWhiteSpace(smsService.CognomeRS) ? "--" : smsService.CognomeRS;
            var fiscalCode = String.IsNullOrWhiteSpace(smsService.CodiceFiscale) ? "--" : smsService.CodiceFiscale;
            if (String.IsNullOrWhiteSpace(smsService.Nome) && !String.IsNullOrWhiteSpace(smsService.PartitaIVA))
            {
                Surname = "--";
            }
            else
            {
                Company_name = "--";
            }

            subaccountEdited.Company_name = Company_name.Length > AllineaSMSTrendooConst.TrendooAddress_CompanyNameFieldlimit ? Company_name.Substring(0, AllineaSMSTrendooConst.TrendooAddress_CompanyNameFieldlimit) : Company_name;
            subaccountEdited.Name = Name.Length > AllineaSMSTrendooConst.TrendooName_SurnameFieldlimit ? Name.Substring(0, AllineaSMSTrendooConst.TrendooAddress_CompanyNameFieldlimit) : Name;
            subaccountEdited.Surname = Surname.Length > AllineaSMSTrendooConst.TrendooAddress_CompanyNameFieldlimit ? Surname.Substring(0, AllineaSMSTrendooConst.TrendooAddress_CompanyNameFieldlimit) : Surname;
            subaccountEdited.Email = smsService.Email;
            subaccountEdited.Fiscal_code = smsService.CodiceFiscale.Length > AllineaSMSTrendooConst.TrendooCity_Province_CFFieldlimit ? smsService.CodiceFiscale.Substring(0, AllineaSMSTrendooConst.TrendooCity_Province_CFFieldlimit) : smsService.CodiceFiscale;
            subaccountEdited.Vat_number = String.IsNullOrWhiteSpace(smsService.PartitaIVA) ? "--" : smsService.PartitaIVA;
            subaccountEdited.Address = smsService.Indirizzo.Length > AllineaSMSTrendooConst.TrendooAddress_CompanyNameFieldlimit ? smsService.Indirizzo.Substring(0, AllineaSMSTrendooConst.TrendooAddress_CompanyNameFieldlimit) : smsService.Indirizzo;
            subaccountEdited.City = smsService.Comune.Length > AllineaSMSTrendooConst.TrendooCity_Province_CFFieldlimit ? smsService.Comune.Substring(0, AllineaSMSTrendooConst.TrendooCity_Province_CFFieldlimit) : smsService.Comune;
            subaccountEdited.Zip = smsService.Cap.Length > AllineaSMSTrendooConst.TrendooZipCodeFieldlimit ? smsService.Cap.Substring(0, AllineaSMSTrendooConst.TrendooZipCodeFieldlimit) : smsService.Cap;
            subaccountEdited.Province = smsService.Provincia.Length > AllineaSMSTrendooConst.TrendooCity_Province_CFFieldlimit ? smsService.Provincia.Substring(0, AllineaSMSTrendooConst.TrendooCity_Province_CFFieldlimit) : smsService.Provincia;
            subaccountEdited.Mobile = string.IsNullOrEmpty(smsService.Cell) ? smsService.Tel : smsService.Cell;

            var subaccountEditedStr = JsonConvert.SerializeObject(subaccountEdited);

            return subaccountStr != subaccountEditedStr;

        }

        public List<PSD2DeviceAlert> GetPSD2DeviceAlerts(int companyId, string userName, string ipAddress, DTOEnums.PSD2AlertType alertType)
        {
            var cba = ServiceReferences.ServiceManager.Get_CBASEC_ServiceClient();
            var request = new ServiceReferences.CBASEC_ServiceReference.GetPSD2AlertByLogin_Request
            {
                Company_ID = companyId,
                Correlation_ID = Guid.NewGuid(),
                UserType_ID = 0,
                User_IPAddress = ipAddress,
                User_Login = userName,
                Alert_Type = MapPSD2AlertType(alertType)
            };
            var response = cba.GetPSD2AlertByLogin(request);

            if (!IsCBAResponseSuccessful(response.Result_Data))
                throw new InvalidOperationException(response.Result_Data.Message);


            List<PSD2DeviceAlert> list = new List<PSD2DeviceAlert>();

            if (response.Devices != null)
                foreach (var alert in response.Devices)
                {
                    list.Add(new PSD2DeviceAlert
                    {
                        DeviceId = alert.DeviceID,
                        DeviceType = MapCbaProvider(alert.Provider),
                        LastAuthenticateDate = alert.LastAuthenticationDate,
                        AlertType = MapPSD2AlertTypeToReadModel(alertType)
                    });
                }


            return list.Count > 0 ? list : null;
        }

        private bool IsCBAResponseSuccessful(ServiceReferences.CBASEC_ServiceReference.CBA_Result_Data resultData) => resultData.Success
                                                            || resultData.Code == (int)CbaAccountStatus.LoginNotExists || resultData.Code == (int)CbaAccountStatus.LoginDisabled;

        private ServiceReferences.CBASEC_ServiceReference.EnumPSD2AlertByLogin MapPSD2AlertType(DTOEnums.PSD2AlertType alertType)
        {
            switch (alertType)
            {
                case DTOEnums.PSD2AlertType.GrandFatheredOrOldChain:
                    return ServiceReferences.CBASEC_ServiceReference.EnumPSD2AlertByLogin.GrandFatheredOrOldChain;
                default:
                    throw new InvalidCastException(
                        string.Format("Unsupport mapping: {0}", Enum.GetName(typeof(DTOEnums.PSD2AlertType), alertType)));
            }
        }

        private PSD2AlertType MapPSD2AlertTypeToReadModel(DTOEnums.PSD2AlertType alertType)
        {
            switch (alertType)
            {
                case DTOEnums.PSD2AlertType.GrandFatheredOrOldChain:
                    return PSD2AlertType.GrandFatheredOrOldChain;
                default:
                    throw new InvalidCastException(
                        string.Format("Unsupport mapping: {0}", Enum.GetName(typeof(DTOEnums.PSD2AlertType), alertType)));
            }
        }

        private DeviceType MapCbaProvider(ServiceReferences.CBASEC_ServiceReference.Provider provider)
        {
            switch (provider)
            {
                case ServiceReferences.CBASEC_ServiceReference.Provider.SELLA:
                    return DeviceType.CreditCard;
                case ServiceReferences.CBASEC_ServiceReference.Provider.PAYPAL:
                    return DeviceType.PayPal;
                case ServiceReferences.CBASEC_ServiceReference.Provider.INGENICO:
                    return DeviceType.Ingenico;
                case ServiceReferences.CBASEC_ServiceReference.Provider.FABRICK:
                    return DeviceType.Sdd;
                default:
                    throw new InvalidCastException(string.Format("Unsupport mapping: {0}", Enum.GetName(typeof(ServiceReferences.CBASEC_ServiceReference.Provider), provider)));
            }
        }

        public List<ComplianceAGICOM> GetComplianceAGCOMData(int paymentYear, int? operationTimeoutSec = null)
        {
            int? originalTimeout = null;
            if (operationTimeoutSec.HasValue)
            {
                originalTimeout = dal.ArubaTechnorailContext.Database.CommandTimeout;
                dal.ArubaTechnorailContext.Database.CommandTimeout = operationTimeoutSec;
            }

            List<ComplianceAGICOM> result = null;
            try
            {
                result = dal.ArubaTechnorailContext.USP_Compliance_GetAGCOMData(paymentYear)
                .Select(s => new ComplianceAGICOM()
                {
                    AnnoFatturazione = s.AnnoFatturazione,
                    CodiceCatastale = s.CodiceCatastale,
                    CodiceFiscale = s.CodiceFiscale,
                    CognomeRs = s.CognomeRs,
                    ComuneAnagrafica = s.ComuneAnagrafica,
                    ComuneNascita = s.ComuneNascita,
                    DataAttivazione = s.DataAttivazione,
                    DataNascita = s.DataNascita,
                    DescrizioneUtente = s.DescrizioneUtente,
                    FatturatoSenzaIva = s.FatturatoSenzaIva,
                    IDRisorsa = s.IDRisorsa,
                    IndirizzoAttivazione = s.IndirizzoAttivazione,
                    Nome = s.Nome,
                    ProvinciaAnagrafica = s.ProvinciaAnagrafica,
                    ProvinciaNascita = s.ProvinciaNascita,
                    Sesso = s.Sesso,
                    IDTipoUtente = (SubjectLegalType?)s.IDTipoUtente
                }).ToList();
            }
            finally
            {
                if (operationTimeoutSec.HasValue)
                {
                    dal.ArubaTechnorailContext.Database.CommandTimeout = originalTimeout;
                }
            }

            return result;
        }

        #region VDSOpenStack

        #region Cloud Web Api interface
        public WsAdminClient GetCloudVDSOpenStackWsAdminInstance(WsAdminClient wsAdminService = null)
        {
            if (wsAdminService == null || VDSOS_CDM.ValidateAdminToken)
            {
                wsAdminService = new ServiceManager().GetWsAdminServiceByConfigSection(VDSOS_CDM.CfgKeyPrefix, true, wsAdminService?.ClientCredentials.UserName.Password);

            }
            return wsAdminService;
        }

        public WsEndUserClient GetCloudVDSOpenStackWsEndUserInstance(int customerUserId, string customerUsername, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            return new ServiceManager().GetWsEndUserServiceByWsAdmin(wsAdminService, customerUserId, customerUsername, null, VDSOS_CDM.CfgKeyPrefix, wsAdminService?.ClientCredentials.UserName.Password, VDSOS_CDM.ValidateAdminToken, ipAddress);
        }

        /// <summary>
        /// Check if exists ARUSD user (returns UserName and UserId, pwd will be a token returned by a given call carried on each WSEndUser api calling)
        /// </summary>
        /// <param name="login"></param>
        /// <param name="wsAdminService"></param>
        /// <returns></returns>
        public ReadModels.CloudUser GetCloudVDSOpenStackUserByLogin(string login, WsAdminClient wsAdminService = null)
        {
            wsAdminService = GetCloudVDSOpenStackWsAdminInstance(wsAdminService);
            return wsAdminInterface.GetCloudUserByLogin(wsAdminService, login, VDSOS_CDM.CompanyId).SingleOrDefault(usr => usr.Status != CloudUserStatus.Deleted);
        }

        /// <summary>
        /// Returns Cloud OpenStack servers info list available in the pricelist for the Virtual Dedicated Servers (VDS) - OpenStack
        /// </summary>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService">used to retrieve customer authentication token</param>
        /// <returns></returns>
        public List<ReadModels.CloudOpenStackInfo> GetCloudVDSOpenStackInfo(int customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.GetOpenStackInfo(VDSOS_CDM.LanguageId);
        }

        /// <summary>
        /// Returns Cloud VM Operating Systems templates list available in the pricelist for the Virtual Dedicated Servers (VDS) - OpenStack PRO
        /// </summary>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService"></param>
        /// <returns></returns>
        public List<ReadModels.CloudHypervisorTemplate> GetCloudVDSOpenStackOSTemplates(int customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.GetHypervisorDetails(ServiceReferences.CloudWsEndUser.HypervisorTypes.OpenStackPro);
        }

        //GetServerNetMetrics  --> returns traffic info to/from the server    //TODO 00 ciro: GetCloudVDSOpenStackNetMetrics - To be tested
        public ReadModels.CloudOpenStackNetMetrics GetCloudVDSOpenStackNetMetrics(int cloudServerId, DateTime? startDate, DateTime? endDate, int customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var result = new ReadModels.CloudOpenStackNetMetrics();
            result.ServerId = cloudServerId;
            result.Metrics = new List<ReadModels.CloudOpenStackNetMetric>();

            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            var metrics = wsEndUserInterface.GetServerNetMetrics(cloudServerId, startDate, endDate);

            result.ServerUniqueName = metrics.Item1;

            foreach (var metric in metrics.Item2)
            {
                result.Metrics.Add(new ReadModels.CloudOpenStackNetMetric
                {
                    KbpsIn = metric.NetKbpsIn,
                    KbpsOut = metric.NetKbpsOut,
                    Time = metric.Time
                });
            }

            return result;
        }


        /// <summary>
        /// Request to Cloud to launch a job to create an url in order to allow user to access to the server from web browser
        /// </summary>
        /// <param name="cloudServerId">Cloud virtual machine id</param>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService"></param>
        /// <param name="ipAddress"></param>
        /// <returns>the request id</returns>
        public ReadModels.VDSOpenStackRequestRemoteAccessUrlResult RequestCloudVDSOpenStackRemoteAccessURl(int cloudServerId, int customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return new VDSOpenStackRequestRemoteAccessUrlResult
            {
                RequestId = wsEndUserInterface.RequestRemoteAccessUrl(cloudServerId).Value
            };
        }

        /// <summary>
        /// Returns an url, created by a job requested previously, to allow user to access by remote desktop to the server from web browser
        /// </summary>
        /// <param name="cloudRequestId">the request id of the job that has been launched to create the url</param>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        /// <remarks>if VDSOpenStackGetRemoteAccessUrlResult.Completed is false the url has not been created and need further requests</remarks>
        public ReadModels.VDSOpenStackGetRemoteAccessUrlResult GetCloudVDSOpenStackRemoteAccessURl(int cloudRequestId, int customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            var result = wsEndUserInterface.GetRemoteAccessUrlAsyncResponse(cloudRequestId);

            return new VDSOpenStackGetRemoteAccessUrlResult
            {
                Completed = result.JobCompleted,
                Url = result.Uri?.AbsoluteUri
            };
        }

        /// <summary>
        /// Returns from Cloud an OpenStack server
        /// </summary>
        /// <param name="cloudServerId"></param>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService"></param>
        /// <returns></returns>
        public ReadModels.CloudOpenStackServerDetails GetCloudVDSOpenStackServerDetails(int cloudServerId, int customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.GetOpenStackServerDetails(cloudServerId);
        }

        /// <summary>
        /// Returns server current status on cloud by through a WsEndUsers.GetServerDetails api call
        /// </summary>
        /// <param name="cloudServerId"></param>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService"></param>
        /// <returns></returns>
        public ReadModels.Enums.VDSOpenStackServerStatus GetCloudVDSOpenStackServerStatus(int cloudServerId, int customerUserId, string customerUsername, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            var cloudServer = wsEndUserInterface.GetOpenStackServerDetails(cloudServerId);
            if (cloudServer == null)
            {
                throw new InvalidOperationException($"GetCloudVDSOpenStackServerStatus failed: server id {cloudServerId} not found on Cloud systems.");
            }

            //getjobs --> if a start/shut-off job is in waiting or running status then set server status accordingly
            var jobs = cloudServer.ActiveJobs;
            if (jobs != null && jobs.Count > 0)
            {

                if (jobs.Any(job => job.JobType == (ReadModels.WsEndUser.Enums.CloudJobType)VDSOpenStackJobType.ServerStart))
                {
                    return VDSOpenStackServerStatus.StartingJobRunning;
                }

                if (jobs.Any(job => job.JobType == (ReadModels.WsEndUser.Enums.CloudJobType)VDSOpenStackJobType.ServerStop))
                {
                    return VDSOpenStackServerStatus.StoppingJobRunning;
                }
            }


            return (VDSOpenStackServerStatus)Enum.Parse(typeof(VDSOpenStackServerStatus), cloudServer.ServerStatus.ToString());
        }


        /// <summary>
        /// Returns the status for a given job status, or null if job was not found.
        /// </summary>
        /// <param name="jobId"></param>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="cloudServerId"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService"></param>
        /// <returns>VDSOpenStackJobStatus | null => not found)</returns>
        public VDSOpenStackJobStatus? GetCloudVDSOpenStackJobStatus(int jobId, int customerUserId, string customerUsername, int? cloudServerId = null, string ipAddress = null, DateTime? from = null, DateTime? to = null, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, bool getLast24HoursLogs = true)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            var jobs = wsEndUserInterface.GetCurrentJobs();

            if (jobs != null && jobs.Count > 0)
            {
                var job = jobs.FirstOrDefault(j => j.JobId == jobId);
                if (job != null)
                {
                    return (VDSOpenStackJobStatus)Enum.Parse(typeof(VDSOpenStackJobStatus), job.Status.ToString());
                }
            }

            var logs = wsEndUserInterface.GetLogs(cloudServerId, from, to, getLast24HoursLogs);

            if (logs != null && logs.Count > 0)
            {
                var log = logs.FirstOrDefault(l => l.JobId == jobId);
                if (log != null)
                {
                    return (VDSOpenStackJobStatus)Enum.Parse(typeof(VDSOpenStackJobStatus), log.Status.ToString());
                }
            }

            return null;
        }

        /// <summary>
        /// Returns the status for a given job matched by its type and the serverId, or null if job was not found.
        /// </summary>
        /// <param name="cloudServerId"></param>
        /// <param name="jobType"></param>
        /// <param name="customerUserId"></param>
        /// <param name="customerUsername"></param>
        /// <param name="from"></param>
        /// <param name="to"></param>
        /// <param name="wsEndUserClient"></param>
        /// <param name="wsAdminService"></param>
        /// <param name="checkLastJobStatus">allows to check the status of the last job executed (as appears in the ordered by time logs list) when the jobid is not known</param>
        /// <param name="checkRunningJobs">allows to include/exclude GetJobs api call to get the job status (for instance in order to know only the status of terminated jobs)</param>
        /// <returns></returns>
        public ReadModels.VDSOpenStackJobStatusInfo GetCloudVDSOpenStackJobStatus(int cloudServerId, VDSOpenStackJobType jobType, int customerUserId, string customerUsername, string ipAddress = null, DateTime? from = null, DateTime? to = null, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, bool checkLastJobStatus = false, bool checkRunningJobs = true, bool getLast24HoursLogs = true)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            if (checkRunningJobs)
            {
                var jobs = wsEndUserInterface.GetCurrentJobs();

                if (jobs != null && jobs.Count > 0)
                {
                    var job = jobs.FirstOrDefault(j => j.ServerId == cloudServerId && j.OperationName == GetCloudVDSOpenStackOperationName(jobType));
                    if (job != null)
                    {
                        return new VDSOpenStackJobStatusInfo
                        {
                            JobId = job.JobId,
                            JobStatus = (VDSOpenStackJobStatus)Enum.Parse(typeof(VDSOpenStackJobStatus), job.Status.ToString())
                        };
                    }
                }
            }

            var logs = wsEndUserInterface.GetLogs(cloudServerId, from, to, getLast24HoursLogs);

            if (logs != null && logs.Count > 0)
            {
                ServiceReferences.CloudWsEndUser.Log log = null;
                if (checkLastJobStatus)
                {
                    log = logs.OrderByDescending(l => l.LogDate).FirstOrDefault();
                }
                else
                {
                    log = logs.OrderByDescending(l => l.LogDate).FirstOrDefault(l => l.OperationName == GetCloudVDSOpenStackOperationName(jobType));
                }
                if (log != null && log.OperationName == GetCloudVDSOpenStackOperationName(jobType))
                {
                    return new VDSOpenStackJobStatusInfo
                    {
                        JobId = log.JobId,
                        JobStatus = (VDSOpenStackJobStatus)Enum.Parse(typeof(VDSOpenStackJobStatus), log.Status.ToString())
                    };
                }
            }

            return null;
        }

        public List<ServiceReferences.CloudWsEndUser.Log> GetCloudVDSOpenStackLogs(int customerUserId, string customerUsername, int? cloudServerId = null, DateTime? from = null, DateTime? to = null, WsEndUserClient wsEndUserClient = null, WsAdminClient wsAdminService = null, bool getLast24HoursLogs = true, string ipAddress = null)
        {
            var wsEndUserInterface = new CloudWsEndUserInterface(wsAdminService, wsEndUserClient, customerUserId, customerUsername, VDSOS_CDM.ValidateCustomerToken, VDSOS_CDM.CfgKeyPrefix, VDSOS_CDM.ValidateAdminToken, ipAddress);

            return wsEndUserInterface.GetLogs(cloudServerId, from, to, getLast24HoursLogs);
        }

        public string GetCloudVDSOpenStackOperationName(VDSOpenStackJobType jobType)
        {
            return CloudWsEndUserInterface.GetCloudJobTypeOperationName((ReadModels.WsEndUser.Enums.CloudJobType)jobType);
        }
        #endregion Cloud Web Api interface

        /// <summary>
        /// Retrieves already paid servers that have to be provisioned yet
        /// </summary>
        /// <param name="numMaxToPick"></param>
        /// <param name="numMaxRetry"></param>
        /// <returns></returns>
        public List<VDSOpenStackPendingProvisioning> GetVDSOpenStackPendingsToBeProvisioned(int numMaxToPick, int numMaxRetry)
        {
            return GetVDSOpenStackPendingProvisionings(numMaxToPick, numMaxRetry, VDSOpenStackPendingProvisioningType.Activation, VDSOpenStackPendingPaymentState.PaidOrders);
        }

        /// <summary>
        /// Retrieves all servers to be deprovisioned
        /// </summary>
        /// <param name="numMaxToPick"></param>
        /// <param name="numMaxRetry"></param>
        /// <returns></returns>
        public List<VDSOpenStackPendingProvisioning> GetVDSOpenStackPendingsToBeDeprovisioned(int numMaxToPick, int numMaxRetry)
        {
            return GetVDSOpenStackPendingProvisionings(numMaxToPick, numMaxRetry, VDSOpenStackPendingProvisioningType.Delete, VDSOpenStackPendingPaymentState.PaidOrders);
        }

        /// <summary>
        /// Retrieves all paid servers to be activated, deleted or upgraded
        /// </summary>
        /// <param name="numMaxToPick"></param>
        /// <param name="numMaxRetry"></param>
        /// <returns></returns>
        public List<VDSOpenStackPendingProvisioning> GetVDSOpenStackAllPaidPendings(int numMaxToPick, int numMaxRetry)
        {
            return GetVDSOpenStackPendingProvisionings(numMaxToPick, numMaxRetry, VDSOpenStackPendingProvisioningType.AllTypes, VDSOpenStackPendingPaymentState.PaidOrders);
        }


        /// <summary>
        /// Retrieves all servers that need to be provisioned and/or deprovisioned
        /// </summary>
        /// <param name="numMaxToPick"></param>
        /// <param name="numMaxRetry"></param>
        /// <param name="provisioningType">to be provisioned or deprov</param>
        /// <param name="paymentState">paid or unpaid servers' orders</param>
        /// <returns></returns>
        public List<VDSOpenStackPendingProvisioning> GetVDSOpenStackPendingProvisionings(
            int numMaxToPick,
            int numMaxRetry,
            VDSOpenStackPendingProvisioningType provisioningType = VDSOpenStackPendingProvisioningType.AllTypes,
            VDSOpenStackPendingPaymentState paymentState = VDSOpenStackPendingPaymentState.AllStates)
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetVDSOpenStackPendingProvisionings(numMaxToPick, numMaxRetry, (int)provisioningType, (int)paymentState)
                .Select(p => new VDSOpenStackPendingProvisioning()
                {
                    PendingVDSOpenStackProvisioningId = p.IDServerDedicati_VDSOpenStack_Provisioning,
                    ProvisioningType = (VDSOpenStackPendingProvisioningType)p.TipoProvisioning,

                    OrderId = p.IDOrdine,
                    ServerId = p.IDServerDedicato,
                    ServerName = p.NomeServer,
                    IDLogin = p.IDLogin,
                    ArubaLogin = p.ArubaLogin,
                    Email = p.Email,
                    CloudBackupUrl = p.CloudBackupUrl,
                    CloudBackupUsername = p.CloudBackupUsername,
                    ArubaProducts = Newtonsoft.Json.JsonConvert.DeserializeObject<List<VDSOpenStackPendingProvisioning.ArubaProduct>>(p.ProductCodes),

                    JobId = p.JobId,
                    CloudServerId = p.CloudServerId,
                    Secret = p.Terces

                }).ToList();
        }

        public List<VDSOpenStackPendingProvisioning> GetVDSOpenStackActivatePendingProvisionings_ForCancelledOrders(int numMaxToPick, int numMaxRetry)
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetVDSOpenStackPendings_ForCancelledOrders(numMaxToPick, numMaxRetry)
                .Select(p => new VDSOpenStackPendingProvisioning
                {

                    PendingVDSOpenStackProvisioningId = p.IDServerDedicati_VDSOpenStack_Provisioning,
                    ProvisioningType = VDSOpenStackPendingProvisioningType.Activation,

                    OrderId = p.IDOrdine,
                    ServerId = p.IDServerDedicato,
                    ServerName = p.NomeServer,
                    IDLogin = p.IDLogin,
                    ArubaLogin = p.ArubaLogin

                }).ToList();
        }

        public ReadModels.VDSOpenStackGetServerNetMetricsResult VDSOpenStackGetServerNetMetrics(int dedicatedServerId, DateTime? startDate = null, DateTime? endDate = null, string ipAddress = null)
        {
            var netMetrics = new VDSOpenStackGetServerNetMetricsResult
            {
                ServerId = dedicatedServerId,
                Metrics = new List<VDSOpenStackNetMetric>()
            };

            var vdsDetails = GetValidVDSOpenStackServerDetails(dedicatedServerId);

            var result = GetCloudVDSOpenStackNetMetrics(vdsDetails.CloudServerId.Value, startDate, endDate, vdsDetails.CloudUserId.Value, vdsDetails.CloudUsername, null, null, ipAddress);
            if (result != null)
            {
                foreach (var metric in result.Metrics)
                {
                    netMetrics.Metrics.Add(new VDSOpenStackNetMetric
                    {
                        KbpsIn = metric.KbpsIn ?? 0,
                        KbpsOut = metric.KbpsOut ?? 0,
                        Time = metric.Time
                    });
                }
            }

            return netMetrics;
        }

        /// <summary>
        /// Requests to Cloud an url to access its server by dedicated server id and receive from Cloud a request ID
        /// </summary>
        /// <param name="dedicatedServerId"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        public ReadModels.VDSOpenStackRequestRemoteAccessUrlResult VDSOpenStackRequestRemoteAccessUrl(int dedicatedServerId, string ipAddress = null)
        {
            var vdsDetails = GetValidVDSOpenStackServerDetails(dedicatedServerId);

            return RequestCloudVDSOpenStackRemoteAccessURl(vdsDetails.CloudServerId.Value, vdsDetails.CloudUserId.Value, vdsDetails.CloudUsername, null, null, ipAddress);
        }

        /// <summary>
        /// Requests to Cloud an url to access its server by dedicated server id and receive from Cloud a request ID
        /// </summary>
        /// <param name="dedicatedServerId"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        public ReadModels.VDSOpenStackGetRemoteAccessUrlResult VDSOpenStackGetRemoteAccessUrl(int dedicatedServerId, int cloudRequestId, string ipAddress = null)
        {
            var vdsDetails = GetValidVDSOpenStackServerDetails(dedicatedServerId);

            return GetCloudVDSOpenStackRemoteAccessURl(cloudRequestId, vdsDetails.CloudUserId.Value, vdsDetails.CloudUsername, null, null, ipAddress);
        }

        /// <summary>
        /// Returns server current status on Cloud
        /// </summary>
        /// <param name="dedicatedServerId"></param>
        /// <returns></returns>
        public ReadModels.VDSOpenStackGetServerStatusResult VDSOpenStackGetServerStatus(int dedicatedServerId, string ipAddress = null)
        {
            var vdsDetails = GetValidVDSOpenStackServerDetails(dedicatedServerId);

            var status = GetCloudVDSOpenStackServerStatus(vdsDetails.CloudServerId.Value, vdsDetails.CloudUserId.Value, vdsDetails.CloudUsername, null, null, ipAddress);

            return new VDSOpenStackGetServerStatusResult
            {
                Status = status
            };
        }

        /// <summary>
        /// Returns a valid vds openstack server from Dedicated Server db or throws an invalid operation exception
        /// </summary>
        /// <param name="dedicatedServerId"></param>
        /// <returns></returns>
        public VDSOpenStackServerDetails GetValidVDSOpenStackServerDetails(int dedicatedServerId)
        {

            var vdsDetails = GetVDSOpenStackServerDetails(dedicatedServerId);
            if (vdsDetails == null)
            {
                throw new InvalidOperationException($"Invalid VDS OpenStack server {dedicatedServerId}: server doesn't exists.");
            }
            if (!vdsDetails.CloudServerId.HasValue)
            {
                throw new InvalidOperationException($"Invalid VDS OpenStack server {dedicatedServerId}: server not evaded.");
            }

            return vdsDetails;
        }


        /// <summary>
        /// Returns VDS OpenStack server details from Dedicated Server db, or null if the server was not found.
        /// </summary>
        /// <param name="dedicatedServerId"></param>
        /// <returns></returns>
        private ReadModels.VDSOpenStackServerDetails GetVDSOpenStackServerDetails(int dedicatedServerId)
        {
            var vdsDetails = dal.ArubaTechnorailContext.USP_DedicatedServers_GetVDSOpenStackDetail(dedicatedServerId).FirstOrDefault();

            if (vdsDetails != null)
            {

                return new VDSOpenStackServerDetails
                {
                    IDServerDedicato = vdsDetails.IDServerDedicato,
                    CloudDatacenterId = vdsDetails.CloudDatacenterId,
                    CloudServerId = vdsDetails.CloudServerId,
                    CloudServerName = vdsDetails.CloudServerName,
                    CloudServerUniqueName = vdsDetails.CloudServerUniqueName,
                    CloudServerIPAddress = vdsDetails.CloudServerIPAddress,
                    CloudUsername = vdsDetails.CloudUsername,
                    CloudUserId = vdsDetails.CloudUserid,
                    FlavorId = vdsDetails.IdArtFlavor,
                    ArubaUserName = vdsDetails.ArubaUserName
                };
            }
            return null;
        }

        public Dictionary<string, string> GetVDSOpenStackMappings(string productCode = null)
        {
            var mappings = new Dictionary<string, string>();

            var dbMappings = dal.ArubaTechnorailContext.USP_DedicatedServers_GetVDSOpenStackMappings(productCode).ToList();
            foreach (var dbMapping in dbMappings)
            {
                mappings.Add(dbMapping.SDProductCode, dbMapping.CloudProductIdCode);
            }

            return mappings;
        }


        /// <summary>
        /// Returns VDS OpenStack server info from Dedicated Server db with also status info retrived from Cloud, or null if the server was not found.
        /// </summary>
        /// <param name="dedicatedServerId"></param>
        /// <param name="retrieveStatus">executes a GetServerDetails api call to retrieve server status info</param>
        /// <returns></returns>
        /// <remarks>This method returns null, so it is possible use it in conjunction with other servers types retrieving methods in order to match the exact server type.</remarks>
        private ReadModels.VDSOpenStackServerResult GetVDSOpenStackServerResult(int dedicatedServerId, bool retrieveStatus = true, string ipAddress = null)
        {
            var vdsDetails = dal.ArubaTechnorailContext.USP_DedicatedServers_GetVDSOpenStackDetail(dedicatedServerId).FirstOrDefault();

            if (vdsDetails != null)
            {

                VDSOpenStackServerStatus status = VDSOpenStackServerStatus.None;
                if (retrieveStatus && vdsDetails.CloudServerId.HasValue)
                {

                    status = GetCloudVDSOpenStackServerStatus(vdsDetails.CloudServerId.Value, vdsDetails.CloudUserid.Value, vdsDetails.CloudUsername, null, null, ipAddress);
                }

                return new VDSOpenStackServerResult
                {
                    IDServerDedicato = vdsDetails.IDServerDedicato,
                    CloudServerName = vdsDetails.CloudServerName,
                    CloudServerIPAddress = vdsDetails.CloudServerIPAddress,
                    ArubaUserName = vdsDetails.ArubaUserName,
                    CloudServerStatus = status,
                };
            }
            return null;
        }

        public List<USP_DedicatedServers_GetVDSOpenStackServersToBeDeprovisioned_Result> GetVDSOpenStackServersToBeDeprovisioned()
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetVDSOpenStackServersToBeDeprovisioned()?.ToList();
        }
        #endregion VDSOpenStack

        public List<CustomerDomainsResponse> GetCustomerDomains()
        {
            var access_token = GetKeyKloakAccessToken_HedApi();
            var ownerDomains = new List<CustomerDomainsResponse>();
            if (access_token != null && UserContext.IDAnagraficaTechnorail.HasValue)
            {
                var hostingHedDomainsBaseUrl = ConfigurationManager.AppSettings["Hosting.Hed.Domains.ApiBaseUrl"];
                var hostingHedDomainsInterface = new HostingHedDomainsInterface(hostingHedDomainsBaseUrl, access_token);
                ownerDomains = hostingHedDomainsInterface.GetOwnerDomains(UserContext.IDAnagraficaTechnorail.Value);
            }
            return ownerDomains;
        }

        public CustomerDomainsAlignResponse CustomerDomainsAlign(List<CustomerDomainsResponse> customerDomains)
        {
            var access_token = GetKeyKloakAccessToken_HedApi();
            var domainsAlignResponse = new CustomerDomainsAlignResponse();
            if (access_token != null && UserContext.IDAnagraficaTechnorail.HasValue)
            {
                var hostingHedDomainsBaseUrl = ConfigurationManager.AppSettings["Hosting.Hed.Domains.ApiBaseUrl"];
                var hostingHedDomainsInterface = new HostingHedDomainsInterface(hostingHedDomainsBaseUrl, access_token);
                domainsAlignResponse = hostingHedDomainsInterface.OwnerDomainsAlign(customerDomains);
            }
            return domainsAlignResponse;
        }

        private string GetKeyKloakAccessToken_HedApi()
        {
            string keyCloakClientId = ConfigurationManager.AppSettings["OtpService.KeyCloak.ClientId.HedApi"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings["OtpService.KeyCloak.ClientSecret.HedApi"];
            return GetKeyKloakAccessToken_WithClientCredentials(keyCloakClientId, keyCloakClientSecret);
        }

        private string GetKeyKloakAccessToken_WithClientCredentials(string keyCloakClientId, string keyCloakClientSecret)
        {
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings["OtpService.KeyCloak.ApiBaseUrl"];
            var keykloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);

            return keykloakInterface.GetAccessToken();
        }

        public PECGetTitolareDataResponse GetAccountDataPec(string codiceFiscale = null, string PartitaIva = null, string idRiv = null)
        {
            PECGetTitolareDataResponse response = new PECGetTitolareDataResponse();
            try
            {
                var ipAddr = ArubaMessageBrokerDal.GetLocalIPAddress();
                var pecProvisioningInterface = GetPecProvisioningInterface();
                var resultGetAccountData = pecProvisioningInterface.GetTitolareData(ipAddr, codiceFiscale, PartitaIva, idRiv);
                response = resultGetAccountData;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }
        public PECTitolareDataResponseCode SetAccountDataPecById(PECTitolareData data)
        {
            PECTitolareDataResponseCode response = new PECTitolareDataResponseCode();
            try
            {
                var ipAddr = ArubaMessageBrokerDal.GetLocalIPAddress();
                var pecProvisioningInterface = GetPecProvisioningInterface();
                var resultGetAccountData = pecProvisioningInterface.SetTitolareDataById(ipAddr, data);
                response = resultGetAccountData;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }
        public PECTitolareDataResponseCode SetAccountDataPecByIdMovingMailbox(PECTitolareData data)
        {
            PECTitolareDataResponseCode response = new PECTitolareDataResponseCode();
            try
            {
                var ipAddr = ArubaMessageBrokerDal.GetLocalIPAddress();
                var pecProvisioningInterface = GetPecProvisioningInterface();
                var resultGetAccountData = pecProvisioningInterface.SetTitolareByIdMovingMailboxData(ipAddr, data);
                response = resultGetAccountData;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return response;
        }

        private PECProvisioningInterface GetPecProvisioningInterface()
        {
            var pecProvisioningApiProxyUrl = ConfigurationManager.AppSettings["RequestDataNoAuth.PECProvisioning.ApiProxyUrl"];
            var pecProvisioningAdminUser = ConfigurationManager.AppSettings["RequestDataNoAuth.PECProvisioning.AdminUser"];
            var pecProvisioningAdminPswr = ConfigurationManager.AppSettings["RequestDataNoAuth.PECProvisioning.AdminPswd"];

            var pecProvisioningInterface = new PECProvisioningInterface(pecProvisioningApiProxyUrl, pecProvisioningAdminUser, pecProvisioningAdminPswr);
            return pecProvisioningInterface;
        }

        public List<FiberServiceTechnorailRevertedSddOrder> GetFiberRevertedSddOrders()
        {
            return dal.ArubaTechnorailContext.USP_Fiber_GetRevertedSddOrders().Select(orderData => new FiberServiceTechnorailRevertedSddOrder
            {
                OrderId = orderData.IDOrdine,
                ServiceId = orderData.IDCollegamento.Value,
                CustomerId = orderData.IDAnagrafica.Value,
                RejectedDate = orderData.RejectedDate.Value
            }).ToList();
        }
        public List<SmsProfileWithEnableAutoRecharge> GetSmsProfilesWithEnableAutoRecharge()
        {
            return dal.ArubaTechnorailContext.USP_SMS_GetSmsProfilesWithEnableAutoRecharge()
                .Select(profile => new SmsProfileWithEnableAutoRecharge
                {
                    IdSmsProfile = profile.IDSmsProfile,
                    Login = profile.Login
                }).ToList();
        }

        public List<SmsProfileOfNaturalPerson> GetSmsProfilesOfPhisicalPerson()
        {
            return dal.ArubaTechnorailContext.USP_SMS_GetSmsProfilesOfNaturalPerson()
                .Select(profile => new SmsProfileOfNaturalPerson
                {
                    IdSmsMobyt = profile.IdSmsMobyt,
                    IdSubAccount = profile.IdSubAccount,
                    IsTrendoo = profile.IsTrendoo,
                    LastClearCreditDate = profile.LastClearCreditDate,
                    MobytIdentifier = profile.MobytIdentifier,
                    ProfileName = profile.ProfileName
                }).ToList();

        }
        public DomainDetail GetDomainDetail(string domainName)
        {
            return dal.ArubaTechnorailContext.USP_Domain_GetDomainByName(domainName).
                 Select(domain => new DomainDetail
                 {
                     DomainId = domain.DomainId,
                     DomainName = domain.DomainName,
                     ServiceArticleId = domain.ServiceArticleId ?? 0
                 }).FirstOrDefault();
        }

        public List<Office365WithEnableAutoRecharge> GetOffice365WithEnableAutoRecharge()
        {
            return dal.ArubaTechnorailContext.USP_Office365_GetOffice365WithEnableAutoRecharge()
                .Select(profile => new Office365WithEnableAutoRecharge
                {
                    IdOffice365 = profile.LicenseId.Value,
                    Login = profile.Login
                }).ToList();
        }

        
        }

 


}
