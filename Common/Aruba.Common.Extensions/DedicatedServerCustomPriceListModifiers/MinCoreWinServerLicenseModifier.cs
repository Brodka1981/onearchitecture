using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    public class MinCoreWinServerLicenseModifier : BaseLicenseModifier
    {
        private const string MIN_NUM_CORE_WIN2016_CODE = "MIN_NUM_CORE_WIN2016";
        private const string NUM_CORE_CODE = "NUM_CORE";
        private const string NUM_CPU_CODE = "NUM_CPU";

        protected override string GetProductFeatureCode()
        {
            return MIN_NUM_CORE_WIN2016_CODE;
        }

        protected override void ApplyInternal(DTO.PriceModifierInput input, DTO.PriceModifierOutput output, Dictionary<string, List<DTO.Product>> flattenProductList)
        {
            var fullRuleName = GetType().FullName.ToUpperInvariant();
            var productsToApplyModifier = flattenProductList.Where(flattenProduct =>
                input.ModifierRules.Any(
                    rule => !string.IsNullOrEmpty(rule.CustomModifier) &&
                        rule.CustomModifier.ToUpperInvariantSmart() == fullRuleName &&
                        ((flattenProduct.Key.ToUpperInvariantSmart() == rule.ProductCode.ToUpperInvariantSmart()) ||
                         (flattenProduct.Value.Any(flatt => flatt.ProductCodeCI == rule.ProductCode.ToUpperInvariantSmart()))))).ToDictionary(x => x.Key, y => y.Value);

            foreach (var rootProduct in flattenProductList)
            {
                var product = input.OrderedProducts.FirstOrDefault(op => op.ProductCodeCI == rootProduct.Key.ToUpperInvariantSmart());

                ReadModel.CustomModifierResult loopResult = new ReadModel.CustomModifierResult()
                {
                    RootProductCode = rootProduct.Key.ToUpperInvariantSmart(),
                    Quantity = product.Quantity
                };

                var multiplier = 1;
                if (productsToApplyModifier.Any() && flattenProductList.Values.Any(
                    pr => pr.Any(prod => prod.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == NUM_CORE_CODE) &&
                                         prod.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == NUM_CPU_CODE))
                ))
                {
                    var anyFeatures = flattenProductList.Values
                        .Where(pr => pr.Any(prod => prod.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == NUM_CORE_CODE) &&
                                                    prod.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == NUM_CPU_CODE)))
                        .SelectMany(pr => pr.SelectMany(p => p.ProductFeatures));

                    var coreQty = anyFeatures.Where(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == NUM_CORE_CODE).Max(x => Convert.ToInt32(x.Value));
                    var cpuQty = anyFeatures.Where(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == NUM_CPU_CODE).Max(x => Convert.ToInt32(x.Value));

                    int minPerCpuCoreFeature = 8;
                    var minPerCpuCoreFeatureObj = anyFeatures.Where(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == MIN_NUM_CORE_WIN2016_CODE);
                    if (minPerCpuCoreFeatureObj != null && minPerCpuCoreFeatureObj.Any())
                    {
                        minPerCpuCoreFeature = minPerCpuCoreFeatureObj.Max(x => Convert.ToInt32(x.Value));
                    }
                    
                    multiplier = Math.Max((coreQty), (minPerCpuCoreFeature * cpuQty));
                }

                foreach (DTO.Product childProducts in rootProduct.Value)
                {
                    var productPrice = input.PriceListElements.Where(price => string.Equals(price.ProductCode.ToUpperInvariantSmart(), childProducts.ProductCode.ToUpperInvariantSmart())).ToList();
                    foreach (ReadModel.PriceListElement priceListElement in productPrice)
                    {
                        if (productsToApplyModifier.ContainsKey(childProducts.ProductCodeCI))
                        { 
                            foreach (var price in priceListElement.ProductPricings.Where(element => string.Equals(element.PriceListCode.ToUpperInvariantSmart(), input.PriceList.PriceListCode.ToUpperInvariantSmart())))
                            {
                                price.Price = price.Price * multiplier;
                            }
                        }

                        loopResult.PriceListElements.Add(childProducts.ProductCodeCI, priceListElement);
                    }
                }

                output.CustomModifierResults.Add(loopResult);

            }
        }
    }
}
