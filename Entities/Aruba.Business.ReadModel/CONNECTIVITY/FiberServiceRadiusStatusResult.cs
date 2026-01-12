using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRadiusStatusResult
    {
        public List<FiberServiceRadiusStatus> RadiusStatuses { get; set; }
    }

    public class FiberServiceRadiusStatus
    {
        public DateTime? CheckDateUtc { get; set; }
        public string AcctStatusType { get; set; }
        public string FramedIpAddress { get; set; }
        public string AcctOutputOctets { get; set; }
        public string DiscCauseExt { get; set; }
        public string DisconnectCause { get; set; }
    }
}