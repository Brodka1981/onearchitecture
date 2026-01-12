using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Cache;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static Aruba.Business.ReadModel.Consts;

namespace Aruba.Interfaces.ReadModel.Cache
{
    public class OrderCacheManager
    {
        private OrderCacheInput inputParams;
        private ConcurrentDictionary<string, OrderInfoInternal> ordersDataset;
        private UserContext userContext;

        public OrderCacheManager(UserContext context, List<ServiceTypes> serviceTypes, int? serviceId, string login, string orderId, 
            int? statusId, string sortBy, string sortMode, int? currentPage, int? pageSize, OrderCacheAction? cacheAction)
        {
            userContext = context;
            inputParams = new OrderCacheInput
            {
                ServiceTypes = serviceTypes,
                ServiceId = serviceId,
                Login = login,
                OrderId = orderId,
                StatusId = statusId,
                SortBy = sortBy,
                SortMode = sortMode,
                CurrentPage = currentPage,
                PageSize = pageSize,
                CacheAction = cacheAction ?? OrderCacheAction.None
            };
            ordersDataset = new ConcurrentDictionary<string, OrderInfoInternal>();
        }

        public async Task<OrderInfoResultInternal> GetOrders()
        {
            Init();

            //If inutile. Sempre true perchè cablata nell'init la modalità FullRefresh
            if (inputParams.CacheAction != OrderCacheAction.None)
            {
                await Task.WhenAll(
                    Task.Run(() => GetOrdersForDedicatedServers()),
                    Task.Run(() => GetOrdersForMyDatacenterServer()),                    
                    Task.Run(() => GetOrdersForMyDatacenterSwitch()),
                    Task.Run(() => GetOrdersForMyDatacenterFirewall()),
                    Task.Run(() => GetOrdersForMyDatacenterCloudBackup()),
                    Task.Run(() => GetOrdersForMyDatacenterBoxStorage()),
                    Task.Run(() => GetOrdersForMyDatacenter()),                    
                    Task.Run(() => GetOrdersForHousing()),
                    Task.Run(() => GetOrdersForCloud()),
                    Task.Run(() => GetOrdersForOffice()),
                    Task.Run(() => GetOrdersForSMS()),
                    Task.Run(() => GetOrdersForFiber())
                    ).ConfigureAwait(false);
            }

            var query = ordersDataset.Values.AsQueryable();

            if (inputParams.OrderId != null)
            {
                var isMultiOrder = inputParams.OrderId.ToLower().StartsWith("mo");

                query = isMultiOrder ? query.Where(e => e.MultiOrderId == inputParams.OrderId) : query.Where(e => e.IDOrdine.ToString() == inputParams.OrderId);
            }

            if (inputParams.ServiceId != null)
            {
                if (inputParams.ServiceTypes != null && inputParams.ServiceTypes.Contains(ServiceTypes.ServerGroup))
                {
                    query = query.Where(e => e.ServerGroupID == inputParams.ServiceId);
                }                                    
                else
                {
                    if (!inputParams.ServiceTypes.Contains(ServiceTypes.MyDatacenterModule)){
                        query = query.Where(e => e.ServiceId == inputParams.ServiceId);
                    }                    
                }
            }

            if (inputParams.StatusId != null)
                query = query.Where(e => e.Status == inputParams.StatusId);

            if (inputParams.ServiceTypes != null && inputParams.ServiceTypes.Count > 0 &&
                !inputParams.ServiceTypes.Contains(ServiceTypes.DedicatedServer) &&
                !inputParams.ServiceTypes.Contains(ServiceTypes.MyDataCenterSwitch) &&
                !inputParams.ServiceTypes.Contains(ServiceTypes.MyDataCenterFirewall) &&
                !inputParams.ServiceTypes.Contains(ServiceTypes.MyDataCenterCloudBackup) &&
                !inputParams.ServiceTypes.Contains(ServiceTypes.MyDatacenterBoxStorage)) 
                query = query.Where(e => inputParams.ServiceTypes.Contains((ServiceTypes)e.ServiceType));

            var totalCount = query.Count();
            if (inputParams.SortBy != null && inputParams.SortMode != null)
                query = query.OrderBy(inputParams.SortBy, inputParams.SortMode);

            if (inputParams.CurrentPage != null && inputParams.PageSize != null)
                query = query.Skip((inputParams.CurrentPage.Value - 1) * inputParams.PageSize.Value)
                             .Take(inputParams.PageSize.Value);

            var internalResult = new OrderInfoResultInternal
            {
                CurrentPage = inputParams.CurrentPage,
                TotRec = totalCount,
                OrderInfoList = query.ToList()
            };

            return internalResult;
        }

        private void Init()
        {
            if (inputParams.Login == null)
                throw new ArgumentNullException("Login can't be null");

            inputParams.CacheAction = OrderCacheAction.FullRefresh;

            if (inputParams.CacheAction == OrderCacheAction.ServiceOrders && inputParams.ServiceId == null)
                throw new ArgumentNullException("ServiceId can't be null");

            if (inputParams.CacheAction == OrderCacheAction.SingleOrder && inputParams.OrderId == null)
                throw new ArgumentNullException("OrderId can't be null");
        }

        private void GetOrdersForDedicatedServers()
        {
            if (!inputParams.ServiceTypes.Contains(ServiceTypes.DedicatedServer))
                return;

            var technorailDal = new ArubaTechnorailDAL();
            var orderFilter = GetOrderFilter(ServiceTypes.DedicatedServer);
            bool isServerGroup = inputParams.ServiceTypes.Contains(ServiceTypes.ServerGroup) && inputParams.ServiceId != null;
            var orderList = technorailDal.ArubaTechnorailContext.USP_GetOrdersForDedicatedServers(inputParams.ServiceId, inputParams.Login, orderFilter.OrderIds, orderFilter.LastOrderId, isServerGroup)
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
                    ServerGroupID = order.IDServerGroup,
                    IsPartOfMultiOrder = order.IsPartOfMultiOrder.Value,
                    OrderDescription = order.OrderDescription,
                    DiscountAmount = order.TotalDiscounts ?? decimal.Zero,
                    IsAutoRecharged = order.IsAutoRecharged ?? false,
                    IsFirstOrder = order.IsFirstOrder                    
                })
                .ToList();
            UpdateOrderDataSet(orderList);
        }

        private void GetOrdersForMyDatacenterServer()
        {
            if (inputParams.ServiceTypes.Count == 1 && inputParams.ServiceTypes.Contains(ServiceTypes.DedicatedServer))
            {
                var orderFilter = GetOrderFilter(ServiceTypes.DedicatedServer);
                var mainArticleIds = new List<int>() { 35 };
                GetOrdersForMyDatacenter(mainArticleIds, ServiceTypes.DedicatedServer, inputParams.ServiceId, orderFilter.OrderIds, orderFilter.LastOrderId);
            }
        }

        private void GetOrdersForMyDatacenterSwitch()
        {
            if (inputParams.ServiceTypes.Count == 1 && inputParams.ServiceTypes.Contains(ServiceTypes.MyDataCenterSwitch))
            {
                var orderFilter = GetOrderFilter(ServiceTypes.MyDataCenterSwitch);
                var mainArticleIds = new List<int>() { 6192 };
                GetOrdersForMyDatacenter(mainArticleIds, ServiceTypes.MyDataCenterSwitch, inputParams.ServiceId, orderFilter.OrderIds, orderFilter.LastOrderId);
            }
        }

        private void GetOrdersForMyDatacenterFirewall()
        {
            if (inputParams.ServiceTypes.Count==1 && inputParams.ServiceTypes.Contains(ServiceTypes.MyDataCenterFirewall))
            {
                var orderFilter = GetOrderFilter(ServiceTypes.MyDataCenterFirewall);
                var mainArticleIds = new List<int>() { 6193 };
                GetOrdersForMyDatacenter(mainArticleIds, ServiceTypes.MyDataCenterFirewall, inputParams.ServiceId, orderFilter.OrderIds, orderFilter.LastOrderId);
            }            
        }

        private void GetOrdersForMyDatacenterCloudBackup()
        {
            if (inputParams.ServiceTypes.Count == 1 && inputParams.ServiceTypes.Contains(ServiceTypes.MyDataCenterCloudBackup))
            {
                var orderFilter = GetOrderFilter(ServiceTypes.MyDataCenterCloudBackup);
                var mainArticleIds = new List<int>() { 6194 };
                GetOrdersForMyDatacenter(mainArticleIds, ServiceTypes.MyDataCenterCloudBackup, inputParams.ServiceId, orderFilter.OrderIds, orderFilter.LastOrderId);
            }
        }

        private void GetOrdersForMyDatacenterBoxStorage()
        {
            if (inputParams.ServiceTypes.Count == 1 && inputParams.ServiceTypes.Contains(ServiceTypes.MyDatacenterBoxStorage))
            {
                var orderFilter = GetOrderFilter(ServiceTypes.MyDatacenterBoxStorage);
                var mainArticleIds = new List<int>() { 6866 };
                GetOrdersForMyDatacenter(mainArticleIds, ServiceTypes.MyDatacenterBoxStorage, inputParams.ServiceId, orderFilter.OrderIds, orderFilter.LastOrderId);
            }
        }

        private void GetOrdersForMyDatacenter()
        {
            var orderFilter = GetOrderFilter(ServiceTypes.MyDatacenterModule);

            if (!inputParams.ServiceTypes.Contains(ServiceTypes.MyDatacenterModule))
                return;
            bool isServerGroup = inputParams.ServiceTypes.Contains(ServiceTypes.ServerGroup) && inputParams.ServiceId != null;

            var mainArticleIds = new List<int>() { 35, 6192, 6193, 6194, 6866 };
            GetOrdersForMyDatacenter(mainArticleIds, ServiceTypes.MyDatacenterModule, null, orderFilter.OrderIds, orderFilter.LastOrderId);
        }

        private void GetOrdersForMyDatacenter(List<int> mainArticleIds, ServiceTypes serviceType, int? serviceId = null, string orderIds = null, int? lastOrderId = null)
        {

            var technorailDal = new ArubaTechnorailDAL();
            string mainArticleIdsStr = String.Join(",", mainArticleIds);
            
            #region Query

            string sql = @"	declare @IdLogin int

	                        select @IdLogin = IdLogin from login where login=@Login
	                        select Multiordine.IdMultiOrdine,
                               max(Ordini.IDOrdine) IDOrdine,
	                           min(Ordini.DataOrdine) DataOrdine,
	                           min(Ordini.IdAnagrafica) IdAnagrafica,
	                           min(Items.IDPagamento) IDPagamento,

	                           21 ServiceType,

	                           ISNULL((
		                          SELECT ',' + CAST(o.IDArticolo AS VARCHAR(10)) 
		                          from Multiordine mo 
		                          inner join Ordini o on o.IdOrdine=mo.IdOrdine 		  		  
		                          where mo.IdMultiOrdine = Multiordine.IdMultiOrdine
		                          FOR XML PATH('')) , '')+
	                           ISNULL((
		                          SELECT ',' + CAST(i.IDArticolo AS VARCHAR(10)) 
		                          from Multiordine mo 		  
		                          inner join Items i on mo.IdOrdine=i.IdOrdine 		  
		                          where mo.IdMultiOrdine = Multiordine.IdMultiOrdine
		                          FOR XML PATH('')) , '') AS ArticleIDs,

	                           CASE
		                        WHEN MAX(CAST(Ordini.Annullato AS tinyint)) IS NOT NULL AND MAX(CAST(Ordini.Annullato AS tinyint))=1 THEN 5                                    --Items.FlagDisdetto = 1 -> 5-Cancelled
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MAX(Items.IDTipoPagamenti) IN (110, 116, 117, 118, 120, 121) AND (max(P.DataConto) IS NOT NULL OR max(P2.DataConto) IS NOT NULL) AND MIN(CAST(Items.FlagEvaso AS SMALLINT)) = 1 THEN 4 --paid order
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MAX(Items.IDTipoPagamenti) IN (110, 116, 117, 118, 120, 121) AND (max(P.DataConto) IS NOT NULL OR max(P2.DataConto) IS NOT NULL) AND MIN(CAST(Items.FlagEvaso AS SMALLINT)) = 0 THEN 3 --paid order, processing		
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MAX(CASE WHEN PSDD_Pay.State = 'REJECTED' AND P2.DataConto IS NOT NULL THEN 1 ELSE 0 END) = 1 THEN 4 -- rejected SDD payment but paid with SDO   -> 4 - Paid SDD payment				    
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 0 AND max(PSDD.State) = 'BEGIN' THEN 7 -- processing SDD payment    -> 7-Being processed				    
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MAX(CASE WHEN PSDD_Pay.State = 'REJECTED' THEN 1 ELSE 0 END) = 1 THEN 8 -- rejected SDD payment    -> 8 - Rejected SDD payment
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 0 AND MAX(Items.IDTipoPagamenti) IN (110, 116, 117, 118, 120, 121) THEN 1 --unpaid fake payment
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MAX(Items.IDTipoPagamenti) IN (110, 116, 117, 118, 120, 121) AND max(P.DataConto) IS NULL AND max(P2.DataConto) IS NULL THEN 1 --unpaid fake payment
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MAX(Items.IDTipoPagamenti) NOT IN (110, 116, 117, 118, 120, 121) THEN 4 --standard payment
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 0 AND MAX(Items.IDTipoPagamenti) NOT IN (110, 116, 117, 118, 120, 121) THEN 1 --unpaid standard payment
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MIN(CAST(Items.FlagEvaso AS SMALLINT)) = 1 THEN 4         --Items.IDPagamento != null AND Items.FlagEvaso = 1    -> 4-Processed
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 1 AND MIN(CAST(Items.FlagEvaso AS SMALLINT)) = 0 THEN 3         --Items.IDPagamento != null  & Items.FlagEvaso = 0 -> 3-Processing
		                        WHEN MAX(CASE WHEN Items.IDPagamento IS NULL THEN 0 ELSE 1 END) = 0 THEN 1 --Items.IDPagamento = null  -> 1-Inserted
		                        END AS [Status],
	                            sum(Items.Costo) TotalCosto,
		                        ROUND(CAST(sum(Items.Costo) * (1+ max(AI.PercentualeIVA)/100) AS MONEY), 2) AS TotalCostWithVat,
		                        'SERVIZI DATACENTER' OrderDescription,
		                        SUM(CASE WHEN Items.Costo<0 THEN Items.Costo ELSE 0 END) TotalDiscounts,
		                        CAST(CASE WHEN min(saao.IDServizioAddebitoAutomatico) IS NOT NULL THEN 1
		                              ELSE 0  
		                         END AS BIT) AS IsAutoRecharged		
                          from Multiordine 
                          inner join Ordini on Multiordine.IdOrdine=Ordini.IdOrdine
                          inner join Items on Items.IdOrdine=Ordini.IdOrdine      
                          LEFT OUTER JOIN [dbo].Pagamenti P ON P.IDPagamento = Items.IDPagamento
                          LEFT OUTER JOIN [dbo].PagamentoAggiuntivo PA ON PA.IDPagamento = P.IDPagamento
                          LEFT OUTER JOIN [dbo].Pagamenti P2 ON P2.IDPagamento = PA.IDPagamentoAgg
                          LEFT OUTER JOIN [dbo].PagamentiSDD PSDD ON PSDD.IdPagamentoSDD = (SELECT MAX(PSDD2.IdPagamentoSDD) FROM PagamentiSDD PSDD2 WHERE PSDD2.IDOrdine = Ordini.IDOrdine) 
                          LEFT OUTER JOIN [dbo].PagamentiSDD PSDD_Pay ON PSDD_Pay.IdPagamento = Items.IDPagamento AND PSDD_Pay.IDOrdine = Items.IDOrdine
                          INNER JOIN AliquoteIva AI ON AI.IDAliquotaIVA = Ordini.IDAliquotaIVA	
                          LEFT OUTER JOIN [dbo].[ServiziAddebitiAutomaticiOrdini] saao ON saao.IDOrdine = Ordini.IDOrdine	
                         where  
                          --exists 
                          Multiordine.IdMultiordine in 
	                        (select mo.IdMultiordine
		                          from Multiordine mo 
		                          inner join Ordini o on o.IdOrdine=mo.IdOrdine 
		                          inner join Items i on o.IdOrdine=i.IdOrdine 
		                          inner join Login l on l.IdAnagrafica = o.IdAnagrafica
		                          where l.login=@Login
		                            and i.idareavendita = 6  
			                        and (@ServiceId is null or i.Idcollegamento = @ServiceId)
			                        and o.IdArticolo in (SELECT Item from dbo.fn_SplitString(@MainArticleIds, ','))
			                        and (
				                           (Ordini.IDArticolo = 35 and exists (select * from ServerDedicati where IdLogin=@IdLogin and IDServerDedicato = items.IDCollegamento and (@ServiceId is null or IDServerDedicato = @ServiceId) ))
				                        or (Ordini.IDArticolo = 6192 and exists (select * from ServerDedicatiSwitch where IdLogin=@IdLogin and IDServerDedicatiSwitch = items.IDCollegamento and (@ServiceId is null or IDServerDedicatiSwitch = @ServiceId) ))
				                        or (Ordini.IDArticolo = 6193 and exists (select * from ServerDedicatiFirewall where IdLogin=@IdLogin and IDServerDedicatiFirewall = items.IDCollegamento and (@ServiceId is null or IDServerDedicatiFirewall = @ServiceId) ))
				                        or (Ordini.IDArticolo = 6194 and exists (select * from ServerDedicatiCloudBackup where IdLogin=@IdLogin and IDServerDedicatiCloudBackup = items.IDCollegamento and (@ServiceId is null or IDServerDedicatiCloudBackup = @ServiceId) ))
				                        or (Ordini.IDArticolo = 6866 and exists (select * from ServerDedicatiBoxStorage where IdLogin=@IdLogin and IDServerDedicatiBoxStorage = items.IDCollegamento and (@ServiceId is null or IDServerDedicatiBoxStorage = @ServiceId) ))
		                            )
			                        --and mo.IdMultiOrdine=Multiordine.IdMultiOrdine
	                               )      
                           AND 
                           ((@LastOrderId IS NULL OR Ordini.IDOrdine > @LastOrderId) OR 
	                            (@OrderIds IS NULL OR Ordini.IDOrdine IN (SELECT Item from dbo.fn_SplitString(@OrderIds, ',')))
	                        ) 	
                           group by Multiordine.IdMultiOrdine";

            #endregion

            #region Parameters

            var parameters = new List<SqlParameter>()
            {
                new SqlParameter()
                {
                    ParameterName = "@Login",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = 100,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)inputParams.Login ?? DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@MainArticleIds",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = 255,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)mainArticleIdsStr ?? DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@ServiceId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = serviceId ?? SqlInt32.Null
                },
                new SqlParameter()
                {
                    ParameterName = "@OrderIds",
                    SqlDbType = System.Data.SqlDbType.VarChar,
                    Size = -1,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = (object)orderIds ?? DBNull.Value
                },
                new SqlParameter()
                {
                    ParameterName = "@LastOrderId",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Input,
                    Value = lastOrderId ?? SqlInt32.Null
                }
            };

            #endregion

            var orderList = technorailDal.ArubaTechnorailContext.Database.SqlQuery<Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults.GetOrdersForMyDatacenter_QueryResult>(sql, parameters.ToArray())
                .Select(order => new OrderInfoInternal
                {
                    ArticleIDs = order.ArticleIDs,
                    DataOrdine = order.DataOrdine,
                    IDAnagrafica = order.IdAnagrafica,
                    IDOrdine = order.IdOrdine,
                    IDPagamento = order.IDPagamento,
                    ServiceType = (int)ServiceTypes.MyDatacenterModule, // (int)serviceType,
                    Status = order.Status,
                    TotalCosto = order.TotalCosto,
                    TotalCostWithVat = order.TotalCostWithVat,
                    MainCategoryCode = "MYDATACENTER", //order.MainCategoryCode,
                    ServiceId = serviceId, 
                    IsPartOfMultiOrder = false,//order.IsPartOfMultiOrder.Value,
                    OrderDescription = order.OrderDescription,
                    DiscountAmount = order.TotalDiscounts ?? decimal.Zero,
                    IsAutoRecharged = order.IsAutoRecharged ?? false,
                    IsFirstOrder = true,
                    MultiOrderId = order.IdMultiOrdine.Trim()
                })
                .ToList();

            UpdateOrderDataSet(orderList);
        }

        private void GetOrdersForHousing()
        {
            if (!inputParams.ServiceTypes.Contains(ServiceTypes.Housing))
                return;

            var technorailDal = new ArubaTechnorailDAL();
            var orderFilter = GetOrderFilter(ServiceTypes.Housing);
            bool isServerGroup = inputParams.ServiceTypes.Contains(ServiceTypes.ServerGroup) && inputParams.ServiceId != null;
            var orderList = technorailDal.ArubaTechnorailContext.USP_GetOrdersForHousing(inputParams.ServiceId, inputParams.Login, orderFilter.OrderIds, orderFilter.LastOrderId, isServerGroup)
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
                    ServerGroupID = order.IDServerGroup,
                    OrderDescription = order.OrderDescription,
                    DiscountAmount = order.TotalDiscounts ?? decimal.Zero,
                    IsAutoRecharged = order.IsAutoRecharged ?? false,
                    IsFirstOrder =order.IsFirstOrder,
                    MultiOrderId = !string.IsNullOrWhiteSpace(order.MultiOrderId) ? order.MultiOrderId.Trim() : null
                })
                .ToList();
            UpdateOrderDataSet(orderList);
        }

        private void GetOrdersForCloud()
        {
            if (!inputParams.ServiceTypes.Contains(ServiceTypes.Cloud))
                return;

            var technorailDal = new ArubaTechnorailDAL();
            var cloudTechno = new TECHNO_CLOUD_ReadModelInterface(userContext);

            var cloudDetails = cloudTechno.GetCloudDetailsEntity(userContext.UserName, userContext.IDAnagraficaTechnorail.Value);

            var orderFilter = GetOrderFilter(ServiceTypes.Cloud);
            var orderList = technorailDal.ArubaTechnorailContext.USP_GetOrdersForCloud(inputParams.ServiceId, inputParams.Login, orderFilter.OrderIds, orderFilter.LastOrderId)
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
                    CloudPaidWithVoucher = order.CloudPaidWithVoucher,
                    IsPaymentDisabled = cloudDetails == null ? false : cloudDetails.IsCloudDisabled
                })
                .ToList();
            UpdateOrderDataSet(orderList);
        }

        private void GetOrdersForOffice()
        {
            if (!inputParams.ServiceTypes.Contains(ServiceTypes.MSOffice))
                return;

            var technorailDal = new ArubaTechnorailDAL();
            var deliverDal = new ArubaDeliveryReadDAL();
            var totRec = new ObjectParameter("TotRec", typeof(int));
            var result = technorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(inputParams.Login).SingleOrDefault();
            if (result == null)
                throw new Exception(String.Format("Login {0} not found", inputParams.Login));
            var office365Licenses = deliverDal.Context.GetOffice365ServiceByIdUser(result.Value, null, null, null, null, null, totRec)
                .Select(x => new Office365LicenseInfo()
                {
                    LicenseId = x.LicenseId,
                    PrimaryDomainName = x.PrimaryDomainName
                })
                .ToList();
            var office365Ids = string.Join(",", office365Licenses.Select(item => item.LicenseId.ToString()).ToArray());

            var orderFilter = GetOrderFilter(ServiceTypes.MSOffice);
            var orderList = technorailDal.ArubaTechnorailContext.USP_GetOrdersForOffice(inputParams.ServiceId, inputParams.Login, orderFilter.OrderIds, office365Ids, orderFilter.LastOrderId)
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
                    IsAutoRecharged = order.IsAutoRecharged ?? false
                })
                .ToList();
            UpdateOrderDataSet(orderList);
        }

        private void GetOrdersForSMS()
        {
            if (!inputParams.ServiceTypes.Contains(ServiceTypes.Sms))
                return;

            var locTechnorailDal = new ArubaTechnorailDAL();
            var orderFilter = GetOrderFilter(ServiceTypes.Sms);
            var orderList = locTechnorailDal.ArubaTechnorailContext.USP_GetOrdersForSMS(inputParams.ServiceId, inputParams.Login, orderFilter.OrderIds, orderFilter.LastOrderId)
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
                    Profile = order.SmsProfile,
                    DiscountAmount = order.TotalDiscounts ?? decimal.Zero,
                    IsAutoRecharged = order.IsAutoRecharged ?? false
                })
                .ToList();
            if (orderList.Count > 0)
            {
                decimal? idAnagrafica = orderList.FirstOrDefault().IDAnagrafica;
                if (idAnagrafica.HasValue)
                {
                    var anagraficaUtente = locTechnorailDal.ArubaTechnorailContext.USP_Anagrafica_GetAnagraficaByIDAnagrafica(Convert.ToInt32(idAnagrafica.Value)).ToList();
                    if (anagraficaUtente != null && anagraficaUtente.Count() > 0)
                    {
                        if(anagraficaUtente.FirstOrDefault().IDTipoUtenteAnagrafica == 1)
                        foreach (OrderInfoInternal o in orderList)
                        {
                            o.IsPaymentDisabled = true;
                        }

                    }
                }
            }
            UpdateOrderDataSet(orderList);
        }

        private void GetOrdersForFiber()
        {
            if (!inputParams.ServiceTypes.Contains(ServiceTypes.Fiber))
                return;

            var technorailDal = new ArubaTechnorailDAL();
            var deliverDal = new ArubaDeliveryReadDAL();
            var loginId = technorailDal.ArubaTechnorailContext.USP_Anagrafica_GetIDLoginByLogin(inputParams.Login).SingleOrDefault();
            if (loginId == null)
                throw new Exception(string.Format("Login {0} not found", inputParams.Login));

            var fibers = deliverDal.Context.CustomerGetFiberServices(loginId, null)
                .Select(x => new { x.ServiceId, x.IsMise, x.ServiceStatusId, x.DocumentMISEStatus })
                .ToArray();

            var ids = string.Join(",", fibers.Select(item => item.ServiceId.ToString()).ToArray());

            var orderFilter = GetOrderFilter(ServiceTypes.Fiber);
            var orderList = technorailDal.ArubaTechnorailContext.USP_GetOrdersForFiber(inputParams.ServiceId, inputParams.Login, orderFilter.OrderIds, ids, orderFilter.LastOrderId);

            var result = new List<OrderInfoInternal>();
            foreach (var order in orderList) {
                var fiberDetails = fibers.Where(f => f.ServiceId == order.IDService).FirstOrDefault();
                var extendedOrderInfo = new OrderInfoInternal()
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
                    AssociatedServiceStatus = fiberDetails?.ServiceStatusId,
                    //Allow FIBER MISE order payemnt only if  fiber status is Active or Suspended and DocumentMISEStatus is ProcessCompleted
                    IsPaymentDisabled = fiberDetails != null && fiberDetails.IsMise
                        &&
                        !(
                            (fiberDetails.ServiceStatusId == (int)ConnectivityServiceStatus.Active || fiberDetails.ServiceStatusId == (int)ConnectivityServiceStatus.Suspended)
                            && fiberDetails.DocumentMISEStatus == (int)CustomerDocumentMISEStatus.ProcessCompleted
                        )
                };
                result.Add(extendedOrderInfo);
            }

            UpdateOrderDataSet(result);
        }

        private OrderFiler GetOrderFilter(ServiceTypes serviceType)
        {
            OrderFiler result = new OrderFiler();

            var query = ordersDataset.Values.AsQueryable();
            query = query.Where(item => item.ServiceType == (int)serviceType && (item.Status != (int)OrderStatus.Cancelled && item.Status != (int)OrderStatus.Processed));
            if (inputParams.CacheAction == OrderCacheAction.ServiceOrders)
                query = query.Where(item => item.ServiceId == inputParams.ServiceId);

            if (inputParams.CacheAction == OrderCacheAction.SingleOrder)
            {
                result.OrderIds = inputParams.OrderId.ToString();
            }
            else
            {
                var ordersList = query.ToList();
                if (ordersList.Count > 0)
                    result.OrderIds = string.Join(",", ordersList.Select(item => item.IDOrdine.ToString()).ToArray());
            }
            result.LastOrderId = ordersDataset.Values.Max(item => item.IDOrdine);
            return result;
        }

        private void UpdateOrderDataSet(List<OrderInfoInternal> orderList)
        {
            orderList.ForEach((order) =>
            {
                OrderInfoInternal item = null;

                string orderCode = order.HasMultiOrderId ? order.MultiOrderId : order.IDOrdine.Value.ToString();

                if (ordersDataset.ContainsKey(orderCode))
                {
                    if (!ordersDataset.TryRemove(orderCode, out item))
                        throw new InvalidOperationException(string.Format("Couldn't remove order ", orderCode));
                }
                ordersDataset.TryAdd(orderCode, order);
            });
        }

        private class OrderFiler
        {
            public string OrderIds { get; set; }

            public int? LastOrderId { get; set; }
        }
    }
}