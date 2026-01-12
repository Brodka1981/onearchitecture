using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using ReadModel = Aruba.Interfaces.ReadModel;
using Aruba;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.WebApi.Controllers.Order
{
    public class OrderCalculationEngine
    {
        
        private ReadModel.COMM_ReadModelInterface _readModelInterface;
        private List<RM.ProductInfo> _allProducts;

        public OrderCalculationEngine(UserContext UserContext)
        {            
            _readModelInterface = new ReadModel.COMM_ReadModelInterface(UserContext);
            _allProducts = _readModelInterface.GetProductsOfCompany();
        }

        public List<DTO.OrderElementPrice> CalculateProductPrice(string customerCode, string brandCode, string productCode, string parentProductCode, int quantity, int duration, List<DTO.OrderElementProvisioningParameter> provisioningParameters, List<int> pricingTypeIDToConsider,out string currencyID)
        {            

            //Create empty list for pricings
            var prices = new List<DTO.OrderElementPrice>();

            //Get information of product selected
            var productInfo = _allProducts.Where(prod => prod.ProductCode == productCode).FirstOrDefault();            
            var parentProductInfo = _allProducts.Where(prod => prod.ProductCode == parentProductCode).FirstOrDefault();            

            //Get the catalog
            var catalog = _readModelInterface.GetCatalog(customerCode, brandCode, productInfo.ProductCategoryCode, true);
            
            //Get the priceListElement for the curret product
            var product = catalog.Products.Where(prod => prod.ProductCode == productCode).FirstOrDefault();
            var priceLists = product.ProductPricings.Where(ple => pricingTypeIDToConsider.Contains(ple.PricingTypeID)).ToList();

            //Assign the Currency
            currencyID = catalog.PriceList.CurrencyCode;

            //Get optional PriceModifier for the product
            var lstPriceModMatched = new List<RM.PriceModifierRule>();

            foreach (var priceList in priceLists)
            {          
                             
                //Check if exists a Modifier for this product
                foreach (var priceMod in catalog.PriceModifierRules)
                {
                    if ((priceMod.CustomerCode == customerCode || priceMod.CustomerCode == null) &&
                        (priceMod.ProductCode == productInfo.ProductCode || priceMod.ProductCode == null) &&
                        (priceMod.CategoryCode == productInfo.ProductCategoryCode || priceMod.CategoryCode == null) &&
                        (priceMod.ParentProductCode == (parentProductInfo!=null?parentProductInfo.ProductCode:null) || priceMod.ParentProductCode == null) &&
                        (priceMod.ParentCategoryCode == (parentProductInfo!=null?parentProductInfo.ProductCategoryCode:null) || priceMod.ParentCategoryCode == null) &&
                        (priceMod.PriceListCode == priceList.PriceListCode || priceMod.PriceListCode == null) &&
                        (priceMod.PricingTypeID == priceList.PricingTypeID || priceMod.PricingTypeID == null) &&
                        (provisioningParameters.Any(pp => pp.ParameterName==priceMod.ProvisioningParameterName) || priceMod.ProvisioningParameterName == null) &&
                        (provisioningParameters.Any(pp => pp.ParameterValue.ContainsIfNotNull(priceMod.ProvisioningParameterValueExpression)) || priceMod.ProvisioningParameterValueExpression == null) 
                        )
                    {
                        lstPriceModMatched.Add(priceMod);
                    }
                }
                
                //Get the first that match well with features
                var selectedPriceModifier = lstPriceModMatched
                    .OrderByDescending(l => l.CustomerCode)
                    .ThenByDescending(l => l.ProductCode)
                    .ThenByDescending(l => l.CategoryCode)
                    .ThenByDescending(l => l.ParentProductCode)
                    .ThenByDescending(l => l.ParentCategoryCode)
                    .ThenByDescending(l => l.PriceListCode)
                    .ThenByDescending(l => l.PricingTypeID)
                    .ThenByDescending(l => l.ProvisioningParameterName)
                    .ThenByDescending(l => l.ProvisioningParameterValueExpression)
                    .FirstOrDefault();

                int? selectedPriceModifierID=null;
                decimal price = priceList.Price;

                //If exists a PriceModifier value it
                if (selectedPriceModifier != null && (selectedPriceModifier.Price.HasValue || selectedPriceModifier.DiscountRate.HasValue))
                {
                    selectedPriceModifierID = selectedPriceModifier.PriceModifierRuleID;

                    if(selectedPriceModifier.Price.HasValue){
                        price = selectedPriceModifier.Price.Value;
                    }
                    else
                    {
                        price -= price*selectedPriceModifier.DiscountRate.Value;
                    }                    
                }                

                //Check duration
                if (duration <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDERELEMENT_DURATION_EQUALZERO.AddPar(productCode));
                }
                else if (duration > priceList.MaxDurationPeriods.GetValueOrDefault(int.MaxValue))
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDERELEMENT_DURATION_OUTOFRANGE.AddPar(productCode));
                }
                else if ((duration % priceList.DurationPeriods) != 0)
                {
                    throw new WorkflowOperationException(MessageCodesOrder.VLD_ORDERELEMENT_DURATION_ISNOT_MULTIPLE.AddPar(productCode, duration, priceList.DurationPeriods));
                }

                //Prepare data to insert
                int? vatRateID = productInfo.VatRateID;
                decimal vatRate = (decimal)(productInfo.Rate == null ? 0 : productInfo.Rate);
                decimal priceBeforeVAT = price * quantity * (duration / priceList.DurationPeriods);
                decimal priceWithVAT = priceBeforeVAT * (1 + vatRate);

                //Add new element of price and calculate it
                prices.Add(new DTO.OrderElementPrice()
                {                    
                    PriceListElementID = priceList.PriceListElementID,
                    PriceModifierRuleID = selectedPriceModifierID,
                    PriceBeforeVAT = priceBeforeVAT,
                    PriceWithVAT = priceWithVAT,
                    VatRateID = vatRateID                  
                });

            }

            return prices;
        }

        public void FillOrderWithPrices(DTO.OrderInternal order, List<int> pricingTypeIDToConsider)
        {
            string currencyCode = null;
            order.TotalPriceBeforeVat = 0;
            order.TotalPriceWithVat = 0;
            foreach (var element in order.OrderElements)
            {
                string parentProductCode=null;
                if(element.ParentElementNumber != null){
                    parentProductCode = order.OrderElements.Where(prod => prod.ElementNumber == element.ParentElementNumber).FirstOrDefault().ProductCode;
                }
                var prices = CalculateProductPrice(order.CustomerCode, 
                                                   order.BrandCode, 
                                                   element.ProductCode, 
                                                   parentProductCode, 
                                                   element.Quantity, 
                                                   element.Periods,
                                                   element.ProvisioningParameters,
                                                   pricingTypeIDToConsider,
                                                   out currencyCode);
                element.Prices = prices;
                order.TotalPriceBeforeVat += prices.Sum(p => p.PriceBeforeVAT);
                order.TotalPriceWithVat += prices.Sum(p => p.PriceWithVAT);
            }

            order.CurrencyCode = currencyCode;                       

        }

    }
}