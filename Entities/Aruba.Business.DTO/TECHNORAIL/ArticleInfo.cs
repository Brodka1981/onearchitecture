using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Aruba.Business.DTO
{
    public class ArticleInfo : ICloneable
    {
        public List<AttributeInfo> Attributes { get; set; }
        public string Description { get; set; }
        public int ParentRowID { get; set; }
        public List<PriceInfo> Prices { get; set; }
        public int ProductID { get; set; } //It's the ArticleID!!!
        public int Quantity { get; set; }
        public int TotalQuantity { get; set; }
        public int RowOrderID { get; set; }
        public int Duration { get; set; }
        public decimal? FuturePrice { get; set; }
        public string ProductCode { get; set; }
        public string ParentProductCode { get; set; }
        public bool IsRenew { get; set; }
        public bool IsFree { get; set; }

        public decimal PricesByType(PaymentTypes paymentType)
        {
            if (paymentType == PaymentTypes.Monthly && FuturePrice.HasValue)
                return FuturePrice.Value;

            var price = Prices.SingleOrDefault(p => p.PaymentType == paymentType);
            if (price == null) return 0;
            return price.Value * Quantity;
        }
        public decimal PricesByTypeSingleQuantity(PaymentTypes paymentType)
        {
            if (paymentType == PaymentTypes.Monthly && FuturePrice.HasValue)
                return FuturePrice.Value;

            var price = Prices.SingleOrDefault(p => p.PaymentType == paymentType);
            if (price == null) return 0;
            return price.Value;
        }

        public bool HasAdditionalCosts()
        {
            return Prices.Any(p => p.PaymentType == DTO.PaymentTypes.OneTimeRenewAdditionalCost);
        }

        public bool isPackageArticle()
        {
            return this.Attributes.Any(x => x.Value.Equals("PACKAGE_ARTICLE"));
        }
		
		 public bool isDefaultBanda()
        {
			return this.Attributes.Any(x => x.Value.Equals("SIBandaDefault"));
        }

        public bool isAccessoryArticle()
        {
            return this.Attributes.Any(x => x.Value.Equals("ACCESSORI"));
        }
        public bool isSSLArticle()
        {
            return this.Attributes.Any(x => x.Value.Equals("SSL"));
        }

        public bool isServerArticle()
        {
            return this.Attributes.Any(x => x.Value.Equals("SERVER"));
        }

        public bool isManaged()
        {
            return this.Attributes.Any(x => x.Value.Equals("MANAGED"));
        }

        public bool isWebmatrix()
        {
            return this.Attributes.Any(x => x.Value.Equals("WEBMATRIX"));
        }

        private readonly int[] SpecialTipoVenditaArticleIDsFirstOrder = { 899 };
        private readonly int[] SpecialTipoVenditaArticleIDsRenewal = { 376, 2100, 2101 };
		
		public int findIdTipoVendita(bool isRenewal)
        {
            return !isRenewal && (SpecialTipoVenditaArticleIDsFirstOrder.Contains(ProductID) || isSSLArticle()) || isRenewal && SpecialTipoVenditaArticleIDsRenewal.Contains(ProductID)
                ? 2
                : 1;
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
