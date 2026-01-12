namespace Aruba.Business.Infrastructure.Model.ReadModel.ServiceExpiry
{
    public class ServiceExpiryWindow
    {
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public System.Guid WindowID { get; set; }
        public int Threshold { get; set; }
        public int Duration { get; set; }
    }
}
