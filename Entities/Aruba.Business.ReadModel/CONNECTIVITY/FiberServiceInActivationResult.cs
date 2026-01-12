using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceInActivationResult
    {
        public int? CurrentPage { get; set; }
        public int TotalRecord { get; set; }
        public List<FiberServiceInActivation> FiberServices { get; set; }
    }

    public class FiberServiceInActivation
    {
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public ConnectivityServiceStatus ConnectivityStatus { get; set; }
        public FiberServiceProvider Provider { get; set; }
        public FiberServiceConnectionType ConnectionType { get; set; }
        public DateTime? ActivationRequestDateOnUtc { get; set; }
        public DateTime? ActivationSuspendedDateOnUtc { get; set; }
        public DateTime? ActivationAppointmentDate { get; set; }
        public bool IsActivationAppointmentDateConfirmed { get; set; }
        public string ContactLastName { get; set; }
        public FiberServiceType FiberServiceType { get; set; }
        public string Area { get; set; }
        public bool HasRouter { get; set; }
        public string StatusReason { get; set; }
        public string Note { get; set; }
        public string Login { get; set; }
        public FiberServiceActivationType FiberServiceActivationType { get; set; }
        public int? ActivationWaitDays { get; set; }
        public ServiceStatuses InternalStatus { get; set; }
    }
}