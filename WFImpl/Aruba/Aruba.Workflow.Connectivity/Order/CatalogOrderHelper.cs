using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Workflow.Connectivity
{
    public class CatalogOrderHelper
    {
        private readonly COMM_ReadModelInterface _readModelInterface;
        private readonly Catalog _catalog;

        public CatalogOrderHelper(Catalog catalog, COMM_ReadModelInterface readModelInterface)
        {
            _catalog = catalog;
            _readModelInterface = readModelInterface;
        }

        public decimal? GetProductPrice(string productCode, string parentProductCode, PricingType pricingType, int duration, int quantity = 1)
        {
            decimal? price = GetProductBasePrice(productCode, pricingType);

            if (price.HasValue)
            {
                price = _readModelInterface.GetProductPriceModified(_catalog, productCode, parentProductCode, (int)pricingType, quantity, price.Value);

                List<DiscountItem> discountItems = _readModelInterface.GetItemsDiscount(_catalog.PriceList.BrandCode, _catalog.PriceList.PriceListCode, productCode, GetCategoryCodeOfProduct(productCode),
                    duration, quantity, price.Value, new Dictionary<string, string>(), (int)pricingType, null);

                if (discountItems.Count > 0)
                {
                    price = discountItems[0].DiscountedPrice;
                }
            }

            return price;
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
