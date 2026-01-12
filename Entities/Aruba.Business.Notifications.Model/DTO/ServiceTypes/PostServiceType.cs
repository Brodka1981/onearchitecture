using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PostServiceType
    {
        public string ServiceTypeCode { get; set; }
        public string Description { get; set; }
        public List<DTO.ServiceTypeProvider> DeliveryProviders { get; set; }
    }
}
