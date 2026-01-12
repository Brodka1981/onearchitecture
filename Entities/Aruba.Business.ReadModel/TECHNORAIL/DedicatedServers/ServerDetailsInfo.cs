using System;

namespace Aruba.Business.ReadModel
{
    public class ServerDetailsInfo
    {
        public int ArticleId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? Price { get; set; }
        public decimal? FuturePrice { get; set; }
        public int Quantity { get; set; }
        public int Duration { get; set; }
        public string DescriptionArt { get; set; }
        public string DescriptionFullArt { get; set; }
        public string ProductCategoryCode { get; set; }
        public DateTime? ServerExpiration { get; set; }
    }

    public class ServerDetailsProductInfo
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductCategoryCode { get; set; }
    }
}