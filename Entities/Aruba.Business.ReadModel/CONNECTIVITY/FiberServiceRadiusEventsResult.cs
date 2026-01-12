using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRadiusEventsResult
    {
        public int TotalRecords { get; set; }
        public List<FiberServiceRadiusEvent> Events { get; set; }
    }

    public class FiberServiceRadiusEvent
    {
        public DateTime Timestamp { get; set; }
        public string AcctStatusType { get; set; }
        public string AcctOutputOctets { get; set; }
        public string CallingStationId { get; set; }
        public string CiscoAvPairClientMacAddress { get; set; }
        public string UserCvid { get; set; }
        public string UserSvid { get; set; }
        public string FramedIPAddress { get; set; }
        public string DiscCauseExt { get; set; }
        public string DisconnectCause { get; set; }
        public string NasIdentifier { get; set; }
        public string UserPort { get; set; }
    }
}
