namespace Aruba.Business.ReadModel
{
    public class CommercialContractSubcategoryInfo
    {
        public int SubcategoryId { get; set; }

        public int CategoryId { get; set; }

        public string SubcategoryName { get; set; }

        public int? SortOrder { get; set; }
    }
}