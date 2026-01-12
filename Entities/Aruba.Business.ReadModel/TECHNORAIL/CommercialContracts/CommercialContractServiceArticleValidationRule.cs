namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceArticleValidationRule
    {
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public int? ServiceArticleId { get; set; }
        public int? CompatibilityCategoryId { get; set; }
        public int? CompatibilitySubCategoryId { get; set; }
        public int? CompatibilityArticleId { get; set; }
        public bool IsOrRule { get; set; }
        public int? MinQuantity { get; set; }
        public int? MaxQuantity { get; set; }
    }
}