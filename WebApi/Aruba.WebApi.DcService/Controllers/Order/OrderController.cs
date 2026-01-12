using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Web.Http;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.DTO;
using System.Transactions;

namespace Aruba.WebApi.DcService.Controllers.Order
{
    public class OrderController : ApiControllerBase
    {
        public ApiResponse<ReadModel.OrderInfoResult> GetOrders(int? serverID, int? serverGroupID, int? customerCode, int? serviceTypeID, int? statusID, string sortBy = null, string sortMode = null, 
            int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.OrderInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            ServiceTypes? serviceType = null;
            if (serviceTypeID.HasValue)
            {
                ServiceTypes stTemp;
                if (Enum.TryParse(serviceTypeID.Value.ToString(), out stTemp))
                {
                    serviceType = stTemp;
                }
            }

            try
            {
                var readModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                if (IsCustomer && customerCode.HasValue && customerCode != UserContext.IDAnagraficaTechnorail)
                {
                    response.Body = new ReadModel.OrderInfoResult
                    {
                        CurrentPage = currentPage,
                        TotRec = 0,
                        OrderInfoList = new List<ReadModel.OrderInfo>()
                    };
                }
                else
                {
                    response.Body = readModel.GetOrders(serverID, serverGroupID, customerCode, serviceType, statusID, sortBy, sortMode, currentPage, pageSize, IsCustomer && serverID.HasValue ? UserContext.IDAnagraficaTechnorail : null);
                }
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.OrderInfoResult>(MessageCodesDcsOrder.ERR_DCSORDER_GETORDERS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<bool> PutOrder(ModifiedOrderStatus orderStatus)
        {
            var dataCenterServiceTypes = new List<ServiceTypes>() { ServiceTypes.DedicatedServer, ServiceTypes.Housing, ServiceTypes.MyDatacenterModule };

            if (orderStatus.OrderStatusID != DTO.Enums.OrderStatus.Cancelled)
                return new ApiResponse<bool>(MessageCodesOrder.VLD_STATUS_NOT_ALLOWED);

            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                ApiResponse<bool> validationErr;

                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                var tcReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                var commReadModel = new COMM_ReadModelInterface(UserContext);

                var isMultiOrder = orderStatus.OrderCode.Trim().ToLower().StartsWith("mo");
                if (isMultiOrder)
                {
                    var mo = tcReadModel.GetMultiorderdetail(orderStatus.OrderCode.Trim());
                    bool resultBool = true;

                    using (var transaction = new TransactionScope())
                    {
                        foreach (var o in mo.Orders)
                        {
                            validationErr = ValidateOrderCode(o.OrderId.ToString(), tReadModel);
                            if (validationErr != null)
                                return validationErr;

                            var result = tReadModel.CancelOrder(o.OrderId, mantainMultiOrder: true);
                            resultBool &= result.HasValue && result.Value == 1;
                        }

                        transaction.Complete();               
                    }

                    if (resultBool)
                    {
                        response.Success = true;

                        var od = tcReadModel.GetOrderDetail(mo.Orders.First().OrderId);
                        var orders = commReadModel.GetOrdersAruba(null, String.Join(",", dataCenterServiceTypes.Select(type => (int)type)), UserContext.UserName, orderStatus.OrderCode.Trim(), null, null, null, null, null, null);
                        if (orders.OrderInfoResult?.OrderInfoList?.Count() > 0)
                        {
                            var workFlowResults = ExecuteWorkflowEx<SendMailForCancelOrderInfo, SendMailForCancelOrderResult>(new SendMailForCancelOrderInfo { OrderId = orderStatus.OrderCode.Trim(), CustomerId = (int)od.IDAnagrafica },
                                "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSendMailForCancelOrder", true);
                        }

                        response.Body = true;
                    }
                    else
                    {
                        return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_FAILED);
                    }
                }
                else
                {
                    validationErr = ValidateOrderCode(orderStatus.OrderCode, tReadModel);
                    if (validationErr != null)
                        return validationErr;

                    var orderId = int.Parse(orderStatus.OrderCode.Trim());

                    var result = tReadModel.CancelOrder(orderId);
                    if (result.HasValue && result.Value == 1)
                    {
                        response.Success = true;

                        var od = tcReadModel.GetOrderDetail(orderId);
                        var orders = commReadModel.GetOrdersAruba(null, String.Join(",", dataCenterServiceTypes.Select(type => (int)type)), UserContext.UserName, orderId.ToString(), null, null, null, null, null, null);
                        if (orders.OrderInfoResult?.OrderInfoList?.Count() > 0)
                        {
                            var workFlowResults = ExecuteWorkflowEx<SendMailForCancelOrderInfo, SendMailForCancelOrderResult>(new SendMailForCancelOrderInfo { OrderId = orderId.ToString(), CustomerId = (int)od.IDAnagrafica },
                                "Aruba.Workflow.ArubaWF.DcServices", "Aruba.Workflow.ArubaWF.DcServices.WFOrder.WFSendMailForCancelOrder", true);
                        }

                        response.Body = true;
                    }
                    else
                    {
                        return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_FAILED);
                    }
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.PostOrderDedicatedServersResponse> PostOrderDedicatedServers([FromBody] DTO.CustomerOrder value, bool? validateOnly = false, int? serverID = null, int? serviceTypeID = null, int? periods = null, bool? sendMail = null)
        {
            var response = new ApiResponse<ReadModel.PostOrderDedicatedServersResponse>();
            string rootServerCategory = null;
            sendMail = sendMail ?? true;
            bool isActive1MonthOffer = false;
            string firewallTypeSelected = null;

            var readModelInterface = new COMM_ReadModelInterface(UserContext);
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            bool isNotModificableRenewOrder = serverID.HasValue && periods.HasValue && value == null;
            var autoEvadeArticles = new List<DcServiceAutoEvadeArticle>();
            OrderElement rootElement = null;


            try
            {
                var isRenewal = serverID.HasValue;
                ReadModel.ServerBaseInfo serverInfo = null;
                List<ReadModel.ServerDetailsInfoElement> serverDetails = null;

                //Get masterCategory
                if (value != null && value.Order != null && value.Order.OrderElements != null)
                {
                    rootElement = value.Order.OrderElements.FirstOrDefault(oe => oe.ParentElementNumber == null);
                    if (rootElement != null)
                    {
                        rootServerCategory = readModelInterface.GetProductCategoryCode(rootElement.ProductCode, value.Order.BrandCode);
                    }

                    var firewallTypeProvisioningParameter = value.Order.OrderElements.SelectMany(oe => oe.ProvisioningParameters).FirstOrDefault(pp => pp.ParameterName == "FW_MODE_SETTING");
                    if (firewallTypeProvisioningParameter != null)
                    {
                        firewallTypeSelected = firewallTypeProvisioningParameter.ParameterValue;
                        if(firewallTypeSelected != "TRANSPARENT" && firewallTypeSelected != "NAT")
                        {
                            throw new Exception(string.Format("FirewallType '{0} not valid'", firewallTypeSelected));
                        }
                    }
                }

                if (isRenewal)
                {
                    ServiceTypes serviceType;
                    if (!serviceTypeID.HasValue || !Enum.TryParse(serviceTypeID.Value.ToString(), out serviceType))
                    {
                        return new ApiResponse<ReadModel.PostOrderDedicatedServersResponse>(MessageCodesDcsOrder.ERR_DCSORDER_SERVICETYPEID_NOT_PROVIDED_OR_INVALID);
                    }
                    
                    switch (serviceType)
                    {
                        case ServiceTypes.DedicatedServer:
                            var dedicatedServerInfo = technoReadModelInterface.GetDedicatedServerDetails(serverID.Value);
                            if (dedicatedServerInfo != null)
                            {
                                serverInfo = dedicatedServerInfo;
                                serverDetails = dedicatedServerInfo.Attributes;
                                isActive1MonthOffer = dedicatedServerInfo.IsActive1MonthOffer;

                                //AutoMigration products
                                if(dedicatedServerInfo.AutoMigrateProducts != null && dedicatedServerInfo.AutoMigrateProducts.Any() && !isNotModificableRenewOrder)
                                {
                                    for(int k=0; k<serverDetails.Count; k++)
                                    {
                                        var currentProd = serverDetails[k];
                                        var prodToMigrate = dedicatedServerInfo.AutoMigrateProducts.FirstOrDefault(amp => amp.OldProductCodeToMigrate == currentProd.ProductCode);
                                        if (prodToMigrate != null)
                                        {
                                            if(value.Order.OrderElements.Any(oe => oe.ProductCode == prodToMigrate.NewServerDetailsInfoElement.ProductCode))
                                            {
                                                serverDetails[k] = prodToMigrate.NewServerDetailsInfoElement;
                                                autoEvadeArticles.Add(new DcServiceAutoEvadeArticle { IdServerScheda = prodToMigrate.IdServerScheda, ArticleId = prodToMigrate.NewServerDetailsInfoElement.ArticleId });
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
                                serverInfo = housingInfo;
                                serverDetails = housingInfo.Attributes;
                            }
                            break;
                        default:
                            return new ApiResponse<ReadModel.PostOrderDedicatedServersResponse>(MessageCodesDcsOrder.ERR_DCSORDER_SERVICETYPEID_NOT_PROVIDED_OR_INVALID);
                    }

                    if (serverInfo == null)
                    {
                        return new ApiResponse<ReadModel.PostOrderDedicatedServersResponse>(MessageCodesDcsOrder.ERR_DCSORDER_GETSERVERDETAILS_INACTIVE.AddPar(serverID, (int)serviceType));
                    }
                }

                if (isNotModificableRenewOrder)
                {
                    var mappingResult = readModelInterface.MapOrderToDedicatedServerOrderRenewAsIs(serverInfo.OwnerIDAnagrafica.Value, periods.Value, serverDetails, serviceTypeID.Value);
                    var dedicatedServerOrder = mappingResult.DedicatedServerOrder;

                    dedicatedServerOrder.ServerName = serverInfo.Name;
                    dedicatedServerOrder.ServerID = serverInfo.LinkID;
                    
                    var oneTimeArticleIDs = serverDetails.Where(item => item.Duration == 0).Select(item => item.ArticleId).ToList();
                    if (oneTimeArticleIDs.Count > 0)
                    {
                        dedicatedServerOrder.ListOfProducts[0].Articles.ListOfArticles.RemoveAll(item => oneTimeArticleIDs.Contains(item.ProductID));
                    }

                    string priceListCode = null;
                    if (serverInfo != null && !string.IsNullOrEmpty(serverInfo.PriceListCode))
                    {
                        priceListCode = serverInfo.PriceListCode;
                    }

                    var internalOrder = new DTO.CustomerOrderInternal(mappingResult);

                    var catalogServerDetailsProduct = serverDetails.Where(sd => !sd.FuturePrice.HasValue && !string.IsNullOrWhiteSpace(sd.ProductCode)).ToList();

                    try
                    {
                        if (catalogServerDetailsProduct.Any())
                        {
                            var postOrderPriceModifier = technoReadModelInterface.PostOrderPriceModifier(internalOrder, readModelInterface, mappingResult, catalogServerDetailsProduct, priceListCode);
                            if (postOrderPriceModifier != null)
                            {
                                dedicatedServerOrder.AdditionalCost = postOrderPriceModifier.AdditionalCosts;
                                dedicatedServerOrder.AdditionalCostDuration = postOrderPriceModifier.AdditionalCostDuration;
                            }
                        }
                    }
                    catch { }

                    dedicatedServerOrder.SendMail = sendMail;
                    dedicatedServerOrder.RootServerCategory = rootServerCategory;
                    dedicatedServerOrder.IsActive1MonthOffer = isActive1MonthOffer;                    

                    if (serverInfo != null)
                    {
                        dedicatedServerOrder.ExpirationDate = serverInfo.ExpiringOnUTC;
                    }

                    var workflowResult = ExecuteWorkflow<DTO.DedicatedServerOrder, ReadModel.DcServiceOrderResult>(dedicatedServerOrder);
                    response = new ApiResponse<ReadModel.PostOrderDedicatedServersResponse>(workflowResult);
                    if (workflowResult.Success && workflowResult.Body != null)
                    {
                        response.Body = new Business.ReadModel.PostOrderDedicatedServersResponse()
                        {
                            OrderId = workflowResult.Body.OrderID,
                            ServiceId = workflowResult.Body.ServiceID ?? 0,
                            ServiceType = workflowResult.Body.DcServiceType
                        };
                    }

                }
                else
                {
                    var internalOrder = new DTO.CustomerOrderInternal(value);
                    var validator = new PostOrderDedicatedServersValidator(this);
                    internalOrder.Order.IsRenewal = isRenewal;
                    validator.Validate(internalOrder.Order, serverDetails);
                    
                    if (!validateOnly.HasValue || !validateOnly.Value)
                    {

                        var mappingResult = readModelInterface.MapOrderToDedicatedServerOrder(internalOrder.Order, serverDetails);
                        var dedicatedServerOrder = mappingResult.DedicatedServerOrder;
                        if (isRenewal)
                        {
                            dedicatedServerOrder.ServerName = serverInfo.Name;
                            dedicatedServerOrder.ServerID = serverInfo.LinkID;
                            
                            var oneTimeArticleIDs = serverDetails.Where(item => item.Duration == 0).Select(item => item.ArticleId).ToList();
                            if (oneTimeArticleIDs.Count > 0)
                            {
                                dedicatedServerOrder.ListOfProducts[0].Articles.ListOfArticles.RemoveAll(item => oneTimeArticleIDs.Contains(item.ProductID));
                            }
                            
                        }

                        //If valued take priceListCode of the server to renew
                        string priceListCode = null;
                        if (serverInfo != null && !string.IsNullOrEmpty(serverInfo.PriceListCode))
                        {
                            priceListCode = serverInfo.PriceListCode;
                        }
                        else
                        {
                            var priceList = readModelInterface.GetPriceListValidInDate("Aruba", "DED-SRV", DateTime.Now);
                            if (priceList != null)
                            {
                                priceListCode = priceList.PriceListCode;
                            }
                        }
                        dedicatedServerOrder.PriceListCode = priceListCode;

                        
                        var postOrderPriceModifier = technoReadModelInterface.PostOrderPriceModifier(internalOrder, readModelInterface, mappingResult, serverDetails, priceListCode);
                        if (postOrderPriceModifier != null)
                        {

                            dedicatedServerOrder.AdditionalCost = postOrderPriceModifier.AdditionalCosts;
                            dedicatedServerOrder.AdditionalCostDuration = postOrderPriceModifier.AdditionalCostDuration;

                            if (serverDetails != null)
                            {
                                readModelInterface.SplitDedicatedServerOrderArticlesByAdditionalCost(mappingResult.ArticleIDToProductCodeMappings, dedicatedServerOrder, serverDetails);
                            }
                        }                        
                        
                        
                        ValidateOrderTotalPrice(mappingResult);
                        dedicatedServerOrder.SendMail = sendMail;
                        dedicatedServerOrder.VoucherCode = value.Order.VoucherCode;
                        dedicatedServerOrder.RootServerCategory = rootServerCategory;
                        dedicatedServerOrder.CustomerInvoiceIdentity = value.CustomerInvoiceIdentity;
                        dedicatedServerOrder.IsActive1MonthOffer = isActive1MonthOffer;
                        dedicatedServerOrder.FirewallModeSetting = firewallTypeSelected;

                        if (serverInfo != null)
                        {
                            dedicatedServerOrder.ExpirationDate = serverInfo.ExpiringOnUTC;
                        }

                        //Set Notes - Raid configs         
                        if (value != null && value.Order != null && value.Order.OrderElements != null && value.Order.OrderElements.Any())
                        {
                            foreach (var item in value.Order.OrderElements)
                            {
                                if (item.ProvisioningParameters != null)
                                {
                                    if (item.ProvisioningParameters.Any(pp => pp.ParameterName == "NOTE"))
                                    {
                                        var notes = item.ProvisioningParameters.Where(pp => pp.ParameterName == "NOTE").Select(pp => pp.ParameterValue).ToList();
                                        if (notes != null && notes.Any())
                                        {
                                            if (dedicatedServerOrder.Notes == null) { dedicatedServerOrder.Notes = new List<string>(); }
                                            dedicatedServerOrder.Notes.AddRange(notes);
                                        }
                                    }

                                    if (item.ProvisioningParameters.Any(pp => pp.ParameterName == "RAID_CONFIG"))
                                    {
                                        var raids = item.ProvisioningParameters.Where(pp => pp.ParameterName == "RAID_CONFIG").Select(pp => pp.ParameterValue).ToList();
                                        if (raids != null && raids.Any())
                                        {
                                            if (dedicatedServerOrder.RaidConfigurations == null)
                                                dedicatedServerOrder.RaidConfigurations = new List<RaidConfiguration>();

                                            IEnumerable<RaidConfiguration> mapped;
                                            if (rootServerCategory == "OFFERTE")
                                            {
                                                int qnty;
                                                var proddesc = GetOfferTypeProdDesc(readModelInterface, item.ProductCode, rootServerCategory, out qnty);

                                                mapped = raids.Select(x =>
                                                    new RaidConfiguration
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
                                                    new RaidConfiguration
                                                    {
                                                        HddArticleId = dedicatedServerOrder.ListOfProducts.Select(y => y.Articles).SelectMany(y => y.ListOfArticles).First(y => y.ProductCode == item.ProductCode).ProductID,
                                                        Quantity = item.Quantity,
                                                        RaidType = (DTO.RaidConfigurationType)Convert.ToInt32(x)
                                                    }
                                                );
                                            }

                                            dedicatedServerOrder.RaidConfigurations.AddRange(mapped);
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
                                                dedicatedServerOrder.HddSoInstallArticleDesc = GetOfferTypeProdDesc(readModelInterface, item.ProductCode, rootServerCategory, out qnty);
                                            }
                                            else
                                            {
                                                var art = dedicatedServerOrder.ListOfProducts.Select(y => y.Articles).SelectMany(y => y.ListOfArticles).First(y => y.ProductCode == item.ProductCode);
                                                dedicatedServerOrder.HddSoInstallArticleId = art.ProductID;
                                                dedicatedServerOrder.HddSoInstallArticleDesc = art.Description;
                                            }
                                        }
                                    }
                                }
                            }

                            if (dedicatedServerOrder.RaidConfigurations != null && dedicatedServerOrder.RaidConfigurations.Any(x => !x.HddArticleId.HasValue) && dedicatedServerOrder.RaidConfigurations.Count > 1)
                                throw new Exception("Si sta tentando di aggiungere più di una configurazione RAID per un server con configurazione a pacchetto");
                        }

                        dedicatedServerOrder.AutoEvadeArticles = autoEvadeArticles;

                        if (value != null && value.Order != null && value.Order.OrderElements != null)
                        {
                            foreach (OrderElement element in value.Order.OrderElements)
                            {
                                var category = readModelInterface.GetProductCategoryCode(element.ProductCode, value.Order.BrandCode);
                                if (category == "LOCATION")
                                {
                                    var articleId = readModelInterface.GetTechnorailArticleIdByCommSysProductCode(element.ProductCode);
                                    dedicatedServerOrder.ServerPositionArticleId = articleId;
                                    break;
                                }
                            }
                        }

                        //VDS pwd
                        if (rootServerCategory == "VDS-OPENSTACK" )
                        {
                            dedicatedServerOrder.IsVDSServer = true;

                            if (rootElement.ProvisioningParameters != null && !isRenewal)
                            {
                                var provPar = rootElement.ProvisioningParameters.FirstOrDefault(pp => pp.ParameterName == "VDS_Terces");
                                if (provPar != null)
                                {
                                    dedicatedServerOrder.CryptedVDSPwd = provPar.ParameterValue;
                                }
                                else
                                {                                    
                                    throw new Exception("VDS First Purchase pwd not provided");
                                }
                            }
                            else if(!isRenewal)
                            {
                                throw new Exception("VDS First Purchase pwd not provided");
                            }                            
                        }

                        var workflowResult = ExecuteWorkflow<DedicatedServerOrder, ReadModel.DcServiceOrderResult>(dedicatedServerOrder);
                        response = new ApiResponse<ReadModel.PostOrderDedicatedServersResponse>(workflowResult);
                        if (workflowResult.Success && workflowResult.Body != null)
                        {
                            response.Body = new ReadModel.PostOrderDedicatedServersResponse()
                            {
                                OrderId = workflowResult.Body.OrderID,
                                ServiceId = workflowResult.Body.ServiceID ?? 0,
                                ServiceType = workflowResult.Body.DcServiceType
                            };
                        }
                    }
                    else
                    {
                        response.Success = true;
                    }
                }
            }
            catch (LockedAddonException ex)
            {
                response.SetMessageCode(MessageCodesDcsOrder.VLD_DCSORDER_LOCKED_ADDONS);
                response.ExceptionMessage =
                    String.Join(", ", ex.LockedAddons.Select(lockedAddon =>
                    {
                        if (lockedAddon.Key == 0)
                        {
                            return String.Format("Element number: {0} and Product code: {1}", lockedAddon.Key, lockedAddon.Value);
                        }
                        else
                        {
                            return String.Format("Missing product with Product code: {0}", lockedAddon.Value);
                        }
                    }));
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesDcsOrder.ERR_DCSORDER_SAVEORDER_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }

            return response;
        }

        //private bool IsChangedOrder(DTO.CustomerOrderInternal internalOrder, List<ReadModel.ServerDetailsInfoElement> serverDetails)
        //{
        //    foreach (var element in internalOrder.Order.OrderElements)
        //    {
        //        if (serverDetails.FirstOrDefault(s => s.ProductCode == element.ProductCode && s.Quantity == element.Quantity) == null)
        //        {
        //            return true;
        //        }    
        //    }

        //    foreach (var detail in serverDetails)
        //    {
        //        if (internalOrder.Order.OrderElements.FirstOrDefault(s => s.ProductCode == detail.ProductCode && s.Quantity == detail.Quantity) == null)
        //        {
        //            return true;
        //        }
        //    } 

        //    return false;
        //}

        //private ServerRenewOrderModifierOutput PostOrderPriceModifier(DTO.CustomerOrderInternal internalOrder,
        //                                                              COMM_ReadModelInterface readModelInterface, DTO.OrderToDedicatedServerOrderMappingResult orderMapping,
        //                                                              List<ReadModel.ServerDetailsInfoElement> serverDetails,
        //                                                              string priceListCode)
        //{
        //    PriceModifierInput priceModifierInput = new PriceModifierInput();

        //    bool isRenew = serverDetails != null;

        //    var brandCode = internalOrder.Order.BrandCode.ToUpperInvariant();

        //    readModelInterface.InitializeCatalogData(brandCode, null);

        //    var brandData = readModelInterface.GetBrandDetails(brandCode);
        //    if (brandData == null)
        //        throw new InvalidOperationException("Can't load brand details.");

        //    if (string.IsNullOrEmpty(priceListCode))
        //        priceListCode = brandData.PriceListCode;

        //    var priceList = readModelInterface.GetPriceList(priceListCode, brandCode);
        //    priceModifierInput.PriceList = priceList;            

        //    var priceModifiers = readModelInterface.GetPriceModifierRules(priceListCode, brandCode).PriceModifierRules;

        //    priceModifierInput.ModifierRules.AddRange(priceModifiers.Select(pm => new ReadModel.PriceModifierRule()
        //    {
        //        CustomModifier = pm.CustomModifier,
        //        ProductCode = pm.ProductCode,
        //        CategoryCode = pm.CategoryCode,
        //        ParentProductCode = pm.ParentProductCode,
        //        ParentCategoryCode = pm.ParentCategoryCode,
        //        Price = pm.Price                
        //    }));

        //    var orderProductCodes = internalOrder.Order.OrderElements.Select(element => element.ProductCodeCI).ToList();
        //    var orderProducts = readModelInterface.UserProducts.Values.Where(product => orderProductCodes.Contains(product.ProductCodeCI)).ToDictionary(product => product.ProductCodeCI);
        //    var orderProductIDs = orderProducts.Values.Select(product => product.ProductID).ToList();

        //    var orderProductVariants = COMM_ReadModelInterface.ProductVariantsCache.Values.Where(variant => orderProductIDs.Contains(variant.ProductID))
        //                                                       .ToDictionary(variant => variant.ProductVariantID);
        //    var orderProductFeatures = COMM_ReadModelInterface.ProductFeaturesCache.Values.Where(feature => feature.ProductID.HasValue && orderProductIDs.Contains(feature.ProductID.Value) ||
        //                                                                                         feature.ProductVariantID.HasValue &&
        //                                                                                         orderProductVariants.ContainsKey(feature.ProductVariantID.Value))
        //        .ToLookup(feature => feature.ProductID.HasValue ? feature.ProductID.Value : orderProductVariants[feature.ProductVariantID.Value].ProductID,
        //                                feature => new ReadModel.ProductFeature
        //                                {
        //                                    Name = feature.Name,
        //                                    ProductFeatureCode = feature.ProductFeatureCode,
        //                                    UnitAbbreviation = feature.UnitAbbreviation,
        //                                    UnitName = feature.UnitName,
        //                                    Value = feature.Value
        //                                });

        //    var products = new List<Aruba.Common.Extensions.DTO.Product>();

        //    foreach (var element in internalOrder.Order.OrderElements)
        //    {
        //        ReadModel.ProductInternal product;
        //        if (!orderProducts.TryGetValue(element.ProductCodeCI, out product))
        //        {
        //            throw new InvalidOperationException(String.Format("Invalid ProductCode: {0}.", element.ProductCode));
        //        }

        //        var parentCategoryCodes = new List<string>();
        //        parentCategoryCodes.Add(readModelInterface.UserProductCategories[product.ProductCategoryID].ProductCategoryCode);
        //        var parentCategoryOneLevel = string.Empty;
        //        foreach (var categoryID in readModelInterface.UserSupCategories[product.ProductCategoryID])
        //        {
        //            parentCategoryCodes.Add(readModelInterface.UserProductCategories[categoryID].ProductCategoryCode);
        //            var parentCategoryiId = readModelInterface.UserProductCategories[categoryID].ParentCategoryID;

        //            while (parentCategoryiId.HasValue && parentCategoryiId.Value > 0)
        //            {
        //                parentCategoryCodes.Add(readModelInterface.UserProductCategories[parentCategoryiId.Value].ProductCategoryCode);
        //                parentCategoryiId = readModelInterface.UserProductCategories[parentCategoryiId.Value].ParentCategoryID;
        //            }
        //        }

        //        int? quantity = DedicatedServerHelpers.GetFixedQuantityByProductCode(element.ProductCode);
        //        if (quantity.HasValue)
        //            element.Quantity = quantity.Value;


        //        products.Add(new Aruba.Common.Extensions.DTO.Product
        //        {
        //            Quantity = element.Quantity,
        //            ProductCode = element.ProductCode,
        //            ProductCategoryCode = product.ProductCategory.ProductCategoryCode,
        //            ParentCategoryCode = parentCategoryOneLevel,
        //            ProductFeatures = orderProductFeatures[product.ProductID].ToList(),
        //            ProductParentCategoryCodes = parentCategoryCodes.ToList()
        //        });
        //    }

        //    if (isRenew)
        //    {
        //        foreach (ReadModel.ServerDetailsInfoElement detail in serverDetails)
        //        {
        //            int? quantity = DedicatedServerHelpers.GetFixedQuantityByProductCode(detail.ProductCode);
        //            if (quantity.HasValue)
        //                detail.Quantity = quantity.Value;

        //            if (readModelInterface.UserProductCategories.ContainsKey(detail.ProductCategoryId))
        //            {
        //                var parentCategoryCodes = new List<string>();
        //                parentCategoryCodes.Add(readModelInterface.UserProductCategories[detail.ProductCategoryId].ProductCategoryCode);

        //                foreach (var categoryID in readModelInterface.UserSupCategories[detail.ProductCategoryId])
        //                {
        //                    parentCategoryCodes.Add(readModelInterface.UserProductCategories[categoryID].ProductCategoryCode);
        //                    if (readModelInterface.UserProductCategories[categoryID].ParentCategoryID > 0 && string.IsNullOrEmpty(detail.ParentCategoryCode))
        //                    {
        //                        detail.ParentCategoryCode = readModelInterface.UserProductCategories[categoryID].ProductCategoryCode;
        //                    }
        //                }

        //                detail.ParentCategoryCodes.AddRange(parentCategoryCodes);
        //            }
        //        }
        //    }

        //    foreach (DTO.ProductInfo productInfo in orderMapping.DedicatedServerOrder.ListOfProducts)
        //    {
        //        foreach (var articleInfo in productInfo.Articles.ListOfArticles)
        //        {
        //            var priceElement = new ReadModel.PriceListElement();
        //            if (orderMapping.ArticleIDToProductCodeMappings.ContainsKey(articleInfo.ProductID))
        //            {
        //                priceElement.ProductCode = orderMapping.ArticleIDToProductCodeMappings[articleInfo.ProductID];

        //                foreach (DTO.PriceInfo priceInfo in articleInfo.Prices)
        //                {
        //                    priceElement.ProductPricings.Add(new ReadModel.ProductPricing()
        //                    {
        //                        Price = priceInfo.Value,
        //                        PriceListCode = priceListCode,
        //                        PricingTypeID = priceInfo.Type
        //                    });
        //                }

        //                priceModifierInput.PriceListElements.Add(priceElement);
        //            }
                    
        //        }
        //    }

        //    priceModifierInput.OrderedProducts.AddRange(products);

        //    CustomPriceModifierManager manager = new CustomPriceModifierManager();
        //    var modifierResults = manager.ApplyModifiers(priceModifierInput);

        //    if (isRenew)
        //    {
        //        manager.ApplyServerDetailsModifiers(new ServerDetailsPriceModifierInput()
        //        {
        //            ServerDetails = serverDetails,
        //            ModifierRules = priceModifierInput.ModifierRules
        //        });
        //    }

        //    var serverRenewOrderModifierOutput = ApplyPriceModifications(orderMapping, serverDetails, isRenew,
        //                                                                 modifierResults, priceListCode, priceModifierInput.OrderedProducts);

        //    return serverRenewOrderModifierOutput;
        //}

        //private ServerRenewOrderModifierOutput ApplyPriceModifications(DTO.OrderToDedicatedServerOrderMappingResult orderMapping, List<ReadModel.ServerDetailsInfoElement> serverDetails,
        //                                                               bool isRenew, PriceModifierOutput modifierResults,string priceListCode, List<Product> orderedProducts)
        //{
        //    var listOfNewProduct = new List<int>();

        //    var renewDedicatedServerExpirationDayDelay = Convert.ToInt32(ConfigurationManager.AppSettings["ArubaDedicatedServerExpirationDelay"] ?? "1");

        //    var serverRenewOrderModifierInput = new ServerRenewOrderModifierInput()
        //    {
        //        NumberOfSkipDaysBeforeEndOfMonth = renewDedicatedServerExpirationDayDelay,
        //        OldServerDetail = serverDetails,
        //        OrderedProducts = orderedProducts
        //    };

        //    foreach (DTO.ProductInfo productInfo in orderMapping.DedicatedServerOrder.ListOfProducts)
        //    {
        //        foreach (var articleInfo in productInfo.Articles.ListOfArticles)
        //        {
        //            var priceElement = new ReadModel.PriceListElement();
        //            if (orderMapping.ArticleIDToProductCodeMappings.ContainsKey(articleInfo.ProductID))
        //            {
        //                priceElement.ProductCode = orderMapping.ArticleIDToProductCodeMappings[articleInfo.ProductID];

        //                var productCode = orderMapping.ArticleIDToProductCodeMappings[articleInfo.ProductID];

        //                //check for prices from modifier.
        //                var modifierItem = modifierResults.CustomModifierResults.FirstOrDefault(cmr => cmr.RootProductCode == productCode);
        //                ReadModel.PriceListElement modifierPriceListElement = null;
        //                if (modifierItem != null)
        //                {
        //                    modifierPriceListElement = modifierItem.PriceListElements[productCode];
        //                }

        //                foreach (DTO.PriceInfo priceInfo in articleInfo.Prices)
        //                {
        //                    decimal newPrice = priceInfo.Value;
        //                    if (modifierPriceListElement != null)
        //                    {
        //                        var productPriceAfterModifier = modifierPriceListElement.ProductPricings.FirstOrDefault(pp => pp.PricingTypeID == priceInfo.Type);
        //                        if (productPriceAfterModifier != null)
        //                        {
        //                            newPrice = productPriceAfterModifier.Price;
        //                        }
        //                    }

        //                    priceElement.ProductPricings.Add(new ReadModel.ProductPricing()
        //                    {
        //                        Price = newPrice,
        //                        PriceListCode = priceListCode,
        //                        PricingTypeID = priceInfo.Type
        //                    });

        //                    if (priceInfo.PaymentType == DTO.PaymentTypes.Monthly)
        //                        serverRenewOrderModifierInput.PriceListElements.Add(priceElement);

        //                    priceInfo.Value = newPrice;
        //                }
        //            }
                    
        //        }
        //    }

        //    if (isRenew)
        //    {
        //        var manager = new DedicatedServerRenewOrderModifier();
        //        return manager.ApplyModifier(serverRenewOrderModifierInput);
        //    }
        //    else
        //        return null;
        //}

        private ApiResponse<bool> ValidateOrderCode(string orderCode, TECHNO_SERV_ReadModelInterface readInterf)
        {
            int orderId = 0;
            var parseResult = int.TryParse(orderCode.Trim(), out orderId);
            if (!parseResult)
                return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_WRONG_PARAM_FORMAT);

            var orderInfo = readInterf.GetOrderDetailsForCancellation(orderId);
            if (orderInfo == null)
                return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_FAILED);

            if (!UserContext.IDAnagraficaTechnorail.HasValue || orderInfo.RegisterId != UserContext.IDAnagraficaTechnorail.Value)
                return new ApiResponse<bool>(MessageCodesOrder.VLD_ORDER_CANCEL_NOT_BELONGS_TO_CUSTOMER);

            if (orderInfo.PaymentId.HasValue)
                return new ApiResponse<bool>(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PAID);

            if (orderInfo.ActivationDate.HasValue)
                return new ApiResponse<bool>(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PROCESSED);

            if (orderInfo.Cancelled)
                return new ApiResponse<bool>(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_ALREDY_CANCELLED);

            return null;
        }

        private void ValidateOrderTotalPrice(DTO.OrderToDedicatedServerOrderMappingResult orderMapping)
        {
            int duration = orderMapping.DedicatedServerOrder.Duration;
            decimal totalOrderAmount = decimal.Zero;

            foreach (DTO.ProductInfo productInfo in orderMapping.DedicatedServerOrder.ListOfProducts)
            {
                foreach (var article in productInfo.Articles.ListOfArticles)
                {
                    decimal totalArticleCost = decimal.Zero;
                    var totalArticleActivationCost = decimal.Zero;

                    bool isActivationCost = false;
                    bool isSpecificActivationCost = false;

                    var articlePrice = article.PricesByTypeSingleQuantity(DTO.PaymentTypes.Monthly);
                    if (article.FuturePrice.HasValue)
                    {
                        articlePrice = article.FuturePrice.Value;
                    }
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

        private string GetOfferTypeProdDesc(COMM_ReadModelInterface readModelInterface, string productCode, string rootServerCategory, out int qnty)
        {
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
    }
}