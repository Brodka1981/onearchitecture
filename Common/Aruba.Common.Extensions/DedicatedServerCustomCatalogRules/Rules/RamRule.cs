using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions.DedicatedServerCustomCatalogRules.Rules
{
    public class RamRule : CustomCatalogRuleBase
    {
        const string FEATURE_MIN_CPU = "MIN_CPU";
        const string FEATURE_NUM_CPU = "NUM_CPU";

        protected override void Apply(CatalogRuleInput input, CatalogRuleOutput result, List<Product> products)
        {
            var minCpuPreRuleSatisfied = products.Any(product => product.ProductFeatures != null 
                && product.ProductFeatures.Any(feature => feature.ProductFeatureCode.ToUpperInvariantSmart() == FEATURE_MIN_CPU));

            if (!minCpuPreRuleSatisfied)
            {
                return;
            }

            var fullRuleName = typeof(RamRule).FullName.ToUpperInvariantSmart();
            foreach (var product in products.Where(product => input.EvaluatedProductCodes.Contains(product.ProductCodeCI)))
            {
                result.RuleApplicability[product.ProductCodeCI] = true;

                var ruleExist = input.Rules.Any(rule => !String.IsNullOrWhiteSpace(rule.ApplicabilityVerifier) && rule.ApplicabilityVerifier.ToUpperInvariantSmart() == fullRuleName 
                    && (!String.IsNullOrWhiteSpace(rule.ProductACode) && rule.ProductACode.ToUpperInvariantSmart() == product.ProductCodeCI 
                        || !String.IsNullOrWhiteSpace(rule.CategoryACode) && (product.ProductCategoryCodeCI == rule.CategoryACode.ToUpperInvariantSmart() 
                            || product.ProductParentCategoryCodes != null && product.ProductParentCategoryCodes.Contains(rule.CategoryACode.ToUpperInvariantSmart()))));
                
                if (ruleExist && product.ProductFeatures != null)
                {
                    var cpuNumberFeature = product.ProductFeatures.FirstOrDefault(feature => feature.ProductFeatureCode.ToUpperInvariantSmart() == FEATURE_NUM_CPU);
                    if (cpuNumberFeature != null)
                    {
                        int reqCpuNumber;
                        int minCpuNumber;
                        if (Int32.TryParse(cpuNumberFeature.Value, out reqCpuNumber))
                        {
                            var isApply = result.RuleApplicability[product.ProductCodeCI] = products.Any(prod => prod.ProductFeatures != null
                                && prod.ProductFeatures.Any(feature => feature.ProductFeatureCode.ToUpperInvariantSmart() == FEATURE_MIN_CPU
                                && Int32.TryParse(feature.Value, out minCpuNumber) && reqCpuNumber >= minCpuNumber));

                            if (!isApply)
                                result.Success = false;
                        }
                    }
                }
            }
        }
    }
}