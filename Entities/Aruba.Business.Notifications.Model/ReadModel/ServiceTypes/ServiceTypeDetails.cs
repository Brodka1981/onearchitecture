using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class ServiceTypeDetails : ServiceType
    {
        public List<ServiceTypeProvider> DeliveryProviders { get; set; }
    }
}
