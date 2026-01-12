using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceParentalControlSettingHistoryEntry
    {
        public int SettingId { get; set; }
        public string DnsServerName { get; set; }
        public List<int> FilterIds { get; set; }
        public string RequestedBy { get; set; }
        public DateTime RequestedOnUtc { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingDetails { get; set; }
        public string RadiusResponse { get; set; }
        public string RadiusRequest { get; set; }
    }
}