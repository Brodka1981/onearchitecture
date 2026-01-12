using Aruba.Interfaces.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.WebApi.Entities;
using Aruba.MessageBrokerSystem.Entities;
using System.Web.Configuration;
using Newtonsoft.Json;
using Aruba.Business.DTO;

namespace Aruba.Interfaces.ReadModel
{
    public partial class TECHNO_COMM_ReadModelInterface
    {
        //private readonly TECHNO_SERV_ReadModelInterface _technoReadModelInterface;
        //private readonly COMM_ReadModelInterface _readModelInterface;

        public string GetOfferTypeProdDesc(string productCode, string rootServerCategory, out int qnty)
        {
            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            var bc = readModelInterface.GetBaseConfigurations("Aruba");

            var hddprod = bc.FirstOrDefault(x => x.MainProductCode == productCode)?.Products.FirstOrDefault(x => x.ProductCode.Contains("HDD"));
            if (hddprod == null)
                throw new Exception($"Non è stato possibile trovare l'elemento HDD nella configurazione base server categoria {rootServerCategory}");

            var proddesc = readModelInterface.GetCatalogProductInfos().FirstOrDefault(x => x.ProductCode == hddprod.ProductCode).ProductName;
            if (proddesc == null)
                throw new Exception($"Non è stato possibile recuperare la descrizione HDD {hddprod.ProductCode} nel catalogo");

            qnty = hddprod.Quantity;

            return proddesc;
        }

        public void ValidateOrderTotalPrice(DTO.MyDatacenterServerOrderInternal order)
        {
            int duration = order.Duration;
            decimal totalOrderAmount = decimal.Zero;

            foreach (DTO.ProductInfo productInfo in order.ListOfProducts)
            {
                foreach (var article in productInfo.Articles.ListOfArticles)
                {
                    decimal totalArticleCost = decimal.Zero;
                    var totalArticleActivationCost = decimal.Zero;

                    bool isActivationCost = false;
                    bool isSpecificActivationCost = false;

                    var articlePrice = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly); //future price viene già preso in considerazione
                    //if (article.FuturePrice.HasValue)
                    //{
                    //    articlePrice = article.FuturePrice.Value;
                    //}
                    var articleActivationPrice = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTime);
                    var articleRenewAdditionalCost = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.OneTimeRenewAdditionalCost);
                    var articleIsLinuxActivation = article.ProductID == 899; // unfortunately we don't have more elegant way to do it...

                    if (!articleIsLinuxActivation && articleActivationPrice != 0)
                    {
                        isActivationCost = true;
                        isSpecificActivationCost = article.isAccessoryArticle() && articlePrice == 0;
                    }
                    //Verifico se è un accessorio
                    if (article.isAccessoryArticle())
                    {
                        var insertedPrice = isSpecificActivationCost ? articleActivationPrice : articlePrice * article.Duration;
                        totalArticleCost += (insertedPrice + articleRenewAdditionalCost) * article.Quantity;
                    }
                    else
                    {
                        var insertedPrice = articlePrice * article.Quantity;
                        if (!articleIsLinuxActivation)
                            insertedPrice = insertedPrice * article.Duration;

                        totalArticleCost += insertedPrice + articleRenewAdditionalCost * article.Quantity;
                    }

                    if (isActivationCost && !isSpecificActivationCost)
                        totalArticleActivationCost += articleActivationPrice * article.Quantity;

                    totalOrderAmount += (totalArticleCost + totalArticleActivationCost);
                }
            }

            if (totalOrderAmount <= 0)
                throw new InvalidOperationException(string.Format("Invalid order amount: {0}", totalOrderAmount));
        }

        public string GetRootElementCategory(DTO.MyDatacenterModuleOrder moduleOrder, string brandCode, out DTO.OrderElement rootElement)
        {
            var readModelInterface = new COMM_ReadModelInterface(UserContext);

            string result = null;
            rootElement = null;
            if(moduleOrder.OrderElements != null)
            {
                rootElement = moduleOrder.OrderElements.Where(x => x.ParentElementNumber == null).FirstOrDefault();
                result = readModelInterface.GetProductCategoryCode(rootElement.ProductCode, brandCode);
            }
            return result;
        }

        public Business.ReadModel.ServerBaseInfo EvaluateRenewal(DTO.MyDatacenterModuleOrder order, ServiceTypes serviceType, int? serverID, int? periods, out List<DTO.DcServiceAutoEvadeArticle> autoEvadeArticles, out List<Business.ReadModel.ServerDetailsInfoElement> serverDetails) {
            Business.ReadModel.ServerBaseInfo result = null;
            autoEvadeArticles = new List<DTO.DcServiceAutoEvadeArticle>();
            serverDetails = new List<Business.ReadModel.ServerDetailsInfoElement>();
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            switch (serviceType)
            {
                case ServiceTypes.DedicatedServer:
                    var myDatacenterServerInfo = technoReadModelInterface.GetDedicatedServerDetails(serverID.Value);
                    if (myDatacenterServerInfo != null)
                    {
                        result = myDatacenterServerInfo;
                        serverDetails = myDatacenterServerInfo.Attributes;
                        var isActive1MonthOffer = myDatacenterServerInfo.IsActive1MonthOffer;

                        //AutoMigration products
                        if (myDatacenterServerInfo.AutoMigrateProducts != null && myDatacenterServerInfo.AutoMigrateProducts.Any() && !myDatacenterServerInfo.RenewAsIs && order.OrderElements != null)
                        {
                            for (int k = 0; k < serverDetails.Count; k++)
                            {
                                var currentProd = serverDetails[k];
                                var prodToMigrate = myDatacenterServerInfo.AutoMigrateProducts.FirstOrDefault(amp => amp.OldProductCodeToMigrate == currentProd.ProductCode);
                                if (prodToMigrate != null)
                                {
                                    if (order.OrderElements.Any(oe => oe.ProductCode == prodToMigrate.NewServerDetailsInfoElement.ProductCode))
                                    {
                                        serverDetails[k] = prodToMigrate.NewServerDetailsInfoElement;
                                        autoEvadeArticles.Add(new DTO.DcServiceAutoEvadeArticle { IdServerScheda = prodToMigrate.IdServerScheda, ArticleId = prodToMigrate.NewServerDetailsInfoElement.ArticleId });
                                    }
                                }
                            }
                        }

                    }
                    break;

                case ServiceTypes.Housing:
                    var housingInfo = technoReadModelInterface.GetHousingDetails(serverID.Value);
                    if (housingInfo != null)
                    {
                        result = housingInfo;
                        serverDetails = housingInfo.Attributes;
                    }
                    break;

                default:
                    throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_SERVICETYPEID_NOT_PROVIDED_OR_INVALID);
            }

            return result;
        }

        public DTO.MyDatacenterServerOrderInternal GenerateOrderAsIs(Business.ReadModel.ServerBaseInfo serverInfo, List<Business.ReadModel.ServerDetailsInfoElement> serverDetails, string rootServerCategory, int? serviceTypeID, int? periods, bool? sendMail, string voucherCode)
        {
            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            DTO.OrderToDedicatedServerOrderMappingResult mappingResult = readModelInterface.MapOrderToDedicatedServerOrderRenewAsIs(serverInfo.OwnerIDAnagrafica.Value, periods.Value, serverDetails, serviceTypeID.Value);
            
            mappingResult.DedicatedServerOrder.ServerName = serverInfo.Name;
            mappingResult.DedicatedServerOrder.ServerID = serverInfo.LinkID;

            CheckAndRemoveOneTimeArticles(serverDetails, ref mappingResult);

            string priceListCode = null;
            if (serverInfo != null && !string.IsNullOrEmpty(serverInfo.PriceListCode))
            {
                priceListCode = serverInfo.PriceListCode;
            }

            mappingResult.DedicatedServerOrder.PriceListCode = priceListCode;

            var catalogServerDetailsProduct = serverDetails.Where(sd => !string.IsNullOrWhiteSpace(sd.ProductCode)).ToList();
            //var catalogServerDetailsProduct = serverDetails.Where(sd => !sd.FuturePrice.HasValue && !string.IsNullOrWhiteSpace(sd.ProductCode)).ToList(); //Perché levava gli articoli con future price?
            var internalOrder = new DTO.CustomerOrderInternal(mappingResult);

            try
            {
                if (catalogServerDetailsProduct.Any())
                {
                    var postOrderPriceModifier = technoReadModelInterface.PostOrderPriceModifier(internalOrder, readModelInterface, mappingResult, catalogServerDetailsProduct, priceListCode);
                    if (postOrderPriceModifier != null)
                    {
                        mappingResult.DedicatedServerOrder.AdditionalCost = postOrderPriceModifier.AdditionalCosts;
                        mappingResult.DedicatedServerOrder.AdditionalCostDuration = postOrderPriceModifier.AdditionalCostDuration;

                        if (serverDetails != null)
                        {
                            readModelInterface.SplitDedicatedServerOrderArticlesByAdditionalCostAsIs(mappingResult.ArticleIDToProductCodeMappings, mappingResult.DedicatedServerOrder, serverDetails);
                        }
                    }
                }
            }
            catch { }

            //USING OF OLD OBJECT ENDS HERE, CONVERTING TO NEW OBJECT MyDatacenterServerOrderInternal
            //WARNING: If there are some property pointing on this object by Reference (e.g. mappingResult.DedicatedServerOrder), in this passage the reference will be lost
            DTO.MyDatacenterServerOrderInternal dedicatedServerOrder = JsonConvert.DeserializeObject<DTO.MyDatacenterServerOrderInternal>(JsonConvert.SerializeObject(mappingResult.DedicatedServerOrder));

            ValidateOrderTotalPrice(dedicatedServerOrder);
            dedicatedServerOrder.SendMail = sendMail;
            dedicatedServerOrder.RootServerCategory = rootServerCategory;
            dedicatedServerOrder.IsActive1MonthOffer = serverInfo.IsActive1MonthOffer;
            dedicatedServerOrder.VoucherCode = voucherCode;

            if (serverInfo != null)
            {
                dedicatedServerOrder.ExpirationDate = serverInfo.ExpiringOnUTC;
            }

            return dedicatedServerOrder;
        }

        public DTO.MyDatacenterServerOrderInternal GenerateOrder(DTO.CustomerOrderInternal order, Business.ReadModel.ServerBaseInfo serverInfo, List<Business.ReadModel.ServerDetailsInfoElement> serverDetails, DTO.CustomerInvoiceIdentity invoiceIdentity, List<DTO.DcServiceAutoEvadeArticle> autoEvadeArticles,
                                                        string rootServerCategory, bool isRenewal, string voucherCode, int? serverID, int? serviceTypeID, int? periods, bool? sendMail, FirstOrderPriceList firstOrderPriceList)
        {
            DTO.MyDatacenterServerOrderInternal result;
            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);

            //Validations are made with old object and then will be converted in the new MyDatacenterServerOrderInternal object.
            //This is done to avoid rewrite and testing the old already-working complex procedures.
            var mappingResult = readModelInterface.MapOrderToDedicatedServerOrder(order.Order, serverDetails);

            //If valued take priceListCode of the server to renew
            string priceListCode = null;
            if (isRenewal && serverInfo != null && !string.IsNullOrEmpty(serverInfo.PriceListCode))
            {
                priceListCode = serverInfo.PriceListCode;
            }
            else if (!isRenewal && firstOrderPriceList != null && !string.IsNullOrEmpty(firstOrderPriceList.Code))
            {
                priceListCode = firstOrderPriceList.Code;
            }

            mappingResult.DedicatedServerOrder.PriceListCode = priceListCode;
            mappingResult.DedicatedServerOrder.CustomPriceListConfigurationCode = firstOrderPriceList?.CustomConfigurationCode;


            //I need to remove oneTime items before calling postOrderPriceModifier:
            if (isRenewal)
            {
                CheckAndRemoveOneTimeArticles(serverDetails, ref mappingResult);
            }

            var postOrderPriceModifier = technoReadModelInterface.PostOrderPriceModifier(order, readModelInterface, mappingResult, serverDetails, priceListCode);

            //USING OF OLD OBJECT ENDS HERE, CONVERTING TO NEW OBJECT MyDatacenterServerOrderInternal
            //WARNING: If there are some property pointing on this object by Reference (e.g. mappingResult.DedicatedServerOrder), in this passage the reference will be lost
            result = JsonConvert.DeserializeObject<DTO.MyDatacenterServerOrderInternal>(JsonConvert.SerializeObject(mappingResult.DedicatedServerOrder));

            //Since it's a renewal, I need serverInfo. Need to throw an exception if serverInfo is null
            if (isRenewal)
            {
                if (serverInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesDcsOrder.ERR_DCSORDER_GETSERVERDETAILS_INACTIVE.AddPar(serverID, serviceTypeID));
                }

                result.ServerName = serverInfo.Name;
                result.ServerID = serverInfo.LinkID;

            }

            if (postOrderPriceModifier != null)
            {
                result.AdditionalCost = postOrderPriceModifier.AdditionalCosts;
                result.AdditionalCostDuration = postOrderPriceModifier.AdditionalCostDuration;

                if (serverDetails != null)
                {
                    readModelInterface.SplitDedicatedServerOrderArticlesByAdditionalCost(mappingResult.ArticleIDToProductCodeMappings, result, serverDetails);
                }
            }

            ValidateOrderTotalPrice(result);
            result.SendMail = sendMail;
            result.VoucherCode = voucherCode;
            result.RootServerCategory = rootServerCategory;
            result.CustomerInvoiceIdentity = invoiceIdentity;
            //dedicatedServerOrder.FirewallModeSetting = firewallTypeSelected;

            if (serverInfo != null)
            {
                result.ExpirationDate = serverInfo.ExpiringOnUTC;
                result.IsActive1MonthOffer = serverInfo.IsActive1MonthOffer;
            }

            //Set Notes - Raid configs         
            if (order != null && order.Order != null && order.Order.OrderElements != null && order.Order.OrderElements.Any())
            {
                foreach (var item in order.Order.OrderElements)
                {
                    if (item.ProvisioningParameters != null)
                    {
                        if (item.ProvisioningParameters.Any(pp => pp.ParameterName == "NOTE"))
                        {
                            var notes = item.ProvisioningParameters.Where(pp => pp.ParameterName == "NOTE").Select(pp => pp.ParameterValue).ToList();
                            if (notes != null && notes.Any())
                            {
                                if (result.Notes == null) { result.Notes = new List<string>(); }
                                result.Notes.AddRange(notes);
                            }
                        }

                        if (item.ProvisioningParameters.Any(pp => pp.ParameterName == "RAID_CONFIG"))
                        {
                            var raids = item.ProvisioningParameters.Where(pp => pp.ParameterName == "RAID_CONFIG").Select(pp => pp.ParameterValue).ToList();
                            if (raids != null && raids.Any())
                            {
                                if (result.RaidConfigurations == null)
                                    result.RaidConfigurations = new List<DTO.RaidConfiguration>();

                                IEnumerable<DTO.RaidConfiguration> mapped;
                                if (rootServerCategory == "OFFERTE")
                                {
                                    int qnty;
                                    var proddesc = GetOfferTypeProdDesc(item.ProductCode, rootServerCategory, out qnty);

                                    mapped = raids.Select(x =>
                                        new DTO.RaidConfiguration
                                        {
                                            Quantity = qnty,
                                            RaidType = (DTO.RaidConfigurationType)Convert.ToInt32(x),
                                            DescArticoloHdd = proddesc
                                        }
                                    );
                                }
                                else
                                {
                                    mapped = raids.Select(x =>
                                        new DTO.RaidConfiguration
                                        {
                                            HddArticleId = result.ListOfProducts.Select(y => y.Articles).SelectMany(y => y.ListOfArticles).First(y => y.ProductCode == item.ProductCode).ProductID,
                                            Quantity = item.Quantity,
                                            RaidType = (DTO.RaidConfigurationType)Convert.ToInt32(x)
                                        }
                                    );
                                }

                                result.RaidConfigurations.AddRange(mapped);
                            }
                        }

                        if (item.ProvisioningParameters.Any(pp => pp.ParameterName == "HDD_INSTALL_SO"))
                        {
                            var found = item.ProvisioningParameters.Where(pp => pp.ParameterName == "HDD_INSTALL_SO").Select(pp => pp.ParameterValue).FirstOrDefault();
                            if (found != null && Convert.ToBoolean(found))
                            {
                                if (rootServerCategory == "OFFERTE")
                                {
                                    int qnty;
                                    result.HddSoInstallArticleDesc = GetOfferTypeProdDesc(item.ProductCode, rootServerCategory, out qnty);
                                }
                                else
                                {
                                    var art = result.ListOfProducts.Select(y => y.Articles).SelectMany(y => y.ListOfArticles).First(y => y.ProductCode == item.ProductCode);
                                    result.HddSoInstallArticleId = art.ProductID;
                                    result.HddSoInstallArticleDesc = art.Description;
                                }
                            }
                        }
                    }
                }

                if (result.RaidConfigurations != null && result.RaidConfigurations.Any(x => !x.HddArticleId.HasValue) && result.RaidConfigurations.Count > 1)
                    throw new Exception("Si sta tentando di aggiungere più di una configurazione RAID per un server con configurazione a pacchetto");
            }

            result.AutoEvadeArticles = autoEvadeArticles;
            result.LoginID = UserContext.IDLoginTechnorail;

            return result;
        }

        private void CheckAndRemoveOneTimeArticles(List<Business.ReadModel.ServerDetailsInfoElement> serverDetails, ref DTO.OrderToDedicatedServerOrderMappingResult mappingResult)
        {
            var oneTimeArticleIDs = serverDetails.Where(item => item.Duration == 0).Select(item => item.ArticleId).ToList();
            if (oneTimeArticleIDs.Count > 0)
            {
                mappingResult.DedicatedServerOrder.ListOfProducts[0].Articles.ListOfArticles.RemoveAll(item => oneTimeArticleIDs.Contains(item.ProductID));
            }
        }

    }
}
