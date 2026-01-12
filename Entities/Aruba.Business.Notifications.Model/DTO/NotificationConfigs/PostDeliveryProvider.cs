using Aruba.Business.Notifications.Model.Enums;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PostDeliveryProvider
    {
        public int ProviderTypeID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ProviderConfig { get; set; }
        public int CertificationTypeID { get; set; }
    }
}
