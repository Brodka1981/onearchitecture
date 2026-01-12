using System;

namespace Aruba.Business.ReadModel
{
    public class ServiceOrderToProcess
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public int ClassOfServiceId { get; set; }
        public int ProvisioningTypeId { get; set; }
        public DateTime NextDateTimeToProcessFrom { get; set; }
    }
}
