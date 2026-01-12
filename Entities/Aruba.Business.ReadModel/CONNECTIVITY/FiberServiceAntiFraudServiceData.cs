using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceAntiFraudServiceData
    {
        public DateTime? DeactivationRequestedOnUtc { get; set; }
        public string ActivationBuildingId { get; set; }
        public long? ActivationEgonAddressNumberId { get; set; }
        public FiberServiceProvider Provider { get; set; }
    }
}