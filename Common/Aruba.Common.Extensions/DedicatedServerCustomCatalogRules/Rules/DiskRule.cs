using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules
{
    public class DiskRule : CustomCatalogRuleBase
    {
        const string FEATURE_MIN_DISK = "MIN_DISK";
        const string CATEGORY_CODE_HDD = "HDD";
        const string ERROR_CODE_HDD = "MIN_2_IDENTICAL_DISKS_REQUIRED";

        protected override void Apply(CatalogRuleInput input, CatalogRuleOutput result, List<Product> products)
        {
            var fullRuleName = typeof(DiskRule).FullName.ToUpperInvariantSmart();
            var filteredProducts = products.Where(product => input.Rules.Any(rule => !String.IsNullOrWhiteSpace(rule.ApplicabilityVerifier) && rule.ApplicabilityVerifier.ToUpperInvariantSmart() == fullRuleName
                && (!String.IsNullOrWhiteSpace(rule.ProductACode) && rule.ProductACode.ToUpperInvariantSmart() == product.ProductCodeCI
                    || !String.IsNullOrWhiteSpace(rule.CategoryACode) && (product.ProductCategoryCodeCI == rule.CategoryACode.ToUpperInvariantSmart()
                        || product.ProductParentCategoryCodes != null && product.ProductParentCategoryCodes.Contains(rule.CategoryACode.ToUpperInvariantSmart())))));

            if (filteredProducts.Any())
            {
                int minDiskNumber;
                var minDiskNumberSatisfied = filteredProducts.Any(product => product.ProductFeatures != null && product.ProductFeatures.Any(feature => 
                    feature.ProductFeatureCode.ToUpperInvariantSmart() == FEATURE_MIN_DISK && Int32.TryParse(feature.Value, out minDiskNumber) && minDiskNumber > 1));

                result.Success = !minDiskNumberSatisfied;
                if (minDiskNumberSatisfied)
                {
                    var hardDisks = products.Where(product => product.ProductCategoryCodeCI == CATEGORY_CODE_HDD);
                    result.Success = hardDisks.Any(hdd => hdd.Quantity > 1) || hardDisks.GroupBy(hdd => hdd.ProductCode).Any(group => group.Count() > 1);
                    if (!result.Success)
                    {
                        result.ErrorMessage = ERROR_CODE_HDD;
                    }
                }
            }
        }
    }
}