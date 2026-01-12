using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    public class ManagedServerFirewallModifier : CustomPriceModifierBase
    {
        private readonly string _firewallPriceSetting = System.Configuration.ConfigurationManager.AppSettings["ManagedServerFirewallModifierPrice"] ?? "50";

        protected override string GetProductFeatureCode()
        {
            return "TS2";
        }

        protected override void ApplyInternal(PriceModifierInput input, PriceModifierOutput output, Dictionary<string, List<Product>> flattenProductList)
        {
            var firewallPrice = Convert.ToDecimal(_firewallPriceSetting);

            var fullRuleName = GetType().FullName.ToUpperInvariant();
            var productsToApplyModifier = flattenProductList.Where(flattenProduct =>
                input.ModifierRules.Any(
                    rule => !string.IsNullOrEmpty(rule.CustomModifier) &&
                        rule.CustomModifier.ToUpperInvariantSmart() == fullRuleName &&
                        ((flattenProduct.Key.ToUpperInvariantSmart() == rule.ProductCode.ToUpperInvariantSmart()) ||
                         (flattenProduct.Value.Any(flatt => flatt.ProductCodeCI == rule.ProductCode.ToUpperInvariantSmart()))))).ToDictionary(x => x.Key, y => y.Value);

            bool shouldApplyRule = flattenProductList.Values.Any(prod => prod.Any(pr => string.Equals(pr.ProductCodeCI, GetProductFeatureCode())));

            foreach (var rootProduct in flattenProductList)
            {
                var product = input.OrderedProducts.FirstOrDefault(op => op.ProductCodeCI == rootProduct.Key.ToUpperInvariantSmart());

                var loopResult = new Business.ReadModel.CustomModifierResult()
                {
                    RootProductCode = rootProduct.Key.ToUpperInvariantSmart(),
                    Quantity = product.Quantity
                };


                foreach (DTO.Product childProducts in rootProduct.Value)
                {
                    var productPrice = input.PriceListElements.Where(price => price.ProductCode.ToUpperInvariantSmart() == childProducts.ProductCodeCI).ToList();

                    foreach (Business.ReadModel.PriceListElement priceListElement in productPrice)
                    {
                        if (productsToApplyModifier.ContainsKey(childProducts.ProductCodeCI))
                            foreach (var price in priceListElement.ProductPricings.Where(element => string.Equals(element.PriceListCode.ToUpperInvariantSmart(), input.PriceList.PriceListCode.ToUpperInvariantSmart())))
                            {
                                price.Price = (shouldApplyRule) ? price.Price + firewallPrice : price.Price;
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

            bool shouldApplyRule = input.ServerDetails.Any(prod => string.Equals(prod.ProductCode, GetProductFeatureCode(), StringComparison.InvariantCultureIgnoreCase));

            if (!shouldApplyRule || !productsToApplyModifier.Any())
                return;

            var firewallPrice = Convert.ToDecimal(_firewallPriceSetting);


            foreach (var rootProduct in productsToApplyModifier)
            {
                var productPrice = rootProduct.UnitPrice;

                productPrice = productPrice + firewallPrice;

                rootProduct.UnitPrice = productPrice;
            }
        }
    }
}
