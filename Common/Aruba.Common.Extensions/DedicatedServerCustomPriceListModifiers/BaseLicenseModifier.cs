using System;
using System.Linq;
using System.Collections.Generic;
using DTO = Aruba.Common.Extensions.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    public abstract class BaseLicenseModifier : CustomPriceModifierBase
    {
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
                if (flattenProductList.Values.Any(pr => pr.Any(prod => prod.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == GetProductFeatureCode()))))
                {
                    var anyFeatures = flattenProductList.Values.Where(pr => pr.Any(prod => prod.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == GetProductFeatureCode())))
                                                        .SelectMany(pr => pr.SelectMany(p => p.ProductFeatures));
                    var maxCpuQty = anyFeatures.Where(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == GetProductFeatureCode()).Max(x => Convert.ToInt32(x.Value));
                    multiplier = maxCpuQty;
                }

                foreach (DTO.Product childProducts in rootProduct.Value)
                {
                    var productPrice = input.PriceListElements.Where(price => string.Equals(price.ProductCode.ToUpperInvariantSmart(), childProducts.ProductCode.ToUpperInvariantSmart())).ToList();
                    foreach (ReadModel.PriceListElement priceListElement in productPrice)
                    {
                        if (productsToApplyModifier.ContainsKey(childProducts.ProductCodeCI))
                            foreach (var price in priceListElement.ProductPricings.Where(element => string.Equals(element.PriceListCode.ToUpperInvariantSmart(), input.PriceList.PriceListCode.ToUpperInvariantSmart())))
                            {
                                price.Price = price.Price * multiplier;
                            }

                        loopResult.PriceListElements.Add(childProducts.ProductCodeCI, priceListElement);
                    }
                }

                output.CustomModifierResults.Add(loopResult);

            }
        }

        public override void ApplyOnServerDetails(DTO.ServerDetailsPriceModifierInput input)
        {
            var fullRuleName = GetType().FullName.ToUpperInvariant();
            var productsToApplyModifier = input.ServerDetails.Where(flattenProduct => flattenProduct.IsUpgrade && input.ModifierRules.Any(
                rule => !string.IsNullOrEmpty(rule.CustomModifier) &&
                        rule.CustomModifier.ToUpperInvariantSmart() == fullRuleName &&
                        ((flattenProduct.ProductCode.ToUpperInvariantSmart() == rule.ProductCode.ToUpperInvariantSmart())))).ToList();

            if (!productsToApplyModifier.Any())
                return;

            var multiplier = 1;
            if (input.ServerDetails.Any(pr => pr.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == GetProductFeatureCode())))
            {
                var anyFeatures = input.ServerDetails.Where(pr => pr.ProductFeatures.Any(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == GetProductFeatureCode()))
                                                     .SelectMany(p=>p.ProductFeatures);
                var maxCpuQty = anyFeatures.Where(feat => feat.ProductFeatureCode.ToUpperInvariantSmart() == GetProductFeatureCode()).Max(x => Convert.ToInt32(x.Value));
                multiplier = maxCpuQty;
            }

            foreach (var rootProduct in productsToApplyModifier)
            {
                var productPrice = rootProduct.UnitPrice;

                productPrice = productPrice * multiplier;

                rootProduct.UnitPrice = productPrice;
            }
        }
    }
}