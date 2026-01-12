using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity.Common
{
    public class CatalogOrderHelper
    {
        private readonly Catalog _catalog;

        public CatalogOrderHelper(Catalog catalog)
        {
            _catalog = catalog;
        }

        public decimal? TryGetProductPrice(string productCode, List<string> relatedProductCodes, PricingType pricingType)
        {
            decimal? price = GetProductBasePrice(productCode, pricingType);

            if (price.HasValue)
            {
                PriceModifierRule priceModifier = GetPriceModifierToApply(productCode, relatedProductCodes, pricingType);
                if (priceModifier != null)
                {
                    if (priceModifier.DiscountRate.HasValue)
                    {
                        price = price - (price * priceModifier.DiscountRate.Value);
                    }
                    else if (priceModifier.Price.HasValue)
                    {
                        price = priceModifier.Price.Value;
                    }
                }
            }

            return price;
        }

        public decimal GetProductPrice(string productCode, List<string> relatedProductCodes, PricingType pricingType)
        {
            decimal? price = TryGetProductPrice(productCode, relatedProductCodes, pricingType);
            if (!price.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_PRICENOTFOUND.AddPar(pricingType, productCode));
            }

            return price.Value;
        }

        public decimal GetProductPrice(string productCode, string parentProductCode, PricingType pricingType) => GetProductPrice(productCode, new List<string> { parentProductCode }, pricingType);

        public PriceModifierRule GetPriceModifierToApply(string productCode, List<string> parentProductCodes, PricingType pricingType)
        {
            if (_catalog.PriceModifierRules == null) return null;

            PriceModifierRule ruleToApply = null;

            List<PriceModifierRule> productRules = _catalog.PriceModifierRules
                .Where(rule => rule.PriceListCode == _catalog.PriceList.PriceListCode && rule.ProductCode == productCode && string.IsNullOrWhiteSpace(rule.CustomModifier))
                .ToList();

            // below ordering rules are 1:1 with cart
            productRules = productRules
                .OrderByDescending(rule => rule.CustomerCode)
                .ThenByDescending(rule => rule.ProductCode)
                .ThenByDescending(rule => rule.CategoryCode)
                .ThenByDescending(rule => rule.ParentProductCode)
                .ThenByDescending(rule => rule.ParentCategoryCode)
                .ThenByDescending(rule => rule.PriceListCode)
                .ThenByDescending(rule => rule.PricingTypeID)
                .ThenByDescending(rule => rule.ProvisioningParameterName)
                .ThenByDescending(rule => rule.ProvisioningParameterValueExpression)
                .ThenByDescending(rule => rule.FromQuantity)
                .ToList();

            // below ordering rules are 1:1 with cart
            productRules = productRules
                .OrderByDescending(rule => rule.ProductCode != null)
                .ThenByDescending(rule => rule.CategoryCode != null)
                .ThenByDescending(rule => rule.FromQuantity.HasValue)
                .ToList();

            foreach (PriceModifierRule rule in productRules)
            {
                bool isMatched = (!rule.PricingTypeID.HasValue || rule.PricingTypeID == (int)pricingType)
                    && (rule.ParentProductCode == null || parentProductCodes != null && parentProductCodes.Contains(rule.ParentProductCode));

                if (isMatched)
                {
                    ruleToApply = rule;
                    break;
                }
            }

            return ruleToApply;
        }

        public decimal? GetProductBasePrice(string productCode, PricingType pricingType)
        {
            var prod = _catalog.Products.FirstOrDefault(p => p.ProductCode == productCode);
            if (prod != null)
            {
                var productPricing = prod.ProductPricings.FirstOrDefault(pp => pp.PricingTypeID == (int)pricingType);
                if (productPricing != null)
                {
                    return productPricing.Price;
                }
            }
            return null;
        }

        public int GetPaymentID(string PaymentCode)
        {
            int paymentID = 0;

            switch (PaymentCode)
            {
                case "CCONT": //PrecompiledPaymentSlip
                    paymentID = (int)ArubaPaymentTypes.BollettinoPostale;
                    break;
                case "CCRED": //CreditCard
                    paymentID = (int)ArubaPaymentTypes.CartaDiCredito;
                    break;
                case "PAYP": //PayPal
                    paymentID = (int)ArubaPaymentTypes.PayPal;
                    break;
                case "CCRBCC": //WireTransfer
                    paymentID = (int)ArubaPaymentTypes.BonificoBancario;
                    break;
                default:
                    break;
            }

            return paymentID;
        }
    }
}
