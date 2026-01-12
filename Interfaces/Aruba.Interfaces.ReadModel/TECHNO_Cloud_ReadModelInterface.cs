using Aruba.Business.DTO.TECHNORAIL.Cloud.XmlParameters;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.WsAdminService;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Cloud = Aruba.Interfaces.Cloud;
using CloudComputing = Aruba.Business.ReadModel.CloudComputing;
using CloudCoupon = Aruba.Business.ReadModel.CloudCoupon;
using CloudDiscount = Aruba.Business.ReadModel.CloudDiscount;
using CloudOrder = Aruba.Business.ReadModel.CloudOrder;
using CloudOrderItemDetail = Aruba.Business.ReadModel.CloudOrderItemDetail;
using CloudFlexibleContract = Aruba.Business.ReadModel.CloudFlexibleContract;
using UsersWithoutAutorecharge = Aruba.Business.ReadModel.UsersWithoutAutorecharge;
using DTO = Aruba.Business.DTO;
using XML = Aruba.Interfaces.Cloud.XMLParameters;
using Aruba.ServiceReferences.WsAdminMaster;
using System.Data.Entity.Infrastructure;
using Aruba.Interfaces.Common.Extensions;

namespace Aruba.Interfaces.ReadModel
{
    public class TECHNO_CLOUD_ReadModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL dal = new ArubaTechnorailDAL();
        private Cloud.WsAdminReadInterface wsAdminInterface = new Cloud.WsAdminReadInterface();

        public TECHNO_CLOUD_ReadModelInterface(UserContext userContext) : base(userContext) { }

        protected T RemapCloudSqlException<T>(Func<T> func)
        {
            try
            {
                return func();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException eex)
            {
                if (eex.InnerException is SqlException)
                {
                    var sex = (SqlException)eex.InnerException;
                    if (sex.Number == 50000 && !string.IsNullOrEmpty(sex.Message) && sex.Message.Contains('|'))
                    {
                        var args = sex.Message.Split('|');
                        if (MessageCodesRepository<MessageCode>.Instance.ContainsCode(args[0]))
                        {
                            if (args.Length > 2)
                                throw new WorkflowOperationException(MessageCodesRepository<MessageCode>.Instance.Get(args[0]).AddPar(args.Skip(2).Select(s => (object)s).ToArray()));
                            throw new WorkflowOperationException(MessageCodesRepository<MessageCode>.Instance.Get(args[0]));
                        }
                        else
                            throw new WorkflowOperationException(new MessageCode(args[0], args[1], MessageCode.enMessageType.Error));
                    }
                }
                throw;
            }
        }

        public CloudServiceState? GetCloudComputingBlockingState(int idLogin)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingBlockingState(idLogin).ToList();
            if (result != null && result.Any())
            {
                return (CloudServiceState)result.FirstOrDefault().Value;
            }

            return null;
        }

        public CloudServiceOwner GetCloudOwner(int iDCloudComputing)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudServiceOwner(iDCloudComputing).FirstOrDefault();
            if (result == null)
                return null;

            return new CloudServiceOwner()
            {
                AziendaRiferimento = result.AziendaRiferimento,
                Cap = result.Cap,
                CodiceFiscale = result.CodiceFiscale,
                CognomeRs = result.CognomeRs,
                Comune = result.Comune,
                Comunenascita = result.Comunenascita,
                DataDocumentazioneValidata = result.DataDocumentazioneValidata,
                DataNascita = result.DataNascita,
                DescrizioneUtenteInt = result.DescrizioneUtenteInt,
                DocumentoIdentita = result.DocumentoIdentita,
                Email = result.Email,
                Fax = result.Fax,
                FlagDocumentazioneValidata = result.FlagDocumentazioneValidata,
                IDAnagrafica = result.IDAnagrafica,
                IDDatiIntestatarioServizio = result.IDDatiIntestatarioServizio,
                IDTabServizio = result.IDTabServizio,
                IDTipoUtenteInt = result.IDTipoUtenteInt,
                NumeroCellulare = result.NumeroCellulare,
                CommLanguage = result.Language,
                FlagPivaNonDisponibile = result.FlagPivaNonDisponibile,
                FlagEsenteIva = result.FlagEsenteIva
            };
        }

        public FlexibleContract GetFlexibleContractById(int flexibleContractId)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetFlexibleContractById(flexibleContractId)
                .Select(f => new FlexibleContract()
                {
                    ActivationStatusID = f.ActivationStatusID,
                    ContractCode = f.ContractCode,
                    CreatedOnUtc = f.CreatedOnUtc,
                    DeletedOnUtc = f.DeletedOnUtc,
                    FlexibleContractID = f.FlexibleContractID,
                    HasActivationError = f.HasActivationError,
                    IDCloudComputing = f.IDCloudComputing,
                    InitialParameters = f.InitialParameters,
                    InvoiceFrequency = f.InvoiceFrequency,
                    LastMessage = f.LastMessage,
                    ModifiedOnUtc = f.ModifiedOnUtc,
                    MonthlyCommitment = f.MonthlyCommitment,
                    MonthlyProjection = f.MonthlyProjection,
                    MonthlyProjectionUpdatedOnUtc = f.MonthlyProjectionUpdatedOnUtc,
                    Note = f.Note,
                    OfferCode = f.OfferCode,
                    OperatorName = f.OperatorName,
                    StatusID = f.StatusID,
                    EffectiveDate = f.EffectiveDate,
                    ExpirationDate = f.ExpirationDate,
                    MonthsDuration = f.MonthsDuration,
                    EnableCommitmentAdjustmentOrder = f.EnableCommitmentAdjustmentOrder,
                    HideContractInCustomerArea = f.HideContractInCustomerArea
                })
                .FirstOrDefault();
        }

        public FlexibleContract GetFlexibleContractByUserName(string userName)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetFlexibleContractByUserName(userName)
                .Where(x => x.StatusID != (int)CloudComputingStatusFlexible.Deleted)
                .Select(f => new FlexibleContract()
                {
                    ActivationStatusID = f.ActivationStatusID,
                    ContractCode = f.ContractCode,
                    CreatedOnUtc = f.CreatedOnUtc,
                    DeletedOnUtc = f.DeletedOnUtc,
                    FlexibleContractID = f.FlexibleContractID,
                    HasActivationError = f.HasActivationError,
                    IDCloudComputing = f.IDCloudComputing,
                    InitialParameters = f.InitialParameters,
                    InvoiceFrequency = f.InvoiceFrequency,
                    LastMessage = f.LastMessage,
                    ModifiedOnUtc = f.ModifiedOnUtc,
                    MonthlyCommitment = f.MonthlyCommitment,
                    MonthlyProjection = f.MonthlyProjection,
                    MonthlyProjectionUpdatedOnUtc = f.MonthlyProjectionUpdatedOnUtc,
                    Note = f.Note,
                    OfferCode = f.OfferCode,
                    OperatorName = f.OperatorName,
                    StatusID = f.StatusID,
                    EffectiveDate = f.EffectiveDate,
                    ExpirationDate = f.ExpirationDate,
                    MonthsDuration = f.MonthsDuration,
                    HideContractInCustomerArea = f.HideContractInCustomerArea
                }).FirstOrDefault();

        }

        public CloudRechargeState? GetCloudComputingRechargeBlockingState(int idLogin)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudDettagliRicaricaBlockingState(idLogin).ToList();
            if (result != null && result.Any())
            {
                return (CloudRechargeState)result.FirstOrDefault().Value;
            }

            return null;
        }

        public PaginatedResult<CloudFlexibleContract> GetActivatingFlexibleContracts(int pageSize, int pageNum)
        {
            return RemapCloudSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var items = dal.ArubaTechnorailContext.USP_Cloud_GetActivatingFlexibleContracts(pageSize, pageNum, totRec)
                    .Select(c =>
                    {
                        return new CloudFlexibleContract()
                        {
                            CompanyID = c.CompanyID,
                            ContractActivationStatusID = c.ActivationStatusID,
                            ContractStatusID = c.StatusID,
                            CreatedOnUtc = c.CreatedOnUtc,
                            DeletedOnUtc = c.DeletedOnUtc,
                            FlexibleContractID = c.FlexibleContractID,
                            IDCloudComputing = c.IDCloudComputing,
                            IDLogin = c.IDLogin,
                            IDTipoPagamenti = c.IDTipoPagamenti,
                            InitialParameters = c.InitialParameters,
                            InvoiceFrequency = c.InvoiceFrequency,
                            Login = c.Login,
                            ModifiedOnUtc = c.ModifiedOnUtc,
                            Note = c.Note,
                            OperatorName = c.OperatorName,
                            ParentCompanyID = c.ParentCompanyID,
                            UserID = c.UserID,
                            HasActivationError = c.HasActivationError,
                            LastMessage = c.LastMessage,
                            Language = c.Language,
                            HideContractInCustomerArea = c.HideContractInCustomerArea
                        };
                    }).ToList();

                return new PaginatedResult<CloudFlexibleContract>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public PaginatedResult<CloudFlexibleContract> GetFlexibleContracts(int pageSize, int pageNum,
            int? userID = null, string login = null, DateTime? creationDateFromUtc = null, DateTime? creationDateToUtc = null,
            int? contractStatusFilter = null, string companyCode = null, int? contractStatusID = null, int? cloudStatusID = null,
            bool? hasMonthlyCommitment = null, bool? hasMonthlyProjection = null)
        {
            return RemapCloudSqlException(() =>
            {

                var totRec = new ObjectParameter("TotRec", typeof(int));

                var items =
                     dal.ArubaTechnorailContext.USP_Cloud_GetFlexibleContracts(userID, login, creationDateFromUtc,
                        creationDateToUtc, contractStatusFilter, companyCode, contractStatusID, cloudStatusID,
                        hasMonthlyCommitment, hasMonthlyProjection, pageSize, pageNum, totRec)
                    .Select(c => new CloudFlexibleContract()
                    {
                        AvvisiSMS = c.AvvisiSMS,
                        CloudComputingStatusDescription = c.CloudComputingStatusDescription,
                        CompanyID = c.CompanyID,
                        ContractActivationStatusDescription = c.ContractActivationStatusDescription,
                        ContractActivationStatusID = c.ContractActivationStatusID,
                        ContractStatusDescription = c.ContractStatusDescription,
                        ContractStatusID = c.ContractStatusID,
                        CreatedOnUtc = c.CreatedOnUtc,
                        CreditToAutoRecharge = c.CreditToAutoRecharge,
                        DataAttivazione = c.DataAttivazione,
                        DataDisattivazione = c.DataDisattivazione,
                        DeletedOnUtc = c.DeletedOnUtc,
                        Descrizione_Pagamento = c.Descrizione_Pagamento,
                        Descrizione_tipo_servizio = c.Descrizione_tipo_servizio,
                        FlexibleContractID = c.FlexibleContractID,
                        FriendCodeID = c.FriendCodeID,
                        GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                        IDCloudComputing = c.IDCloudComputing,
                        IDLogin = c.IDLogin,
                        IDTipoPagamenti = c.IDTipoPagamenti,
                        InitialParameters = c.InitialParameters,
                        InvoiceFrequency = c.InvoiceFrequency,
                        Language = c.Language,
                        Login = c.Login,
                        ModifiedOnUtc = c.ModifiedOnUtc,
                        Note = c.Note,
                        OperatorName = c.OperatorName,
                        ParentCompanyID = c.ParentCompanyID,
                        RivenditoreNome = c.RivenditoreNome,
                        RivenditoreTag = c.RivenditoreTag,
                        SogliaAvvisiSMS = c.SogliaAvvisiSMS,
                        TestoDescrizione = c.TestoDescrizione,
                        UserID = c.UserID,
                        ViesAttempts = c.ViesAttempts,
                        ViesFirstAttemptDate = c.ViesFirstAttemptDate,
                        HasActivationError = c.HasActivationError,
                        LastMessage = c.LastMessage,
                        MonthlyCommitment = c.MonthlyCommitment,
                        MonthlyProjection = c.MonthlyProjection,
                        MonthlyProjectionUpdatedOnUtc = c.MonthlyProjectionUpdatedOnUtc,
                        IDAnagrafica = c.IDAnagrafica,
                        PartitaIva = c.PartitaIva,
                        CommLanguage = c.CommLanguage,
                        Username = c.Username,
                        ContractCode = c.ContractCode,
                        OfferCode = c.OfferCode,
                        EffectiveDate = c.EffectiveDate,
                        ExpirationDate = c.ExpirationDate,
                        CommitmentAdjustmentOrderEnabled = c.EnableCommitmentAdjustmentOrder.GetValueOrDefault(),
                        HideContractInCustomerArea = c.HideContractInCustomerArea.Value
                    }).ToList();

                return new PaginatedResult<CloudFlexibleContract>
                {
                    Items = items,
                    PageNum = pageNum,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public IntranetAnagraficaResult GetAnagraficaIntranet(int[] serviceStatus,
            string name, string surname, string businessName, string vatNumber,
            string email, string taxCode, string country, string contratto)
        {
            var oldTimeout = dal.ArubaTechnorailContext.Database.CommandTimeout;
            dal.ArubaTechnorailContext.Database.CommandTimeout = 10 * 60;

            string listServiceStatus = null;
            if (serviceStatus != null && serviceStatus.Any())
            {
                XML.IntCollection serviceStatusCollection = new XML.IntCollection();
                serviceStatusCollection.Items = serviceStatus.ToList();
                listServiceStatus = serviceStatusCollection.ToXml();
            }

            var result = new IntranetAnagraficaResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));
            int top;
            if (!int.TryParse(ConfigurationManager.AppSettings["NumberOfAnagraficaRecordsToReturn"], out top))
            {
                top = 25;
            }

            result.IntranetAnagraficaList = dal.ArubaTechnorailContext.USP_Cloud_GetAnagraficaIntranet(listServiceStatus, name, surname, businessName, vatNumber, email, taxCode, country, contratto, top, totRec)
                .Select(s => new IntranetAnagrafica(s)).ToList();

            result.TotRec = (int)totRec.Value;

            dal.ArubaTechnorailContext.Database.CommandTimeout = oldTimeout;
            return result;

        }

        public IntranetOrderTypesResult GetOrderTypesIntranet()
        {
            var oldTimeout = dal.ArubaTechnorailContext.Database.CommandTimeout;
            dal.ArubaTechnorailContext.Database.CommandTimeout = 10 * 60;

            var result = new IntranetOrderTypesResult();

            result.OrderTypesList = dal.ArubaTechnorailContext.USP_Cloud_GetOrderTypesIntranet()
                .Select(s => new IntranetOrderTypes() 
                {
                    OrderTypeID = s.OrderTypeID,
                    Name = s.Name,
                    Description = s.Description
                }).ToList();

            dal.ArubaTechnorailContext.Database.CommandTimeout = oldTimeout;
            return result;

        }

        public IntranetOrderResult GetOrdersIntranet(int? orderId, int[] serviceStatus,
            int? paymentStatus, DateTime? fromDate, DateTime? toDate, string login,
            string name, string surname, string businessName, string vatNumber,
            string email, string taxCode, int? userId, string account, string country, string voucherCode,
            int? orderStatus, bool? isFirstOrder, int? orderType = null, int? companyId = null, int? salesArea = null, bool? isAutoRecharge = null, int? currentPage = null, int? pageSize = null, List<int> userIds = null)
        {
            var oldTimeout = dal.ArubaTechnorailContext.Database.CommandTimeout;
            dal.ArubaTechnorailContext.Database.CommandTimeout = 10 * 60;

            string listUserIds = null;
            if (userIds != null && userIds.Any())
            {
                XML.IntCollection userIdsCollection = new XML.IntCollection();
                userIdsCollection.Items = userIds;
                listUserIds = userIdsCollection.ToXml();
            }

            string listServiceStatus = null;
            if (serviceStatus != null && serviceStatus.Any())
            {
                XML.IntCollection serviceStatusCollection = new XML.IntCollection();
                serviceStatusCollection.Items = serviceStatus.ToList();
                listServiceStatus = serviceStatusCollection.ToXml();
            }

            var result = new IntranetOrderResult();
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var totCost = new ObjectParameter("TotCost", typeof(decimal));
            var totCostWating = new ObjectParameter("TotCostWaiting", typeof(decimal));
            var totCostEvaded = new ObjectParameter("TotCostEvaded", typeof(decimal));

            result.IntranetOrderList = dal.ArubaTechnorailContext.USP_Cloud_GetOrdersIntranet(
                orderId, listServiceStatus, paymentStatus, fromDate,
                toDate, login, name, surname, businessName, vatNumber, email, taxCode,
                userId, account, country, orderStatus, isFirstOrder, orderType, companyId, salesArea, voucherCode, isAutoRecharge, listUserIds, currentPage, pageSize,
                totRec, totCost, totCostWating, totCostEvaded)
                .Select(s => new IntranetOrder
                {
                    BloccoFatturazione = s.BloccoFatturazione.GetValueOrDefault(),
                    Login = s.Login,
                    IDOrdine = s.IDOrdine.Value,
                    DettagliIntestatario = new Owner()
                    {
                        Name = s.Nome,
                        Surname = s.CogomeRS,
                        BusinessName = s.RagioneSociale,
                        TaxCode = s.CodiceFiscale,
                        Address = s.Indirizzo,
                        VatNumber = s.PartitaIva,
                        ParentCompanyID = s.ParentCompanyID,
                        Cap = s.Cap,
                        Email = s.Email,
                        MobilePhone = s.NumeroCellulare,
                        Country = s.Nazione,
                    },
                    DataOrdine = s.DataOrdine.Value,
                    IDCloud = s.IDCloudComputing.Value,
                    StatoCloud = s.IDStatoCloud.Value,
                    IDPagamento = s.IDPagamento.HasValue ? s.IDPagamento.Value : 0,
                    ImportoRicarica = s.Costo.Value,
                    DataPagamento = s.DataPagamento,
                    StatoOrdine = s.IDStatoRicarica,
                    Language = GetSafeLanguageType(s.Language),
                    DataEvasione = s.DataEvasione,
                    IsFirstOrder = s.IsFirstOrder.Value,
                    IsCommercialOrder = s.IsCommercialOrder.Value,
                    ContractId = s.ContractID.HasValue ? s.ContractID.Value : 0,
                    UserID = s.UserID,
                    AreaVendita = (AreaVendita)s.IdAreaVendita.Value,
                    VatRate = s.PercentualeIVA,
                    IdAnagrafica = s.IDAnagrafica.Value,
                    VoucherCode = s.VoucherCode,
                    IsAutoRecharge = s.IsAutoRecharge.Value,
                    IdItems = s.IDItems,
                    Annullato = s.Annullato,
                    TipoUtente = GetSTD_TipoUtente(s),
                    IsFinalBalance = s.IsFinalBalance.Value,
                    OrderType = s.OrderType,
                    CloudCouponTypeID = s.CloudCouponTypeID,
                    CouponValue = s.CouponValue
                }).ToList();

            result.CurrentPage = currentPage;
            result.TotRec = (int)totRec.Value;
            result.TotalCost = (decimal)totCost.Value;
            result.TotalCostEvadedOrders = (decimal)totCostEvaded.Value;
            result.TotalCostWaitingOrders = (decimal)totCostEvaded.Value;

            dal.ArubaTechnorailContext.Database.CommandTimeout = oldTimeout;
            return result;

        }

        private LanguageType? GetSafeLanguageType(string language)
        {
            if (string.IsNullOrEmpty(language))
            {
                return null;
            }
            LanguageType result;
            if (Enum.TryParse(language.ToLower().Trim(), out result))
            {
                return result;
            }
            return null;
        }

        private STD_TipoUtente GetSTD_TipoUtente(USP_Cloud_GetOrdersIntranet_Result s)
        {
            /*
             * db:
             * IDTipoUtente DescrizioneUtente
             * 1   Persona Fisica
             * 2   Libero Professionista
             * 3   Azienda
             * 4   Ditta Individuale
             */
            STD_TipoUtente r = STD_TipoUtente.Persona_Fisica;
            if (s.IDTipoUtente.HasValue)
            {
                switch (s.IDTipoUtente.Value)
                {
                    case 1:
                        r = STD_TipoUtente.Persona_Fisica;
                        break;
                    case 2:
                        r = STD_TipoUtente.Libero_Professionista;
                        break;
                    case 3:
                        r = STD_TipoUtente.Azienda;
                        break;
                    case 4:
                        r = STD_TipoUtente.Azienda_costituenda;
                        break;
                }
            }
            return r;
        }

        public CloudViesInfo GetViesInfo(int cloudComputingID)
        {
            var ret = new CloudViesInfo { AttemptNumber = 0, FirstTryDate = null };
            var viesInfo = dal.ArubaTechnorailContext.USP_Cloud_GetViesInfo(cloudComputingID).FirstOrDefault();

            if (viesInfo != null && viesInfo.ViesAttempts.HasValue)
            {
                ret.AttemptNumber = viesInfo.ViesAttempts.Value;
                ret.FirstTryDate = viesInfo.ViesFirstAttemptDate;
            }

            return ret;
        }

        /// <summary>
        /// Return true if order passed as input is not Cloud Service order (so we cannot find it in W_CloudComputing) or if Cloud Service status for this order is not active
        /// </summary>
        /// <param name="idOrdine">The order ID</param>
        /// <returns></returns>
        public bool IsCloudFirstOrder(int idOrdine)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByOrderID(idOrdine)
                .FirstOrDefault(ccs => ccs.IDStato != (int)CloudServiceState.Cancelled && ccs.IDStato != (int)CloudServiceState.Terminated);
            return result == null;
        }

        public bool IsCloudFirstOrderByLoginID(int idLogin)
        {
            var cc = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(idLogin)
                .FirstOrDefault(ccs => ccs.IDStato != (int)CloudServiceState.Cancelled && ccs.IDStato != (int)CloudServiceState.Terminated);
            return cc == null;
        }


        public CloudComputing GetCloudComputingByServiceID(int cloudComputingID)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByServiceID(cloudComputingID)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    EnableAutoRecharge = c.EnableAutoRecharge,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                }).FirstOrDefault();

            return result;
        }

        public CloudComputing GetCloudComputingByOrderID(int orderID)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByOrderID(orderID)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? true
                }).FirstOrDefault();

            return result;
        }

        public IEnumerable<CloudComputing> GetCloudComputingByIdLogin(int idLogin)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(idLogin)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false,
                    Username = c.Username
                }).ToList();

            return result;
        }

        public CloudComputing GetActiveCloudComputing(int idLogin)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing(idLogin)
                .Where(c => c.IDStato == (int)CloudServiceState.Active)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false,
                    Username = c.Username
                }).FirstOrDefault();

            return result;
        }

        public CloudCoupon GetCloudCoupon(string codiceCoupon)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudCoupon(codiceCoupon)
                .Select(c => new CloudCoupon()
                {
                    Available = c.Avalaible,
                    CloudCouponTypeDescription = c.Description,
                    CloudCouponTypeID = c.CloudCouponTypeID,
                    Code = c.Codice,
                    FriendCode = c.FriendCode,
                    CouponID = c.IDCoupon,
                    Operator = c.Operatore,
                    SentDate = c.SentDate,
                    SentTo = c.SentTo,
                    Value = c.Value,
                    FriendCodeID = c.FriendCodeID,
                    ValidForRenewing = c.ValidForRenewing,
                    IsFriendCodeValid = Convert.ToBoolean(c.IsFriendCodeValid)
                })
                .FirstOrDefault();

            return result;
        }

        public CloudFriendCode GetCloudFriendCodeValidity(string friendCode)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudFriendCodeValidity(friendCode)
               .Select(c => new CloudFriendCode()
               {
                   CreationDate = c.CreationDate,
                   TellAFriendNetworkID = c.TellAFriendNetworkID,
                   FriendCode = c.FriendCode,
                   FriendCodeID = c.FriendCodeID,
                   CloudComputingID = c.IDCloudComputing,
                   SentCoupon = c.SentCoupon,
                   SharingDate = c.SharingDate,
                   ValidityEndDate = c.ValidityEndDate,
                   IsFriendCodeValid = Convert.ToBoolean(c.IsFriendCodeValid),
               })
               .FirstOrDefault();

            return result;
        }


        public List<CloudDiscount> GetActiveCloudDiscounts(int customerId)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetActivesDiscounts(customerId)
                .Select(d => new CloudDiscount()
                {
                    CloudDiscountId = d.IDCloudComputingSconto,
                    CustomerId = d.IDAnagrafica,
                    InsertDate = d.DataInserimento,
                    MinThreshold = d.SogliaMinima,
                    Operator = d.Operatore,
                    PercentValue = d.ValorePercentuale,
                    RevocationDate = d.DataRevoca
                })
                .ToList();

            return result;
        }

        public CloudDiscount GetBestActiveCloudDiscount(int customerId, decimal rechargeCredit)
        {
            var discounts = GetActiveCloudDiscounts(customerId);

            if (discounts != null)
            {
                return discounts
                    .Where(d => d.MinThreshold <= rechargeCredit)
                    .OrderByDescending(d => d.MinThreshold)
                    .FirstOrDefault();
            }

            return null;
        }


        public async Task<CustomerCloudDetails> GetCustomerCloudDetails(string login, int idAnagrafica = -1) //idAnagrafica is not used... Why I need to pass it?!
        {
            CustomerCloudDetails result = GetCloudDetailsEntity(login, idAnagrafica);

            if (result != null && result.Status != CloudServiceState.WaitingForPayment && result.UserId.HasValue)
            {
                await Task.WhenAll(GetCloudUserCredit(result), GetCloudUserContacts(result), GetCloudUserTrialInfo(result), GetCloudBilledAmount(result), GetCloudOtpVisibility(result)).ConfigureAwait(false);
            }

            return result;
        }

        public CustomerCloudDetailsLite GetCustomerCloudDetailsLite(string login, int? idAnagrafica = null)
        {
            CustomerCloudDetailsLite result = null;
            var cloud = GetCloudDetailsEntity(login, idAnagrafica);
            if (cloud != null)
            {
                result = new CustomerCloudDetailsLite()
                {
                    CloudId = cloud.CloudId,
                    RetailerName = cloud.RetailerName,
                    Status = cloud.Status,
                    LowCreditAlertEnabled = cloud.LowCreditAlertEnabled,
                    UnpaidOrderId = cloud.UnpaidOrderId,
                    CompanyId = cloud.CompanyId,
                    ParentCompanyId = cloud.ParentCompanyId,
                    CreditToAutoRecharge = cloud.CreditToAutoRecharge,
                    EnableAutoRecharge = cloud.EnableAutoRecharge,
                    DeviceId = cloud.DeviceId,
                    DeviceType = cloud.DeviceType,
                    IsCloudDisabled = cloud.IsCloudDisabled,
                    UserStatus = cloud.UserStatus
                };
            }
            return result;
        }

        public CustomerCloudDetails GetCloudDetailsEntity(string login, int? idAnagrafica = null)
        {
            CustomerCloudDetails result = null;

            var cloud = dal.ArubaTechnorailContext.USP_Customer_Cloud_GetDetails(login).SingleOrDefault();
            if (cloud != null)
            {
                result = new CustomerCloudDetails()
                {
                    CloudId = cloud.IDCloudComputing,
                    RetailerName = cloud.RivenditoreNome,
                    Status = (CloudServiceState)cloud.IDStato,
                    LowCreditAlertEnabled = cloud.AvvisiSMS,
                    UnpaidOrderId = cloud.UnpaidOrderId,
                    CompanyId = cloud.CompanyID,
                    ParentCompanyId = cloud.ParentCompanyID,
                    CreditToAutoRecharge = cloud.CreditToAutoRecharge,
                    EnableAutoRecharge = cloud.EnableAutoRecharge,
                    DeviceId = cloud.DeviceID,
                    DeviceType = cloud.DeviceType == null ? (DeviceType?)null : (DeviceType)cloud.DeviceType,
                    LowCreditAmountAlert = (CloudServiceState)cloud.IDStato == CloudServiceState.InActivation ? cloud.SogliaAvvisiSMS : null,
                    ContractId = cloud.CommContractsID,
                    ContractCode = cloud.ContractCode,
                    PaymentType = cloud.PaymentType
                };

                if (!(cloud.IDStato == (int)CloudServiceState.WaitingForPayment))
                {
                    using (var cloudComputingService = new ServiceManager().GetWsAdminService(result.AuthCloudCompanyId))
                    {
                        WsResultOfUser cloudUser = cloudComputingService.GetUserById(cloud.UserID.GetValueOrDefault());
                        if (cloudUser.Success)
                        {
                            result.UserId = cloudUser.Value.UserId;
                            result.Username = cloudUser.Value.Username;
                            result.UserStatus = (CloudUserStatus)cloudUser.Value.Status;
                            result.IsOtpActive = cloudUser.Value.OtpActive;
                        }
                    }
                }

                result.IsCloudDisabled = result.Status == CloudServiceState.ActivationKO || result.UserStatus == CloudUserStatus.Suspended || result.UserStatus == CloudUserStatus.Deleted;
            }

            return result;
        }

        public List<AbuseTipoSegnalazione> GetAbuseTipiSegnalazione()
        {
            var s = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseTipiSegnalazione();
            List<AbuseTipoSegnalazione> r = s.Select(x => new AbuseTipoSegnalazione()
            {
                IDTipoSegnalazione = x.IDTipoSegnalazione,
                Descrizione = x.Descrizione
            }).ToList();
            return r;
        }

        public List<AbuseSTD_Stati> GetAbuseSTD_Stati()
        {
            var s = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseSTD_Stati();
            List<AbuseSTD_Stati> r = s.Select(x => new AbuseSTD_Stati()
            {
                IDStato = x.IDStato,
                DescrizioneStato = x.DescrizioneStato,
                DescrizioneOnline = x.DescrizioneOnline
            }).ToList();
            return r;
        }

        public CloudUserCredit GetCloudUserCredit(int userIdCloud)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var creditInfo = wsAdminService.GetUserCredit(userIdCloud);

                if (creditInfo.Success)
                {
                    return new CloudUserCredit
                    {
                        AvailableBalance = creditInfo.Value.AvailableBalance,
                        LowCreditAmountAlert = creditInfo.Value.ThresholdCredit,
                        OverdraftLimit = creditInfo.Value.OverdraftLimit
                    };
                }
                return null;
            }
        }

        public string GetCloudUserContactEMail(int cloudUserId, int? cloudCompanyId)
        {
            var serviceManager = new ServiceManager();
            var wsAdminService = cloudCompanyId.HasValue ? serviceManager.GetWsAdminServiceByCompany(cloudCompanyId.Value) : serviceManager.GetWsAdminService();
            var userContacts = wsAdminService.GetUserContacts(cloudUserId);

            if (userContacts.Value != null)
            {
                var userEmailContact = userContacts
                    .Value
                    .FirstOrDefault(c => c.ContactType == AdminContactType.Email);

                if (userEmailContact != null)
                {
                    return userEmailContact.Value;
                }
            }

            return null;
        }

        public string GetCloudUserContactPhoneNumber(int cloudUserId, int? cloudCompanyId)
        {
            var serviceManager = new ServiceManager();
            var wsAdminService = cloudCompanyId.HasValue ? serviceManager.GetWsAdminServiceByCompany(cloudCompanyId.Value) : serviceManager.GetWsAdminService();
            var userContacts = wsAdminService.GetUserContacts(cloudUserId);

            if (userContacts.Value != null)
            {
                var userPhoneNumberContact = userContacts
                    .Value
                    .FirstOrDefault(c => c.ContactType == AdminContactType.MobileNumber);

                if (userPhoneNumberContact != null)
                {
                    return userPhoneNumberContact.Value;
                }
            }

            return null;
        }

        private async Task GetCloudOtpVisibility(CustomerCloudDetails result)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService(result.AuthCloudCompanyId))
            {
                var companySetting = await wsAdminService.GetCompanySettingsAsync().ConfigureAwait(false);
                result.OtpVisibility = companySetting.Value?.OtpVisibility ?? false;
            }
        }

        private async Task GetCloudUserContacts(CustomerCloudDetails result)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService(result.AuthCloudCompanyId))
            {
                var userContacts = await wsAdminService.GetUserContactsAsync(result.UserId.Value).ConfigureAwait(false);
                if (userContacts.Value != null)
                {
                    var emailContact = userContacts.Value.Where(uc => uc.ContactType == ServiceReferences.WsAdminService.AdminContactType.Email).FirstOrDefault();
                    if (emailContact != null)
                        result.Email = emailContact.Value;

                    var phoneContact = userContacts.Value.Where(uc => uc.ContactType == ServiceReferences.WsAdminService.AdminContactType.MobileNumber).FirstOrDefault();
                    if (phoneContact != null)
                        result.Phone = phoneContact.Value;
                }
            }
        }

        private async Task GetCloudBilledAmount(CustomerCloudDetails result)
        {
            var daysFrom = int.Parse(ConfigurationManager.AppSettings["CloudMonthlyForecastDaysNumber"]);
            using (var wsAdminService = new ServiceManager().GetWsAdminService(result.AuthCloudCompanyId))
            {
                DateTime dateTo = DateTime.Now.Date;
                DateTime dateFrom = dateTo.AddDays(-daysFrom);

                var billedAmount = await wsAdminService.GetTotalBilledAmountPerDataCenterAsync(dateFrom, dateTo, result.UserId.Value).ConfigureAwait(false);
                if (billedAmount.Value != null)
                {
                    result.MonthlyForecast = billedAmount.Value.Sum(p => p.Amount);
                }
            }
        }

        private async Task GetCloudUserCredit(CustomerCloudDetails result)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService(result.AuthCloudCompanyId))
            {
                var creditInfo = await wsAdminService.GetUserCreditAsync(result.UserId.Value).ConfigureAwait(false);

                if (creditInfo.Success)
                {
                    result.AvailableBalance = creditInfo.Value.AvailableBalance;
                    result.LowCreditAmountAlert = creditInfo.Value.ThresholdCredit;
                    result.OverdraftLimit = creditInfo.Value.OverdraftLimit;
                }
            }
        }

        private async Task GetCloudUserTrialInfo(CustomerCloudDetails result)
        {
            int trialProfileID = int.Parse(ConfigurationManager.AppSettings["ProfileIDTrial"]);
            using (var wsAdminService = new ServiceManager().GetWsAdminService(result.AuthCloudCompanyId))
            {
                var resUserProfiles = await wsAdminService.GetUsersProfilesAsync(new[] { result.UserId.Value }).ConfigureAwait(false);
                result.IsTrialUser = !resUserProfiles.Success || resUserProfiles.Value.Any(p => p.Profile.ProfileID == trialProfileID);
            }
        }

        public CloudTechnicPanel GetSsoDataForTechnicPanel(string login, int idAnagrafica, string clientIP)
        {
            int datacenterID;
            if (!int.TryParse(ConfigurationManager.AppSettings["AdminCompanyUrlsDatacenterID"], out datacenterID))
            {
                datacenterID = 1001;
            }
            CloudTechnicPanel result = new CloudTechnicPanel();

            var cloudDetails = GetCloudDetailsEntity(login, idAnagrafica);

            using (var wsAdminService = new ServiceManager().GetWsAdminService(cloudDetails.AuthCloudCompanyId))
            {
                var userToken = wsAdminService.GetUserStandardAuthenticationToken(cloudDetails.UserId.Value, 0, clientIP);
                if (!userToken.Success)
                {
                    if (userToken.ResultCode == (int)WsAdminErrorCodes.RequiredChangePasswordFirstAccess
                        || userToken.ResultCode == (int)WsAdminErrorCodes.PasswordExpired
                        || cloudDetails.IsOtpActive)
                    {
                        var companyUrls = wsAdminService.GetAdminCompanyUrls(cloudDetails.UserId.Value);
                        if (!companyUrls.Success)
                            throw new Exception(userToken.ResultMessage);


                        var adminUrl = companyUrls.Value.Where(x => x.DatacenterID == datacenterID).FirstOrDefault();

                        if (adminUrl == null)
                        {
                            throw new Exception("GetAdminCompanyUrls is null");
                        }

                        switch (userToken.ResultCode)
                        {
                            case (int)WsAdminErrorCodes.RequiredChangePasswordFirstAccess: result.HttpUrl = adminUrl.FirstAccessUrl; break;
                            case (int)WsAdminErrorCodes.PasswordExpired: result.HttpUrl = adminUrl.ExpiredPasswordUrl; break;
                            default:
                                result.HttpUrl = adminUrl.LoginUrl;
                                break;
                        }

                        return result;
                    }

                    throw new Exception(userToken.ResultMessage);
                }

                var user = wsAdminService.ValidateUser(cloudDetails.Username, userToken.Value, clientIP);
                if (!user.Success)
                {
                    throw new Exception(user.ResultMessage);
                }

                var _DataCenterLogin = user.Value.DataCenterLogins.Where(x => x.DataCenterID == datacenterID).FirstOrDefault();
                if (_DataCenterLogin == null)
                {
                    throw new Exception("DataCenterLogins is null");
                }
                result.HttpUrl = _DataCenterLogin.LoginURL;

                result.ActionParameters = new Dictionary<string, string>()
        {
            { "Username", user.Value.Username },
            { "Token", user.Value.Token }
        };
            }

            return result;
        }

        public CloudComputing GetClodComputingByUserName(string username)
        {
            var userId = Cloud.Helper.GetCloudUserIDByUsername(username);
            if (!userId.HasValue)
                return null;

            var cloudComputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByUserId(userId)
                .Where(c => c.IDStato == (int)CloudServiceState.Active)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false
                }).FirstOrDefault();

            return cloudComputing;
        }

        public CloudComputing GetLastClodComputingByUserName(string username)
        {
            var userId = Cloud.Helper.GetCloudUserIDByUsername(username);
            if (!userId.HasValue)
                return null;

            var cloudComputings = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByUserId(userId)
                .OrderByDescending(x => x.DataAttivazione)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false
                }).FirstOrDefault();

            return cloudComputings;
        }

        public List<CloudComputing> GetClodComputingByIDLogin(int IDLogin)
        {
            var cloudComputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByIDLogin(IDLogin)
                .Where(c => c.IDStato == (int)CloudServiceState.Active)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false
                }).ToList();

            return cloudComputing;
        }

        public CloudComputing GetCloudComputingByUserID(int userId)
        {
            var cloudComputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByUserId(userId)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false,
                    CreditToAutoRecharge = c.CreditToAutoRecharge
                }).FirstOrDefault();

            return cloudComputing;
        }

        public List<CloudComputing> GetAllCloudComputingByUserID(int userId)
        {
            var cloudComputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByUserId(userId)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false,
                    CreditToAutoRecharge = c.CreditToAutoRecharge
                }).ToList();

            return cloudComputing;
        }

        public List<CloudComputing> GetAllCloudComputingByIDLogin(int IDLogin)
        {
            var cloudComputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByIDLogin(IDLogin)
                //.Where(c => c.IDStato == (int)CloudServiceState.Active)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false
                }).ToList();

            return cloudComputing;
        }

        /// <summary>
        /// Get Cloud Computing Service for a reseller
        /// </summary>
        /// <param name="companyId">Reseller's company ID</param>
        /// <returns></returns>
        public CloudComputing GetCloudComputingResellerByCompanyId(int companyId)
        {
            var cloudComputing = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputingByCompanyId(companyId)
                .Where(c => c.IDCloudComputingTipoServizio == (int)CloudComputingServiceType.Reseller)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false
                }).FirstOrDefault();

            return cloudComputing;
        }

        public string GetCloudCompanySetting(int companyID, string key, int? statusID = null)
        {
            var fromDal = dal.ArubaTechnorailContext.USP_Cloud_GetCompanySettings(companyID, statusID).ToList();
            return fromDal.Where(s => s.Key == key).Select(s => s.Value).SingleOrDefault();
        }

        public CloudCompanySettings GetCloudCompanySettings(int companyID, int? statusID = null)
        {
            List<USP_Cloud_GetCompanySettings_Result> fromDal = dal.ArubaTechnorailContext.USP_Cloud_GetCompanySettings(companyID, statusID).ToList();

            return MapGetCompanySettingsResultToCompanySettings(companyID, fromDal);
        }

        public List<CloudCompanySettings> GetCloudCompaniesSettings(int? statusID = null)
        {
            List<USP_Cloud_GetCompanySettings_Result> fromDal = dal.ArubaTechnorailContext.USP_Cloud_GetCompanySettings(null, statusID).ToList();


            List<CloudCompanySettings> result = new List<CloudCompanySettings>();



            var grouped = (from el in fromDal
                           group el by el.CompanyID
                into g
                           select new { Key = g.Key, Items = g.ToList() }).ToList();

            grouped.ForEach(kv =>
            {
                result.Add(MapGetCompanySettingsResultToCompanySettings(kv.Key, kv.Items));
            });

            return result;
        }

        public bool CheckCloudCompanySettingExists(int companyID, string key)
        {
            var result = dal.ArubaTechnorailContext
                .USP_Cloud_GetCompanySettings(companyID, null).FirstOrDefault(cs => cs.Key == key);

            return result != null;
        }

        public IEnumerable<CloudRechargeOrder> GetOrdersForViesReport(int maxViesRetryNumber)
        {
            var orders = dal.ArubaTechnorailContext.
                USP_Cloud_GetOrdersViesReport(maxViesRetryNumber)
                .Select(o => new CloudRechargeOrder
                {
                    Cost = o.Costo,
                    OrderDate = o.DataOrdine,
                    CloudComputingID = o.IDCloudComputing,
                    CloudComputingServiceType = (CloudComputingServiceType)o.IDCloudComputingTipoServizio,
                    ItemsID = o.IDItems,
                    LoginID = o.IDLogin,
                    OrderID = o.IDOrdine,
                    CloudStatus = (CloudServiceState)o.IdStatoCloud,
                    RechargeStatus = (CloudRechargeStatus)o.IDStatoRicarica,
                    PaymentsTypeID = o.IDTipoPagamenti,
                    Language = o.Language,
                    Login = o.Login,
                    ResellerName = o.RivenditoreNome,
                    ResellerTag = o.RivenditoreTag,
                    SMSThreshold = o.SogliaAvvisiSMS,
                    CompanyID = o.CompanyID,
                    ParentCompanyID = o.ParentCompanyID,
                    CustomerCode = (int)o.IDAnagrafica
                });

            return orders;
        }

        public IEnumerable<CloudRechargeOrder> GetNotProcessedPaidOrders(int maxNumber)
        {
            var orders = dal.ArubaTechnorailContext.
                USP_Cloud_GetNotProcessedPaidOrders(maxNumber)
                .Select(o => new CloudRechargeOrder
                {
                    Cost = o.Costo,
                    OrderDate = o.DataOrdine,
                    CloudComputingID = o.IDCloudComputing,
                    CloudComputingServiceType = (CloudComputingServiceType)o.IDCloudComputingTipoServizio,
                    ItemsID = o.IDItems,
                    LoginID = o.IDLogin,
                    OrderID = o.IDOrdine,
                    CloudStatus = (CloudServiceState)o.IdStatoCloud,
                    RechargeStatus = (CloudRechargeStatus)o.IDStatoRicarica,
                    PaymentsTypeID = o.IDTipoPagamenti,
                    Language = o.Language,
                    Login = o.Login,
                    ResellerName = o.RivenditoreNome,
                    ResellerTag = o.RivenditoreTag,
                    SMSThreshold = o.SogliaAvvisiSMS,
                    CompanyID = o.CompanyID,
                    ParentCompanyID = o.ParentCompanyID,
                    CustomerCode = (int)o.IDAnagrafica,
                    ViesState = (ValidationVatNumberVIESState)o.ViesState,
                    Rephrased = o.Riformulato ?? false,
                    RechargeContext = (o.Business.HasValue && o.Business.Value) ? CloudRechargeContext.Business : CloudRechargeContext.EndUser,
                    UserId = o.UserID,
                    IDAreaVendita = o.IDAreaVendita,
                    CodiceVoucher = o.CodiceVoucher,
                    IDServizioAddebitoAutomatico = o.IDServizioAddebitoAutomatico,
                    IDArticoloItems = o.IDArticoloItems,
                    ImportoDaRicaricare = o.ImportoDaRicaricare.GetValueOrDefault()
                });

            return orders;
        }

        public int GetDefaultPricelistID(int companyid, string currency)
        {
            using (var wsAdmin = new ServiceManager().GetWsAdminServiceByCompany(companyid))
            {
                var result = wsAdmin.GetCompany(companyid);

                if (!result.Success)
                    throw new Exception(string.Format("Error while calling WsAdmin: {0}", result.ResultMessage));

                var company = result.Value;

                return company.DefaultPriceLists.First(pl => pl.CurrencyCode == currency).PriceListId;
            }
        }

        /// <summary>
        /// Gets order items and aggregates cloud computing recharge details
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public IEnumerable<CloudOrderItemWithRechargeDetail> GetOrderItemsWithRechargeDetail(int orderId)
        {
            var ordersItems = dal.ArubaTechnorailContext.USP_Items_GetItemsByOrderId(orderId)
                .Select(o => new CloudOrderItemWithRechargeDetail
                {
                    CodiceAnagrafico = o.CodiceAnagrafico,
                    Costo = o.Costo,
                    CostoFuturo = o.CostoFuturo,
                    CostoUnitario = o.CostoFuturo,
                    DataEvasione = o.DataEvasione,
                    DataFineCompetenza = o.DataFineCompetenza,
                    DataInizioCompetenza = o.DataInizioCompetenza,
                    Descrizione = o.Descrizione,
                    Durata = o.Durata,
                    FlagArticoloRinnovo = o.FlagArticoloRinnovo,
                    Detail = null,
                    FlagDisdetto = o.FlagDisdetto,
                    FlagEvaso = o.FlagEvaso,
                    FlagFatturaChiusura = o.FlagFatturaChiusura,
                    FlagPerditaCredito = o.FlagPerditaCredito,
                    IDAnagFat = o.IDAnagFat,
                    IDAreaVendita = o.IDAreaVendita,
                    IDArticolo = o.IDArticolo,
                    IDCollegamento = o.IDCollegamento,
                    IDItems = o.IDItems,
                    IDOffertaVendita = o.IDOffertaVendita,
                    IDOrdine = o.IDOrdine,
                    IDPacchettoOrdinato = o.IDPacchettoOrdinato,
                    IDPagamento = o.IDPagamento,
                    IDStatusArticoli = o.IDStatusArticoli,
                    IDTipoConversione = o.IDTipoConversione,
                    IDTipoPagamenti = o.IDTipoPagamenti,
                    IDTipoVendita = o.IDTipoVendita,
                    NomeTabCollegamento = o.NomeTabCollegamento,
                    Quantita = o.Quantita,
                    Rinnovo = o.Rinnovo,
                    TipoModifica = o.TipoModifica
                }).ToList();


            // there should be only 1 o 0 detail per item
            ordersItems.ForEach(oi =>
            {
                var detail =
                    dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing_DettagliRicaricheByIdItems(oi.IDItems)
                        .SingleOrDefault();

                if (detail != null)
                {
                    oi.Detail = new CloudOrderItemDetail()
                    {
                        OrderDetailId = detail.IDDettaglio,
                        CloudComputingId = detail.IDCloudComputing,
                        ItemsId = detail.IDItems,
                        LastUdateDate = detail.DataUltimaElaborazione,
                        StatusId = detail.IDStato

                    };
                }
            });

            return ordersItems;
        }

        public CloudOrderDetails GetOrderDetails(int orderID, bool getOrderItems = true)
        {
            var order = dal.ArubaTechnorailContext.USP_Order_GetOrderByOrderID(orderID).FirstOrDefault();

            if (order == null)
                return null;

            var orderDetails = new CloudOrderDetails
            {
                OrderID = order.IDOrdine,
                InvoiceClosedFlag = order.FlagFatturaChiusura,
                LooseCreditFlag = order.FlagPerditaCredito,
                OrderedPackageID = order.IDPacchettoOrdinato,
                ArticleID = order.IDArticolo,
                CustomerID = (int?)order.IDAnagrafica,
                ActivationDate = order.DataAttivazione,
                ConversionArticleID = order.IDArticoloConversione,
                ConversionType = order.TipoConversione,
                CurrencyID = order.IDValuta,
                DateOKFlag = order.FlagDateOK,
                Discarded = order.Annullato,
                ExpirationDate = order.DataScadenza,
                IPAddress = order.IpAddress,
                OrderDate = order.DataOrdine,
                OrderServiceArticleID = order.IDArticoloServizioOrdine,
                PaymentID = order.IDPagamento,
                PaymentType = order.TipoPagamento,
                PreviousService = order.ServizioPrecedente,
                RivAnaID = order.IDRivAna,
                UpdateDate = order.LastUPDData,
                VatRateCodeID = order.IDAliquotaIVA
            };

            if (getOrderItems)
            {
                var ordersItems = dal.ArubaTechnorailContext.USP_Items_GetItemsByOrderId(orderID)
                .Select(o => new CloudOrderItemWithRechargeDetail
                {
                    CodiceAnagrafico = o.CodiceAnagrafico,
                    Costo = o.Costo,
                    CostoFuturo = o.CostoFuturo,
                    CostoUnitario = o.CostoFuturo,
                    DataEvasione = o.DataEvasione,
                    DataFineCompetenza = o.DataFineCompetenza,
                    DataInizioCompetenza = o.DataInizioCompetenza,
                    Descrizione = o.Descrizione,
                    Durata = o.Durata,
                    FlagArticoloRinnovo = o.FlagArticoloRinnovo,
                    FlagDisdetto = o.FlagDisdetto,
                    FlagEvaso = o.FlagEvaso,
                    FlagFatturaChiusura = o.FlagFatturaChiusura,
                    FlagPerditaCredito = o.FlagPerditaCredito,
                    IDAnagFat = o.IDAnagFat,
                    IDAreaVendita = o.IDAreaVendita,
                    IDArticolo = o.IDArticolo,
                    IDCollegamento = o.IDCollegamento,
                    IDItems = o.IDItems,
                    IDOffertaVendita = o.IDOffertaVendita,
                    IDOrdine = o.IDOrdine,
                    IDPacchettoOrdinato = o.IDPacchettoOrdinato,
                    IDPagamento = o.IDPagamento,
                    IDStatusArticoli = o.IDStatusArticoli,
                    IDTipoConversione = o.IDTipoConversione,
                    IDTipoPagamenti = o.IDTipoPagamenti,
                    IDTipoVendita = o.IDTipoVendita,
                    NomeTabCollegamento = o.NomeTabCollegamento,
                    Quantita = o.Quantita,
                    Rinnovo = o.Rinnovo,
                    TipoModifica = o.TipoModifica
                }).ToList();

                //Get recharge details
                ordersItems.ForEach(oi =>
                {
                    var detail =
                        dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing_DettagliRicaricheByIdItems(oi.IDItems)
                            .SingleOrDefault();

                    if (detail != null)
                    {
                        oi.Detail = new CloudOrderItemDetail()
                        {
                            OrderDetailId = detail.IDDettaglio,
                            CloudComputingId = detail.IDCloudComputing,
                            ItemsId = detail.IDItems,
                            LastUdateDate = detail.DataUltimaElaborazione,
                            StatusId = detail.IDStato

                        };
                    }
                });

                orderDetails.Items = ordersItems;
            }

            return orderDetails;
        }

        public CloudOrder GetOrdineCloud(int orderID)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetOrdiniCloudByOrderID(orderID).Select(o => new CloudOrder
            {
                OrderID = o.IDOrdine,
                Amount = o.ImportoRicarica,
                OrderDate = o.DataOrdine,
                IsFirstOrder = o.PrimoOrdine,
                CloudOrderID = o.IDOrdiniCloud,
                CouponCode = o.CodiceVoucher,
                CouponID = o.IDVoucher
            }).FirstOrDefault();
        }


        public CustomerCloudContacts GetCustomerCloudDetailsFromCloudUsername(string cloudUsername)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                var userResp = wsAdminService.GetUserByUserName(cloudUsername);

                if (userResp == null)
                {
                    throw new Exception("wsAdmin Resp is null");
                }
                if (!userResp.Success)
                {
                    throw new Exception("Error calling wsAdmin: " + userResp.ResultMessage);
                }
                if (!userResp.Value.Username.Equals(cloudUsername, System.StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception("Username doesn't match");
                }


                var contactResp = wsAdminService.GetUserContacts(userResp.Value.UserId);

                if (contactResp == null)
                {
                    throw new Exception("wsAdmin Resp is null");
                }
                if (!contactResp.Success)
                {
                    throw new Exception("Error calling wsAdmin: " + contactResp.ResultMessage);
                }

                var cells = contactResp.Value.Where(e => e.ContactType == Aruba.ServiceReferences.WsAdminService.AdminContactType.MobileNumber);
                string cellNumber = "";
                if (cells != null && cells.Count() > 0)
                    cellNumber = cells.FirstOrDefault().Value;
                var emails = contactResp.Value.Where(e => e.ContactType == Aruba.ServiceReferences.WsAdminService.AdminContactType.Email);
                string email = "";
                if (emails != null && emails.Count() > 0)
                    email = emails.FirstOrDefault().Value;

                CustomerCloudContacts customerCloudContacts = new CustomerCloudContacts()
                {
                    UserId = userResp.Value.UserId,
                    Username = userResp.Value.Username,
                    Cell = cellNumber,
                    Country = "",
                    Email = email,
                    UserExternalId = userResp.Value.UserExternalId,
                    Status = (CloudUserState)userResp.Value.Status,
                    Language = userResp.Value.Language.ToString(),
                    CompanyId = userResp.Value.CompanyId
                };

                return customerCloudContacts;

            }
        }

        public List<CustomerCloud> GetCustomerCloudAccountsFromEmail(string email)
        {
            using (var wsAdminService = new ServiceManager().GetWsAdminService())
            {
                int[] company = ConfigurationManager.AppSettings["CloudCompany"].Split(';').Select(p => p.ToInt()).ToList().ToArray();
                var resp = wsAdminService.GetUsersByEmailAddress(email, company);

                if (resp == null)
                {
                    throw new Exception("wsAdmin Resp is null");
                }
                if (!resp.Success)
                {
                    throw new Exception("Error calling wsAdmin: " + resp.ResultMessage);
                }

                var result = resp.Value.Select(d => new CustomerCloud()
                {
                    CompanyID = d.CompanyID,
                    RoleID = d.RoleID,
                    UserID = d.UserID,
                    Username = d.Username,
                    ExternalUserID = d.ExternalUserID,
                    Status = (CloudUserState)d.Status
                })
                .ToList();

                return result;

            }
        }

        public List<DTO.CheckCreateTryAndBuyCloudCoupon> CheckCreateTryAndBuyCloudCoupon(List<DTO.CheckCreateTryAndBuyCloudCoupon> checkCreateTryAndByuCloudCoupons)
        {
            var result = new List<DTO.CheckCreateTryAndBuyCloudCoupon>();

            if (checkCreateTryAndByuCloudCoupons != null && checkCreateTryAndByuCloudCoupons.Any())
            {
                var parametersCollection = new ParametersCollectionIncomingRequests()
                {
                    Items = new List<DTO.CheckCreateTryAndBuyCloudCouponParameter>()
                };

                parametersCollection.Items.AddRange(checkCreateTryAndByuCloudCoupons.Select(x => x.ToXMLParameter()).ToList());

                var xmlParams = parametersCollection.ToXml();

                var res = dal.ArubaTechnorailContext.USP_Cloud_CheckRequestTryAndBuyCloudCoupons(xmlParams);

                result.AddRange(res.Select(req => new DTO.CheckCreateTryAndBuyCloudCoupon
                {
                    RequestDate = req.RequestDate.Value,
                    RequestIndex = req.RequestIndex.Value,
                    ResultCode = req.ResultCode,
                    SendTo = req.SendTo,
                    TaxId = req.TaxId

                }).ToList());
            }

            return result;
        }

        public List<CustomerPersonalDataAssociation> GetPersonalDataAssociation(int customerCode)
        {
            var personalDataAssociations = new List<CustomerPersonalDataAssociation>();

            if (customerCode > 0)
            {
                var res = dal.ArubaTechnorailContext.USP_Cloud_GetPersonalDataAssociation(null, customerCode).ToList();

                res.ToList().ForEach(x => personalDataAssociations.Add(new CustomerPersonalDataAssociation()
                {
                    IDDatiFatturazioneServizio = x.IDDatiFatturazioneServizio,
                    IDDatiIntestatarioServizio = x.IDDatiIntestatarioServizio,
                    IDCloudComputing = x.IDCloudComputing,
                    IdAnagrafica = x.IDAnagrafica.Value,
                    IdLogin = x.IDLogin,
                    CloudUserID = x.CloudUserId
                }));
            }

            return personalDataAssociations;
        }

        public List<CustomerPersonalDataAssociation> GetPersonalDataAssociation(string taxCodeVatNumber)
        {
            var personalDataAssociations = new List<CustomerPersonalDataAssociation>();

            if (!string.IsNullOrEmpty(taxCodeVatNumber))
            {
                var res = dal.ArubaTechnorailContext.USP_Cloud_GetPersonalDataAssociation(taxCodeVatNumber, null).ToList();

                res.ToList().ForEach(x => personalDataAssociations.Add(new CustomerPersonalDataAssociation()
                {
                    IDDatiFatturazioneServizio = x.IDDatiFatturazioneServizio,
                    IDDatiIntestatarioServizio = x.IDDatiIntestatarioServizio,
                    IDCloudComputing = x.IDCloudComputing,
                    IdAnagrafica = x.IDAnagrafica.Value,
                    IdLogin = x.IDLogin,
                    CloudUserID = x.CloudUserId
                }));
            }

            return personalDataAssociations;
        }


        private CloudCompanySettings MapGetCompanySettingsResultToCompanySettings(int companyID, List<USP_Cloud_GetCompanySettings_Result> fromDal)
        {
            CloudCompanySettings result = new CloudCompanySettings
            {
                CompanyID = companyID,
                CompanyPrefixCode =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.PrefixCode") != null
                        ? fromDal.First(cs => cs.Key == "Company.PrefixCode").Value
                        : null,
                CouponUserProfileTrialProfileID =
                    fromDal.FirstOrDefault(cs => cs.Key == "Coupon.UserProfile.TrialProfileID") != null
                        ? int.Parse(fromDal.First(cs => cs.Key == "Coupon.UserProfile.TrialProfileID").Value)
                        : -1,
                CurrencyEUR =
                    fromDal.FirstOrDefault(cs => cs.Key == "Currency.EUR") != null
                        ? fromDal.First(cs => cs.Key == "Currency.EUR").Value
                        : null,
                RechargeFirstMinAmountEUR =
                    fromDal.FirstOrDefault(cs => cs.Key == "Recharge.First.MinAmount.EUR") != null
                        ? decimal.Parse(fromDal.First(cs => cs.Key == "Recharge.First.MinAmount.EUR").Value)
                        : -1,
                RechargeMinAmountEUR =
                    fromDal.FirstOrDefault(cs => cs.Key == "Recharge.MinAmount.EUR") != null
                        ? decimal.Parse(fromDal.First(cs => cs.Key == "Recharge.MinAmount.EUR").Value)
                        : -1,
                ResellerPricelistIDCurrencyEUR =
                    fromDal.FirstOrDefault(cs => cs.Key == "ResellerPricelistID.Currency.EUR") != null
                        ? int.Parse(fromDal.First(cs => cs.Key == "ResellerPricelistID.Currency.EUR").Value)
                        : -1,
                CreditThresholdEmailSenderName =
                    fromDal.FirstOrDefault(cs => cs.Key == "CreditThreshold.Email.SenderName") != null
                        ? fromDal.First(cs => cs.Key == "CreditThreshold.Email.SenderName").Value
                        : null,
                CreditThresholdSmsSenderName =
                    fromDal.FirstOrDefault(cs => cs.Key == "CreditThreshold.SMS.SenderName") != null
                        ? fromDal.First(cs => cs.Key == "CreditThreshold.SMS.SenderName").Value
                        : null,
                SmsCreditThresholdEUR =
                    fromDal.FirstOrDefault(cs => cs.Key == "Sms.Credit.Threshold.EUR") != null
                        ? int.Parse(fromDal.First(cs => cs.Key == "Sms.Credit.Threshold.EUR").Value)
                        : -1,
                CompanyCartUrl =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.Cart.URL") != null
                        ? fromDal.First(cs => cs.Key == "Company.Cart.URL").Value
                        : null,
                CompanyCustomerAreaUrl =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.CustomerArea.URL") != null
                        ? fromDal.First(cs => cs.Key == "Company.CustomerArea.URL").Value
                        : null,
                TellAFriendShareCouponAmountEUR =
                    fromDal.FirstOrDefault(cs => cs.Key == "TellAFriend.Share.CouponAmount.EUR") != null
                        ? decimal.Parse(fromDal.First(cs => cs.Key == "TellAFriend.Share.CouponAmount.EUR").Value)
                        : -1,
                TellAFriendRechargeCouponAmountEUR =
                    fromDal.FirstOrDefault(cs => cs.Key == "TellAFriend.Recharge.CouponAmount.EUR") != null
                        ? decimal.Parse(fromDal.First(cs => cs.Key == "TellAFriend.Recharge.CouponAmount.EUR").Value)
                        : -1,
                TellAFriendMinDaysFromLastShare =
                    fromDal.FirstOrDefault(cs => cs.Key == "TellAFriend.Share.MinDaysFromLastShare") != null
                        ? int.Parse(fromDal.First(cs => cs.Key == "TellAFriend.Share.MinDaysFromLastShare").Value)
                        : -1,
                CouponSmsSenderName =
                    fromDal.FirstOrDefault(cs => cs.Key == "Coupon.SMS.SenderName") != null
                        ? fromDal.First(cs => cs.Key == "Coupon.SMS.SenderName").Value
                        : null,
                CouponEmailSenderName =
                    fromDal.FirstOrDefault(cs => cs.Key == "Coupon.Email.SenderName") != null
                        ? fromDal.First(cs => cs.Key == "Coupon.Email.SenderName").Value
                        : null,
                CompanyTechpanelUrl =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.TechPanel.DC1.URL") != null
                        ? fromDal.First(cs => cs.Key == "Company.TechPanel.DC1.URL").Value
                        : null,
                CheckVATNumber =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.VIES.CheckVAT") != null &&
                    bool.Parse(fromDal.First(cs => cs.Key == "Company.VIES.CheckVAT").Value),
                CustomerCareEmailAddress =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.CustomerCare.EmailAddress") != null
                        ? fromDal.First(cs => cs.Key == "Company.CustomerCare.EmailAddress").Value
                        : null,
                AuthenticationWsAdminUsername =
                    fromDal.FirstOrDefault(cs => cs.Key == "Authentication.WsAdmin.Username") != null
                        ? fromDal.First(cs => cs.Key == "Authentication.WsAdmin.Username").Value
                        : null,
                CompanyEmailSignature =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.Email.Signature") != null
                        ? fromDal.First(cs => cs.Key == "Company.Email.Signature").Value
                        : null,
                CompanyMainWebSite =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.Main.Website") != null
                        ? fromDal.First(cs => cs.Key == "Company.Main.Website").Value
                        : null,
                TryAndBuyCouponDefaultAmount =
                    fromDal.FirstOrDefault(cs => cs.Key == "Coupon.TryAndBuyCouponDefaultAmount") != null
                        ? decimal.Parse(fromDal.First(cs => cs.Key == "Coupon.TryAndBuyCouponDefaultAmount").Value, CultureInfo.InvariantCulture)
                        : -1,
                CompanyDefaultLanguage =
                    fromDal.FirstOrDefault(cs => cs.Key == "Company.DefaultLanguage") != null
                        ? fromDal.First(cs => cs.Key == "Company.DefaultLanguage").Value
                        : null
            };


            return result;

        }


        public List<SalesArea> GetSalesAreas()
        {
            var res = new List<SalesArea>();
            ObjectResult<USP_Cloud_GetSalesAreas_Result> salesAreas = dal.ArubaTechnorailContext.USP_Cloud_GetSalesAreas();
            if (salesAreas != null)
            {
                salesAreas.ToList().ForEach(x =>
                {
                    res.Add(new SalesArea() { Id = x.IDAreaVendita, Name = x.NomeArea, Url = x.UrlArea, LanguageId = x.IDLingua });
                });
            }

            return res;
        }

        /// <summary>
        /// Return true if CloudComputing Service status is 'InActivation', 'ActivationKO', 'Active'
        /// Throw a NullReferenceException if CloudComputing Service doesn't exists
        /// </summary>
        /// <param name="cloudComputingID">The CloudComputing Service ID</param>
        public bool CloudComputingCanBeDeativated(int cloudComputingID)
        {
            var cloudComputing = this.GetCloudComputingByServiceID(cloudComputingID);
            if (cloudComputing == null)
                throw new NullReferenceException("CloudComputing service doesn't exists");

            return (cloudComputing.ServiceState == CloudServiceState.InActivation
                    || cloudComputing.ServiceState == CloudServiceState.ActivationKO
                    || cloudComputing.ServiceState == CloudServiceState.Active
                    || cloudComputing.ServiceState == CloudServiceState.WaitingForPayment);
        }

        public PaginatedResult<AbuseCloudModel> GetAbuseCloud(DTO.GetAbuseCloudRequest filters)
        {
            PaginatedResult<AbuseCloudModel> response = new PaginatedResult<AbuseCloudModel>();
            List<AbuseCloudModel> abusi = new List<AbuseCloudModel>();

            int? userID = null;
            if (!string.IsNullOrWhiteSpace(filters.Username))
            {
                userID = Cloud.Helper.GetCloudUserIDByUsername(filters.Username);
                if (userID == null)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_USERNAME_WRONG);
            }

            int? loginID = null;
            if (!string.IsNullOrWhiteSpace(filters.Login))
            {
                loginID = dal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(filters.Login).FirstOrDefault();
                if (loginID == null)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_ABUSE_LOGIN_WRONG);
            }

            if (filters.PageNum <= 0)
                filters.PageNum = 1;
            if (filters.PageSize <= 0)
                filters.PageSize = 1;

            DateTime? dataCreazioneDa = null;
            DateTime? dataCreazioneA = null;
            DateTime? dataCancellazioneDa = null;
            DateTime? dataCancellazioneA = null;
            if (filters.DataCreazione != null)
            {
                dataCreazioneDa = filters.DataCreazione.From;
                dataCreazioneA = filters.DataCreazione.To;
            }
            if (filters.DataCancellazione != null)
            {
                dataCancellazioneDa = filters.DataCancellazione.From;
                dataCancellazioneA = filters.DataCancellazione.To;
            }

            ObjectParameter totRecAbusi = new ObjectParameter("TotRec", SqlDbType.Int);

            string ipAddress = null;
            if (filters.IPAddresses != null && filters.IPAddresses.Any())
            {
                XML.StringCollection ipAddressCollection = new XML.StringCollection();
                ipAddressCollection.Items = filters.IPAddresses.Select(ip => ip).ToList();
                ipAddress = ipAddressCollection.ToXml();
            }

            string idStatiSegnalazione = null;
            if (filters.IDsStatoSegnalazione != null && filters.IDsStatoSegnalazione.Any())
            {
                XML.IntCollection idStatiSegnalazioneCollection = new XML.IntCollection();
                idStatiSegnalazioneCollection.Items = filters.IDsStatoSegnalazione.Select(id => id).ToList();
                idStatiSegnalazione = idStatiSegnalazioneCollection.ToXml();
            }

            string idTipoSegnalazioni = null;
            if (filters.IDsTipoSegnalazione != null && filters.IDsTipoSegnalazione.Any())
            {
                XML.IntCollection idSTipoSegnalazioniCollection = new XML.IntCollection();
                idSTipoSegnalazioniCollection.Items = filters.IDsTipoSegnalazione.Select(id => id).ToList();
                idTipoSegnalazioni = idSTipoSegnalazioniCollection.ToXml();
            }

            string sortingXml = null;
            if (!string.IsNullOrEmpty(filters.Sorting))
            {
                var sortingCollection = new XML.StringCollection { Items = filters.Sorting.Split(new[] { ',' }).ToList() };
                sortingXml = sortingCollection.ToXml();
            }


            ObjectResult<USP_Cloud_GetAbusesCloud_Result> abusiFromDal =
                dal.ArubaTechnorailContext.USP_Cloud_GetAbusesCloud(filters.IDSegnalazione, ipAddress, userID, loginID,
                    filters.Emergency, filters.DataInvioMailAbuso,
                    // filters.RispostaDettagliAbuso, filters.DataInvioMailDettagliAbuso, 
                    filters.RispostaAbuso,
                    dataCreazioneDa,
                    dataCreazioneA, filters.DataModifica, dataCancellazioneDa, dataCancellazioneA, idStatiSegnalazione,
                    filters.Operatore, filters.AskmeTicketID, idTipoSegnalazioni,
                    filters.SuperamentoLimitePeriodoRisposta
                    , filters.OrderId, sortingXml, filters.PageNum, filters.PageSize, totRecAbusi);

            abusi = abusiFromDal
                .Where(x =>
                    x.DataCreazione.HasValue &&
                    x.Emergency.HasValue &&
                    x.IDLogin.HasValue &&
                    x.IDSegnalazione.HasValue &&
                    x.IDStatoCloud.HasValue &&
                    x.IDStatoSegnalazione.HasValue &&
                    x.IDTipoAttacco.HasValue &&
                    x.IDTipoSegnalazione.HasValue
                    ).Select(a => new AbuseCloudModel()
                    {
                        DataCancellazione = a.DataCancellazione,
                        DataCreazione = a.DataCreazione.Value,
                        DataInvioMailAbuso = a.DataInvioMailAbuso,
                        //DataInvioMailDettagliAbuso = a.DataInvioMailDettagliAbuso,
                        DataModifica = a.DataModifica,
                        DataRispostaAbuso = a.DataRispostaAbuso,
                        //DataRispostaDettagliAbuso = a.DataRispostaDettagliAbuso,
                        DataUltimaSegnalazione = a.DataUltimaSegnalazione,
                        Dettaglio = a.Dettaglio,
                        AskmeTicketID = a.AskmeTicketID,
                        Emergency = a.Emergency.Value,
                        IDLogin = a.IDLogin.Value,
                        IDSegnalazione = a.IDSegnalazione.Value,
                        IDStatoCloud = a.IDStatoCloud.Value,
                        IDStatoSegnalazione = a.IDStatoSegnalazione.Value,
                        IDTipoAttacco = a.IDTipoAttacco.Value,
                        Login = a.Login,
                        Operatore = a.Operatore,
                        TotSegnalazioniLogin = a.TotSegnalazioniLogin ?? 0,
                        UserID = a.UserID,
                        Username = a.Username,
                        IDTipoSegnalazione = a.IDTipoSegnalazione.Value,
                        SuperamentoLimitePeriodoRisposta = a.SuperamentoLimitePeriodoRisposta ?? false,
                        OrderId = a.OrderId,
                        DettagliAnagrafica = new AbuseCloudRegistryDetails()
                        {
                            Cognome = a.Cognome,
                            Email = a.Email,
                            Nome = a.Nome,
                            IDTipoUtente = a.IDTipoUtente.Value,
                            NumeroCellulare = a.NumeroCellulare,
                            RagioneSociale = a.RagioneSociale
                        }
                    }).ToList();

            var userIds = abusi.Where(x => x.UserID.HasValue).Select(a => a.UserID.Value).ToList();

            List<CloudUser> users = new List<CloudUser>();

            if (userIds.Any())
            {
                users = wsAdminInterface.GetCloudUsers(userIds);

            }

            foreach (var abuso in abusi)
            {
                //Adding information about user
                var cu = users.FirstOrDefault(u => u.ID == abuso.UserID);
                if (cu == null)
                {
                    abuso.CloudUserStatus = null;
                }
                else
                {
                    abuso.CloudUserStatus = cu.Status;
                }

                //Complete with IP and Note
                abuso.Ips = GetAbuseCloudIps(null, abuso.IDSegnalazione).Items;

                if (filters.ResultSet == DTO.GetAbuseCloudResultSet.Full)
                {
                    abuso.Note = GetAbuseCloudNotes(null, abuso.IDSegnalazione).Items;
                }
            }

            response.Items = abusi;
            response.PageNum = filters.PageNum;
            response.TotalItems = (int)totRecAbusi.Value;

            return response;
        }

        public List<USP_Cloud_GetTotalCountPerType_Result> GetTotalCountPerType()
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetTotalCountPerType().ToList();
        }

        public PaginatedResult<AbuseNotaModel> GetAbuseCloudNotes(int? idNota, int? idSegnalazione, int? pageNum = null, int? pageSize = null)
        {
            var totRecNote = new ObjectParameter("TotRec", typeof(int));
            var notesFromDal = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseCloudNote(idNota, idSegnalazione, pageNum, pageSize, totRecNote).ToList();

            var notes = new PaginatedResult<AbuseNotaModel>() { PageNum = pageNum ?? 0, TotalItems = (int)totRecNote.Value };

            if (notesFromDal.Any())
            {
                notes.Items = notesFromDal.Select(r => new AbuseNotaModel()
                {
                    IDSegnalazione = r.IDSegnalazione.Value,
                    DataCreazione = r.DataCreazione.Value,
                    IDNota = r.IDNota.Value,
                    Nota = r.Nota,
                    Operatore = r.Operatore,
                    DataCancellazione = r.DataCancellazione
                })
                .Where(x => !x.DataCancellazione.HasValue)
                .ToList();
            }

            return notes;
        }

        public PaginatedResult<AbuseIPAddressModel> GetAbuseCloudIps(int? idIP, int? idSegnalazione, DateTime? dataDisconnessione = null, int? pageNum = null, int? pageSize = null)
        {
            var totRecIps = new ObjectParameter("TotRec", typeof(int));
            var ipsFromDal = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseCloudIps(idIP, idSegnalazione, dataDisconnessione, pageNum, pageSize, totRecIps).ToList();

            var ips = new PaginatedResult<AbuseIPAddressModel>() { PageNum = pageNum ?? 0, TotalItems = (int)totRecIps.Value };

            if (ipsFromDal.Any())
            {
                ips.Items = ipsFromDal.Select(r => new AbuseIPAddressModel()
                {
                    IDSegnalazione = r.IDSegnalazione.Value,
                    DataCenter = r.DataCenter.Value,
                    DataCreazione = r.DataCreazione.Value,
                    DataDisconnessione = r.DataDisconnessione,
                    DataModifica = r.DataModifica,
                    IDIp = r.IDIp.Value,
                    IPAddress = r.IPAddress,
                    VMUniqueName = r.VMUniqueName,
                    DataCancellazione = r.DataCancellazione
                }).ToList();
            }

            return ips;
        }

        public List<AbuseTipiAttaccoModel> GetAbuseTipiAttacco()
        {
            var tipiAttacco = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseTipiAttacco();
            List<AbuseTipiAttaccoModel> r = tipiAttacco.Select(x => new AbuseTipiAttaccoModel()
            {
                IDTipoAttacco = x.IDTipoAttacco,
                Descrizione = x.Descrizione
            }).ToList();
            return r;
        }

        public List<AbuseStatiSegnalazioniModel> GetAbuseStatiSegnalazioni()
        {
            var statiSegnalazioni = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseStatiSegnalazioni();
            List<AbuseStatiSegnalazioniModel> r = statiSegnalazioni.Select(x => new AbuseStatiSegnalazioniModel()
            {
                IDStatoSegnalazione = x.IDStatoSegnalazione,
                Descrizione = x.Descrizione
            }).ToList();
            return r;
        }

        public List<AbuseSettingsModel> GetAbuseSettings()
        {
            var s = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseSettings();
            List<AbuseSettingsModel> r = s.Select(x => new AbuseSettingsModel()
            {
                IDSetting = x.IDSetting,
                Key = x.Key,
                Value = x.Value
            }).ToList();
            return r;
        }

        public List<string> GetAbuseCloudOperators()
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetAbuseCloudOperators().ToList();
        }

        public PaginatedResult<AbuseCloudHistoryModel> GetAbuseCloudHistories(DTO.GetAbuseCloudHistoryRequest request)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));

            var res = dal.ArubaTechnorailContext.USP_Cloud_GetAbuseCloudHistory(request.DateHistoryFrom,
                request.DateHistoryTo, request.IdSegnalazione, request.PageNum, request.PageSize, totRec).ToList()
                .Select(x => new AbuseCloudHistoryModel
                {
                    IdSegnalazione = x.IDSegnalazione.Value,
                    DataCreazione = x.DataCreazione.Value,
                    DataInvioMailAbuso = x.DataInvioMailAbuso,
                    //DataInvioMailDettagliAbuso = x.DataInvioMailDettagliAbuso,
                    DataModifica = x.DataModifica,
                    DataRispostaAbuso = x.DataRispostaAbuso,
                    //DataRispostaDettagliAbuso = x.DataRispostaDettagliAbuso,
                    DateHistory = x.DateHistory.Value,
                    Emergency = x.Emergency.Value,
                    HistoryId = x.HistoryID.Value,
                    IdStatoSegnalazione = x.IDStatoSegnalazione.Value,
                    IdTipoAttacco = x.IDTipoAttacco.Value,
                    IdTipoSegnalazione = 0, // to be fixed
                    Operatore = x.Operatore

                }).ToList();

            var abuseCloudHistories =
                new PaginatedResult<AbuseCloudHistoryModel>
                {
                    PageNum = request.PageNum,
                    TotalItems = (int)totRec.Value,
                    Items = res
                };

            return abuseCloudHistories;

        }

        public CustomerCloudBalanceResultResponse GetCloudBalanceResult(int userId, DateTime datetime)
        {
            using (var client = new ServiceManager().GetWsAdminMasterClient())
            {
                var result = client.GetBalanceResult(new ServiceReferences.WsAdminMaster.GetBalanceResultRequest { UserId = userId, CurrentDate = datetime });

                if (!result.Success)
                {
                    var msg = string.Format("TECHNO_CLOUD_ReadModelInterface::GetCloudBalanceResult - Got Exception {0}", result.ExceptionInfo._message);
                    throw new Exception(msg);
                }

                if (result.Value.Any())
                {
                    var item = result.Value.First();

                    var response = new CustomerCloudBalanceResultResponse
                    {
                        AccountBalance = item.AccountBalance,
                        BalancedAmount = item.BalancedAmount,
                        Exceedance = item.Exceedance,
                        TotalAmount = item.TotalAmount,
                        VirtualAmount = item.VirtualAmount,
                        UserResources = item.UserResources.Select(ConvertWCFUserResourceExtendedToDTO).ToArray()
                    };

                    return response;
                }

                return CustomerCloudBalanceResultResponse.EmptyResponse;
            }
        }

        public PaginatedResult<Business.ReadModel.EndlessUser> GetEndlessUsers(int? UserID, int? pageSize, int? pageNum, string sortBy, string sortMode)
        {
            using (var client = new ServiceManager().GetWsAdminMasterClient())
            {
                var request = new GetEndlessUsersRequest 
                {
                    UserID = UserID,
                    Sort = new ServiceReferences.WsAdminMaster.Sorting
                    {
                        ByProperty = sortBy,
                        Descending = sortMode != "ASC"
                    }
                };

                if(pageSize.HasValue && pageNum.HasValue)
                {
                    request.Pagination = new ServiceReferences.WsAdminMaster.Pagination
                    {
                        Skip = pageNum.Value,
                        Take = pageSize.Value
                    };
                }

                var result = client.GetEndlessUsers(request);

                if (!result.Success)
                {
                    var msg = string.Format("TECHNO_CLOUD_ReadModelInterface::GetEndlessUsers - Got Exception {0}", result.ExceptionInfo._message);
                    throw new Exception(msg);
                }

                var parsedItems = result.Value.Items.Select(u => new Business.ReadModel.EndlessUser()
                 {
                     UserID = u.UserID,
                     Type = u.Type,
                     ExpirationDate = u.ExpirationDate
                 })
                .ToList();

                return new PaginatedResult<Business.ReadModel.EndlessUser>
                {
                    Items = parsedItems,
                    PageNum = pageNum.HasValue ? pageNum.Value : 0,
                    TotalItems = parsedItems.Count
                };
            }
        }

        private CustomerCloudUserResourceExtended ConvertWCFUserResourceExtendedToDTO(ServiceReferences.WsAdminMaster.UserResourceExtended ure)
        {
            return new CustomerCloudUserResourceExtended
            {
                BalancePeriod = new CustomerCloudBalancePeriod { BeginField = ure.BalancePeriod?.Begin, EndField = ure.BalancePeriod?.End },
                DataCenterId = ure.DataCenterID,
                ProductDescription = ure.ProductDescription,
                ProductId = ure.ProductId,
                ResourceId = ure.ResourceID,
                Type = ure.Type,
                Amount = ure.Amount,
            };
        }

        public int? GetCloudProductId(int articleId)
        {
            var res = dal.ArubaTechnorailContext.USP_GetCloudProductId(articleId).FirstOrDefault();
            if (res != null)
            {
                return res.Value;
            }
            return null;
        }

        public OverdraftOrdersToResume GetOverdraftOrdersToResume(DateTime? referenceDate, int pageSize)
        {
            return RemapCloudSqlException(() =>
            {
                var totRec = new ObjectParameter("TotRec", typeof(int));
                var usedDate = new ObjectParameter("UsedDate", typeof(DateTime));
                var items =
                    dal.ArubaTechnorailContext.USP_Cloud_GetOverdraftOrdersToResume(referenceDate, pageSize, totRec, usedDate)
                    .Select(u => new OverdraftOrderToResume
                    {
                        Data = u.Data,
                        Discount = u.Discount,
                        Eccedenza = u.Eccedenza,
                        FinePeriodo = u.FinePeriodo,
                        IDConguagliOrdiniCommerciali = u.IDConguagliOrdiniCommerciali,
                        IDOrdineEccedenza = u.IDOrdineEccedenza,
                        ImportoConguaglio = u.ImportoConguaglio,
                        InizioPeriodo = u.InizioPeriodo,
                        LastMessage = u.LastMessage,
                        LastUpdateOnUtc = u.LastUpdateOnUtc,
                        Source = (ConguagliOrdiniCommercialiSources)Enum.Parse(typeof(ConguagliOrdiniCommercialiSources), u.Source),
                        Status = (ConguagliOrdiniCommercialiStatuses)Enum.Parse(typeof(ConguagliOrdiniCommercialiStatuses), u.Status),
                        UserID = u.UserID
                    }).ToList();

                return new OverdraftOrdersToResume
                {
                    Items = items,
                    UsedDate = (DateTime)usedDate.Value,
                    TotalItems = (int)totRec.Value
                };
            });
        }

        public CloudComputing_C004_E GetOrderDataCloudComputing_C004_E(int orderID)
        {
            return RemapCloudSqlException(() =>
            {
                return dal.ArubaTechnorailContext.USP_Cloud_GetOrderDataCloudComputing_C004_E(orderID)
                    .Select(od => new CloudComputing_C004_E()
                    {
                        FlexibleContractID = od.FlexibleContractID,
                        EffectiveDate = od.InizioPeriodo,
                        ExpirationDate = od.FinePeriodo,
                        RegistryID = (int)od.IDAnagrafica,
                        OrderID = od.IDOrdine
                    })
                    .FirstOrDefault();
            });
        }

        public void SetCloudComputingC004(int orderID, string details)
        {
            RemapCloudSqlException(() =>
            {
                return dal.ArubaTechnorailContext.USP_Cloud_SetCloudComputing_C004(orderID, details);
            });
        }

        public bool ExistsCloudComputing_C004_EByOrderId(int orderID)
        {
            return RemapCloudSqlException(() =>
            {
                var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing_C004_EByOrderId(orderID).FirstOrDefault();
                return result != null;
            });
        }

        public bool IsAbuse(int cloudUserId)
        {
            return RemapCloudSqlException(() =>
            {
                var result = dal.ArubaTechnorailContext.USP_Cloud_IsAbuse(cloudUserId).FirstOrDefault();
                return result == 1;
            });
        }

        public BillingNoteAndContractCode GetBillingNotesAndContractCodes(int cloudUserId)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetBillingNotesAndContractCode(cloudUserId)
                .Select(u => new BillingNoteAndContractCode
                {
                    BillingNotes = u.BillingNote,
                    ContractCode = u.ContractCode
                }).FirstOrDefault();
        }

        public CloudBackupAccountDcService GetDcServiceByCloudBackupsAccountId(int cloudBackupAccountId)
        {
            return dal.ArubaTechnorailContext.USP_GetDcServiceByCloudBackupsAccountId(cloudBackupAccountId).Select(c => new CloudBackupAccountDcService()
            {
                CustomerEmail = c.Email,
                CustomerId = c.IdAnagrafica,
                DcServiceId = c.IdServizio,
                DcServiceName = c.Nome
            }).FirstOrDefault();
        }

        public CloudC4CGetChangedServicesResponse GetChangedServices(DateTime referenceDate, List<CloudFlexibleContract> contracts)
        {
            using (var client = new ServiceManager().GetWsAdminMasterClient())
            {
                var csds = client.GetChangedServices(new GetChangedServicesRequest()
                {
                    ReferenceDate = referenceDate,
                    UserIds = contracts.Select(x => x.UserID.Value).ToArray()
                });

                CloudC4CGetChangedServicesResponse r = null;
                if (csds.Success)
                {
                    r = new CloudC4CGetChangedServicesResponse();
                    AddC4CUser(r, csds.Value.GetChangeServicesData, contracts);
                }
                else
                {
                    var msg = string.Format("TECHNO_CLOUD_ReadModelInterface::GetChangedServices - Got Exception {0}", csds.ResultMessage);
                    throw new Exception(msg);
                }

                return r;
            }
        }

        private void AddC4CUser(CloudC4CGetChangedServicesResponse changedServices, GetChangeServicesData[] csds, List<CloudFlexibleContract> contracts)
        {
            var group = csds.Where(x => x.UserID.HasValue).GroupBy(x => new { x.UserID, x.Username });
            foreach (var gr in group)
            {
                var C4CUser = new C4CUser()
                {
                    UserName = gr.Key.Username,
                    PIVA = contracts.Where(x => x.UserID.Value == gr.Key.UserID.Value).FirstOrDefault()?.PartitaIva
                };
                AddChangedServices(C4CUser, csds.Where(x => x.UserID.HasValue && x.UserID.Value == gr.Key.UserID.Value).ToArray());
                changedServices.Users.Add(C4CUser);
            }
        }

        private void AddChangedServices(C4CUser c4CUser, GetChangeServicesData[] changeServicesDatas)
        {
            var group = changeServicesDatas.GroupBy(x => new { x.ChangeType, x.Datacenter, x.ServiceID, x.ServiceName, x.ServiceType });
            foreach (var gr in group)
            {
                var ChangedService = new ChangedService()
                {
                    ChangeType = gr.Key.ChangeType,
                    DataCenter = gr.Key.Datacenter,
                    ID = gr.Key.ServiceID,
                    Name = gr.Key.ServiceName,
                    Type = gr.Key.ServiceType
                };
                AddChanges(ChangedService,
                    changeServicesDatas
                    .Where(x =>
                    x.ChangeType == gr.Key.ChangeType &&
                    x.Datacenter == gr.Key.Datacenter &&
                    x.ServiceID == gr.Key.ServiceID &&
                    x.ServiceName == gr.Key.ServiceName &&
                    x.ServiceType == gr.Key.ServiceType).ToArray());
                c4CUser.ChangedServices.Add(ChangedService);
            }
        }

        private void AddChanges(ChangedService changedService, GetChangeServicesData[] changeServicesDatas)
        {
            var group = changeServicesDatas.GroupBy(x => new
            {
                x.ResourceID,
                x.ProductName,
                x.Quantity,
                x.ChangeType,
                x.Delta
            });
            foreach (var gr in group)
            {
                var Change = new Change()
                {
                    ResourceID = gr.Key.ResourceID,
                    ProductName = gr.Key.ProductName,
                    Quantity = gr.Key.Quantity.Value,
                    ChangeType = gr.Key.ChangeType,
                    Delta = gr.Key.Delta.Value
                };
                changedService.Changes.Add(Change);
            };
        }

        public List<AnagraficaTechnoExt> GetAnagraficaByUserIDs(int[] userIds)
        {
            return RemapCloudSqlException(() =>
            {
                XML.StringCollection UserIdCollection = new XML.StringCollection();
                UserIdCollection.Items = userIds.Select(uid => uid.ToString()).ToList();
                string Uids = UserIdCollection.ToXml();

                var items =
                     dal.ArubaTechnorailContext.USP_Cloud_GetAnagraficaByUserIDs(Uids)
                    .Select(c => new AnagraficaTechnoExt(c)).ToList();

                return items;
            });
        }


        public List<int> CheckConguagliOrdiniEccedenza(IEnumerable<int> idOrdiniEccedenza)
        {
            return RemapCloudSqlException(() =>
            {
                var inputPar = string.Join(",", idOrdiniEccedenza);
                return dal.ArubaTechnorailContext.USP_Cloud_CheckConguagliOrdiniEccedenza(inputPar)
                    .Where(i => i != null)
                    .Select(i => i.Value)
                    .ToList();
            });
        }

        public PaginatedResult<CloudOperazioniPlesk> GetPleskLicensesToCreateOrTerminate(int batchSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var items = dal.ArubaTechnorailContext.USP_BLK_GetPleskLicensesToCreateOrTerminate(1, batchSize, totRec);
            var plesks = items.GroupBy(i => i.IDCloudOperazioniPlesk)
                .Select(grp =>
                {
                    var plesk = grp.First();
                    return new CloudOperazioniPlesk
                    {
                        IDCloudOperazioniPlesk = plesk.IDCloudOperazioniPlesk,
                        CloudTipoOperazioniPlesk = (CloudTipoOperazioniPlesk)plesk.IDCloudTipoOperazioniPlesk,
                        IDTipoLicenza = plesk.IDTipoLicenza.GetValueOrDefault(),
                        CodiceLicenza = plesk.CodiceLicenza,
                        IDTipoLicenzaAddOn = grp.Where(x => x.IDTipoLicenzaAddOn != null).Select(x => (int)x.IDTipoLicenzaAddOn).ToArray()
                    };
                }).ToList();
            return new PaginatedResult<CloudOperazioniPlesk>
            {
                Items = plesks,
                PageNum = 1,
                TotalItems = (int)totRec.Value
            };
        }

        public PaginatedResult<CloudOperazioniPleskAutomation> GetRunningPleskAutomations(int page, int batchSize)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var items = dal.ArubaTechnorailContext.USP_BLK_GetRunningPleskAutomations(page, batchSize, totRec)
                .Select(x => new CloudOperazioniPleskAutomation
                {
                    IdCloudOperazioniPlesk = x.IdCloudOperazioniPlesk,
                    AutomaticProcessID = x.AutomaticProcessID,
                    AutomaticProcessType = (PleskAutomationProcessType)x.AutomaticProcessTypeID
                }).ToList();
            return new PaginatedResult<CloudOperazioniPleskAutomation>
            {
                Items = items,
                PageNum = 1,
                TotalItems = (int)totRec.Value
            };
        }

        public List<FlexibleContract> GetFlexibleContractsByContractCode(string contractCode)
        {
            return
                dal.ArubaTechnorailContext.USP_Cloud_GetFlexibleContractsByContractCode(contractCode)
                    .Select(f => new FlexibleContract
                    {
                        ActivationStatusID = f.ActivationStatusID,
                        ContractCode = f.ContractCode,
                        CreatedOnUtc = f.CreatedOnUtc,
                        DeletedOnUtc = f.DeletedOnUtc,
                        FlexibleContractID = f.FlexibleContractID,
                        HasActivationError = f.HasActivationError,
                        IDCloudComputing = f.IDCloudComputing,
                        InitialParameters = f.InitialParameters,
                        InvoiceFrequency = f.InvoiceFrequency,
                        LastMessage = f.LastMessage,
                        ModifiedOnUtc = f.ModifiedOnUtc,
                        MonthlyCommitment = f.MonthlyCommitment,
                        MonthlyProjection = f.MonthlyProjection,
                        MonthlyProjectionUpdatedOnUtc = f.MonthlyProjectionUpdatedOnUtc,
                        Note = f.Note,
                        OfferCode = f.OfferCode,
                        OperatorName = f.OperatorName,
                        StatusID = f.StatusID,
                        HideContractInCustomerArea = f.HideContractInCustomerArea
                    })
                    .ToList();
        }

        /// <summary>
        /// Se viene specificato il solo userId il flag di blocco fatturazione viene letto dalla CloudComputing,
        /// altrimenti viene letto dalla CloudComputing_DettagliRicariche per uno specifico ordine
        /// </summary>
        public bool? GetBloccoFatturazione(int userId, int? orderId)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetBloccoFatturazione(userId, orderId).FirstOrDefault();
        }

        public PaginatedResult<UtenteFatturazioneBloccata> GetUtentiFatturazioneBloccata(int pageNum, int pageSize, string sortBy, string sortMode)
        {
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var items = dal.ArubaTechnorailContext.USP_Cloud_GetUtentiFatturazioneBloccata(sortBy, sortMode, pageNum, pageSize, totRec)
                .Select(u => new UtenteFatturazioneBloccata()
                {
                    IDCloudComputing = u.IDCloudComputing,
                    UserID = u.UserID,
                    Username = u.Username,
                    CognomeRS = u.CognomeRS,
                    IDLogin = u.IDLogin,
                    Login = u.Login,
                    Nome = u.Nome,
                    RagioneSociale = u.RagioneSociale
                })
                .ToList();

            return new PaginatedResult<UtenteFatturazioneBloccata>
            {
                Items = items,
                PageNum = pageNum,
                TotalItems = (int)totRec.Value
            };
        }

        public PricelistType GetPricelistTypeBySAPCode(string sapCode)
        {
            var prlt = dal.ArubaTechnorailContext.USP_Cloud_GetPricelistTypeBySAPCode(sapCode).FirstOrDefault();

            return prlt == null ? null : new PricelistType()
            {
                PricelistTypeID = prlt.TipoListinoID,
                SAPCode = prlt.CodiceSAP,
                PricelistName = prlt.NomeListino,
                C4CCode = prlt.CodiceC4C,
                C4CCode_EN = prlt.CodiceC4C_EN
            };
        }

        public CloudUserOtpInfo GetCloudUserOtpInfo(int userID)
        {
            return wsAdminInterface.GetCloudUserOtpInfo(userID);
        }

        public List<PendingDcServiceCloudBackupProvisioning> GetPendingDcServiceCloudBackupProvisionings(int numMaxToPick, int numMaxRetry)
        {
            return dal.ArubaTechnorailContext.USP_GetPendingDcServiceCloudBackupProvisionings(numMaxToPick, numMaxRetry)
                .Select(p => new PendingDcServiceCloudBackupProvisioning()
                {
                    PendingDcServiceCloudBackupProvisioningId = p.IDServerDedicati_CloudBackup_Provisioning,
                    ArticleId = p.IDArticolo ?? 0,
                    DcServiceId = p.IDServerDedicato,
                    IDItems = p.IDItems,
                    ProvisioningType = (PendingDcServiceCloudBackupProvisioningType)p.TipoProvisioning,
                    IsRenew = p.Rinnovo > 0 ? true : false,
                    OrderId = p.IDOrdine ?? 0,
                    CloudBackupAccountId = p.CloudBackupAccountId,
                    CloudBackupArticleId = p.CloudBackupArticleId,
                    IDLogin = p.IDLogin ?? 0,
                    IsActiveServer = p.ServerAttivo,
                    ServerName = p.NomeServer,
                    ServerSpianato = p.ServerSpianato
                }).ToList();
        }

        public bool SchedaProductExist(int id)
        {
            return dal.ArubaTechnorailContext.USP_GetSchedaProducts()
                .FirstOrDefault(p => p.SchedaProdottoID == id) != null;
        }

        public List<SchedaProduct> GetSchedaProductList()
        {
            return dal.ArubaTechnorailContext.USP_GetSchedaProducts()
                .Select(p => new SchedaProduct()
                {
                    SchedaProductId = p.SchedaProdottoID,
                    Description = p.Descrizione,
                    CodeC4C = p.CodiceC4C,
                    EnCodeC4C = p.CodiceC4C_EN,
                    IsEnable = p.IsEnable,
                }).ToList();
        }

        public List<ProductListType> GetProductListTypes()
        {
            return dal.ArubaTechnorailContext.USP_GetTipiListino()
                .Select(p => new ProductListType()
                {
                    ListTypeId = p.TipoListinoID,
                    CodeSAP = p.CodiceSAP,
                    ListName = p.NomeListino,
                    CodeC4C = p.CodiceC4C,
                    EnCodeC4C = p.CodiceC4C_EN
                }).ToList();
        }

        public List<AnagraficaUser> GetUsersByUsernames(List<string> usernames)
        {
            XML.StringCollection usernamesCollection = new XML.StringCollection();
            usernamesCollection.Items = usernames;
            string usernamesXml = usernamesCollection.ToXml();

            return dal.ArubaTechnorailContext.USP_GetUsersByUsernames(usernamesXml)
                .Select(p => new AnagraficaUser()
                {
                    Login = p.Login,
                    Name = p.Nome,
                    Surname = p.Cognome,
                    Username = p.Username,
                    Language = p.Language,
                    Email = p.Email,
                    ContractCode = p.ContractCode
                }).ToList();
        }
        #region MyDatacenterCloudBackup provisioning

        public List<PendingMyDatacenterCloudBackupProvisioning> GetPendingMyDatacenterCloudBackupProvisionings(int numMaxToPick, int numMaxRetry)
        {
            return dal.ArubaTechnorailContext.USP_MyDatacenter_GetPendingCloudBackupProvisionings(numMaxToPick, numMaxRetry)
                .Select(p => new PendingMyDatacenterCloudBackupProvisioning()
                {
                    PendingMyDatacenterCloudBackupProvisioningId = p.IDServerDedicatiCloudBackup_MyDCProvisioning,
                    ArticleId = p.IDArticolo ?? 0,
                    ServiceId = p.IdServerDedicatiCloudBackup,
                    IDItems = p.IDItems,
                    ProvisioningType = (PendingMyDatacenterCloudBackupProvisioningType)p.TipoProvisioning,
                    IsRenew = p.Rinnovo > 0 ? true : false,
                    OrderId = p.IDOrdine ?? 0,
                    CloudBackupAccountId = p.AccountId,
                    CloudBackupArticleId = p.sdArticleId,
                    IDLogin = p.IDLogin,
                    IsActive = p.Attivo,
                    ServiceName = p.NomeCloudBackup,
                    DurationMonths = p.Durata,
                    ActivateImmediatly = p.ActivateImmediatly
                }).ToList();
        }

        #endregion

        public NotificheCredito GetNotificheCreditoByIDCloudComputing(int idCloudComputing)
        {
            return dal.ArubaTechnorailContext.USP_GetCloudComputingNotificheCredito(idCloudComputing)
                .Select(n => new NotificheCredito
                {
                    IDCloudComputing = n.IDCloudComputing,
                    FlagNotificationFiveDays = n.FlagNotificationFiveDays,
                    FlagNotificationOneDay = n.FlagNotificationOneDay,
                    FlagNotificationTwoDays = n.FlagNotificationTwoDays,
                    NotificheCreditoID = n.NotificheCreditoID
                })
                .SingleOrDefault();
        }


        public CloudUserExtraCreditResult GetCloudUserExtraCredit(int userId)
        {
            var uspResult = dal.ArubaTechnorailContext.USP_Cloud_GetUserExtraCredit(userId).SingleOrDefault();            

            if (uspResult != null)
            {
                using (var cloudComputingService = new ServiceManager().GetWsAdminService())
                {
                    var cloudUserInfo = cloudComputingService.GetUserInfoExtraCredit(userId); //GetUsers(new GetUsersRequest()

                    if (cloudUserInfo.Success)
                    {
                        var userFound = cloudUserInfo.Value;
                        if(userFound == null)
                        {
                            var msg = string.Format("TECHNO_CLOUD_ReadModelInterface::GetCloudUserExtraCredit - User not found (WsAdmin.GetUsers) userid={0}", userId);
                            throw new Exception(msg);
                        }

                        if (userFound.EndlessUser != null)
                            return null;

                        if (userFound.AvailableBalance > uspResult.CostoArticolo)
                        {
                            var dateToCheck = userFound.CreationDate.AddDays(uspResult.ExpirationDays.Value);
                            if (dateToCheck > DateTime.Now)

                                return new CloudUserExtraCreditResult
                                {
                                    ExpirationDate = dateToCheck,
                                    ExtraCredit = Math.Min(uspResult.ExtraCredit.Value, userFound.AvailableBalance - uspResult.CostoArticolo.Value)
                                };
                        }
                    }
                }
            }

            return null;
        }

        public string GetAruUsernameByLogin(int IdLogin)
        {
            var aruUsers = GetCloudComputingByIdLogin(IdLogin).Where(x => x.ServiceState == CloudServiceState.Active).ToList();
            return aruUsers.FirstOrDefault()?.Username;
        }

        public ConfigEvento[] GetConfigEventi(string tipoFlusso)
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetConfigEventi(tipoFlusso)
                .Select(e => new ConfigEvento 
                { 
                    GiorniScadenza = e.GiorniScadenza,
                    NomeEvento = e.NomeEvento,
                    Parametri = e.Parametri,
                    TipoEvento = e.TipoEvento,
                    TipoFlusso = e.TipoFlusso,
                    TipoUtente = e.TipoUtente
                })
                .ToArray();
        }

        public LogEvento[] GetLogEventi(string tipoFlusso, int[] usersIds)
        {
            XmlSerializer ser = new XmlSerializer(typeof(int[]));
            string usersIdsXml;
            using (var writer = new StringWriter())
            {
                ser.Serialize(writer, usersIds);
                usersIdsXml = writer.ToString();
            }

            return dal.ArubaTechnorailContext.USP_Cloud_GetLogEventi(tipoFlusso, usersIdsXml)
                .Select(l => new LogEvento 
                { 
                    CostoArticolo = l.CostoArticolo,
                    CreditoExtra = l.CreditoExtra,
                    DataEvento = l.DataEvento,
                    IDCloudComputing = l.IDCloudComputing,
                    NomeEvento = l.NomeEvento,
                    SuccessoNotifica = l.SuccessoNotifica,
                    SuccessoOperazione = l.SuccessoOperazione,
                    TipoEvento = l.TipoEvento,
                    TipoUtente = l.TipoUtente,
                    UserID = l.UserID,
                    DataEvasione = l.DataEvasione,
                    IDOrdine = l.IDOrdine
                }).ToArray();
        }

        public bool? IsTrialUser()
        {
            bool? isTrial = null;
            int? cloudComputingUserId = 0;

            //if current logged user is a reseller's customer then he is not a Trial user 
            if (UserContext.IsCloudResellerCustomerUser())
            {
                isTrial = false;
            }
            else
            {
                try
                {

                    var technorailReadInterface = new TECHNO_CLOUD_ReadModelInterface(null);

                    cloudComputingUserId = UserContext.IsCloudUser() ?
                        Interfaces.Cloud.Helper.GetCloudUserIDByUsername(UserContext.ProviderLogin) :
                        technorailReadInterface.GetClodComputingByIDLogin(UserContext.IDLoginTechnorail.Value)?.FirstOrDefault()?.UserID;

                    if (cloudComputingUserId.HasValue)
                    {
                        var serviceManager = new ServiceManager();
                        var wsAdminService = serviceManager.GetWsAdminService();

                        var resGetProfile = wsAdminService.GetUsersProfiles(new[] { cloudComputingUserId.Value });
                        if (resGetProfile.Success && resGetProfile.Value != null)
                        {
                            if (resGetProfile.Value.Any(prof => prof.Profile.Description.ToLower() == "trial"))
                            {
                                isTrial = true;
                            }
                            else
                            {
                                isTrial = false;
                            }
                        }
                    }
                }
                catch {/*intentionally suppressed all errors*/}
            }

            return isTrial;
        }

        public bool GetFoldersUser(string username) { 

            return true; 
        }

        public PaginatedResult<PleskTuxCareQueueToProcess> GetPleskTuxCareQueuesToProcess(int dataCenterId, int pageNum, int pageSize)
        {
            var totRec = new ObjectParameter("Total", typeof(int));

            var items = dal.ArubaTechnorailContext.USP_Cloud_GetPleskTuxCareQueuesToProcess(dataCenterId, pageNum, pageSize, totRec)
                .Select(x => new PleskTuxCareQueueToProcess
                {
                    CodiceLicenza = x.CodiceLicenza,
                    DatacenterID = x.DatacenterID,
                    DataFineElaborazione = x.DataFineElaborazione,
                    DataInserimento = x.DataInserimento,
                    DataPresaInCarico = x.DataPresaInCarico,
                    ExternalLicenseID = x.ExternalLicenseID,
                    IdCoda = x.IdCoda,
                    idLicenza = x.idLicenza,
                    idLicenzaMadre = x.idLicenzaMadre,
                    idTipoLicenza = x.idTipoLicenza,
                    Stato = (PleskTuxCareQueueStatuses)x.Stato,
                    TipoOperazione = (PleskTuxCareQueueOperationTypes)x.TipoOperazione
                }).ToList();

            return new PaginatedResult<PleskTuxCareQueueToProcess>
            {
                PageNum = pageNum,
                Items = items,
                TotalItems = (int)totRec.Value
            };
        }

        public IEnumerable<CloudComputing> GetCloudComputingByCF(string FiscalCode)
        {
            var result = dal.ArubaTechnorailContext.USP_Cloud_GetCloudComputing_By_CF(FiscalCode)
                .Select(c => new CloudComputing()
                {
                    ActivationDate = c.DataAttivazione,
                    CompanyID = c.CompanyID,
                    DeactivationDate = c.DataDisattivazione,
                    FriendCodeID = c.FriendCodeID,
                    GeneratedFriendCoupon = c.GeneratedFriendCoupon,
                    IDCloudComputing = c.IDCloudComputing,
                    ServiceType = (CloudComputingServiceType)c.IDCloudComputingTipoServizio,
                    IDLogin = c.IDLogin,
                    ServiceState = (CloudServiceState)c.IDStato,
                    LanguageCode = c.Language,
                    PaymentTypeId = c.IDTipoPagamenti,
                    ResellerName = c.RivenditoreNome,
                    ResellerTag = c.RivenditoreTag,
                    SMSAlert = c.AvvisiSMS,
                    ThresholdAlertSMS = c.SogliaAvvisiSMS,
                    UserID = c.UserID,
                    ParentCompanyId = c.ParentCompanyID,
                    CreditToAutoRecharge = c.CreditToAutoRecharge,
                    EnableAutoRecharge = c.EnableAutoRecharge ?? false,
                    Username = c.Username
                }).ToList();

            return result;
        }

        public IEnumerable<UsersWithoutAutorecharge> GetUsersWithoutAutorecharge()
        {
            return dal.ArubaTechnorailContext.USP_Cloud_GetUsersWithoutAutorecharge()
                .Select(uwa => new UsersWithoutAutorecharge()
                {                    
                    IDLogin = uwa.IDLogin,
                    UserID = uwa.UserID,
                    IDServizioAddebitoAutomatico = uwa.IDServizioAddebitoAutomatico,
                    LastEnabledOrDisabledDate = uwa.LastEnabledOrDisabledDate
                }).ToList();
        }

    }
}

