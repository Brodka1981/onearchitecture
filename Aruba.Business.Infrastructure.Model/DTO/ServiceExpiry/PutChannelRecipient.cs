namespace Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry
{
    public class PutChannelRecipient
    {
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public string RecipientCode { get; set; }
        public int Index { get; set; }
    }
}
