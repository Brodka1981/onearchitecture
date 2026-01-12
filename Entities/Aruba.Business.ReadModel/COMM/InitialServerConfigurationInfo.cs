namespace Aruba.Business.ReadModel
{
    public class InitialServerConfigurationInfo
    {
        public string ProductCode { get; set; }

        public int? ArticleID { get; set; }

        public string Description { get; set; }

        public int Quantity { get; set; }

        public bool IsBundle { get; set; }

        public bool IsBaseConfig { get; set; }

        public bool IsMasterServiceArticle { get; set; }

        public decimal OriginalPrice { get; set; }

        public decimal? DefaultPriceActivation { get; set; }

        public decimal? DefaultPriceRecurring { get; set; }

        public decimal? DefaultPriceCost { get; set; }

        public bool ArticleAccountingOneTime { get; set; }

        public bool ArticleAccountingRecurrent { get; set; }

        public int? CategoryId { get; set; }

        public int? SubCategoryId { get; set; }
    }
}