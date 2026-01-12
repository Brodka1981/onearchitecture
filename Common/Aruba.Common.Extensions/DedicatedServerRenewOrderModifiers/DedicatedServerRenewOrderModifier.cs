using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using Aruba.Common.Extensions.DTO;
using Aruba.Common.Extensions.Helpers;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DedicatedServerRenewOrderModifiers
{
    public class DedicatedServerRenewOrderModifier : IDedicatedServerRenewOrderModifier
    {
        private readonly Dictionary<string, string[]> NotDowngradableRootCategories = new Dictionary<string, string[]>()
        {
            {"PSKW",  new string[]{"PSKMW", "PSKMWWP", "PSKLPW", "PSKW"}},
            {"PSKL",  new string[]{"PSKML", "PSKMLWP", "PSKLPL", "PSKL"}}
        };

        private void Validate(ServerRenewOrderModifierInput input)
        {
            if (input == null)
                throw new ArgumentException("Null input object");

            if (input.OldServerDetail == null || !input.OldServerDetail.Any())
                throw new ArgumentException("Null OldServerDetail object");

            if (input.OldServerDetail.Any(osd => !osd.UnitPrice.HasValue))
                throw new ArgumentException("Invalid UnitPrice in OldServerDetails");
        }

        public int GetMissingMonthsToExpirationDate(DateTime expirationDate, DateTime upgradeDate, int renewalTheresold = 1)
        {
            int missingMonths = 0;            

            var dayToExpiring = (double)expirationDate.Subtract(DateTime.UtcNow.Date).TotalDays;
            if (dayToExpiring > 0)
            {
                if (dayToExpiring > renewalTheresold)
                {
                    double missingMonthDbl = dayToExpiring / 30;
                    if (missingMonthDbl - ((int)missingMonthDbl) <= 0.5)
                    {
                        missingMonths = (int)missingMonthDbl;
                    }
                    else
                    {
                        missingMonths = (int)missingMonthDbl + 1;
                    }                    
                }
            }

            return missingMonths;
        }

        public ServerRenewOrderModifierOutput ApplyModifier(ServerRenewOrderModifierInput input)
        {
            Validate(input);

            var result = new ServerRenewOrderModifierOutput();

            int renewPriceRecalculationMothsCount = 0;
            var currentDate = DateTime.UtcNow;
            var expirationDate = input.OldServerDetail.Max(x => x.ServerExpiration);
            if (expirationDate.HasValue)
            {
                renewPriceRecalculationMothsCount = GetMissingMonthsToExpirationDate(expirationDate.Value, DateTime.UtcNow, input.NumberOfSkipDaysBeforeEndOfMonth);
            }

            if (renewPriceRecalculationMothsCount <= 0)
            {
                result.AdditionalCostDuration = 0;

                result.AdditionalCosts = new Dictionary<string, AdditionalCostInfo>(0);
                return result;
            }

            var dependencyItems = new List<DedicatetServerOrderRenewDependencyItem>();

            var oldServerProductsQty = input.OldServerDetail.GroupBy(sdri => sdri.ProductCode.ToUpperInvariant()).ToDictionary(sdi => sdi.Key, sdi => sdi.Sum(item => item.Quantity));

            var newServerProductsQty = input.OrderedProducts.GroupBy(sdri => sdri.ProductCode.ToUpperInvariant()).ToDictionary(sdi => sdi.Key, sdi => sdi.Sum(item => item.Quantity));

            foreach (string newProductCode in newServerProductsQty.Keys.ToList())
            {
                var newProduct = input.OrderedProducts.First(sdi => sdi.ProductCode.ToUpperInvariant() == newProductCode.ToUpperInvariant());
                var productCategoryCode = newProduct.ProductCategoryCode.ToUpperInvariant();
                var productParentCategoryCodes = newProduct.ProductParentCategoryCodes;


                while (newServerProductsQty[newProductCode] > 0 && oldServerProductsQty.ContainsKey(newProductCode) && oldServerProductsQty[newProductCode] > 0)
                {//when is the same product
                    var qty = 1;
                    if (newServerProductsQty[newProductCode] >= oldServerProductsQty[newProductCode])
                        qty = oldServerProductsQty[newProductCode];

                    dependencyItems.Add(new DedicatetServerOrderRenewDependencyItem(new DependedServerDetailItem(newProductCode, qty, newProduct.ProductParentCategoryCodes))
                    {
                        Qty = qty,
                        IsNewProduct = false,
                        ProductCode = newProductCode,
                        ParentCategories = newProduct.ProductParentCategoryCodes,
                        IsSameProduct = true
                    });

                    newServerProductsQty[newProductCode] -= qty;
                    oldServerProductsQty[newProductCode] -= qty;
                }

                if (newServerProductsQty[newProductCode] == 0)
                    continue;

                var oldServerCategoryProducts = input.OldServerDetail.Where(sdi => (sdi.ProductCategoryCode.ToUpperInvariant() == productCategoryCode
                                                || (sdi.ParentCategoryCodes.Any(x => productParentCategoryCodes.Contains(x.ToUpperInvariant()) && x == "BANDE")))
                                                && (sdi.ProductCategoryCode.ToUpperInvariant() != "PSKLPW" && sdi.ProductCategoryCode.ToUpperInvariant() != "PSKLPL")
                                                ).ToList();

                if (oldServerCategoryProducts.Any())
                {//when one product changes to another
                    var productFromSameCategoryNotInNewOrder = oldServerCategoryProducts.Where(old =>
                                                               newServerProductsQty.Where(npq => npq.Value > 0).All(npq => npq.Key != old.ProductCode.ToUpperInvariant())).ToList();

                    var productCodeFromTheSameCategory = oldServerProductsQty.FirstOrDefault(opq => productFromSameCategoryNotInNewOrder.Any(pc =>
                                                         opq.Key.ToUpperInvariant() == pc.ProductCode.ToUpperInvariant() && opq.Value > 0)).Key;
                    if (productFromSameCategoryNotInNewOrder.Any() && productCodeFromTheSameCategory != null)
                    {
                        var oldProduct = input.OldServerDetail.First(x => x.ProductCode.ToUpperInvariant() ==
                                                                    productCodeFromTheSameCategory.ToUpperInvariant());

                        var qty = 1;
                        if (newServerProductsQty[newProductCode] >= oldServerProductsQty[productCodeFromTheSameCategory.ToUpperInvariant()])
                            qty = oldServerProductsQty[productCodeFromTheSameCategory.ToUpperInvariant()];

                        dependencyItems.Add(new DedicatetServerOrderRenewDependencyItem(new DependedServerDetailItem(productCodeFromTheSameCategory, qty, oldProduct.ParentCategoryCodes))
                        {
                            Qty = qty,
                            IsNewProduct = false,
                            ProductCode = newProductCode,
                            IsSameProduct = false,
                            ParentCategories = newProduct.ProductParentCategoryCodes
                        });

                        newServerProductsQty[newProductCode] -= qty;
                        oldServerProductsQty[productCodeFromTheSameCategory.ToUpperInvariant()] -= qty;
                    }
                }

                if (newServerProductsQty[newProductCode] == 0)
                    continue;

                dependencyItems.Add(new DedicatetServerOrderRenewDependencyItem()
                {
                    Qty = newServerProductsQty[newProductCode],
                    IsNewProduct = true,
                    ProductCode = newProductCode,
                    IsSameProduct = false,
                    ParentCategories = newProduct.ProductParentCategoryCodes
                });

                newServerProductsQty[newProductCode] = 0;
            }

            result = CalculateAdditionalCosts(input.OrderedProducts.Select(op => op.ProductCode).Distinct().ToList(), dependencyItems, input);
            result.AdditionalCostDuration = renewPriceRecalculationMothsCount;

            return result;
        }


        private void ChectForDowngrades(List<DedicatetServerOrderRenewDependencyItem> dependedItems)
        {
            foreach (var rootCategory in NotDowngradableRootCategories.Keys)
            {
                foreach (var dependedItem in dependedItems.Where(di => !di.IsSameProduct && !di.IsNewProduct && di.ParentCategories.Any(pc => NotDowngradableRootCategories[rootCategory].Contains(pc))))
                {
                    dependedItem.IsNewProduct = true;
                    dependedItem.IsSameProduct = false;

                    foreach (var relatedDependedItem in dependedItems.Where(di => di.DependedServerItems.Any(dsi => dsi.ParentCategories.Any(pc => NotDowngradableRootCategories[rootCategory].Contains(pc) || rootCategory == pc))))
                    {
                        relatedDependedItem.IsNewProduct = true;
                        relatedDependedItem.IsSameProduct = false;

                        if (dependedItems.Count(x => x.ProductCode == relatedDependedItem.ProductCode && !x.IsDeleted) > 1)
                        {
                            foreach (var source in dependedItems.Where(x => x.ProductCode == relatedDependedItem.ProductCode && !x.IsDeleted && !x.DependedServerItems.Any()))
                            {
                                source.IsDeleted = true;
                            }

                            relatedDependedItem.Qty = dependedItems.Where(x => x.ProductCode == relatedDependedItem.ProductCode).Sum(x => x.Qty);
                        }
                    }
                }
            }
        }

        private ServerRenewOrderModifierOutput CalculateAdditionalCosts(List<string> distinctProductCodeList, List<DedicatetServerOrderRenewDependencyItem> dependedItems, ServerRenewOrderModifierInput input)
        {
            //Get if there's some products in order that will be repay all
            var oldProducts = input.OldServerDetail.Select(o => new ProductInfo() { ProductCode = o.ProductCode, ProductCategoryCode = o.ProductCategoryCode }).ToList();
            var newProducts = input.OrderedProducts.Select(o => new ProductInfo() { ProductCode = o.ProductCode, ProductCategoryCode = o.ProductCategoryCode }).ToList();
            var productToRepay = DedicatedServerHelpers.GetProductsToRepay(newProducts, oldProducts);
            int lastOrderDuration = input.OldServerDetail.Min(o => o.Duration);

            ChectForDowngrades(dependedItems);

            var result = new ServerRenewOrderModifierOutput();

            foreach (var productCode in distinctProductCodeList)
            {
                var currentUnitCost = decimal.Zero;
                var currentCostQuantity = 0;
                var newOrderProductPriceElement = input.PriceListElements.FirstOrDefault(ple => ple.ProductCode.ToUpperInvariant() == productCode.ToUpperInvariant());
                var isProductToRepay = false;
                var isProductDowgraded = false;

                if (newOrderProductPriceElement == null)
                    continue;

                var newOrderPriceItem = newOrderProductPriceElement.ProductPricings.FirstOrDefault();
                var newOrderPrice = newOrderPriceItem != null ? newOrderPriceItem.Price : decimal.Zero;

                bool skipActivationPrice = true;
                //bool isRenew = true;

                foreach (var productDependedItem in dependedItems.Where(dp => dp.ProductCode.ToUpperInvariant() == productCode.ToUpperInvariant() && !dp.IsDeleted))
                {
                    skipActivationPrice = true;
                    var productCategoryCode = input.OrderedProducts.First(x => x.ProductCode.ToUpperInvariant() == productDependedItem.ProductCode.ToUpperInvariant()).ProductCategoryCode;

                    if (productToRepay.Contains(productDependedItem.ProductCode))
                    {
                        currentUnitCost += newOrderPrice;
                        skipActivationPrice = input.OldServerDetail.Any(osd => osd.ProductCode.ToUpperInvariant() == productDependedItem.ProductCode.ToUpperInvariant());
                        //isRenew = false;
                        isProductToRepay = true;
                    }
                    else if (productDependedItem.IsSameProduct)
                    {
                        continue;
                        
                        /*
                        var oldOrderProduct = input.OldServerDetail.First(osd => osd.ProductCode.ToUpperInvariant() == productDependedItem.ProductCode.ToUpperInvariant());
                        bool isAlreadyAdjusted = (oldOrderProduct.Duration > lastOrderDuration);

                        bool haveFuturePrice = oldOrderProduct.FuturePrice.HasValue && oldOrderProduct.FuturePrice.Value > decimal.Zero;

                        //FuturePrice Repricing
                        if (haveFuturePrice && oldOrderProduct.Duration>0 && oldOrderProduct.Quantity > 0)
                        {
                            newOrderPrice = oldOrderProduct.FuturePrice.Value / oldOrderProduct.Duration / oldOrderProduct.Quantity;
                        }

                        //Commented for FuturePrice Repricing
                        //if (haveFuturePrice || isAlreadyAdjusted) 

                        if (isAlreadyAdjusted)
                            continue;

                        var oldUnitCost = oldOrderProduct.Price / oldOrderProduct.Duration / oldOrderProduct.Quantity;
                        currentUnitCost += (newOrderPrice - oldUnitCost.Value);
                        */
                    }
                    else if (productDependedItem.IsNewProduct)
                    {
                        currentUnitCost += newOrderPrice;
                        skipActivationPrice = input.OldServerDetail.Any(osd => osd.ProductCode.ToUpperInvariant() == productDependedItem.ProductCode.ToUpperInvariant());
                        //isRenew = false;
                    }
                    else//one product changed to the another
                    {
                        decimal oldPrice = decimal.Zero;
                        int oldQty = 0;

                        if (productDependedItem.DependedServerItems.Any())
                        {
                            var totalOldAmount = decimal.Zero;
                            foreach (var oldProductDependedItem in productDependedItem.DependedServerItems)
                            {
                                oldQty = oldProductDependedItem.DependedQty;

                                //Old version
                                //oldPrice = input.OldServerDetail.First(osd => osd.ProductCode.ToUpperInvariant() == oldProductDependedItem.ProductCode.ToUpperInvariant())
                                //                .UnitPrice ?? decimal.Zero;
                                //End Old version

                                //NewVersion
                                var oldProd = input.OldServerDetail.First(osd => osd.ProductCode.ToUpperInvariant() == oldProductDependedItem.ProductCode.ToUpperInvariant());
                                oldPrice = (oldProd.Price ?? 0) > 0 ? oldProd.Price.Value / oldProd.Duration / oldProd.Quantity : decimal.Zero;
                                //End NewVersion                                                
                                    
                                /*
                                var multiProdQty = DedicatedServerHelpers.GetFixedQuantityByProductCode(oldProductDependedItem.ProductCode.ToUpperInvariant());
                                if (multiProdQty.HasValue)
                                {
                                    oldPrice /= multiProdQty.Value;
                                    oldQty = multiProdQty.Value;
                                }
                                */

                                totalOldAmount += (oldQty * oldPrice);
                            }
                                

                            var totalNewAmount = (newOrderPrice * productDependedItem.Qty);

                            currentUnitCost += (totalNewAmount - totalOldAmount) / productDependedItem.Qty;

                            if (currentUnitCost < 0 && productDependedItem.ParentCategories.Contains("BANDE"))
                            {
                                currentUnitCost = 0;
                            }

                            if(totalNewAmount <= totalOldAmount && productDependedItem.ParentCategories.Contains("BANDE"))
                            {
                                isProductDowgraded = true;
                            }

                            //isRenew = false;
                        }

                    }

                    if (currentUnitCost != 0 || isProductToRepay || isProductDowgraded)
                    {
                        currentCostQuantity += productDependedItem.Qty;
                    }
                        
                }

                if (currentUnitCost > 0 || isProductToRepay || isProductDowgraded)
                {
                    result.AdditionalCosts.Add(productCode.ToUpperInvariant(), new AdditionalCostInfo()
                    {
                        AdditionalUnitCost = currentUnitCost,
                        NumberofUnits = currentCostQuantity,
                        SkipActivationPrice = skipActivationPrice,
                        IsRenew = false //isRenew,
                    });
                }
                    
            }

            return result;
        }





    }
}