using System;
using System.Linq;
using System.Collections.Generic;
using Aruba.Common.Extensions.DTO;
using Aruba.Business.ReadModel;

namespace Aruba.Common.Extensions.DedicatedServerCustomCatalogRules
{
    public abstract class CustomCatalogRuleBase : ICustomCatalogRule
    {
        public CatalogRuleOutput Apply(CatalogRuleInput input)
        {
            if (input == null)
            {
                throw new ArgumentNullException("input");
            }
            if (input.Rules == null)
            {
                throw new ArgumentNullException("input.Rules");
            }
            if (input.OrderedProducts == null)
            {
                throw new ArgumentNullException("input.OrderedProducts");
            }
            if (input.EvaluatedProductCodes == null)
            {
                throw new ArgumentNullException("input.EvaluatedProductCodes");
            }

            var result = new CatalogRuleOutput
            {
                Success = true
            };
            result.RuleApplicability = new Dictionary<string,bool>();

            var flattenedProducts = new List<Product>();
            FlattenProducts(flattenedProducts, input.OrderedProducts);

            input.EvaluatedProductCodes = input.EvaluatedProductCodes.Select(code => code.ToUpperInvariantSmart()).ToList();

            Apply(input, result, flattenedProducts);

            return result;
        }

        protected abstract void Apply(CatalogRuleInput originalInput, CatalogRuleOutput result, List<Product> flattenedProducts);

        private void FlattenProducts(List<Product> flattenedProducts, List<Product> products)
        {
            foreach (var product in products)
            {
                flattenedProducts.Add(product);
                if (product.Children != null)
                {
                    FlattenProducts(flattenedProducts, product.Children);
                }
            }
        }
    }
}