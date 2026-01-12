using Aruba.Business.ReadModel;
using Aruba.Common.Extensions.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.DedicatedServerCustomPriceListModifiers
{
    /// <summary>
    /// This custom modifier change price if the 2 products are togheter
    /// ProductID is the product to change price
    /// </summary>
    public class ParentNotRootCustomModifier : CustomPriceModifierBase
    {
        protected override void ApplyInternal(DTO.PriceModifierInput input, DTO.PriceModifierOutput output, Dictionary<string, List<DTO.Product>> flattenProductList)
        {
            //ParentProductID can't be root
            //ProductID is the product to change price

            var fullRuleName = GetType().FullName.ToUpperInvariant();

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
                        foreach (var modifierRule in input.ModifierRules.Where(modifier => CheckMofifier(modifier, fullRuleName, childProducts, input.OrderedProducts)))                        
                        {
                            foreach (var price in priceListElement.ProductPricings.Where(element => string.Equals(element.PriceListCode.ToUpperInvariantSmart(), input.PriceList.PriceListCode.ToUpperInvariantSmart())))
                            {
                                decimal priceToApply = 0;

                                if (modifierRule.Price.HasValue)
                                {
                                    priceToApply = modifierRule.Price.Value;
                                }
                                else if (modifierRule.DiscountRate.HasValue)
                                {
                                    priceToApply = price.Price - (price.Price * modifierRule.DiscountRate.Value);
                                }

                                price.Price = priceToApply;
                               
                            }
                        }                        

                        loopResult.PriceListElements.Add(childProducts.ProductCodeCI, priceListElement);
                    }
                }

                output.CustomModifierResults.Add(loopResult);

            }
           
        }

        private bool CheckMofifier(PriceModifierRule rule, string assemblyFullName, Product product, List<Product> productsInOrder)
        {
            if (rule.CustomModifier.ToUpperInvariantSmart() == assemblyFullName.ToUpperInvariantSmart())
            {
                //Check for ProductCode A
                if ((!string.IsNullOrEmpty(rule.ProductCode.ToUpperInvariantSmart()) && !string.IsNullOrEmpty(product.ProductCode.ToUpperInvariantSmart())) &&
                    (rule.ProductCode.ToUpperInvariantSmart() == product.ProductCode.ToUpperInvariantSmart()) 
                    )
                {
                    //Check for ProductCode B
                    if(!string.IsNullOrEmpty(rule.ParentProductCode) && productsInOrder.Any(o=>o.ProductCode.ToUpperInvariantSmart()==rule.ParentProductCode.ToUpperInvariantSmart())){
                        return true;
                    }
                    //Check for ProductCategoryCode B
                    else if(!string.IsNullOrEmpty(rule.ParentCategoryCode) && productsInOrder.Any(o=>o.ProductCategoryCode.ToUpperInvariantSmart()==rule.ParentCategoryCode.ToUpperInvariantSmart())){
                        return true;
                    }else{
                        return false;
                    }
                }
                //Check for ProductCategoryCode A
                else if((!string.IsNullOrEmpty(rule.CategoryCode.ToUpperInvariantSmart()) && !string.IsNullOrEmpty(product.ProductCategoryCode.ToUpperInvariantSmart())) &&
                    (rule.CategoryCode.ToUpperInvariantSmart() == product.ProductCategoryCode.ToUpperInvariantSmart()) 
                    )
                {
               
                    //Check for ProductCode B
                    if(!string.IsNullOrEmpty(rule.ParentProductCode) && productsInOrder.Any(o=>o.ProductCode.ToUpperInvariantSmart()==rule.ParentProductCode.ToUpperInvariantSmart())){
                        return true;
                    }
                    //Check for ProductCategoryCode B
                    else if(!string.IsNullOrEmpty(rule.ParentCategoryCode) && productsInOrder.Any(o=>o.ProductCategoryCode.ToUpperInvariantSmart()==rule.ParentCategoryCode.ToUpperInvariantSmart())){
                        return true;
                    }else{
                        return false;
                    }
                }else{
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        public override void ApplyOnServerDetails(DTO.ServerDetailsPriceModifierInput input)
        {
            
        }

        protected override string GetProductFeatureCode()
        {
            return "";
        }
    }
}
