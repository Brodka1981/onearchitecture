namespace Aruba.Business.ReadModel
{
    public class OrderArticle
    {
        public int? ArticleId { get; set; }
        public string Description { get; set; }
        public Enums.MultiOrderServiceStatus ServiceStatus { get; set; }
        public Enums.OrderStatus Status { get; set; }
    }
}
