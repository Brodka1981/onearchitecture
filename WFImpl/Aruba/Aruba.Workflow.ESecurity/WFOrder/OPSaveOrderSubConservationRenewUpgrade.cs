using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.ESecurity.Helpers;

namespace Aruba.Workflow.ESecurity
{
    public class OPSaveOrderSubConservationRenewUpgrade : OperationBase<DTO.ESecurityOrder, DTO.ESecuritySubConservationOrderInternalResult, NullWorkflowOperationValidator<DTO.ESecurityOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        readonly DELIVERY_ModelInterface _deliveryModelInterface;
        readonly TECHNO_COMM_ModelInterface _technoCommModelInterface;

        public OPSaveOrderSubConservationRenewUpgrade(DTO.ESecurityOrder parameter, DELIVERY_ModelInterface deliveryModelInterface, TECHNO_COMM_ModelInterface technoCommModelInterface) : base(parameter)
        {
            _deliveryModelInterface = deliveryModelInterface;
            _technoCommModelInterface = technoCommModelInterface;
        }

        public override void Run()
        {
            if (Parameter.SubConservationOrder == null || !Parameter.SubConservationOrder.PricingType.HasValue || (!Parameter.SubConservationOrder.PricingType.Value.Equals(PricingType.Upgrade) && !Parameter.SubConservationOrder.PricingType.Value.Equals(PricingType.Renew)))
            {
                return;
            }

            var order = Parameter.SubConservationOrder;
            var anagraphicData = Parameter.AnagraphicData;

            var salesAreaName = ConfigurationManager.AppSettings["SubConservation.SaleAreaName"];
            var rootCategoryCode = ConfigurationManager.AppSettings["SubConservation.CategoryCode"];
            var tableNameLink = ConfigurationManager.AppSettings["SubConservation.TableNameLink"];
            var productCodesInDeliveryNUserQuantity = ConfigurationManager.AppSettings["SubConservation.ArticleCodesInDeliveryNUserQuantity"].ToListString(',');
            var productCodesInDeliveryNArchiveQuantity = ConfigurationManager.AppSettings["SubConservation.ArticleCodesInDeliveryNArchiveQuantity"].ToListString(',');
            var productFamilyCode = ConfigurationManager.AppSettings["SubConservation.ProductFamilyCode"];

            var commReadModelInterface = new COMM_ReadModelInterface(UserContext);
            var technorailServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            var catalog = commReadModelInterface.GetCatalog(null, "Aruba", rootCategoryCode, false, null, SubConservation.ServiceHelper.SubConservationDefaultPriceListCode);
            var orderHelper = new CatalogOrderHelper(catalog);

            var orderDate = DateTime.Now;
            int defaultPaymentType = (int)ArubaPaymentTypes.CartaDiCredito;
            int orderInsertedId = -1;
            decimal totalOrder = 0;
            decimal totalDiscountOrder = 0;

            //Sale Area Id
            int salesAreaId = technoCommReadModelInterface.GetSalesAreaIdByName(salesAreaName);

            //Take principal article
            var articleSubConservationId = commReadModelInterface.GetTechnorailPrincipalArticleIdByProductCategory(rootCategoryCode);
            if (!articleSubConservationId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_PRINCIPALARTICLEID_MAPPING_NOT_FOUND.AddPar(rootCategoryCode));
            }

            //Prepare order
            var orderToInsert = new DTO.ArubaOrder()
            {
                ArticleID = articleSubConservationId.Value,
                CustomerID = anagraphicData.Anagrafica.IDAnagrafica,
                IpAddress = ClientIP,
                RivAna = 230,
                OrderDate = orderDate,
                PaymentType = defaultPaymentType.ToString()
            };

            int? bundleId = null;
            decimal bundlePackagePrice = 0;

            //Prepare Items
            //Insert configuration Base for Renew
            var itemsBaseToInsert = new List<DTO.ArubaOrderItem>();
            if (order.RootProductCode != null)
            {
                //Get bundleId
                var articleBundleId = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(order.RootProductCode);
                if (!articleBundleId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND.AddPar(order.RootProductCode));
                }

                bundleId = technorailServReadModelInterface.GetBundleIdOfOfArticle(articleBundleId.Value);
                if (!bundleId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_BUNDLE_NOT_FOUND.AddPar(articleBundleId));
                }

                //Find total price of package
                bundlePackagePrice = 0;
                var baseConfiguration = catalog.BaseConfigurations.FirstOrDefault();

                var baseConfigurationRenewProducts = baseConfiguration.Products.Where(p => orderHelper.GetProductPrice(p.ProductCode, PricingType.Renew) != null && !productCodesInDeliveryNUserQuantity.Contains(p.ProductCode) && !productCodesInDeliveryNArchiveQuantity.Contains(p.ProductCode)).ToList();
                foreach (var baseProduct in baseConfigurationRenewProducts)
                {
                    var productPrice = orderHelper.GetProductPrice(baseProduct.ProductCode, PricingType.Renew);
                    bundlePackagePrice += (productPrice ?? 0) * order.Duration * baseProduct.Quantity;
                }

                foreach (var baseConfigurationProduct in baseConfigurationRenewProducts)
                {
                    //Get ArticleId
                    var productMapping = commReadModelInterface.GetTechnorailArticleIdByCommSysProductCode(baseConfigurationProduct.ProductCode);
                    if (!productMapping.HasValue)
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_ARTICLEID_MAPPING_NOT_FOUND.AddPar(baseConfigurationProduct.ProductCode));
                    }

                    //Get Price
                    var productPriceRenew = orderHelper.GetProductPrice(baseConfigurationProduct.ProductCode, order.PricingType.Value);

                    //Insert Item
                    if (productPriceRenew.HasValue)
                    {
                        decimal price = productPriceRenew.Value * baseConfigurationProduct.Quantity * order.Duration;
                        itemsBaseToInsert.Add(new DTO.ArubaOrderItem()
                        {
                            AnagFatID = anagraphicData.Anagrafica.IDAnagrafica,
                            ArticleID = productMapping.Value,
                            Price = price,
                            Duration = order.Duration * 12,
                            FuturePrice = null,
                            LinkID = order.ServiceId,
                            SaleAreaID = salesAreaId,
                            TableNameLink = tableNameLink,
                            AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
                            Quantity = baseConfigurationProduct.Quantity,
                            DismissFlag = false,
                            EvadedFlag = false,
                            Renew = 1,
                            InvoiceClosedFlag = false,
                            ModifyType = 0,
                            SaleTypeID = (int)SaleTypes.Renew,
                            LooseCreditFlag = false,
                            PaymentTypeId = defaultPaymentType,
                        });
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
                    var productPrice = orderHelper.GetProductPrice(extraProduct.ProductCode, extraProduct.PricingType.Value);

                    //Add Item
                    if (productPrice.HasValue)
                    {
                        int salesTypeId = extraProduct.PricingType.Equals(PricingType.Renew) ? (int)SaleTypes.Renew : (int)SaleTypes.UpgradeDowngrade;
                        int renew = extraProduct.PricingType.Equals(PricingType.Renew) ? 1 : 0;

                        decimal price = productPrice.Value * extraProduct.Quantity * extraProduct.Duration;

                        itemsExtraToInsert.Add(new DTO.ArubaOrderItem()
                        {
                            AnagFatID = anagraphicData.Anagrafica.IDAnagrafica,
                            ArticleID = productMapping.Value,
                            Price = price,
                            Duration = extraProduct.Duration * 12,
                            FuturePrice = null,
                            LinkID = order.ServiceId,
                            SaleAreaID = salesAreaId,
                            TableNameLink = tableNameLink,
                            AnagraphicCode = Convert.ToInt16(anagraphicData.Anagrafica.CodiceAnagrafico),
                            Quantity = extraProduct.Quantity,
                            DismissFlag = false,
                            EvadedFlag = false,
                            Renew = renew,
                            InvoiceClosedFlag = false,
                            ModifyType = 0,
                            SaleTypeID = salesTypeId,
                            LooseCreditFlag = false,
                            PaymentTypeId = defaultPaymentType
                        });
                    }
                }
            }

            totalOrder += itemsBaseToInsert.Sum(i => i.Price.Value);
            totalOrder += itemsExtraToInsert.Sum(i => i.Price.Value);

            List<DTO.ESecurityOrderItemInternal> listItemInternals = new List<DTO.ESecurityOrderItemInternal>();

            listItemInternals.AddRange(itemsBaseToInsert.Select(i => new DTO.ESecurityOrderItemInternal()
            {
                Duration = i.Duration,
                Price = i.Price,
                Renew = i.Renew,
                SaleTypeID = i.SaleTypeID
            }));

            listItemInternals.AddRange(itemsExtraToInsert.Select(i => new DTO.ESecurityOrderItemInternal()
            {
                Duration = i.Duration,
                Price = i.Price,
                Renew = i.Renew,
                SaleTypeID = i.SaleTypeID
            }));

            //Insert order       
            var orderInsertedResult = _technoCommModelInterface.InsertOrder(orderToInsert);
            if (orderInsertedResult.ReturnValue > 0)
            {
                orderInsertedId = orderInsertedResult.ReturnValue;

                //Insert Items base configuration
                if (order.RootProductCode != null)
                {
                    //Insert ordered package
                    var insertedOrderedPackagesRes = _technoCommModelInterface.InsertOrderedPackages(bundleId, bundlePackagePrice);
                    if (insertedOrderedPackagesRes.ReturnValue <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ORDERED_PACKAGE.AddPar(insertedOrderedPackagesRes.DescErrore));
                    }

                    foreach (var itemToInsert in itemsBaseToInsert)
                    {
                        itemToInsert.OrderedPackageID = insertedOrderedPackagesRes.ReturnValue;
                        itemToInsert.OrderID = orderInsertedId;

                        var itemInserted = _technoCommModelInterface.InsertItem(itemToInsert);
                        if (itemInserted.ReturnValue <= 0)
                        {
                            throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ITEM.AddPar(itemInserted.DescErrore));
                        }
                    }
                }

                //Insert Items extra
                foreach (var itemToInsert in itemsExtraToInsert)
                {
                    itemToInsert.OrderedPackageID = null;
                    itemToInsert.OrderID = orderInsertedId;

                    var itemInserted = _technoCommModelInterface.InsertItem(itemToInsert);
                    if (itemInserted.ReturnValue <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ITEM.AddPar(itemInserted.DescErrore));
                    }
                }
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesESecurity.ERR_SUBCONS_INSERT_ORDER.AddPar(orderInsertedResult.DescErrore));
            }

            var subConservationService = deliveryReadModelInterface.GetSubConservationServicesForCustomer(anagraphicData.Anagrafica.IDAnagrafica).OrderByDescending(s => s.ServiceID).FirstOrDefault();

            Result = new DTO.ESecuritySubConservationOrderInternalResult()
            {
                IsFirstOrder = false,
                OrderDate = orderDate,
                ServiceOrdersToProcess = new List<DTO.ServiceOrderToProcess>() {
                    new DTO.ServiceOrderToProcess()
                    {
                        OrderId = orderInsertedId,
                        ServiceId = order.ServiceId.Value
                    }
                },
                OrdersInserted = new List<int>(){
                    orderInsertedId
                },
                SendMail = true,
                Total = totalOrder,
                MainOrderId = orderInsertedId,
                MainServiceId = order.ServiceId.Value,
                OrderItems = listItemInternals,
                Login = subConservationService.Login
            };

            //Voucher
            //if (!string.IsNullOrWhiteSpace(Parameter.VoucherCode))
            //{
            //    var voucherUtilities = new VoucherUtilities(UserContext);
            //    var purchaseTypeCode = "2"; // First purchase
            //    var orderItems = new List<Business.DTO.ArubaOrderItem>();
            //    orderItems.AddRange(itemsBaseToInsert);
            //    orderItems.AddRange(itemsExtraToInsert);
            //    var discountItems = voucherUtilities.GetVoucherDiscountItems(Parameter.VoucherCode, productFamilyCode, purchaseTypeCode, orderItems);

            //    foreach (var discountItem in discountItems)
            //    {
            //        _technoCommModelInterface.InsertItem(discountItem);
            //    }

            //    totalDiscountOrder = discountItems.Sum(i => i.Price).Value;
            //}
        }

        public override void Reverse()
        {
            _technoCommModelInterface.RollbackTransaction();
            _deliveryModelInterface.RollbackTransaction();
        }
    }
}