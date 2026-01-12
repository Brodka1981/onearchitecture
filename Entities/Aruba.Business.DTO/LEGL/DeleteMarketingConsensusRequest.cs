namespace Aruba.Business.DTO
{
    public class DeleteMarketingConsensusRequest
    {
        public int CustomerId { get; set; }
        public string CustomerEmailSha256 { get; set; }
        public bool UnsubscribeFromMagnews { get; set; }
    }
}
