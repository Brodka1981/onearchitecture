
namespace Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry
{
    public class PostWindow
    {
        public string ChannelType { get; set; }
        public string ProductCode { get; set; }
        public System.Guid WindowID { get; set; }
        public int Threshold { get; set; }
        public int Duration { get; set; }
    }
}
