namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceTypeCategory
    {
        public int ServiceType { get; set; }
        public int? CompatibilityCategoryId { get; set; }
        public int? CompatibilitySubCategoryId { get; set; }
        public int? CompatibilityArticleId { get; set; }
    }
}