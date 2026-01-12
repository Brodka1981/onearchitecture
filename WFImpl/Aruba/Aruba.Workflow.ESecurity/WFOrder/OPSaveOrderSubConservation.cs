using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Linq;
using System.Collections.Generic;
using Aruba.Workflow;
using System.Transactions;
using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.ESecurity.Helpers;

namespace Aruba.Workflow.ESecurity
{
    public class OPSaveOrderSubConservation : OperationBase<DTO.ESecurityOrder, DTO.ESecuritySubConservationOrderInternalResult, NullWorkflowOperationValidator<DTO.ESecurityOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        DELIVERY_ModelInterface _deliveryModelInterface;
        TECHNO_COMM_ModelInterface _technoCommModelInterface;

        public OPSaveOrderSubConservation(DTO.ESecurityOrder parameter, DELIVERY_ModelInterface deliveryModelInterface, TECHNO_COMM_ModelInterface technoCommModelInterface) : base(parameter)
        {
            _deliveryModelInterface = deliveryModelInterface;
            _technoCommModelInterface = technoCommModelInterface;
        }

        public override void Run()
        {

            if (Parameter.SubConservationOrder == null || Parameter.SubConservationOrder.PricingType.HasValue)
            {
                return;
            }

            var order = Parameter.SubConservationOrder;
            var anagraphicData = Parameter.AnagraphicData;

            var salesAreaName = ConfigurationManager.AppSettings["SubConservation.SaleAreaName"];
            var rootCategoryCode = ConfigurationManager.AppSettings["SubConservation.CategoryCode"];
            var tableNameLink = ConfigurationManager.AppSettings["SubConservation.TableNameLink"];
            var articlesInDeliveryGBStorageQuantity = ConfigurationManager.AppSettings["SubConservation.ArticlesInDeliveryGBStorageQuantity"].ToListString(',');
            var articlesInDeliveryClassesQuantity = ConfigurationManager.AppSettings["SubConservation.ArticlesInDeliveryClassesQuantity"].ToListString(',');
            var productCodesInDeliveryNUserQuantity = ConfigurationManager.AppSettings["SubConservation.ArticleCodesInDeliveryNUserQuantity"].ToListString(',');
            var productCodesInDeliveryNArchiveQuantity = ConfigurationManager.AppSettings["SubConservation.ArticleCodesInDeliveryNArchiveQuantity"].ToListString(',');
            var productFamilyCode = ConfigurationManager.AppSettings["SubConservation.ProductFamilyCode"];

            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            var technorailServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var custReadModelInterface = new CUST_ReadModelInterface(UserContext);

            var catalog = commReadModelInterface.GetCatalog(null, "Aruba", rootCategoryCode, false, null, SubConservation.ServiceHelper.SubConservationDefaultPriceListCode);
            var orderHelper = new CatalogOrderHelper(catalog);

            DTO.Voucher.VoucherDiscountUsed VoucherUsed = null;
            var orderDate = DateTime.Now;
            int defaultPaymentType = (int)ArubaPaymentTypes.CartaDiCredito;
            int orderInsertedId = -1;
            int serviceLinkId = 0;
            int mounthDuration = order.Duration * 12;
            int yearDuration = order.Duration;
            decimal totalOrder = 0;
            decimal totalDiscountOrder = 0;
            int nTotGBStorage = 0;
            int nTotClasses = 0;
            int nTotUsers = 0;
            int nTotArchives = 0;
            int mainOrderId = 0;
            int mainServiceId = 0;

            //Sale Area Id
            int salesAreaId = technoCommReadModelInterface.GetSalesAreaIdByName(salesAreaName);

            //Take principal article
            var articleSubConservationId = commReadModelInterface.GetTechnorailPrincipalArticleIdByProductCategory(rootCategoryCode);
            if (!articleSubConservationId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_PRINCIPALARTICLEID_MAPPING_NOT_FOUND.AddPar(rootCategoryCode));
            }

            //Get bundleId
            var articleBundleId = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(order.RootProductCode);
            if (!articleBundleId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND.AddPar(order.RootProductCode));
            }

            int? bundleId = technorailServReadModelInterface.GetBundleIdOfOfArticle(articleBundleId.Value);
            if (!bundleId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_BUNDLE_NOT_FOUND.AddPar(articleBundleId));
            }

            //Find total price of package
            decimal bundlePackagePrice = 0;
            var baseConfiguration = catalog.BaseConfigurations.FirstOrDefault();
            foreach (var baseProduct in baseConfiguration.Products)
            {
                var productPrice = orderHelper.GetProductPrice(baseProduct.ProductCode, PricingType.FirstPurchase);
                bundlePackagePrice += (productPrice ?? 0) * yearDuration * baseProduct.Quantity;
            }

            //Prepare order
            var orderToInsert = new DTO.ArubaOrder()
            {
                ArticleID = articleSubConservationId.Value,
                CustomerID = UserContext.IDAnagraficaTechnorail.Value,
                IpAddress = ClientIP,
                RivAna = 230,
                OrderDate = orderDate,
                PaymentType = defaultPaymentType.ToString()
            };

            decimal docFlyYearlyTotal = 0;
            decimal docFlyUnaTantumTotal = 0;

            //Prepare Items
            //Insert configuration Base 

            var itemsBaseToInsert = new List<DTO.ArubaOrderItem>();
            foreach (var baseConfigurationProduct in baseConfiguration.Products)
            {
                //Articles NUser and NArchive not insert in Items but take quantity for provisioning
                if (productCodesInDeliveryNUserQuantity.Contains(baseConfigurationProduct.ProductCode))
                {
                    nTotUsers += baseConfigurationProduct.Quantity;
                }
                else if (productCodesInDeliveryNArchiveQuantity.Contains(baseConfigurationProduct.ProductCode))
                {
                    nTotArchives += baseConfigurationProduct.Quantity;
                }
                else
                {
                    //Get ArticleId
                    var productMapping = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(baseConfigurationProduct.ProductCode);
                    if (!productMapping.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND.AddPar(baseConfigurationProduct.ProductCode));
                    }

                    //Get Price
                    decimal priceOfItem = 0;
                    var productPriceActivation = orderHelper.GetProductPrice(baseConfigurationProduct.ProductCode, PricingType.Activation);
                    var productPriceFirstPurchase = orderHelper.GetProductPrice(baseConfigurationProduct.ProductCode, PricingType.FirstPurchase);

                    //Insert Item
                    if (productPriceActivation.HasValue)
                    {
                        decimal price = productPriceActivation.Value * baseConfigurationProduct.Quantity;
                        docFlyUnaTantumTotal += price;

                        itemsBaseToInsert.Add(new DTO.ArubaOrderItem()
                        {
                            AnagFatID = UserContext.IDAnagraficaTechnorail.Value,
                            ArticleID = productMapping.Value,
                            Price = price,
                            Duration = 0,
                            FuturePrice = null,
                            LinkID = serviceLinkId,
                            SaleAreaID = salesAreaId,
                            TableNameLink = tableNameLink,
                            AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
                            Quantity = baseConfigurationProduct.Quantity,
                            DismissFlag = false,
                            EvadedFlag = false,
                            Renew = 0,
                            InvoiceClosedFlag = false,
                            ModifyType = 0,
                            SaleTypeID = (int)SaleTypes.FirstOrder, //AttivazioneServizioAcquistato
                            LooseCreditFlag = false,
                            PaymentTypeId = defaultPaymentType,
                        });
                        priceOfItem += price;
                    }

                    if (productPriceFirstPurchase.HasValue)
                    {
                        decimal price = productPriceFirstPurchase.Value * baseConfigurationProduct.Quantity * yearDuration;
                        docFlyYearlyTotal += productPriceFirstPurchase.Value * baseConfigurationProduct.Quantity;

                        itemsBaseToInsert.Add(new DTO.ArubaOrderItem()
                        {
                            AnagFatID = UserContext.IDAnagraficaTechnorail.Value,
                            ArticleID = productMapping.Value,
                            Price = price,
                            Duration = mounthDuration,
                            FuturePrice = null,
                            LinkID = serviceLinkId,
                            SaleAreaID = salesAreaId,
                            TableNameLink = tableNameLink,
                            AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
                            Quantity = baseConfigurationProduct.Quantity,
                            DismissFlag = false,
                            EvadedFlag = false,
                            Renew = 0,
                            InvoiceClosedFlag = false,
                            ModifyType = 0,
                            SaleTypeID = (int)SaleTypes.FirstOrder, //AttivazioneServizioAcquistato
                            LooseCreditFlag = false,
                            PaymentTypeId = defaultPaymentType,
                        });
                        priceOfItem += price;
                    }
                }

            }

            //Insert extra articles
            var itemsExtraToInsert = new List<DTO.ArubaOrderItem>();
            if (order.OrderItems != null && order.OrderItems.Any())
            {
                foreach (var extraProduct in order.OrderItems)
                {
                    //Get ArticleId
                    var productMapping = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(extraProduct.ProductCode);
                    if (!productMapping.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND.AddPar(extraProduct.ProductCode));
                    }

                    //Get Price
                    decimal priceOfItem = 0;
                    var productPriceActivation = orderHelper.GetProductPrice(extraProduct.ProductCode, PricingType.Activation);
                    var productPriceFirstPurchase = orderHelper.GetProductPrice(extraProduct.ProductCode, PricingType.FirstPurchase);

                    //Add Item
                    if (productPriceActivation.HasValue)
                    {
                        decimal price = productPriceActivation.Value * extraProduct.Quantity;
                        docFlyUnaTantumTotal += price;

                        itemsExtraToInsert.Add(new DTO.ArubaOrderItem()
                        {
                            AnagFatID = UserContext.IDAnagraficaTechnorail.Value,
                            ArticleID = productMapping.Value,
                            Price = price,
                            Duration = 0,
                            FuturePrice = null,
                            LinkID = serviceLinkId,
                            SaleAreaID = salesAreaId,
                            TableNameLink = tableNameLink,
                            AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
                            Quantity = extraProduct.Quantity,
                            DismissFlag = false,
                            EvadedFlag = false,
                            Renew = 0,
                            InvoiceClosedFlag = false,
                            ModifyType = 0,
                            SaleTypeID = (int)SaleTypes.FirstOrder, //AttivazioneServizioAcquistato
                            LooseCreditFlag = false,
                            PaymentTypeId = defaultPaymentType
                        });
                        priceOfItem += price;
                    }

                    if (productPriceFirstPurchase.HasValue)
                    {
                        decimal price = productPriceFirstPurchase.Value * extraProduct.Quantity * yearDuration;
                        docFlyYearlyTotal += productPriceFirstPurchase.Value * extraProduct.Quantity;

                        itemsExtraToInsert.Add(new DTO.ArubaOrderItem()
                        {
                            AnagFatID = UserContext.IDAnagraficaTechnorail.Value,
                            ArticleID = productMapping.Value,
                            Price = price,
                            Duration = mounthDuration,
                            FuturePrice = null,
                            LinkID = serviceLinkId,
                            SaleAreaID = salesAreaId,
                            TableNameLink = tableNameLink,
                            AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
                            Quantity = extraProduct.Quantity,
                            DismissFlag = false,
                            EvadedFlag = false,
                            Renew = 0,
                            InvoiceClosedFlag = false,
                            ModifyType = 0,
                            SaleTypeID = (int)SaleTypes.FirstOrder, //AttivazioneServizioAcquistato
                            LooseCreditFlag = false,
                            PaymentTypeId = defaultPaymentType
                        });
                        priceOfItem += price;
                    }

                }
            }

            totalOrder += itemsBaseToInsert.Sum(i => i.Price.Value);
            totalOrder += itemsExtraToInsert.Sum(i => i.Price.Value);

            //Insert order       
            var orderInsertedResult = _technoCommModelInterface.InsertOrder(orderToInsert);
            if (orderInsertedResult.ReturnValue > 0)
            {
                orderInsertedId = orderInsertedResult.ReturnValue;
                mainOrderId = orderInsertedId;

                //Insert delivery service

                serviceLinkId = _deliveryModelInterface.CreateNewDeliveryService(new DTO.DeliveryService()
                {
                    ClassOfService = ClassOfService.SubConservation,
                    CompanyID = UserContext.CompanyID,
                    CustomerID = UserContext.IDAnagraficaTechnorail.Value,
                    OrderID = orderInsertedId,
                    LoginID = UserContext.IDLoginTechnorail.Value,
                    Login = UserContext.UserName,
                    ParentServiceID = null,
                    ProvisioningType = ProvisioningType.SubConservation,
                    Quantity = 1
                });

                mainServiceId = serviceLinkId;

                //Insert ordered package
                var insertedOrderedPackagesRes = _technoCommModelInterface.InsertOrderedPackages(bundleId, bundlePackagePrice);
                if (insertedOrderedPackagesRes.ReturnValue <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ORDERED_PACKAGE.AddPar(insertedOrderedPackagesRes.DescErrore));
                }

                //Insert Items base configuration
                foreach (var itemToInsert in itemsBaseToInsert)
                {
                    itemToInsert.OrderedPackageID = insertedOrderedPackagesRes.ReturnValue;
                    itemToInsert.OrderID = orderInsertedId;
                    itemToInsert.LinkID = serviceLinkId;

                    var itemInsertedId = 0;
                    var itemInserted = _technoCommModelInterface.InsertItem(itemToInsert);
                    itemToInsert.ItemsID = itemInserted.ReturnValue;

                    if (itemInserted.ReturnValue > 0)
                    {
                        itemInsertedId = itemInserted.ReturnValue;
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ITEM.AddPar(itemInserted.DescErrore));
                    }

                    //Increment count
                    if (articlesInDeliveryGBStorageQuantity != null && articlesInDeliveryGBStorageQuantity.Contains(itemToInsert.ArticleID.ToString()))
                    {
                        nTotGBStorage += itemToInsert.Quantity.Value;
                    }
                    else if (articlesInDeliveryClassesQuantity != null && articlesInDeliveryClassesQuantity.Contains(itemToInsert.ArticleID.ToString()))
                    {
                        nTotClasses += itemToInsert.Quantity.Value;
                    }

                }

                //Insert Items extra
                foreach (var itemToInsert in itemsExtraToInsert)
                {
                    itemToInsert.OrderedPackageID = null;
                    itemToInsert.OrderID = orderInsertedId;
                    itemToInsert.LinkID = serviceLinkId;

                    var itemInsertedId = 0;
                    var itemInserted = _technoCommModelInterface.InsertItem(itemToInsert);
                    itemToInsert.ItemsID = itemInserted.ReturnValue;

                    if (itemInserted.ReturnValue > 0)
                    {
                        itemInsertedId = itemInserted.ReturnValue;
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ITEM.AddPar(itemInserted.DescErrore));
                    }

                    //Increment count
                    if (articlesInDeliveryGBStorageQuantity != null && articlesInDeliveryGBStorageQuantity.Contains(itemToInsert.ArticleID.ToString()))
                    {
                        nTotGBStorage += itemToInsert.Quantity.Value;
                    }
                    else if (articlesInDeliveryClassesQuantity != null && articlesInDeliveryClassesQuantity.Contains(itemToInsert.ArticleID.ToString()))
                    {
                        nTotClasses += itemToInsert.Quantity.Value;
                    }
                }

                //Insert delivery service detail
                _deliveryModelInterface.CreateSubConservationService(new DTO.SubConservationService()
                {
                    Duration = order.Duration,
                    NArchives = nTotArchives, //Default
                    NClasses = nTotClasses,
                    NGBStorage = nTotGBStorage,
                    NUsers = nTotUsers,
                    ServiceId = serviceLinkId
                });

            }
            else
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ORDER.AddPar(orderInsertedResult.DescErrore));
            }

            //Voucher
            if (!string.IsNullOrWhiteSpace(Parameter.VoucherCode))
            {
                var voucherUtilities = new VoucherUtilities(UserContext);
                var purchaseTypeCode = "2"; // First purchase
                var orderItems = new List<Business.DTO.ArubaOrderItem>();
                orderItems.AddRange(itemsBaseToInsert);
                orderItems.AddRange(itemsExtraToInsert);
                var discountItemResponse = voucherUtilities.GetVoucherDiscountItem(Parameter.VoucherCode, productFamilyCode, purchaseTypeCode, orderItems, mainOrderId);
                if (discountItemResponse != null && discountItemResponse.OrderItem != null)
                {
                    _technoCommModelInterface.InsertItem(discountItemResponse.OrderItem);
                    totalDiscountOrder = -(discountItemResponse.OrderItem.Price ?? 0);
                    VoucherUsed = discountItemResponse.VoucherUsed;
                }
            }

            Result = new Business.DTO.ESecuritySubConservationOrderInternalResult()
            {
                IsFirstOrder = true,
                OrderDate = orderDate,
                ServiceOrdersToProcess = new List<DTO.ServiceOrderToProcess>() {
                    new DTO.ServiceOrderToProcess()
                    {
                        OrderId = orderInsertedId,
                        ServiceId = serviceLinkId
                    }
                },
                OrdersInserted = new List<int>(){
                    orderInsertedId
                },
                SendMail = true,
                Total = totalOrder - totalDiscountOrder,
                TotalDiscount = totalDiscountOrder,
                NumberOfGB = nTotGBStorage,
                NumberOfClass = nTotClasses,
                NumberOfArchives = 1,
                MainOrderId = mainOrderId,
                MainServiceId = mainServiceId,
                DocFlyYearlyTotal = docFlyYearlyTotal,
                DocFlyUnaTantumTotal = docFlyUnaTantumTotal,
                VoucherUsed = VoucherUsed,
                Login = UserContext.UserName
            };

        }

        public override void Reverse()
        {
            _technoCommModelInterface.RollbackTransaction();
            _deliveryModelInterface.RollbackTransaction();
        }

    }
}
