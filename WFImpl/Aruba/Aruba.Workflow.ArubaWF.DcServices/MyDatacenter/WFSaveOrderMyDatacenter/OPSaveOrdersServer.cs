using Aruba.Business.ReadModel.AUTH;
using Aruba.Interfaces.Common.Extensions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPSaveOrdersServer : OperationBase<List<DTO.MyDatacenterServerOrderInternal>, List<ReadModel.DcServiceOrderResult>, NullWorkflowOperationValidator<List<DTO.MyDatacenterServerOrderInternal>>>
    {
        private readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;
        private readonly TECHNO_SERV_ModelInterface _technoServModelInterface;

        private readonly COMM_ReadModelInterface _commReadModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface _technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface _technoServReadModelInterface;

        private readonly TECHNO_CLOUD_ReadModelInterface _technoCloudReadModelInterface;

        private readonly int[] NonSplittedArticleIds = { 2351, 2106, 899 };
        private readonly string productFamilyCode = ConfigurationManager.AppSettings["MYDC.Server.ProductFamilyCode"];
        private List<ReadModel.Discount> currentPricelistAllDiscounts;
        private DbContextTransaction _currentTransaction;
        private MyDatacenterOrderHelper _orderHelper;


        /// <summary>
        /// Constructor used for standalone transaction. Use the other constructor if the operation is part of multiple transaction.
        /// </summary>
        //public OPSaveOrdersServer(List<DTO.MyDatacenterServerOrderInternal> parameter) : base(parameter)
        //{
        //    _technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
        //    _technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

        //    _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
        //    _technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
        //    _technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);


        //}

        /// <summary>
        /// Constructor used for multi transactions. Use the other constructor if the operation is a stendalone transaction.
        /// </summary>
        public OPSaveOrdersServer(List<DTO.MyDatacenterServerOrderInternal> parameter, TECHNO_COMM_ModelInterface technoCommModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface,
                                                                                        TECHNO_COMM_ReadModelInterface technoCommReadModelInterface, TECHNO_SERV_ReadModelInterface technoServReadModelInterface,
                                                                                        DbContextTransaction currentTransaction) : base(parameter)
        {
            _technoCommModelInterface = technoCommModelInterface;
            _technoServModelInterface = technoServModelInterface;

            _commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            _technoCommReadModelInterface = technoCommReadModelInterface;
            _technoServReadModelInterface = technoServReadModelInterface;

            _technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

            _currentTransaction = currentTransaction;

            //Setting up orderHelper
            _orderHelper = new MyDatacenterOrderHelper(_technoCommModelInterface, _technoCommReadModelInterface, _commReadModelInterface, _technoServReadModelInterface);

        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            if (_currentTransaction != null)
            {
                try
                {
                    _currentTransaction.Rollback();
                }
                catch
                {
                    //here if step OPSetInvoiceData fails but transaction already commited
                }
                _currentTransaction.Dispose();
            }
        }

        public override void Run()
        {
            List<ReadModel.DcServiceOrderResult> result = new List<ReadModel.DcServiceOrderResult>();
            try
            {
                foreach (var incomingOrder in Parameter) {

                    int serverIDResult = 0;
                    int orderIDArticle = 0;
                    int? bundlePackageOrderedID = 0;
                    int? idLogin = 0;
                    bool insertBundlePackageID = true;
                    var connectionStringForDAL = ConfigurationManager.ConnectionStrings["ArubaTechnorail"];
                    decimal? oneMonthCost = 0;
                    decimal totActivation = 0;
                    decimal totConguaglio = 0;

                    orderIDArticle = incomingOrder.ListOfProducts[0].OrderProductID;
                    ReadModel.DcServiceOrderResult orderResult = null;
                    List<DTO.ArubaOrderItem> orderItemsInserted = new List<DTO.ArubaOrderItem>();

                    //INSERIMENTO ORDINE
                    currentPricelistAllDiscounts = _commReadModelInterface.GetAllActiveDiscounts("Aruba", incomingOrder.PriceListCode);

                    ReadModel.DiscountOrder addDurationDiscountOnOrder = null;
                    ReadModel.DiscountOrder maxDiscountRateOnOrder = null;

                    //Get VatRate
                    ReadModel.VatRateMOSSInternal vatRate;
                    if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["UseVatMOSS"]) && ConfigurationManager.AppSettings["UseVatMOSS"] == "true")
                    {
                        vatRate = _commReadModelInterface.GetVatRateForCustomer(incomingOrder.CustomerID.ToString());
                    }
                    else
                    {
                        vatRate = _commReadModelInterface.GetMOSSVatRateDefault();
                    }


                    if (incomingOrder.LoginID.HasValue)
                    {
                        idLogin = incomingOrder.LoginID;
                    }
                    else
                    {
                        idLogin = UserContext.IDLoginTechnorail;
                        if (!idLogin.HasValue)
                        {
                            throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);
                        }
                    }

                    var newOrder = new DTO.ArubaOrder()
                    {
                        ArticleID = orderIDArticle,
                        CustomerID = incomingOrder.CustomerID,
                        PaymentType = (incomingOrder.PaymentID != null) ? incomingOrder.PaymentID.ToString() : null,
                        CurrencyID = null,
                        IpAddress = (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0",
                        OrderDate = DateTime.Now,
                        RivAna = 230,
                        VatRateCode = vatRate.VatRateCode
                    };

                    var res = _technoCommModelInterface.InsertOrder(newOrder);
                    //var res = context.USP_Order_Insert(OrderIDArticle, order.CustomerID, (order.PaymentID != null) ? order.PaymentID.ToString() : null, DateTime.Now, 230, (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0", vatRate.VatRateCode, null);
                    //var res = context.USP_InserisciOrdine(OrderIDArticle, order.CustomerID, (order.PaymentID != null) ? order.PaymentID.ToString() : null, DateTime.Now, 230, (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0", Return, DescErrore);

                    orderResult = new ReadModel.DcServiceOrderResult()
                    {
                        OrderID = res.ReturnValue,
                        OrderVatValue = vatRate.Rate,
                        DcServiceType = (orderIDArticle == 35 || orderIDArticle == 375) ? ReadModel.Enums.DcServiceType.DedicatedServer : ReadModel.Enums.DcServiceType.Housing,
                        IdLogin = idLogin.Value
                    };

                    if (orderResult.OrderID != 0)
                    {
                        int NumServer = 1;
                        List<int> ParentRowIDUsed = new List<int>();
                        string NomeServer = "admin" + orderResult.OrderID.ToString();
                        orderResult.ServerName = NomeServer;
                        string addDurationOrderDiscountContext = incomingOrder.IsActive1MonthOffer == true ? "1MONTHOFFERACTIVE" : null;

                        foreach (DTO.ProductInfo product in incomingOrder.ListOfProducts)
                        {

                            foreach (DTO.ArticleInfo article in product.Articles.ListOfArticles)
                            {
                                decimal? totalFuturePrice = null;

                                //Recupero il ParentRowID e inserisco nel vettore se non lo trovo
                                if (!ParentRowIDUsed.Contains(article.ParentRowID))
                                {
                                    NomeServer = NumServer == 1 ? NomeServer : NomeServer.Replace("admin", "admin" + NumServer.ToString() + "_");
                                    NumServer++;
                                    ParentRowIDUsed.Add(article.ParentRowID);

                                    //1. INSERIMENTO SERVER
                                    //Recupero i dati che mi servono

                                    int bundleId = product.BundlePackageID;

                                    if (!incomingOrder.ServerID.HasValue || incomingOrder.ServerID == 0)
                                    {
                                        if (orderIDArticle == 35 || orderIDArticle == 375)
                                        {
                                            //INSERIMENTO SERVERDEDICATI
                                            res = _technoServModelInterface.InsertNewMyDatacenterServer(FFGeneratePass(incomingOrder.CustomerID.ToString(), 9), NomeServer, idLogin, null, incomingOrder.CustomerID,
                                                Convert.ToInt32(product.Articles.BNDArticleIDByParentRow(article.ParentRowID)),
                                                Convert.ToInt32(product.Articles.OSArticleIDByParentRow(article.ParentRowID)),
                                                false,
                                                product.ParentProductID, incomingOrder.HddSoInstallArticleId, incomingOrder.HddSoInstallArticleDesc
                                            );

                                            //if this server first purchase order cames from a custom pricelist then we store the pricelist code into just created service db record
                                            if (!string.IsNullOrEmpty(incomingOrder.CustomPriceListConfigurationCode))
                                            {
                                                _technoServModelInterface.SetCustomPriceListConfigurationCodeToMyDatacenterService(res.ReturnValue, incomingOrder.CustomPriceListConfigurationCode, DTO.Enums.MyDatacenterModuleType.Server);
                                            }
                                            
                                            //if the user who has purchased the service cames from Cloud then link his/her Cloud username to the service
                                            var technorailReadInterface = new TECHNO_CLOUD_ReadModelInterface(null);
                                            var aruUsername = UserContext.IsCloudUser() ? UserContext.ProviderLogin : technorailReadInterface.GetAruUsernameByLogin(UserContext.IDLoginTechnorail.Value);
                                            if (!string.IsNullOrEmpty(aruUsername))
                                            {
                                                _technoServModelInterface.MyDatacenterUpdateServiceCloudDcsUsername(DTO.Enums.MyDatacenterModuleType.Server, res.ReturnValue, aruUsername);
                                            }
                                            
                                            //Enqueue creation of new VDSServer
                                            if (incomingOrder.IsVDSServer)
                                            {
                                                _technoServModelInterface.CreateNewVDSOpenStack(res.ReturnValue);
                                                _technoServModelInterface.EnqueueNewVDSOpenStackProvisioning(res.ReturnValue, orderResult.OrderID, incomingOrder.CryptedVDSPwd, null, DTO.Enums.VDSOpenStackPendingsProvisioningType.Activation);
                                            }

                                            orderResult.ServiceType = ReadModel.Enums.ServiceTypes.DedicatedServer;
                                        }
                                        else
                                        {
                                            //INSERIMENTO HOUSING (374)
                                            res = _technoServModelInterface.InsertNewMyDatacenterHousing(NomeServer, incomingOrder.LoginID, incomingOrder.CustomerID,
                                                Convert.ToInt32(product.Articles.BNDArticleIDByParentRow(article.ParentRowID)),
                                                Convert.ToInt32(product.Articles.BNDArticleIDByParentRow(article.ParentRowID)));

                                            orderResult.ServiceType = ReadModel.Enums.ServiceTypes.Housing;
                                        }

                                        serverIDResult = res.ReturnValue;
                                    }
                                    else
                                    {
                                        //for renew process
                                        serverIDResult = incomingOrder.ServerID.Value;
                                        if (orderIDArticle == 374) //HOUSING
                                        {
                                            insertBundlePackageID = false;
                                            orderResult.ServiceType = ReadModel.Enums.ServiceTypes.Housing;
                                        }
                                        else {
                                            //get bundleId from existing server
                                            var bundleIdObj = _technoServReadModelInterface.GetDedicatedServerBundleID(serverIDResult);

                                            if (bundleIdObj != null && bundleIdObj.PacchettoId.HasValue)
                                            {
                                                bundleId = bundleIdObj.PacchettoId.Value;
                                            }
                                            else
                                            {
                                                insertBundlePackageID = false;
                                            }

                                            orderResult.ServiceType = Business.ReadModel.Enums.ServiceTypes.DedicatedServer;
                                        }
                                    }

                                    orderResult.ServiceID = serverIDResult;

                                    //2. DETERMINAZIONE SCONTI E INSERIMENTO PACCHETTO ORDINATO
                                    if (orderIDArticle == 35 || orderIDArticle == 375) //ServerDedicato OR VenditaServerDedicati
                                    {
                                        //retrieve if exists discount based on adding free duration (in months)
                                        addDurationDiscountOnOrder = GetAndSetAddDurationOrderDiscount(product.Articles.ListOfArticles, incomingOrder, addDurationOrderDiscountContext);

                                        //retrieve if exists discount based on percentage
                                        maxDiscountRateOnOrder = _orderHelper.GetMaxDiscountRateOnOrder(currentPricelistAllDiscounts, product.Articles.ListOfArticles.Select(a => a.ProductCode).ToList(), incomingOrder.Duration, null, incomingOrder.IsRenewal);

                                        //retrieve bundle package price to be inserted in the orderd packages table
                                        decimal BundlePackagePrice = product.Articles.TotPriceForPackageByParentRow(article.ParentRowID, DTO.PaymentTypes.Monthly);

                                        //evaluate bpp based on duration
                                        var durationPackagePrice = incomingOrder.Duration;
                                        BundlePackagePrice = BundlePackagePrice * durationPackagePrice;

                                        //insert bundle package
                                        var insertRes = _technoCommModelInterface.InsertOrderedPackages(bundleId, BundlePackagePrice);
                                        bundlePackageOrderedID = insertRes.ReturnValue;
                                    }
                                    //TODO: Gestire inserimento Housing?

                                    orderResult.ServerName = incomingOrder.IsRenewal
                                        ? incomingOrder.ServerName
                                        : NomeServer;
                                }

                                //3. INSERIMENTO ITEMS
                                bool isActivationCost = false;
                                bool isSpecificActivationCost = false;

                                var articlePrice = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly); //questo valuta già il future price
                                //if (article.FuturePrice.HasValue)
                                //{
                                //    articlePrice = article.FuturePrice.Value;
                                //}

                                oneMonthCost += articlePrice * article.Quantity;

                                var articleActivationPrice = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime);
                                totActivation += articleActivationPrice;
                                var articleRenewAdditionalCost = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTimeRenewAdditionalCost);
                                totConguaglio += articleRenewAdditionalCost * article.Quantity;
                                var articleRenewAdditionalCostDuration = article.HasAdditionalCosts() ? incomingOrder.AdditionalCostDuration : 0;
                                var articleIsLinuxActivation = article.ProductID == 899; // unfortunately we don't have more elegant way to do it...

                                

                                if (!articleIsLinuxActivation && articleActivationPrice > 0)
                                {
                                    isActivationCost = true;
                                    isSpecificActivationCost = (article.isAccessoryArticle() || article.isSSLArticle()) && articlePrice == 0;
                                }

                                //Verifico se è un accessorio
                                if (NonSplittedArticleIds.All(x => x != article.ProductID))
                                {
                                    var insertedPrice = isSpecificActivationCost
                                        ? articleActivationPrice
                                        : articlePrice * article.Duration;

                                    var insertedDuration = isSpecificActivationCost
                                        ? 0
                                        : article.Duration + articleRenewAdditionalCostDuration;

                                    var totalArticleCost = insertedPrice + articleRenewAdditionalCost;

                                    totalFuturePrice = null;
                                    if (article.FuturePrice.HasValue)
                                    {
                                        totalFuturePrice = article.FuturePrice.Value *
                                            (article.Duration > 0 ? article.Duration : 1);
                                    }

                                    for (int i = 1; i <= article.Quantity; i++)
                                    {
                                        if (totalArticleCost > 0 || insertedDuration > 0)
                                        {
                                            var insertedItem = _orderHelper.InsertItem(orderResult.OrderID, article.ProductID, 6, incomingOrder.CustomerID, totalArticleCost, totalFuturePrice, insertedDuration, 1, serverIDResult, article.IsRenew ? 1 : 0, article.findIdTipoVendita(incomingOrder.IsRenewal), insertBundlePackageID && article.isPackageArticle() ? bundlePackageOrderedID : null);
                                            orderItemsInserted.Add(insertedItem);
                                        }
                                    }

                                    //Apply discounts and add new items to orderItemsInsered
                                    ApplyDiscounts(article, serverIDResult, incomingOrder, orderResult, orderItemsInserted);

                                }
                                else
                                {
                                    var totalQuantity = article.TotalQuantity == 0 ? article.Quantity : article.TotalQuantity;

                                    var insertedPrice = articlePrice * totalQuantity;
                                    var insertedDuration = 0;
                                    if (!articleIsLinuxActivation)
                                    {
                                        insertedPrice = insertedPrice * article.Duration;
                                        insertedDuration = article.Duration + articleRenewAdditionalCostDuration;
                                    }
                                    else
                                    {
                                        insertedPrice = articleActivationPrice;
                                    }

                                    totalFuturePrice = null;
                                    if (article.FuturePrice.HasValue)
                                    {
                                        totalFuturePrice = article.FuturePrice.Value *
                                            (article.Duration > 0 ? article.Duration : 1) * totalQuantity;
                                    }

                                    var totalArticleCost = insertedPrice + (articleRenewAdditionalCost * article.Quantity);
                                    var insertedItem = _orderHelper.InsertItem(orderResult.OrderID, article.ProductID, 6, incomingOrder.CustomerID, totalArticleCost, totalFuturePrice, insertedDuration, totalQuantity, serverIDResult, article.IsRenew ? 1 : 0, article.findIdTipoVendita(incomingOrder.IsRenewal), insertBundlePackageID && article.isPackageArticle() ? bundlePackageOrderedID : null);
                                    orderItemsInserted.Add(insertedItem);
                                }

                                if (isActivationCost && !isSpecificActivationCost)
                                {
                                    var totalArticleActivationCost = articleActivationPrice * article.Quantity;
                                    var insertedItem = _orderHelper.InsertItem(orderResult.OrderID, GetActivationPriceArticle(), 6, incomingOrder.CustomerID, totalArticleActivationCost, null, 0, article.Quantity, serverIDResult, 0, 2); 
                                    orderItemsInserted.Add(insertedItem);
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_FAILED);
                    }

                    //Check and insert addDurationDiscount and percentage discount
                    if (addDurationDiscountOnOrder != null || maxDiscountRateOnOrder != null)
                    {
                        decimal? durationDiscount = 0;
                        decimal? discRateDiscount = 0;
                        
                        if (oneMonthCost.HasValue)
                        {
                            durationDiscount = oneMonthCost * addDurationDiscountOnOrder?.AddDuration ?? 0;

                            discRateDiscount = Math.Round(oneMonthCost * incomingOrder.Duration * maxDiscountRateOnOrder?.DiscountRate ?? 0, 2, MidpointRounding.AwayFromZero);  
                        }

                        //insert addDurationDiscount 
                        if (durationDiscount > 0)
                        {
                            var insertedItem = _orderHelper.InsertItemForDiscountOnOrder(incomingOrder.CustomerID, orderResult, addDurationDiscountOnOrder, durationDiscount.Value, 2); 
                            orderItemsInserted.Add(insertedItem);
                        }

                        //insert percentage discount
                        if (discRateDiscount > 0)
                        {
                            var insertedItem = _orderHelper.InsertItemForDiscountOnOrder(incomingOrder.CustomerID, orderResult, maxDiscountRateOnOrder, discRateDiscount.Value, 2); 
                        }
                    }

                    //Apply voucher (voucher discount is evalutaed at the end of the save order flow (see OPFinalizeOrder))
                    if (!string.IsNullOrWhiteSpace(incomingOrder.VoucherCode))
                    {
                        var applyVoucherResult = ApplyVoucher(incomingOrder.VoucherCode, productFamilyCode, orderResult.OrderID, incomingOrder.RootServerCategory, orderItemsInserted, orderResult.DiscountsApplied);
                        var totalVoucherDiscount = applyVoucherResult.TotalDiscountOrder;
                        if (totalVoucherDiscount > 0)
                        {
                            orderResult.VoucherDetails = new ReadModel.VoucherUsedDetails()
                            {
                                TotalDiscountAmount = totalVoucherDiscount,
                                VoucherCode = incomingOrder.VoucherCode
                            };

                            orderResult.VoucherUsed = applyVoucherResult.VoucherUsed;
                        }
                    }

                    if (incomingOrder.Notes != null && incomingOrder.Notes.Any())
                    {
                        string dcServiceTabName = null;
                        if (orderResult.ServiceType == ReadModel.Enums.ServiceTypes.DedicatedServer)
                        {
                            dcServiceTabName = "serverdedicati";
                        }
                        else if (orderResult.ServiceType == ReadModel.Enums.ServiceTypes.Housing)
                        {
                            dcServiceTabName = "housing";
                        }

                        if (!string.IsNullOrWhiteSpace(dcServiceTabName))
                        {
                            foreach (var note in incomingOrder.Notes)
                            {
                                _technoCommModelInterface.InsertNote(serverIDResult, dcServiceTabName, note, UserContext.UserName);
                            }
                        }
                    }

                    if (incomingOrder.AutoEvadeArticles != null && incomingOrder.AutoEvadeArticles.Any())
                    {
                        foreach (var autoEvadeArticle in incomingOrder.AutoEvadeArticles)
                        {
                            _technoCommModelInterface.SetDedicatedServerArticleScheda(autoEvadeArticle.IdServerScheda, autoEvadeArticle.ArticleId);
                            //context.USP_DedicatedServers_SetArticleServerScheda(autoEvadeArticle.IdServerScheda, autoEvadeArticle.ArticleId);
                        }
                    }

                    if (incomingOrder.RaidConfigurations != null && incomingOrder.RaidConfigurations.Any())
                    {
                        List<ReadModel.RaidConfiguration> existingRaidConfs = _technoServReadModelInterface.GetDedicatedServerRaidConfigs(serverIDResult);

                        foreach (var raidConf in incomingOrder.RaidConfigurations)
                        {
                            ReadModel.RaidConfiguration found = null;

                            if (existingRaidConfs.Any())
                            {
                                found = raidConf.HddArticleId.HasValue ?
                                    existingRaidConfs.FirstOrDefault(x => x.HddArticleId == raidConf.HddArticleId) :
                                    existingRaidConfs.SingleOrDefault(x => x.HddArticleId == raidConf.HddArticleId);
                            }

                            if (found == null)
                            {
                                _technoServModelInterface.InsertDedicatedServerRaidConfig(serverIDResult, raidConf.HddArticleId, raidConf.Quantity, (int)raidConf.RaidType, raidConf.DescArticoloHdd);
                                //context.USP_DedicatedServers_AddConfigurazioneRaid(serverIDResult, raidConf.HddArticleId, raidConf.Quantity, (int)raidConf.RaidType, raidConf.DescArticoloHdd);
                            }
                            else
                            {
                                _technoServModelInterface.UpdateDedicatedServerRaidConfig(serverIDResult, raidConf.HddArticleId, raidConf.Quantity, (int)raidConf.RaidType, raidConf.DescArticoloHdd);
                            }
                        }
                    }

                    //update server location
                    if (incomingOrder.ServerPositionArticleId != null)
                    {
                        //da capire perchè questo non funziona
                        //technoServModelInterface.SetServerPositionArticleId(ServerIDResult, Parameter.ServerPositionArticleId);
                        _technoServModelInterface.SetServerPositionArticleId(serverIDResult, incomingOrder.ServerPositionArticleId);
                    }

                    //Is Vds upgrade?
                    if (incomingOrder.IsVDSServer && incomingOrder.IsRenewal && orderItemsInserted.Any(i => i.Renew == 0))
                    {
                        _technoServModelInterface.EnqueueNewVDSOpenStackProvisioning(serverIDResult, orderResult.OrderID, null, null, DTO.Enums.VDSOpenStackPendingsProvisioningType.Upgrade);
                    }

                    //setupfee activation costs
                    var setupfeeDiscount = orderResult.DiscountsApplied?.FirstOrDefault(d => d.DiscountArticleId == 376);
                    if (setupfeeDiscount != null) {
                        totActivation += Math.Abs(setupfeeDiscount.DiscountAmount);
                        orderResult.DiscountsApplied.Remove(setupfeeDiscount);
                    }


                    orderResult.ServiceID = serverIDResult;

                    if(incomingOrder.hasAIFrameworkOS)
                    {
                        orderResult.hasAIFrameworkOS = true;
                    }

                    //TODO - controlla se il totale degli soconti è mensile o annuale
                    //disc.DiscountAmount è il totale scontato
                    
                    if (incomingOrder != null) { orderResult.ExpiringDate = incomingOrder.ExpirationDate; }
                    var myDatacenterServiceCommercialInfo = _technoServReadModelInterface.GetMyDatacenterServiceCommercialInfo(serverIDResult, orderResult.ServiceType == ReadModel.Enums.ServiceTypes.Housing ? ReadModel.Enums.MyDatacenterModuleType.Housing : ReadModel.Enums.MyDatacenterModuleType.Server);
                    orderResult.TotalAmount = oneMonthCost;
                    orderResult.ConguaglioAmount = totConguaglio;
                    orderResult.ActivationAmount = totActivation;
                    orderResult.IsRenewal = incomingOrder.IsRenewal;
                    orderResult.DiscountAmount = 0;
                    orderResult.OrderVatValue = vatRate.Rate;
                    orderResult.Duration = incomingOrder.Duration + (addDurationDiscountOnOrder?.AddDuration ?? 0);
                    orderResult.ServiceArticleName = myDatacenterServiceCommercialInfo.ServiceDescription;

                    if (orderResult.DiscountsApplied != null)
                    { 
                        foreach (ReadModel.DiscountApplied disc in orderResult.DiscountsApplied) 
                        {
                            orderResult.DiscountAmount = (orderResult.DiscountAmount ?? 0) + disc.DiscountAmount;
                        };
                    };

                    result.Add(orderResult);
                }

                Result = result;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_FAILED)
                {
                    SystemException = e
                };
            }
        }

        private int GetActivationPriceArticle()
        {
            return Convert.ToInt32(ConfigurationManager.AppSettings["activation.price.article"]);
        }

        private string FFGeneratePass(string idanagrafica, int lunghezza)
        {
            string t = Guid.NewGuid().ToString();
            string nn = t.Replace("-", "");
            string res = nn.Substring(1, lunghezza);
            return res;
        }

        private ReadModel.DiscountOrder GetAndSetAddDurationOrderDiscount(List<DTO.ArticleInfo> articles, DTO.DedicatedServerOrder order, string context)
        {
            ReadModel.DiscountOrder result = null;
            var pricingTypeId = order.IsRenewal ? 3 : 2;
            foreach (var discount in currentPricelistAllDiscounts
                                        .Where(d => d.ApplyToOrder == true
                                                    && d.PricingTypeID == pricingTypeId
                                                    && (d.Context == null || (d.Context ?? "") == (context ?? ""))))
            {
                if (articles.Any(a => a.ProductCode == discount.ProductCode)
                    && discount.AddDuration > 0
                    && discount.FromDuration <= order.Duration
                    && (discount.ToDuration == null || discount.ToDuration > order.Duration))
                {
                    result = new Business.ReadModel.DiscountOrder()
                    {
                        AddDuration = discount.AddDuration,
                        ProductCodeDiscount = discount.ProductCodeDiscount
                    };

                    foreach (var article in articles.Where(a => a.Duration > 0))
                    {
                        //if (!Parameter.IsRenewal || (Parameter.IsRenewal && article.IsRenew))
                        {
                            article.Duration += discount.AddDuration.Value;
                        }
                    }

                    break;
                }
            }
            return result;
        }

        private void ApplyDiscounts(DTO.ArticleInfo article, int serviceId, DTO.DedicatedServerOrder dedicatedserverOrder, ReadModel.DcServiceOrderResult orderResult, List<DTO.ArubaOrderItem> insertedOrderItems)
        {
            var pricingTypeId = dedicatedserverOrder.IsRenewal ? 3 : 2;
            var unitPrice = article.Prices.FirstOrDefault(p => p.PaymentType == DTO.PaymentTypes.Monthly);

            if(insertedOrderItems == null)
            {
                insertedOrderItems = new List<DTO.ArubaOrderItem>();
            }

            if (unitPrice != null && unitPrice.Value > 0)
            {
                var discountsToApply = _commReadModelInterface.GetItemsDiscount(currentPricelistAllDiscounts, article.ProductCode, null, article.Duration, article.Quantity, unitPrice.Value, null, pricingTypeId, null);

                foreach (var discountToApply in discountsToApply)
                {
                    int? discountArticleId = null;
                    if (!string.IsNullOrWhiteSpace(discountToApply.ProductCodeDiscount))
                    {
                        var articlesDict = _commReadModelInterface.GetProductTechnorailMappingArticleIDs(new List<string>() { discountToApply.ProductCodeDiscount }).FirstOrDefault();
                        if (articlesDict.Value > 0)
                        {
                            discountArticleId = articlesDict.Value;
                        }
                    }
                    else
                    {
                        discountArticleId = article.ProductID;
                    }

                    if (!discountArticleId.HasValue)
                    {
                        discountArticleId = article.ProductID;
                    }

                    decimal unitDiscount = unitPrice.Value - discountToApply.DiscountedPrice;
                    decimal discount = 0;

                    if (discountToApply.AppliedOnDuration.HasValue)
                    {
                        discount = unitDiscount * Math.Min(article.Duration, discountToApply.AppliedOnDuration.Value);
                    }
                    else
                    {
                        discount = unitDiscount * article.Duration;
                    }

                    if (discountToApply.AppliedOnQuantity.HasValue)
                    {
                        discount = discount * Math.Min(article.Quantity, discountToApply.AppliedOnQuantity.Value);
                    }
                    else
                    {
                        discount = discount * article.Quantity;
                    }

                    //unitPrice.Value -= unitDiscount;
                    if (orderResult.DiscountsApplied == null)
                    {
                        orderResult.DiscountsApplied = new List<ReadModel.DiscountApplied>();
                    }

                    string discountArticleName = string.Empty;
                    if (discountArticleId > 0)
                    {
                        var discountArticleInfo =  _technoCommReadModelInterface.GetArticleInfo(discountArticleId.Value);
                        discountArticleName = discountArticleInfo != null ? discountArticleInfo.DescriptionArt : string.Empty;
                    }

                    orderResult.DiscountsApplied.Add(new Business.ReadModel.DiscountApplied()
                    {
                        DiscountAmount = discount,
                        DiscountArticleId = discountArticleId,
                        DiscountProductCode = discountToApply.ProductCodeDiscount,
                        DiscountProductName = discountArticleName,
                        DiscountedArticleId = article.ProductID
                    });

                    var insertedItem = _orderHelper.InsertItem(orderResult.OrderID, discountArticleId.Value, 6, dedicatedserverOrder.CustomerID, -discount, null, 0, article.Quantity, serviceId, article.IsRenew ? 1 : 0, article.findIdTipoVendita(dedicatedserverOrder.IsRenewal));
                    insertedOrderItems.Add(insertedItem);
                }
            }
        }

        private ApplyVoucherResult ApplyVoucher(string voucherCode, string productFamilyCode, int orderId, string rootServerCategory, List<DTO.ArubaOrderItem> items, List<ReadModel.DiscountApplied> discountsApplied)
        {
            decimal totalDiscountOrder = 0;

            var voucherUtilities = new VoucherUtilities(UserContext);
            var purchaseTypeCode = "2"; // First purchase
            var orderItems = new List<Business.DTO.ArubaOrderItem>();
            
            //retrieve a discount-Item for the current order
            var discountItemResult = voucherUtilities.GetVoucherDiscountItem(voucherCode, productFamilyCode, purchaseTypeCode, rootServerCategory, items, discountsApplied, orderId);
            var discountItem = discountItemResult.OrderItem;

            if (discountItem != null)
            {
                _orderHelper.InsertItem(orderId, discountItem.ArticleID.Value, discountItem.SaleAreaID.Value, discountItem.AnagFatID.Value, discountItem.Price.Value, discountItem.FuturePrice, discountItem.Duration.Value, discountItem.Quantity.Value, discountItem.LinkID.Value, discountItem.Renew.Value, discountItem.SaleTypeID.Value, discountItem.OrderedPackageID);
                totalDiscountOrder = -(discountItem.Price ?? 0);
            }

            return new ApplyVoucherResult {
                TotalDiscountOrder = totalDiscountOrder,
                VoucherUsed = voucherUtilities.MapToReadModelUsedVoucherDiscount(discountItemResult.VoucherUsed)
            };
        }

        protected class ApplyVoucherResult
        {
            public decimal TotalDiscountOrder { get; set; }
            public Business.ReadModel.Voucher.UsedVoucherDiscount VoucherUsed { get; set; }
        }
    }

}
