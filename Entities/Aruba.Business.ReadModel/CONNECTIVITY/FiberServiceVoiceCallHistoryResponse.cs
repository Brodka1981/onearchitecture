using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceVoiceCallHistoryResponse
    {
        public int TotalItems { get; set; }
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public int PageCount { get; set; }
        public IList<FiberServiceVoceCallHistoryItem> CallHistory { get; set; }
    }

    public class FiberServiceVoceCallHistoryItem
    {
        public DateTime Timestamp { get; set; }
        public TypologyCall Status { get; set; }
        public string MaskedNumber { get; set; }
        public TimeSpan Duration { get; set; }
        public decimal Cost { get; set; }
    }

    public enum TypologyCall
    {
        Undefined,
        Incoming,
        Outgoing,
        Lost
    }
}
