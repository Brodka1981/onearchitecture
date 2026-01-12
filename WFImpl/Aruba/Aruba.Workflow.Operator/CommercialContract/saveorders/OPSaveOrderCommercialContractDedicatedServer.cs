using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Data;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;
using System.Transactions;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPSaveOrderCommercialContractDedicatedServer : OperationBase<DTO.CommercialContractOrdersToProcess, DTO.CommercialContractOrderFinalize, NullWorkflowOperationValidator<DTO.CommercialContractOrdersToProcess>>
    {

        private readonly CommercialContractHelpers commercialContractHelpers = new CommercialContractHelpers();

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrderCommercialContractDedicatedServer(DTO.CommercialContractOrdersToProcess parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {

                var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                var contractCurrentVersion = technorailReadModelInterface.GetCommercialContract(Parameter.ContractId, Parameter.VersionId);
                Business.ReadModel.CommercialContractCalendarSpan ordersDuration = commercialContractHelpers.GetOrderDurationDay(contractCurrentVersion);

                var result = new DTO.CommercialContractOrderFinalize();
                result.AssignedServices = new List<CommercialContractAssignedService>();
                result.OrderItems = new List<CommercialContractOrderItem>();
                result.OrderPayments = new List<CommercialContractOrderPayment>();
                result.ContractCode = Parameter.ContractCode;
                result.VersionId = Parameter.VersionId;
                result.Duration = Parameter.Duration;

                int customerId = Parameter.CustomerId;
                int loginId = Parameter.LoginId;
                int? salesAreaId = commercialContractHelpers.GetCommercialContractSalesAreaId();

                var technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var assignedServices = new List<ServiceInserted>();

                using (var transation = new TransactionScope())
                {
                    foreach (var order in Parameter.Orders.Where(o=>o.Articles.Any()))
                    {
                        //Get master ArticleId
                        decimal? OrderIDArticle = GetOrderIDArticle();

                        //Insert Order
                        var paymentTypeId = !order.PaymentIsAnticipated ? order.PaymentTypeId.ToStringEx() : null;

                        var orderInsertedRes = technorailModelInterface.InsertOrder(new DTO.ArubaOrder() {
                            ArticleID = OrderIDArticle.Value.ToInt(),
                            CustomerID = customerId,
                            IpAddress = (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0",
                            OrderDate = DateTime.Now,
                            PaymentType = paymentTypeId,
                            RivAna = 230,
                            VatRateCode = Parameter.VatRateCode
                        });

                        var orderId = Convert.ToInt32(orderInsertedRes.ReturnValue);
                        if (orderId > 0)
                        {
                            order.OrderInserted = orderId;

                            //Insert new service or get and values order if exists
                            var servicesInserted = AddOrGetServices(order, orderId, customerId, loginId, Parameter.Orders, assignedServices);

                            //Insert items
                            foreach (var service in servicesInserted)
                            {
                                foreach (var article in order.Articles)
                                {
                                    var itemQuantity = article.Quantity;
                                    var itemPrice = article.Price;

                                    article.FuturePrice = article.Price;
                                    

                                   
                                        var itemInsertedRes = technorailModelInterface.InsertItem(new ArubaOrderItem()
                                        {
                                            OrderID = orderId,
                                            ArticleID = article.ArticleID,
                                            SaleAreaID = salesAreaId,
                                            AnagFatID = customerId,
                                            Price = itemPrice,
                                            FuturePrice = itemPrice,
                                            Duration = article.Duration,
                                            Quantity = itemQuantity,
                                            LinkID = service.ServiceId,
                                            Renew = article.IsRenew ? 1 : 0,
                                            OrderedPackageID = article.IsBundle ? service.OrderedPackageId : (int?)null,
                                            SaleTypeID = article.SalesTypeId,
                                            Description =(service.IsCustom ? article.Description : article.ItemDescription),
                                            DismissFlag = false,
                                            EvadedFlag = false,
                                            InvoiceClosedFlag = false,
                                            LooseCreditFlag = false
                                        });                                   

                                    if (itemInsertedRes.ReturnValue <= 0)
                                    {
                                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_INSERT_ITEM_ORDER_FAILED.AddPar(itemInsertedRes.DescErrore));
                                    }

                                    result.OrderItems.Add(new CommercialContractOrderItem()
                                    {
                                        CommContractsServicesItemsID = article.ServicesItemsId,
                                        IdItem = itemInsertedRes.ReturnValue,
                                        OrderId = orderId
                                    });
                                }

                                //Cal new expire date
                                var newExpirationDate = service.ExpirationDate;
                                if(service.IsRenew){
                                    //Renew
                                    if(newExpirationDate.HasValue){

                                        DateTime forcedExpirationDate = newExpirationDate.Value;
                                        if (ordersDuration.Months > 0) forcedExpirationDate = forcedExpirationDate.AddMonths(ordersDuration.Months);
                                        if (ordersDuration.Days > 0)
                                        {
                                            newExpirationDate = forcedExpirationDate.AddDays(ordersDuration.Days);
                                        }
                                        else
                                        {
                                            newExpirationDate = newExpirationDate.Value.AddMonths(Parameter.Duration);
                                        }

                                    } else{
                                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_ASSIGNEDSERVICE_EXPIRATIONDATE_NULL.AddPar(service.ServiceId));
                                    }
                                }
                                else if(service.InsertedNow)
                                {
                                    //First purchase
                                    DateTime forcedExpirationDate = DateTime.Now;
                                    if (ordersDuration.Months > 0) forcedExpirationDate = forcedExpirationDate.AddMonths(ordersDuration.Months);
                                    if (ordersDuration.Days > 0)
                                    {
                                        newExpirationDate = forcedExpirationDate.AddDays(ordersDuration.Days);
                                    }
                                    else
                                    {
                                        newExpirationDate = DateTime.Now.AddMonths(Parameter.Duration);
                                    }
                                }

                                service.ExpirationDate = newExpirationDate;

                                //Set result
                                assignedServices.Add(service);
                            }

                            AddResult(result, servicesInserted, order);
                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_INSERT_ORDER_FAILED.AddPar(orderInsertedRes.DescErrore));
                        }
                    }

                    transation.Complete();
                }

                Result = result;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_SAVEORDER_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private void AddResult(CommercialContractOrderFinalize resultCollection, List<ServiceInserted> results, DTO.CommercialContractServiceOrder order)
        {
            foreach (ServiceInserted result in results)
            {
                CommercialContractAssignedService assignedService = resultCollection.AssignedServices.SingleOrDefault(service => service.CommContractServiceId == order.CommContractServiceId && service.ServiceId == result.ServiceId);

                if (assignedService == null)
                {
                    resultCollection.AssignedServices.Add(new CommercialContractAssignedService()
                    {
                        CommContractServiceId = order.CommContractServiceId,
                        ServiceType = order.ServiceType,
                        ServiceDescription = order.ServiceDescription,
                        ServiceId = result.ServiceId,
                        ExpirationDate = result.ExpirationDate,
                        StatusId = 1,
                        OrdersInserted = new List<int> { result.OrderInserted }
                    });
                }
                else
                {
                    assignedService.OrdersInserted.Add(result.OrderInserted);
                }
            }

            resultCollection.OrderPayments.Add(new CommercialContractOrderPayment
            {
                OrderId = order.OrderInserted,
                PaymentTypeId = order.PaymentTypeId,
                IsAnticipated = order.PaymentIsAnticipated,
                TotalPrice = order.Articles.Sum(article => article.Price)
            });
        }

        private List<ServiceInserted> AddOrGetServices(DTO.CommercialContractServiceOrder order, int orderId, int customerId, int loginId, List<DTO.CommercialContractServiceOrder> ordersToProcess, List<ServiceInserted> processedServices)
        {
            var servicesInserted = new List<ServiceInserted>();
            var technorailModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            var technorailServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            //Get MultiOrder to take
            string multiOrderId = GetMultiOrderIdForServerName();
            int maxIncrementalPrg = GetMaxIncrementalForServerName(multiOrderId);

            IEnumerable<DTO.CommercialContractServiceOrder> serviceOrders = ordersToProcess.Where(orderToProcess => orderToProcess.CommContractServiceId == order.CommContractServiceId);
            IEnumerable<ServiceInserted> assignedServices = processedServices.Where(service => service.CommContractServiceId == order.CommContractServiceId);
            List<CommercialContractServiceOrderItem> orderArticles = serviceOrders.SelectMany(serviceOrder => serviceOrder.Articles).ToList();

            int? bundleId = technorailServReadModelInterface.GetBundleIdOfOfArticle(order.ServiceArticleID);
            if (!bundleId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_BUNDLE_NOTFOUND.AddPar(order.ServiceArticleID));
            }

            for (int nService = 1; nService <= order.ServiceQuantity; nService++)
            {
                //Insert the service
                int serverIdAssigned;
                bool isRenew = false;
                bool insertedNow = false;
                bool IsCustom = false;
                DateTime? expirationDate = null;
                int? bundlePackageOrderedID = null;

                if (!assignedServices.Any())
                {
                    if (nService > order.ServicesAssigned.Count())
                    {
                        //New purchase or upgrade
                        //Insert Dedicated Server
                        //Create new Dedicated Server and add to list

                        string password = GeneratePassword(customerId.ToString(), 9);

                        int? bandwidthArticle = commercialContractHelpers.FindArticleInListOfType(orderArticles, order.ServiceType, CommContractsArticleType.Bandwidth);
                        /* SWOCF21-141
                        if (!bandwidthArticle.HasValue)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_BANDWIDTH_NOTFOUND);
                        }*/

                        int? osArticle = commercialContractHelpers.FindArticleInListOfType(orderArticles, order.ServiceType, CommContractsArticleType.OperatingSystem);
                        /* SWOCF21-141
                        if (!osArticle.HasValue)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_OS_NOTFOUND);
                        }*/

                        //int? hwArticle = commercialContractHelpers.FindArticleInListOfType(order.Articles, order.ServiceType, CommContractsArticleType.DedicatedServerHardware);
                        //if (!hwArticle.HasValue)
                        //{
                        //    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_HARDWARE_NOTFOUND);
                        //}

                        //Create serverName
                        maxIncrementalPrg++;
                        string serverName = string.Format("admin{0}{1}", (maxIncrementalPrg == 1 ? "" : maxIncrementalPrg.ToString() + "_"), multiOrderId);

                        //Insert Dedicatedserver
                        var insertedServerRes = technorailModelInterface.InsertCommercialContractDedicatedServer(password, serverName, loginId, null, customerId, bandwidthArticle, osArticle, false, order.ServiceArticleID);
                        if (insertedServerRes.ReturnValue <= 0)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_INSERT_FAILED.AddPar(insertedServerRes));
                        }

                        serverIdAssigned = insertedServerRes.ReturnValue;
                        insertedNow = true;
                        expirationDate = null;
                        IsCustom = order.IsCustom;
                    }
                    else
                    {
                        //renew or upgrade
                        serverIdAssigned = order.ServicesAssigned[(nService - 1)].ServiceId;
                        expirationDate = order.ServicesAssigned[(nService - 1)].ExpirationDate;

                        if (order.OrderType == DTO.Enums.CommContractsOrderType.Renew)
                        {
                            isRenew = true;
                        }
                        else
                        {
                            isRenew = false;

                            //Mod for reuse service
                            //is old taken but is like new
                            if (order.OrderType == DTO.Enums.CommContractsOrderType.FirstPurchase)
                            {
                                insertedNow = true;
                                expirationDate = null;
                            }
                        }
                        IsCustom = order.IsCustom;
                    }

                    //OrderedPackage
                    if (insertedNow || isRenew)
                    {
                        //Get bundle package price
                        decimal bundlePackagePrice = orderArticles.Where(article => article.IsBundle).Sum(article => article.Price);

                        //Insert ordered package
                        var insertedOrderedPackagesRes = technorailModelInterface.InsertOrderedPackages(bundleId, bundlePackagePrice);
                        if (insertedOrderedPackagesRes.ReturnValue <= 0)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DEDICATEDSERVER_HARDWARE_NOTFOUND);
                        }

                        bundlePackageOrderedID = Convert.ToInt32(insertedOrderedPackagesRes.ReturnValue);
                    }
                }
                else
                {
                    ServiceInserted processedService = assignedServices.First(assignedService => !servicesInserted.Any(serviceInserted => serviceInserted.ServiceId == assignedService.ServiceId));

                    serverIdAssigned = processedService.ServiceId;
                    expirationDate = processedService.ExpirationDate;
                    bundlePackageOrderedID = processedService.OrderedPackageId;
                    insertedNow = processedService.InsertedNow;
                    isRenew = processedService.IsRenew;
                    IsCustom = processedService.IsCustom;
                }

                //Add result
                servicesInserted.Add(new ServiceInserted()
                {
                    ServiceId = serverIdAssigned,
                    OrderedPackageId = bundlePackageOrderedID,
                    CommContractServiceId = order.CommContractServiceId,
                    InsertedNow = insertedNow,
                    IsRenew = isRenew,
                    ExpirationDate = expirationDate,
                    OrderInserted = orderId,
                    IsCustom=IsCustom
                });
            }

            return servicesInserted;
        }

        private int GetMaxIncrementalForServerName(string multiOrderId)
        {
            int maxIncremental = 0;
            List<int> incrementalsFound = new List<int>();
            var techoServreadmodelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var dedicatedServers = techoServreadmodelInterface.GetDedicatedServerByName(multiOrderId);

            foreach (var dedicatedServer in dedicatedServers.Where(ds => ds.DedicatedServerName.EndsWith(multiOrderId)).OrderByDescending(ds => ds.DedicatedServerName))
            {
                if (dedicatedServer.DedicatedServerName.StartsWith("admin") && dedicatedServer.DedicatedServerName.EndsWith(multiOrderId))
                {
                    var prg = dedicatedServer.DedicatedServerName.Replace("admin","");
                    prg = prg.Replace(multiOrderId, "");
                    prg = prg.Replace("_", "");
                    if (string.IsNullOrWhiteSpace(prg))
                    {
                        incrementalsFound.Add(1);
                    }
                    else
                    {
                        int res=0;
                        int.TryParse(prg,out res);
                        incrementalsFound.Add(res);
                    }

                }
            }

            if (incrementalsFound.Any())
            {
                maxIncremental = incrementalsFound.Max();
            }

            return maxIncremental;
        }

        private string GetMultiOrderIdForServerName()
        {
            if (string.IsNullOrWhiteSpace(Parameter.FirstMultiOrder))
            {
                return Parameter.MultiOrder;
            }
            else
            {
                return Parameter.FirstMultiOrder;
            }
        }

        private string GeneratePassword(string idanagrafica, int length)
        {
            string t = Guid.NewGuid().ToString();
            string nn = t.Replace("-", "");
            string res = nn.Substring(1, length);
            return res;
        }

        private int? GetOrderIDArticle()
        {
            var dedicatedServerPrincipalArticleId = ConfigurationManager.AppSettings.Get("dedicatedServerPrincipalArticleId").ToInt(35);
            return dedicatedServerPrincipalArticleId;
        }

        public override void Reverse()
        {
            if (Result.AssignedServices != null)
            {
                var tecnorailInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                foreach (var orderId in Result.AssignedServices.SelectMany(s => s.OrdersInserted).Where(o => o > 0))
                {
                    tecnorailInterface.CancelOrderOperator(orderId);
                }
            }
        }
    }

    class ServiceInserted
    {
        public int ServiceId { get; set; }
        public int? OrderedPackageId { get; set; }
        public int CommContractServiceId { get; set; }
        public int OrderInserted { get; set; }
        public bool InsertedNow { get; set; }
        public bool IsRenew { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public bool IsCustom { get; set; }
    }
}
