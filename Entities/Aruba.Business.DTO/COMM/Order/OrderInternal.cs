using System.Collections.Generic;
using System.Linq;

namespace Aruba.Business.DTO
{
    public class OrderInternal
    {
        public string CustomerCode { get; set; }
        public string CustomerCodeCI { get { return CustomerCode.ToUpperInvariantSmart(); } }
	    public List<int> CustomerIdentityIDs  { get; set; }
        public string CompanyCode { get; set; }
        public string CompanyCodeCI { get { return CompanyCode.ToUpperInvariantSmart(); } }
        public string BrandCode { get; set; }
        public string BrandCodeCI { get { return BrandCode.ToUpperInvariantSmart(); } }
        public string CurrencyCode { get; set; }
        public string CurrencyCodeCI { get { return CurrencyCode.ToUpperInvariantSmart(); } }
	    public decimal TotalPriceBeforeVat  { get; set; }
        public decimal TotalPriceWithVat { get; set; }
        public List<OrderElementInternal> OrderElements { get; set; }
        public List<LegalContractSignature> ContractSignatures { get; set; }
        public bool IsRenewal { get; set; }
        public int? IdToRenew { get; set; }

        public OrderInternal() { }

        public OrderInternal(Order order)
        {
            this.CustomerCode = order.CustomerCode;
            this.CompanyCode = order.CompanyCode;
            this.BrandCode = order.BrandCode;
            this.ContractSignatures = order.ContractSignatures;

            if (order.OrderElements != null && order.OrderElements.Any())
            {
                this.OrderElements = order.OrderElements.Select(el => new OrderElementInternal()
                {
                    ElementNumber = el.ElementNumber,
                    ParentElementNumber = el.ParentElementNumber,
                    Periods = el.Periods,
                    ProductCode = el.ProductCode,
                    ProductVariantCode = el.ProductVariantCode,
                    ProvisioningParameters = el.ProvisioningParameters,
                    Quantity = el.Quantity
                }).ToList();
            }
        }

        public OrderInternal(OrderToDedicatedServerOrderMappingResult order)
        {
            this.CustomerCode = order.DedicatedServerOrder.CustomerID.ToString();
            this.CompanyCode = "ARUBA";
            this.BrandCode = "Aruba";
            this.ContractSignatures = null;
            this.OrderElements = new List<OrderElementInternal>();

            if (order.DedicatedServerOrder != null && order.DedicatedServerOrder.ListOfProducts.Any() && order.DedicatedServerOrder.ListOfProducts.FirstOrDefault().Articles.ListOfArticles.Any())
            {
                foreach(var element in order.DedicatedServerOrder.ListOfProducts.FirstOrDefault().Articles.ListOfArticles.Where(a => !string.IsNullOrWhiteSpace(a.ProductCode)))
                {
                    this.OrderElements.Add(new OrderElementInternal() {                        
                        Periods = element.Duration,
                        ProductCode = element.ProductCode,                                                
                        Quantity = element.Quantity
                    });
                }
            }
        }
        

    }
}