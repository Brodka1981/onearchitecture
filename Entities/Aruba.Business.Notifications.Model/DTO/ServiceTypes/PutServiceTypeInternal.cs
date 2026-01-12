using System.Collections.Generic;

namespace Aruba.Business.Notifications.Model.DTO
{
    public class PutServiceTypeInternal
    {
        public bool IsScoped { get; set; }
        public int ServiceTypeID { get; set; }
        public string ServiceTypeCode { get; set; }
        public string Description { get; set; }
        public List<DTO.ServiceTypeProvider> DeliveryProviders { get; set; }

        public PutServiceTypeInternal()
        {

        }

        public PutServiceTypeInternal(DTO.PutServiceType putServiceType)
        {
            IsScoped = false;
            ServiceTypeID = putServiceType.ServiceTypeID;
            ServiceTypeCode = putServiceType.ServiceTypeCode;
            Description = putServiceType.Description;
            DeliveryProviders = new List<ServiceTypeProvider>(putServiceType.DeliveryProviders);
        }

        public PutServiceTypeInternal(DTO.PutScopedServiceType putScopedServiceType)
        {
            IsScoped = true;
            ServiceTypeCode = null;
            ServiceTypeID = putScopedServiceType.ServiceTypeID;
            Description = putScopedServiceType.Description;
            DeliveryProviders = new List<ServiceTypeProvider>(putScopedServiceType.DeliveryProviders);
        }
    }
}
