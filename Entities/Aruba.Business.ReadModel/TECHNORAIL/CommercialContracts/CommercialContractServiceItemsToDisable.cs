namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceItemsToDisable
    {
        public int ServiceId { get; set; }
        public int ServiceItemId { get; set; }
        public int ArticleId { get; set; }
        public string ResourceCode { get; set; }
        public int LoginId { get; set; }
    }
}