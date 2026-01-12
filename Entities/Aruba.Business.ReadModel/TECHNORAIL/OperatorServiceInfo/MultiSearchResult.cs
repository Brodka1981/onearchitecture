namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class MultiSearchResult
    {
        public int? OrderId { get; set; }
        public string MultiOrderId { get; set; }
        public int? ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCategory { get; set; }
        public int? ArticleId { get; set; }
        public string ArticleDescription { get; set; }
        public string Status { get; set; }
        public int? CustomerId { get; set; }
        public string Login { get; set; }
    }
}