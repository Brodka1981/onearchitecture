using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.COMM;
using Aruba.Common.Extensions.DTO;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    public abstract class CustomPriceModifierBase : ICustomPriceModifier
    {
        protected void Validate(PriceModifierInput input)
        {
            if (input.OrderedProducts == null)
                throw new ArgumentNullException("input.OrderedProducts");

            if (input.PriceList == null || string.IsNullOrEmpty(input.PriceList.PriceListCode))
                throw new ArgumentNullException("input.PriceList");

            if (input.ModifierRules == null || !input.ModifierRules.Any())
                throw new ArgumentNullException("input.ModifierRules");

            if (input.PriceListElements == null || !input.PriceListElements.Any())
                throw new ArgumentNullException("input.PriceListElements");
        }

        public abstract void ApplyOnServerDetails(DTO.ServerDetailsPriceModifierInput input);

        protected abstract string GetProductFeatureCode();

        protected abstract void ApplyInternal(PriceModifierInput input, PriceModifierOutput output, Dictionary<string, List<Product>> flattenProductList);

        public PriceModifierOutput Apply(PriceModifierInput input)
        {
            PriceModifierOutput result = new PriceModifierOutput();

            Validate(input);//validate input data

            var flattenedProducts = new Dictionary<string, List<Product>>();//KEY - Root product code, Value - all child products.

            foreach (Product orderedProduct in input.OrderedProducts)
            {
                if (flattenedProducts.ContainsKey(orderedProduct.ProductCodeCI))
                    flattenedProducts[orderedProduct.ProductCodeCI].First(p => p.ProductCodeCI == orderedProduct.ProductCodeCI).Quantity += orderedProduct.Quantity;
                else
                    flattenedProducts.Add(orderedProduct.ProductCodeCI, new List<Product>(new[] { orderedProduct }));

                flattenedProducts[orderedProduct.ProductCodeCI].AddRange(FlattenProducts(orderedProduct));
            }

            ApplyInternal(input, result, flattenedProducts);

            result.Success = true;
            return result;
        }

        protected List<Product> FlattenProducts(Product product)
        {
            var results = new List<Product>();

            if (product != null && product.Children != null && product.Children.Any())
            {
                results.AddRange(product.Children);

                product.Children.ForEach(prod => results.AddRange(FlattenProducts(prod)));
            }

            return results;
        }
    }
}