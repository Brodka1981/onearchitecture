using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Office365.Order
{
    public class OrderHelpers
    {
        private readonly string _office365CategoryCode;
        private readonly int? _office365PrincipalArticleId;
        private readonly COMM_ReadModelInterface _readModelInterface;
        private readonly Catalog _catalog;
        private readonly UserContext _userContext;

        public OrderHelpers(UserContext userContext)
        {
            _readModelInterface = new COMM_ReadModelInterface(userContext);

            _office365CategoryCode = ConfigurationManager.AppSettings.Get("Office365CategoryCode");
            _office365PrincipalArticleId = _readModelInterface.GetTechnorailPrincipalArticleIdByProductCategory(_office365CategoryCode);
            if (!_office365PrincipalArticleId.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_PRINCIPAL_ARTICLEID_NOT_FOUND.AddPar(_office365CategoryCode));
            }

            _catalog = _readModelInterface.GetCatalog(null, "Aruba", _office365CategoryCode, false);
            _userContext = userContext;
        }

        public DTO.Office365Order GetOffice365Mapping(DTO.Office365OrderInternal internalOrder, bool isRenew)
        {            
            var office365Order = new DTO.Office365Order();
            office365Order.CustomerId = internalOrder.Order.CustomerCode.ToIntNull();
            office365Order.VoucherCode = internalOrder.VoucherCode;
            office365Order.OrderVatRate = Convert.ToInt16(ConfigurationManager.AppSettings["order.vatrate"]);

            //Set the principal ArticleId
            office365Order.OrderProductID = _office365PrincipalArticleId.Value;

            foreach (var element in internalOrder.Order.OrderElements)
            {
                var article = new DTO.ArticleInfo();

                //Take Mapping of ProductCode
                var technorailArticleId = _readModelInterface.GetTechnorailArticleIdByCommSysProductCode(element.ProductCode);
                if (!technorailArticleId.HasValue)
                {
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_PRODUCT_NOT_MAPPED.AddPar(element.ProductCode));
                }
                else
                {
                    article.ProductID = technorailArticleId.Value;
                    article.ProductCode = element.ProductCode;
                    var parentProduct = internalOrder.Order.OrderElements.FirstOrDefault(oe => oe.ElementNumber == element.ParentElementNumber);
                    article.ParentProductCode = parentProduct!=null ? parentProduct.ProductCode : null;
                }

                //Take CatalogInfo
                var catalogCatalogInfo = _catalog.Products.FirstOrDefault(p => p.ProductCode == element.ProductCode);
                if (catalogCatalogInfo == null)
                {
                    throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_PRODUCT_NOT_IN_CATEGORY.AddPar(element.ProductCode));
                }

                //Set base data
                article.Description = catalogCatalogInfo.ProductName;
                article.Duration = element.Periods;
                article.IsRenew = false;
                article.Quantity = element.Quantity;               

                //Set provisioning parameters
                var provisioningParameters = new List<DTO.AttributeInfo>();

                if (element.ProvisioningParameters != null)
                {
                    foreach (var provPar in element.ProvisioningParameters)
                    {
                        provisioningParameters.Add(new DTO.AttributeInfo()
                        {
                            Key = provPar.ParameterName,
                            Value = provPar.ParameterValue
                        });
                    }
                }
                article.Attributes = provisioningParameters;

                //Add new article
                office365Order.Articles.Add(article);
            }

            return office365Order;
        }


        public DTO.Office365Order AddAdjustmentRenewOrder(int idOffice365, DTO.Office365Order office365NewOrder)
        {
            var renewOrderAdditional = new List<DTO.ArticleInfo>();
            var readModel = new DELIVERY_ReadModelInterface(_userContext);
            var oldService = readModel.GetOffice365ServiceByServiceID(idOffice365);

            if (oldService.ServiceStatusID == (int)Business.ReadModel.Enums.ServiceStatuses.Created)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_SERVICE_NOT_ACTIVE.AddPar(idOffice365));
            }
            else if (oldService.ServiceStatusID == (int)Business.ReadModel.Enums.ServiceStatuses.Deactivated)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365ORDER_SERVICE_DEACTIVATED.AddPar(idOffice365));
            }
    
            int expirationDaysDelay = Convert.ToInt32(ConfigurationManager.AppSettings.Get("Office365ExpirationDaysDelay") ?? "15");
            var missingMonths = GetMissingMonthsToExpirationDate(oldService.ExpiresOnUtc.Value, DateTime.UtcNow, expirationDaysDelay);

            foreach (var article in office365NewOrder.Articles)
            {
                //If there's a difference of quantity and of missing Mounth
                //add the adjustment 
                var differenceQuantity = article.Quantity - oldService.NumberOfSeats;
                if (missingMonths >= 0 && differenceQuantity > 0)
                {
                    article.IsRenew = true;
                    //Add new article
                    var newArticle = (DTO.ArticleInfo)article.Clone();
                    newArticle.Duration = missingMonths == 0 ? 1 : missingMonths;
                    newArticle.IsRenew = false;
                    newArticle.Quantity = differenceQuantity;
                    newArticle.IsFree = missingMonths == 0;
                    renewOrderAdditional.Add(newArticle);
                }
                else
                {
                    article.IsRenew = true;
                }
            }

            //Remove the renew articles that have 0 duration
            office365NewOrder.Articles.RemoveAll(a => a.Duration == 0 && a.IsRenew);

            if (renewOrderAdditional.Any())
            {
                office365NewOrder.Articles.AddRange(renewOrderAdditional);
            }

            return office365NewOrder;
        }

        public void SetPricesOrder(DTO.Office365Order office365Order)
        {
            int alreadyPresentQuantity = 0;

            if (office365Order.Office365Id.HasValue)
            {
                var readModel = new DELIVERY_ReadModelInterface(_userContext);
                var oldService = readModel.GetOffice365ServiceByServiceID(office365Order.Office365Id.Value);
                alreadyPresentQuantity = oldService.NumberOfSeats;
            }
            
            foreach (var article in office365Order.Articles)
            {
                var catalogCatalogInfo = _catalog.Products.FirstOrDefault(p => p.ProductCode == article.ProductCode);
                var pricingType = article.IsRenew ? 3 : 2;
                var price = catalogCatalogInfo.ProductPricings
                            .Where(p => p.PricingTypeID == pricingType)
                            .Sum(p => p.Price);

                int quantity = 0;
                if (article.IsRenew)
                {
                    quantity = article.Quantity;
                }
                else
                {
                    quantity = alreadyPresentQuantity + article.Quantity;
                }
                
                var modifiedPrice = _readModelInterface.GetProductPriceModified(_catalog, article.ProductCode, article.ParentProductCode, pricingType, quantity, price);
                
                //Get discount
                var provParameters = article.Attributes.ToDictionary(a=>a.Key,a=>a.Value);
                var discountContext = !office365Order.Office365Id.HasValue && !provParameters.ContainsKey("ServiceID") ? "FIRSTMONTH_DISC" : null;                
                var discountItems = _readModelInterface.GetItemsDiscount(_catalog.PriceList.BrandCode, _catalog.PriceList.PriceListCode, article.ProductCode, catalogCatalogInfo.CategoryCode, article.Duration, article.Quantity, modifiedPrice, provParameters, pricingType, discountContext);                
                var discountedDuration = discountItems.Sum(di=>di.AppliedOnDuration);
                var discountedQuantity = discountItems.Sum(di=>di.AppliedOnQuantity);

                //Set Prices
                article.Prices = new List<DTO.PriceInfo>()
                {
                    new DTO.PriceInfo()
                    {                        
                        Type = pricingType,
                        Value = article.IsFree ? 0 : modifiedPrice,
                        PriceForDuration = article.Duration - (discountedDuration ?? 0),
                        PriceForQuantity = article.Quantity - (discountedQuantity ?? 0)
                    }
                };

                foreach (var discountItem in discountItems)
                {
                    article.Prices.Add(                    
                        new DTO.PriceInfo()
                        {                        
                            Type = pricingType,
                            Value = discountItem.DiscountedPrice,
                            PriceForDuration = discountItem.AppliedOnDuration ?? article.Duration,
                            PriceForQuantity = discountItem.AppliedOnQuantity ?? article.Quantity,
                        }
                    );
                }

            }
        }

        public int GetMissingMonthsToExpirationDate(DateTime expiresOnUtc, DateTime orderDate,int expirationDaysDelay)
        {                                
            var referDate = orderDate.Date;
            expiresOnUtc = expiresOnUtc.Date;
            int duration = 0;
            while(referDate < expiresOnUtc)
            {
                duration++;
                if(referDate.AddMonths(1)>expiresOnUtc)
                {
                    if ((expiresOnUtc - referDate).Days <= expirationDaysDelay)
                    {
                        duration--;
                    }
                    break;
                }
                referDate = referDate.AddMonths(1);
            }

            return duration;
        }

        public static decimal GetItemPrice(ArticleInfo article)
        {
            var quantity = (article.Quantity > 0) ? article.Quantity : 0;
            var duration = (article.Duration > 0) ? article.Duration : 0;
            var price = article.Prices.Sum(p =>
                p.Value *
                (p.PriceForDuration ?? duration) *
                (p.PriceForQuantity ?? quantity));
            return price;
        }
    }
}
