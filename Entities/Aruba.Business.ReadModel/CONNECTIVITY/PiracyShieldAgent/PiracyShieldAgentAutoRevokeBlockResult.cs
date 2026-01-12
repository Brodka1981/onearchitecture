using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class PiracyShieldAgentAutoRevokeBlockResult
    {
        public int ToProcess { get; set; }
        public int Processed { get; set; }
        public int Failed { get; set; }
        public List<PiracyShieldAgentAutoRevokeBlockDetail> Details { get; set; }
    }

    public class PiracyShieldAgentAutoRevokeBlockDetail
    {
        public string ItemType { get; set; }
        public bool IsProcessed { get; set; }
        public string ProcessingError { get; set; }
    }
}
