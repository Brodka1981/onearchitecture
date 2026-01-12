namespace Aruba.Business.ReadModel
{
    public class CommercialContractArticleInfo
    {
        public int ArticleId { get; set; }

        public int? CategoryId { get; set; }

        public string CategoryName { get; set; }

        public int? SubCategoryId { get; set; }

        public string SubCategoryName { get; set; }

        public string ArticleDescription { get; set; }

        public int Quantity { get; set; }

        public bool IsBundle { get; set; }

        public bool IsBaseConfig { get; set; }

        public decimal OriginalPrice { get; set; }

        public decimal? DefaultPriceActivation { get; set; }

        public decimal? DefaultPriceRecurring { get; set; }

        public decimal? DefaultPriceCost { get; set; }

        public bool ArticleAccountingOneTime { get; set; }

        public bool ArticleAccountingRecurrent { get; set; }

        public bool IsCustomPackages { get; set; }
    }
}