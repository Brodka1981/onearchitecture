using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.ArubaWF.DcServices.Common;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOrder
{
    public class OPSaveOrder : OperationBase<DTO.DedicatedServerOrder, ReadModel.DcServiceOrderResult, NullWorkflowOperationValidator<DTO.DedicatedServerOrder>>
    {
        private readonly int[] NonSplitedArticleIds = { 2351, 2106, 899 };
        private List<ReadModel.Discount> allDiscounts;
        private List<DTO.ArubaOrderItem> orderItemsInserted = new List<DTO.ArubaOrderItem>();
        private readonly string productFamilyCode = ConfigurationManager.AppSettings["SDProductFamilyCode"];

        #region Utility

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

        #endregion

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSaveOrder(DTO.DedicatedServerOrder parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                int ServerIDResult = 0;
                int OrderIDArticle = 0;
                int? BundlePackageOrderedID = 0;
                int IDLogin = 0;
                bool insertBundlePackageID = true;
                var connectionStringForDAL = ConfigurationManager.ConnectionStrings["ArubaTechnorail"];
                decimal? oneMonthCost = 0;
                OrderIDArticle = Parameter.ListOfProducts[0].OrderProductID;

                //INSERIMENTO ORDINE
                ArubaTechnorailDAL techdal = new ArubaTechnorailDAL();
                var Return = new ObjectParameter("return", typeof(int));
                var DescErrore = new ObjectParameter("descErrore", typeof(string));
                var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);

               
                allDiscounts = commReadModelInterface.GetAllActiveDiscounts("Aruba", Parameter.PriceListCode);

                ReadModel.DiscountOrder addDurationDiscountOrder = null;

                //Get VatRate
                ReadModel.VatRateMOSSInternal vatRate;
                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["UseVatMOSS"]) && ConfigurationManager.AppSettings["UseVatMOSS"] == "true")
                {
                    vatRate = commReadModelInterface.GetVatRateForCustomer(Parameter.CustomerID.ToString());
                }
                else
                {
                    vatRate = commReadModelInterface.GetMOSSVatRateDefault();
                }

                using (var context = techdal.ArubaTechnorailContext)
                {

                    if (Parameter.LoginID.HasValue)
                    {
                        IDLogin = Parameter.LoginID.Value;
                    }
                    else if (!string.IsNullOrEmpty(ContextUserName))
                    {
                        //IDLogin = 1225985;
                        var usp_GetLoginFromAnagraficaResult = context.USP_GetLoginFromAnagrafica(ContextUserName).ToList();

                        if (usp_GetLoginFromAnagraficaResult.Count() > 0)
                            IDLogin = usp_GetLoginFromAnagraficaResult.FirstOrDefault().Value;
                        else
                            throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_GET_LOGIN);
                    }

                    using (var tran = context.Database.BeginTransaction())
                    {
                        var res = context.USP_Order_Insert(OrderIDArticle, Parameter.CustomerID, (Parameter.PaymentID != null) ? Parameter.PaymentID.ToString() : null, DateTime.Now, 230, (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0", vatRate.VatRateCode, null, Return, DescErrore);
                        //var res = context.USP_InserisciOrdine(OrderIDArticle, Parameter.CustomerID, (Parameter.PaymentID != null) ? Parameter.PaymentID.ToString() : null, DateTime.Now, 230, (!string.IsNullOrEmpty(ClientIP)) ? ClientIP : "0.0.0.0", Return, DescErrore);

                        Result = new ReadModel.DcServiceOrderResult()
                        {
                            OrderID = Convert.ToInt32(Return.Value),
                            OrderVatValue = vatRate.Rate,
                            DcServiceType = (OrderIDArticle == 35 || OrderIDArticle == 375) ? ReadModel.Enums.DcServiceType.DedicatedServer : ReadModel.Enums.DcServiceType.Housing,
                            IdLogin = IDLogin
                        };

                        if (Result.OrderID != 0)
                        {
                            int NumServer = 1;
                            List<int> ParentRowIDUsed = new List<int>();
                            string NomeServer = "admin" + Result.OrderID.ToString();
                            string addDurationOrderDiscountContext = Parameter.IsActive1MonthOffer == true ? "1MONTHOFFERACTIVE" : null;

                            foreach (DTO.ProductInfo product in Parameter.ListOfProducts)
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

                                        Return = new ObjectParameter("return", typeof(int));
                                        DescErrore = new ObjectParameter("descErrore", typeof(string));


                                        int bundleId = product.BundlePackageID;

                                        if (!Parameter.ServerID.HasValue || Parameter.ServerID == 0)
                                            if (OrderIDArticle == 35 || OrderIDArticle == 375)
                                            {
                                                //INSERIMENTO SERVERDEDICATI
                                                res = context.USP_InserisciServerDedicato(FFGeneratePass(Parameter.CustomerID.ToString(), 9), NomeServer, IDLogin, null, Parameter.CustomerID,
                                                    Convert.ToInt32(product.Articles.BNDArticleIDByParentRow(article.ParentRowID)),
                                                    Convert.ToInt32(product.Articles.OSArticleIDByParentRow(article.ParentRowID)),
                                                    false,
                                                    product.ParentProductID, Parameter.HddSoInstallArticleId, Parameter.HddSoInstallArticleDesc,
                                                    Return, DescErrore);
                                                ServerIDResult = Convert.ToInt32(Return.Value);
                                                Result.ServiceType = Business.ReadModel.Enums.ServiceTypes.DedicatedServer;

                                                //Enqueue creation of new VDSServer
                                                if (Parameter.IsVDSServer)
                                                {
                                                    technoServModelInterface.CreateNewVDSOpenStack(ServerIDResult);
                                                    technoServModelInterface.EnqueueNewVDSOpenStackProvisioning(ServerIDResult, Result.OrderID, Parameter.CryptedVDSPwd, null, DTO.Enums.VDSOpenStackPendingsProvisioningType.Activation);
                                                }
                                            }
                                            else
                                            {
                                                //INSERIMENTO HOUSING (374)
                                                res = context.USP_InserisciHousing(IDLogin, NomeServer, Convert.ToInt32(product.Articles.BNDArticleIDByParentRow(article.ParentRowID)), Parameter.CustomerID, Convert.ToInt32(product.Articles.BNDArticleIDByParentRow(article.ParentRowID)), Return, DescErrore);
                                                ServerIDResult = Convert.ToInt32(Return.Value);

                                                insertBundlePackageID = false;
                                                Result.ServiceType = Business.ReadModel.Enums.ServiceTypes.Housing;
                                            }
                                        else
                                        {
                                            //for renew process
                                            ServerIDResult = Parameter.ServerID.Value;

                                            if (OrderIDArticle == 374)//if not dedicated server
                                            {
                                                insertBundlePackageID = false;
                                                Result.ServiceType = Business.ReadModel.Enums.ServiceTypes.Housing;
                                            }
                                            else
                                            {
                                                //get bundleId from existing server
                                                var bundleIdObj = context.USP_DedicatedServers_GetBundleID(ServerIDResult).Single().PacchettoID;
                                                if (bundleIdObj.HasValue)
                                                {
                                                    bundleId = bundleIdObj.Value;
                                                }
                                                else
                                                {
                                                    insertBundlePackageID = false;
                                                }

                                                Result.ServiceType = Business.ReadModel.Enums.ServiceTypes.DedicatedServer;
                                            }

                                        }

                                        Result.ServiceID = ServerIDResult;

                                        //2. INSERIMENTO PACCHETTO ORDINATO
                                        if (OrderIDArticle == 35 || OrderIDArticle == 375)
                                        {
                                            var durationPackagePrice = Parameter.Duration;
                                            addDurationDiscountOrder = GetAndSetAddDurationOrderDiscount(product.Articles.ListOfArticles, Parameter.Duration, addDurationOrderDiscountContext);
                                            if (addDurationDiscountOrder != null && addDurationDiscountOrder.AddDuration.HasValue)
                                            {
                                                durationPackagePrice += addDurationDiscountOrder.AddDuration.Value;
                                            }

                                            decimal BundlePackagePrice = product.Articles.TotPriceForPackageByParentRow(article.ParentRowID, DTO.PaymentTypes.Monthly);
                                            BundlePackagePrice = BundlePackagePrice * durationPackagePrice;

                                            Return = new ObjectParameter("return", typeof(int));
                                            DescErrore = new ObjectParameter("descErrore", typeof(string));

                                            res = context.USP_PacchettiOrdinati_Inserisci(bundleId, BundlePackagePrice, DescErrore, Return);
                                            BundlePackageOrderedID = Convert.ToInt32(Return.Value);
                                        }

                                        Result.ServerName = Parameter.IsRenewal
                                            ? Parameter.ServerName
                                            : NomeServer;
                                    }

                                    //3. INSERIMENTO ITEMS
                                    bool isActivationCost = false;
                                    bool isSpecificActivationCost = false;

                                    var articlePrice = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly);
                                    if (article.FuturePrice.HasValue)
                                    {
                                        articlePrice = article.FuturePrice.Value;
                                    }

                                    oneMonthCost += articlePrice * article.Quantity;

                                    var articleActivationPrice = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime);
                                    var articleRenewAdditionalCost = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTimeRenewAdditionalCost);
                                    var articleRenewAdditionalCostDuration = article.HasAdditionalCosts() ? Parameter.AdditionalCostDuration : 0;
                                    var articleIsLinuxActivation = article.ProductID == 899; // unfortunately we don't have more elegant way to do it...

                                    if (!articleIsLinuxActivation && articleActivationPrice > 0)
                                    {
                                        isActivationCost = true;
                                        isSpecificActivationCost = article.isAccessoryArticle() && articlePrice == 0;
                                    }

                                    Return = new ObjectParameter("return", typeof(int));
                                    DescErrore = new ObjectParameter("descErrore", typeof(string));

                                    //Verifico se è un accessorio
                                    if (NonSplitedArticleIds.All(x => x != article.ProductID))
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
                                                InsertItem(context, Result.OrderID, article.ProductID, 6, Parameter.CustomerID, totalArticleCost, totalFuturePrice, insertedDuration, 1, ServerIDResult, article.IsRenew ? 1 : 0, insertBundlePackageID && article.isPackageArticle() ? BundlePackageOrderedID : null, article.findIdTipoVendita(Parameter.IsRenewal));
                                            }
                                            //res = context.USP_InserisciItem(Result.OrderID, article.ProductID, 6, Parameter.CustomerID, totalArticleCost, totalFuturePrice, insertedDuration, 1, ServerIDResult, article.IsRenew ? 1 : 0, insertBundlePackageID && article.isPackageArticle() ? BundlePackageOrderedID : null, article.findIdTipoVendita(Parameter.IsRenewal), Return, DescErrore);
                                        }

                                        //Apply discounts
                                        ApplyDiscounts(context, article, ServerIDResult);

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
                                        InsertItem(context, Result.OrderID, article.ProductID, 6, Parameter.CustomerID, totalArticleCost, totalFuturePrice, insertedDuration, totalQuantity, ServerIDResult, article.IsRenew ? 1 : 0, insertBundlePackageID && article.isPackageArticle() ? BundlePackageOrderedID : null, article.findIdTipoVendita(Parameter.IsRenewal));
                                        //res = context.USP_InserisciItem(Result.OrderID, article.ProductID, 6, Parameter.CustomerID, totalArticleCost, totalFuturePrice, insertedDuration, totalQuantity, ServerIDResult, article.IsRenew ? 1 : 0, insertBundlePackageID && article.isPackageArticle() ? BundlePackageOrderedID : null, article.findIdTipoVendita(Parameter.IsRenewal), Return, DescErrore);                                        

                                    }

                                    if (isActivationCost && !isSpecificActivationCost)
                                    {
                                        var totalArticleActivationCost = articleActivationPrice * article.Quantity;
                                        InsertItem(context, Result.OrderID, GetActivationPriceArticle(), 6, Parameter.CustomerID, totalArticleActivationCost, null, 0, article.Quantity, ServerIDResult, 0, null, 2);
                                        //res = context.USP_InserisciItem(Result.OrderID, GetActivationPriceArticle(), 6, Parameter.CustomerID, totalArticleActivationCost, null, 0, article.Quantity, ServerIDResult, 0, null, 2, Return, DescErrore);
                                    }
                                }
                            }                            
                        }
                        else
                        {
                            tran.Dispose();
                            throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_FAILED);
                        }

                        //Check and insert addDurationDiscount
                        if (addDurationDiscountOrder != null)
                        {
                            //decimal? oneMonthCost = 0;
                            decimal? durationDiscount = 0;
                            //if (!Parameter.IsRenewal)
                            //{
                            //oneMonthCost = orderItemsInserted.Where(i => i.Duration > 0).Sum(i => ((i.Price ?? 0) / i.Duration));                                                            
                            //}else
                            //{
                            //    oneMonthCost = orderItemsInserted.Where(i => i.Duration > 0 && i.Renew > 0).Sum(i => (i.Price ?? 0) / i.Duration);
                            //}

                            if (oneMonthCost.HasValue)
                            {
                                durationDiscount = oneMonthCost * addDurationDiscountOrder.AddDuration;
                            }

                            if (durationDiscount > 0)
                            {
                                var articlesDict = commReadModelInterface.GetProductTechnorailMappingArticleIDs(new List<string>() { addDurationDiscountOrder.ProductCodeDiscount }).FirstOrDefault();
                                if (articlesDict.Value > 0)
                                {
                                    InsertItem(context, Result.OrderID, articlesDict.Value, 6, Parameter.CustomerID, -durationDiscount.Value, null, 0, 1, ServerIDResult, 0, null, 2);
                                    var discountProd = commReadModelInterface.GetProductFromTechnorailArticleId(articlesDict.Value);

                                    if (Result.DiscountsApplied == null)
                                    {
                                        Result.DiscountsApplied = new List<ReadModel.DiscountApplied>();
                                    }

                                    Result.DiscountsApplied.Add(new ReadModel.DiscountApplied()
                                    {
                                        IsTotalDiscount = true,
                                        DiscountAmount = durationDiscount.Value,
                                        DiscountArticleId = articlesDict.Value,
                                        DiscountProductName = discountProd.ProductName,
                                    });
                                }
                            }
                        }

                        //Apply voucher
                        if (!string.IsNullOrWhiteSpace(Parameter.VoucherCode))
                        {
                            var totalVoucherDiscount = ApplyVoucher(Parameter.VoucherCode, productFamilyCode, Result.OrderID, Parameter.RootServerCategory, context, orderItemsInserted, Result.DiscountsApplied, ServerIDResult);
                            if (totalVoucherDiscount > 0)
                            {
                                Result.VoucherDetails = new ReadModel.VoucherUsedDetails()
                                {
                                    TotalDiscountAmount = totalVoucherDiscount,
                                    VoucherCode = Parameter.VoucherCode
                                };
                            }
                        }

                        if (Parameter.Notes != null && Parameter.Notes.Any())
                        {
                            string dcServiceTabName = null;
                            if (Result.ServiceType == ReadModel.Enums.ServiceTypes.DedicatedServer)
                            {
                                dcServiceTabName = "serverdedicati";
                            }
                            else if (Result.ServiceType == ReadModel.Enums.ServiceTypes.Housing)
                            {
                                dcServiceTabName = "housing";
                            }

                            if (!string.IsNullOrWhiteSpace(dcServiceTabName))
                            {
                                foreach (var note in Parameter.Notes)
                                {
                                    technoCommModelInterface.InsertNote(ServerIDResult, dcServiceTabName, note, UserContext.UserName);
                                }
                            }
                        }

                        if (Parameter.AutoEvadeArticles != null && Parameter.AutoEvadeArticles.Any())
                        {
                            foreach (var autoEvadeArticle in Parameter.AutoEvadeArticles)
                            {
                                context.USP_DedicatedServers_SetArticleServerScheda(autoEvadeArticle.IdServerScheda, autoEvadeArticle.ArticleId);
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(Parameter.FirewallModeSetting))
                        {
                            context.USP_DedicatedServers_SetFirewallModeSetting(ServerIDResult, Parameter.FirewallModeSetting);
                        }

                        if (Parameter.RaidConfigurations != null && Parameter.RaidConfigurations.Any())
                        {
                            List<RaidConfiguration> existingRaidConfs = technoServReadModelInterface.GetDedicatedServerRaidConfigs(ServerIDResult);

                            foreach (var raidConf in Parameter.RaidConfigurations)
                            {
                                RaidConfiguration found = null;

                                if (existingRaidConfs.Any())
                                {
                                    found = raidConf.HddArticleId.HasValue ?
                                        existingRaidConfs.FirstOrDefault(x => x.HddArticleId == raidConf.HddArticleId) :
                                        existingRaidConfs.SingleOrDefault(x => x.HddArticleId == raidConf.HddArticleId);
                                }

                                if (found == null)
                                {
                                    context.USP_DedicatedServers_AddConfigurazioneRaid(ServerIDResult, raidConf.HddArticleId, raidConf.Quantity, (int)raidConf.RaidType, raidConf.DescArticoloHdd);
                                }
                                else
                                {
                                    technoServModelInterface.UpdateDedicatedServerRaidConfig(ServerIDResult, raidConf.HddArticleId, raidConf.Quantity, (int)raidConf.RaidType, raidConf.DescArticoloHdd);
                                }
                            }
                        }

                        //update server location
                        if (Parameter.ServerPositionArticleId != null) {
                            //da capire perchè questo non funziona
                           //technoServModelInterface.SetServerPositionArticleId(ServerIDResult, Parameter.ServerPositionArticleId);
                            context.USP_DedicatedServers_SetServerPositionArticleId(ServerIDResult, Parameter.ServerPositionArticleId);
                        }

                        //Is Vds upgrade?
                        if (Parameter.IsVDSServer && Parameter.IsRenewal && orderItemsInserted.Any(i => i.Renew == 0))
                        {
                            technoServModelInterface.EnqueueNewVDSOpenStackProvisioning(ServerIDResult, Result.OrderID, null, null, DTO.Enums.VDSOpenStackPendingsProvisioningType.Upgrade);
                        }

                        Result.ServiceID = ServerIDResult;

                        tran.Commit();
                        tran.Dispose();
                    }
                }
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

        public override void Reverse()
        {

        }

        private void InsertItem(ArubaTechnorailEntities context, int orderID, int productID, int salesAreaId, int customerID, decimal price, decimal? futurePrice, int duration, int quantity, int serviceId, int isRenew, int? orderedPackageId, int salestypeId)
        {
            var Return = new ObjectParameter("return", typeof(int));
            var DescErrore = new ObjectParameter("descErrore", typeof(string));

            context.USP_InserisciItem(orderID, productID, salesAreaId, customerID, price, futurePrice, duration, quantity, serviceId, isRenew, orderedPackageId, salestypeId, Return, DescErrore);

            int idItems = Convert.ToInt32(Return.Value);

            orderItemsInserted.Add(new DTO.ArubaOrderItem()
            {
                OrderID = orderID,
                AnagFatID = customerID,
                ArticleID = productID,
                Price = price,
                Duration = duration,
                FuturePrice = futurePrice,
                LinkID = serviceId,
                SaleAreaID = salesAreaId,
                Quantity = quantity,
                Renew = isRenew,
                ModifyType = 0,
                SaleTypeID = salestypeId,
                ItemsID = idItems
            });
        }

        private ReadModel.DiscountOrder GetAndSetAddDurationOrderDiscount(List<DTO.ArticleInfo> articles, int orderDuration, string context)
        {
            ReadModel.DiscountOrder result = null;
            var pricingTypeId = Parameter.IsRenewal ? 3 : 2;
            foreach (var discount in allDiscounts
                                        .Where(d => d.ApplyToOrder == true
                                                    && d.PricingTypeID == pricingTypeId
                                                    && (d.Context == null || (d.Context ?? "") == (context ?? ""))))
            {
                if (articles.Any(a => a.ProductCode == discount.ProductCode)
                    && discount.AddDuration > 0
                    && discount.FromDuration <= orderDuration
                    && (discount.ToDuration == null || discount.ToDuration > orderDuration))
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

        private void ApplyDiscounts(ArubaTechnorailEntities context, DTO.ArticleInfo article, int serviceId)
        {
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);

            var pricingTypeId = Parameter.IsRenewal ? 3 : 2;
            var unitPrice = article.Prices.FirstOrDefault(p => p.PaymentType == DTO.PaymentTypes.Monthly);
            if (unitPrice != null && unitPrice.Value > 0)
            {
                var discountsToApply = commReadModelInterface.GetItemsDiscount(allDiscounts, article.ProductCode, null, article.Duration, article.Quantity, unitPrice.Value, null, pricingTypeId, null);

                foreach (var discountToApply in discountsToApply)
                {
                    int? discountArticleId = null;
                    if (!string.IsNullOrWhiteSpace(discountToApply.ProductCodeDiscount))
                    {
                        var articlesDict = commReadModelInterface.GetProductTechnorailMappingArticleIDs(new List<string>() { discountToApply.ProductCodeDiscount }).FirstOrDefault();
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
                    if (Result.DiscountsApplied == null)
                    {
                        Result.DiscountsApplied = new List<ReadModel.DiscountApplied>();
                    }

                    string discountArticleName = string.Empty;
                    if (discountArticleId > 0)
                    {
                        var discountArticleInfo = technoCommReadModelInterface.GetArticleInfo(discountArticleId.Value);
                        discountArticleName = discountArticleInfo != null ? discountArticleInfo.DescriptionArt : string.Empty;
                    }

                    Result.DiscountsApplied.Add(new Business.ReadModel.DiscountApplied()
                    {
                        DiscountAmount = discount,
                        DiscountArticleId = discountArticleId,
                        DiscountProductCode = discountToApply.ProductCodeDiscount,
                        DiscountProductName = discountArticleName,
                        DiscountedArticleId = article.ProductID
                    });

                    // Non calcolava correttamente lo sconto della fee con voucher 
                    //var Return = new ObjectParameter("return", typeof(int)); 
                    //var DescErrore = new ObjectParameter("descErrore", typeof(string));
                    //var res = context.USP_InserisciItem(Result.OrderID, discountArticleId, 6, Parameter.CustomerID, -discount, null, 0, article.Quantity, serviceId, article.IsRenew ? 1 : 0, null, article.findIdTipoVendita(Parameter.IsRenewal), Return, DescErrore);

                    if (discountArticleId.HasValue)
                    {
                        InsertItem(context, Result.OrderID, discountArticleId.Value, 6, Parameter.CustomerID, -discount, null, 0, article.Quantity, serviceId, article.IsRenew ? 1 : 0, null, article.findIdTipoVendita(Parameter.IsRenewal));
                    }



                }
            }
        }

        private decimal ApplyVoucher(string voucherCode, string productFamilyCode, int orderId, string rootServerCategory, ArubaTechnorailEntities context, List<DTO.ArubaOrderItem> items, List<ReadModel.DiscountApplied> discountsApplied, int serviceId)
        {
            decimal totalDiscountOrder = 0;

            var voucherUtilities = new VoucherUtilities(UserContext);
            var purchaseTypeCode = "2"; // First purchase
            var orderItems = new List<Business.DTO.ArubaOrderItem>();
            var discountItemResult = voucherUtilities.GetVoucherDiscountItem(voucherCode, productFamilyCode, purchaseTypeCode, rootServerCategory, items, discountsApplied, orderId);
            var discountItem = discountItemResult.OrderItem;

            if (discountItem != null)
            {
                InsertItem(context, orderId, discountItem.ArticleID.Value, discountItem.SaleAreaID.Value, discountItem.AnagFatID.Value, discountItem.Price.Value, discountItem.FuturePrice, discountItem.Duration.Value, discountItem.Quantity.Value, discountItem.LinkID.Value, discountItem.Renew.Value, discountItem.OrderedPackageID, discountItem.SaleTypeID.Value);
                totalDiscountOrder = -(discountItem.Price ?? 0);
            }

            return totalDiscountOrder;
        }

    }
}
