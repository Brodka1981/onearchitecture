using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberYoloCyberSecurityService
    {
        public int AdditionalServiceId { get; set; }
        public string ServiceNumber { get; set; }
        public string ServiceNumber2 { get; set; }
        public string SerialNumber1 { get; set; }
        public string SerialNumber2 { get; set; }
        public ServiceStatuses ServiceStatus { get; set; }
        public FiberServiceWorkOrderStatus? ActivationWorkOrderStatus { get; set; }
        public FiberServiceWorkOrderStatus? DeactivationWorkOrderStatus { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? DeactivationDate { get; set; }
        public int InstanceIndex { get; set; }
        public int LastChangeId { get; set; }
    }
}