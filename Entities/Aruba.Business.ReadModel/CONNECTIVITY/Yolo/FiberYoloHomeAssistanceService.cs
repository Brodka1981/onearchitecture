using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberYoloHomeAssistanceService
    {
        public int AdditionalServiceId { get; set; }
        public string ServiceNumber { get; set; }
        public long EgonAddressId { get; set; }
        public string ProvinceCode { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string AddressName { get; set; }
        public string AddressNumber { get; set; }
        public string AddressNumberExtension { get; set; }
        public ServiceStatuses ServiceStatus { get; set; }
        public FiberServiceWorkOrderStatus? ActivationWorkOrderStatus { get; set; }
        public FiberServiceWorkOrderStatus? DeactivationWorkOrderStatus { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public int InstanceIndex { get; set; }
        public int LastChangeId { get; set; }
    }
}