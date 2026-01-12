using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberYoloCurrentServicesResult
    {
        public ServiceStatuses CyberSecurityStatus { get; set; }
        public FiberYoloCyberSecurityService CyberSecurityDetails { get; set; }
        public ServiceStatuses HomeAssistanceStatus { get; set; }
        public DateTime? HomeAssistanceEffectiveDate { get; set; }
        public FiberYoloHomeAssistanceService HomeAssistanceDetails { get; set; }
    }
}