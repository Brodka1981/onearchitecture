namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceInfo
    {
        public int ArticleId { get; set; }

        public int? CategoryId { get; set; }

        public bool ArticleAccountingOneTime { get; set; }

        public bool ArticleAccountingRecurrent { get; set; }

        public int? SubCategoryId { get; set; }

        public string ArticleDescription { get; set; }

        public int ServiceType { get; set; }
        public bool IsCustom { get; set; }
    }
}