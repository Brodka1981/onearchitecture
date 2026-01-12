using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity
{
    public class CatalogOrderHelper
    {
        private Catalog _catalog { get; set; }
        public CatalogOrderHelper(Catalog catalog)
        {
            _catalog = catalog;
        }
        public decimal? GetProductPrice(string productCode, PricingType pricingType)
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

        public List<Discount> GetActiveDiscounts(string productCode, PricingType pricingType)
        {
            return _catalog.ActiveDiscounts.Where(p => p.ProductCode == productCode && p.PricingTypeID == (int)pricingType).ToList();
        }

        public string GetCategoryCodeOfProduct(string productCode)
        {
            var prod = _catalog.Products.FirstOrDefault(p => p.ProductCode == productCode);
            if (prod != null)
            {
                return prod.CategoryCode;

            }
            return null;
        }

        public string GetProductName(string productCode)
        {
            var prod = _catalog.Products.FirstOrDefault(p => p.ProductCode == productCode);
            if (prod != null)
            {
                return prod.ProductName;

            }
            return null;
        }

        public IEnumerable<Business.ReadModel.PriceModifierRule> GetPriceModifiers(string productCode, PricingType pricingType)
        {
            return _catalog.PriceModifierRules.Where(p => p.ProductCode == productCode).Where(p => p.PricingTypeID == (int)pricingType).ToList();
        }
        
        public IEnumerable<Business.ReadModel.PriceModifierRule> GetCustomPriceModifiers(string productCode)
        {
            var tempResult = _catalog.PriceModifierRules
                .Where(x => !string.IsNullOrWhiteSpace(x.CustomModifier));

            if (!string.IsNullOrWhiteSpace(productCode))
            {
                tempResult = tempResult.Where(m => m.ProductCode == productCode);
            }
            return tempResult.ToList();
        }
    }
}
