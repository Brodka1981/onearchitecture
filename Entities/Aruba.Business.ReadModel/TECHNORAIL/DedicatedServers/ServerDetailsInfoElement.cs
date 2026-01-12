using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class ServerDetailsInfoElement
    {
        public ServerDetailsInfoElement()
        {
            ParentCategoryCodes = new List<string>();
        }

        public int ArticleId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductCategoryCode { get; set; }
        public string ParentCategoryCode { get; set; }
        public List<string> ParentCategoryCodes { get; set; }
        public decimal? Price { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? FuturePrice { get; set; }
        public decimal? VatRate { get; set; }
        public int Quantity { get; set; }
        public int SumQuantity { get; set; }
        public int Duration { get; set; }
        public string DescriptionArt { get; set; }
        public string DescriptionFullArt { get; set; }
        public DateTime? ServerExpiration { get; set; }
        public int ProductCategoryId { get; set; }
        public bool IsUpgrade { get; set; }
        public bool IsRenew { get; set; }
        public List<ProductFeature> ProductFeatures { get; set; }
        public int? RealArticleId { get; set; }
        public string ArticleType { get; set; }
        public int ProductSubCategoryId { get; set; }
        public int? OrderId { get; set; }
        public bool UpgradeBlocked { get; set; }
        
    }
}