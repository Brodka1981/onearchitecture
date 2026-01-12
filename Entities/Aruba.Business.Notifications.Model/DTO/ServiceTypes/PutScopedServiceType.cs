using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PutScopedServiceType
    {
        public int ServiceTypeID { get; set; }
        public string Description { get; set; }
        public List<DTO.ServiceTypeProvider> DeliveryProviders { get; set; }
    }
}
